using System;
using System.Collections.Generic;
using UniLua.Tools;

namespace UniLua
{
	public class Parser
	{
		private const int MAXVARS = 200;

		private LLex Lexer;

		private FuncState CurFunc;

		private List<VarDesc> ActVars;

		private List<LabelDesc> PendingGotos;

		private List<LabelDesc> ActiveLabels;

		private LuaState Lua;

		private const int UnaryPrior = 8;

		private Parser()
		{
			ActVars = new List<VarDesc>();
			PendingGotos = new List<LabelDesc>();
			ActiveLabels = new List<LabelDesc>();
			CurFunc = null;
		}

		public static LuaProto Parse(ILuaState lua, ILoadInfo loadinfo, string name)
		{
			Parser parser = new Parser();
			parser.Lua = (LuaState)lua;
			parser.Lexer = new LLex(lua, loadinfo, name);
			FuncState funcState = new FuncState();
			parser.MainFunc(funcState);
			return funcState.Proto;
		}

		private LuaProto AddPrototype()
		{
			LuaProto luaProto = new LuaProto();
			CurFunc.Proto.P.Add(luaProto);
			return luaProto;
		}

		private void CodeClosure(ExpDesc v)
		{
			FuncState prev = CurFunc.Prev;
			InitExp(v, ExpKind.VRELOCABLE, Coder.CodeABx(prev, OpCode.OP_CLOSURE, 0, (uint)(prev.Proto.P.Count - 1)));
			Coder.Exp2NextReg(prev, v);
		}

		private void OpenFunc(FuncState fs, BlockCnt block)
		{
			fs.Lexer = Lexer;
			fs.Prev = CurFunc;
			CurFunc = fs;
			fs.Pc = 0;
			fs.LastTarget = 0;
			fs.Jpc = -1;
			fs.FreeReg = 0;
			fs.NumActVar = 0;
			fs.FirstLocal = ActVars.Count;
			fs.Proto.MaxStackSize = 2;
			fs.Proto.Source = Lexer.Source;
			EnterBlock(fs, block, false);
		}

		private void CloseFunc()
		{
			Coder.Ret(CurFunc, 0, 0);
			LeaveBlock(CurFunc);
			CurFunc = CurFunc.Prev;
		}

		private void MainFunc(FuncState fs)
		{
			ExpDesc e = new ExpDesc();
			BlockCnt block = new BlockCnt();
			OpenFunc(fs, block);
			fs.Proto.IsVarArg = true;
			InitExp(e, ExpKind.VLOCAL, 0);
			NewUpvalue(fs, "_ENV", e);
			Lexer.Next();
			StatList();
			CloseFunc();
		}

		private bool BlockFollow(bool withUntil)
		{
			switch (Lexer.Token.TokenType)
			{
			case 260:
			case 261:
			case 262:
			case 289:
				return true;
			case 277:
				return withUntil;
			default:
				return false;
			}
		}

		private bool TestNext(int tokenType)
		{
			if (Lexer.Token.TokenType == tokenType)
			{
				Lexer.Next();
				return true;
			}
			return false;
		}

		private void Check(int tokenType)
		{
			if (Lexer.Token.TokenType != tokenType)
			{
				ErrorExpected(tokenType);
			}
		}

		private void CheckNext(int tokenType)
		{
			Check(tokenType);
			Lexer.Next();
		}

		private void CheckCondition(bool cond, string msg)
		{
			if (!cond)
			{
				Lexer.SyntaxError(msg);
			}
		}

		private void EnterLevel()
		{
			Lua.NumCSharpCalls++;
			CheckLimit(CurFunc, Lua.NumCSharpCalls, 200, "C# levels");
		}

		private void LeaveLevel()
		{
			Lua.NumCSharpCalls--;
		}

		private void SemanticError(string msg)
		{
			Lexer.SyntaxError(msg);
		}

		private void ErrorLimit(FuncState fs, int limit, string what)
		{
			int lineDefined = fs.Proto.LineDefined;
			string arg = ((lineDefined != 0) ? string.Format("function at line {0}", lineDefined) : "main function");
			string msg = string.Format("too many {0} (limit is {1}) in {2}", what, limit, arg);
			Lexer.SyntaxError(msg);
		}

		private void CheckLimit(FuncState fs, int v, int l, string what)
		{
			if (v > l)
			{
				ErrorLimit(fs, l, what);
			}
		}

		private int RegisterLocalVar(string varname)
		{
			LocVar locVar = new LocVar();
			locVar.VarName = varname;
			locVar.StartPc = 0;
			locVar.EndPc = 0;
			CurFunc.Proto.LocVars.Add(locVar);
			return CurFunc.Proto.LocVars.Count - 1;
		}

		private VarDesc NewLocalVar(string name)
		{
			FuncState curFunc = CurFunc;
			int index = RegisterLocalVar(name);
			CheckLimit(curFunc, ActVars.Count + 1 - curFunc.FirstLocal, 200, "local variables");
			VarDesc varDesc = new VarDesc();
			varDesc.Index = index;
			return varDesc;
		}

		private LocVar GetLocalVar(FuncState fs, int i)
		{
			int index = ActVars[fs.FirstLocal + i].Index;
			Utl.Assert(index < fs.Proto.LocVars.Count);
			return fs.Proto.LocVars[index];
		}

		private void AdjustLocalVars(int nvars)
		{
			FuncState curFunc = CurFunc;
			curFunc.NumActVar += nvars;
			while (nvars > 0)
			{
				LocVar localVar = GetLocalVar(curFunc, curFunc.NumActVar - nvars);
				localVar.StartPc = curFunc.Pc;
				nvars--;
			}
		}

		private void RemoveVars(FuncState fs, int toLevel)
		{
			int num = fs.NumActVar - toLevel;
			while (fs.NumActVar > toLevel)
			{
				LocVar localVar = GetLocalVar(fs, --fs.NumActVar);
				localVar.EndPc = fs.Pc;
			}
			ActVars.RemoveRange(ActVars.Count - num, num);
		}

		private void CloseGoto(int g, LabelDesc label)
		{
			LabelDesc labelDesc = PendingGotos[g];
			Utl.Assert(labelDesc.Name == label.Name);
			if (labelDesc.NumActVar < label.NumActVar)
			{
				LocVar localVar = GetLocalVar(CurFunc, labelDesc.NumActVar);
				string msg = string.Format("<goto {0}> at line {1} jumps into the scope of local '{2}'", labelDesc.Name, labelDesc.Line, localVar.VarName);
				SemanticError(msg);
			}
			Coder.PatchList(CurFunc, labelDesc.Pc, label.Pc);
			PendingGotos.RemoveAt(g);
		}

		private bool FindLabel(int g)
		{
			LabelDesc labelDesc = PendingGotos[g];
			BlockCnt block = CurFunc.Block;
			for (int i = block.FirstLabel; i < ActiveLabels.Count; i++)
			{
				LabelDesc labelDesc2 = ActiveLabels[i];
				if (labelDesc2.Name == labelDesc.Name)
				{
					if (labelDesc.NumActVar > labelDesc2.NumActVar && (block.HasUpValue || ActiveLabels.Count > block.FirstLabel))
					{
						Coder.PatchClose(CurFunc, labelDesc.Pc, labelDesc2.NumActVar);
					}
					CloseGoto(g, labelDesc2);
					return true;
				}
			}
			return false;
		}

		private LabelDesc NewLebelEntry(string name, int line, int pc)
		{
			LabelDesc labelDesc = new LabelDesc();
			labelDesc.Name = name;
			labelDesc.Pc = pc;
			labelDesc.Line = line;
			labelDesc.NumActVar = CurFunc.NumActVar;
			return labelDesc;
		}

		private void FindGotos(LabelDesc label)
		{
			int num = CurFunc.Block.FirstGoto;
			while (num < PendingGotos.Count)
			{
				if (PendingGotos[num].Name == label.Name)
				{
					CloseGoto(num, label);
				}
				else
				{
					num++;
				}
			}
		}

		private void MoveGotosOut(FuncState fs, BlockCnt block)
		{
			int num = block.FirstGoto;
			while (num < PendingGotos.Count)
			{
				LabelDesc labelDesc = PendingGotos[num];
				if (labelDesc.NumActVar > block.NumActVar)
				{
					if (block.HasUpValue)
					{
						Coder.PatchClose(fs, labelDesc.Pc, block.NumActVar);
					}
					labelDesc.NumActVar = block.NumActVar;
				}
				if (!FindLabel(num))
				{
					num++;
				}
			}
		}

		private void BreakLabel()
		{
			LabelDesc item = NewLebelEntry("break", 0, CurFunc.Pc);
			ActiveLabels.Add(item);
			FindGotos(ActiveLabels[ActiveLabels.Count - 1]);
		}

		private void UndefGoto(LabelDesc gt)
		{
			string format = ((!Lexer.IsReservedWord(gt.Name)) ? "no visible label '{0}' for <goto> at line {1}" : "<{0}> at line {1} not inside a loop");
			string msg = string.Format(format, gt.Name, gt.Line);
			SemanticError(msg);
		}

		private void EnterBlock(FuncState fs, BlockCnt block, bool isLoop)
		{
			block.IsLoop = isLoop;
			block.NumActVar = fs.NumActVar;
			block.FirstLabel = ActiveLabels.Count;
			block.FirstGoto = PendingGotos.Count;
			block.HasUpValue = false;
			block.Previous = fs.Block;
			fs.Block = block;
			Utl.Assert(fs.FreeReg == fs.NumActVar);
		}

		private void LeaveBlock(FuncState fs)
		{
			BlockCnt block = fs.Block;
			if (block.Previous != null && block.HasUpValue)
			{
				int list = Coder.Jump(fs);
				Coder.PatchClose(fs, list, block.NumActVar);
				Coder.PatchToHere(fs, list);
			}
			if (block.IsLoop)
			{
				BreakLabel();
			}
			fs.Block = block.Previous;
			RemoveVars(fs, block.NumActVar);
			Utl.Assert(block.NumActVar == fs.NumActVar);
			fs.FreeReg = fs.NumActVar;
			ActiveLabels.RemoveRange(block.FirstLabel, ActiveLabels.Count - block.FirstLabel);
			if (block.Previous != null)
			{
				MoveGotosOut(fs, block);
			}
			else if (block.FirstGoto < PendingGotos.Count)
			{
				UndefGoto(PendingGotos[block.FirstGoto]);
			}
		}

		private UnOpr GetUnOpr(int op)
		{
			switch (op)
			{
			case 271:
				return UnOpr.NOT;
			case 45:
				return UnOpr.MINUS;
			case 35:
				return UnOpr.LEN;
			default:
				return UnOpr.NOUNOPR;
			}
		}

		private BinOpr GetBinOpr(int op)
		{
			switch (op)
			{
			case 43:
				return BinOpr.ADD;
			case 45:
				return BinOpr.SUB;
			case 42:
				return BinOpr.MUL;
			case 47:
				return BinOpr.DIV;
			case 37:
				return BinOpr.MOD;
			case 94:
				return BinOpr.POW;
			case 279:
				return BinOpr.CONCAT;
			case 284:
				return BinOpr.NE;
			case 281:
				return BinOpr.EQ;
			case 60:
				return BinOpr.LT;
			case 283:
				return BinOpr.LE;
			case 62:
				return BinOpr.GT;
			case 282:
				return BinOpr.GE;
			case 257:
				return BinOpr.AND;
			case 272:
				return BinOpr.OR;
			default:
				return BinOpr.NOBINOPR;
			}
		}

		private int GetBinOprLeftPrior(BinOpr opr)
		{
			switch (opr)
			{
			case BinOpr.ADD:
				return 6;
			case BinOpr.SUB:
				return 6;
			case BinOpr.MUL:
				return 7;
			case BinOpr.DIV:
				return 7;
			case BinOpr.MOD:
				return 7;
			case BinOpr.POW:
				return 10;
			case BinOpr.CONCAT:
				return 5;
			case BinOpr.EQ:
				return 3;
			case BinOpr.LT:
				return 3;
			case BinOpr.LE:
				return 3;
			case BinOpr.NE:
				return 3;
			case BinOpr.GT:
				return 3;
			case BinOpr.GE:
				return 3;
			case BinOpr.AND:
				return 2;
			case BinOpr.OR:
				return 1;
			case BinOpr.NOBINOPR:
				throw new Exception("GetBinOprLeftPrior(NOBINOPR)");
			default:
				throw new Exception("Unknown BinOpr");
			}
		}

		private int GetBinOprRightPrior(BinOpr opr)
		{
			switch (opr)
			{
			case BinOpr.ADD:
				return 6;
			case BinOpr.SUB:
				return 6;
			case BinOpr.MUL:
				return 7;
			case BinOpr.DIV:
				return 7;
			case BinOpr.MOD:
				return 7;
			case BinOpr.POW:
				return 9;
			case BinOpr.CONCAT:
				return 4;
			case BinOpr.EQ:
				return 3;
			case BinOpr.LT:
				return 3;
			case BinOpr.LE:
				return 3;
			case BinOpr.NE:
				return 3;
			case BinOpr.GT:
				return 3;
			case BinOpr.GE:
				return 3;
			case BinOpr.AND:
				return 2;
			case BinOpr.OR:
				return 1;
			case BinOpr.NOBINOPR:
				throw new Exception("GetBinOprRightPrior(NOBINOPR)");
			default:
				throw new Exception("Unknown BinOpr");
			}
		}

		private void StatList()
		{
			while (!BlockFollow(true))
			{
				if (Lexer.Token.TokenType == 274)
				{
					Statement();
					break;
				}
				Statement();
			}
		}

		private void FieldSel(ExpDesc v)
		{
			FuncState curFunc = CurFunc;
			ExpDesc expDesc = new ExpDesc();
			Coder.Exp2AnyRegUp(curFunc, v);
			Lexer.Next();
			CodeString(expDesc, CheckName());
			Coder.Indexed(curFunc, v, expDesc);
		}

		private int Cond()
		{
			ExpDesc expDesc = new ExpDesc();
			Expr(expDesc);
			if (expDesc.Kind == ExpKind.VNIL)
			{
				expDesc.Kind = ExpKind.VFALSE;
			}
			Coder.GoIfTrue(CurFunc, expDesc);
			return expDesc.ExitFalse;
		}

		private void GotoStat(int pc)
		{
			string name;
			if (TestNext(266))
			{
				name = CheckName();
			}
			else
			{
				Lexer.Next();
				name = "break";
			}
			PendingGotos.Add(NewLebelEntry(name, Lexer.LineNumber, pc));
			FindLabel(PendingGotos.Count - 1);
		}

		private void CheckRepeated(FuncState fs, List<LabelDesc> list, string label)
		{
			for (int i = fs.Block.FirstLabel; i < list.Count; i++)
			{
				if (label == list[i].Name)
				{
					SemanticError(string.Format("label '{0}' already defined on line {1}", label, list[i].Line));
				}
			}
		}

		private void SkipNoOpStat()
		{
			while (Lexer.Token.TokenType == 59 || Lexer.Token.TokenType == 285)
			{
				Statement();
			}
		}

		private void LabelStat(string label, int line)
		{
			FuncState curFunc = CurFunc;
			CheckRepeated(curFunc, ActiveLabels, label);
			CheckNext(285);
			LabelDesc labelDesc = NewLebelEntry(label, line, curFunc.Pc);
			ActiveLabels.Add(labelDesc);
			SkipNoOpStat();
			if (BlockFollow(false))
			{
				labelDesc.NumActVar = curFunc.Block.NumActVar;
			}
			FindGotos(labelDesc);
		}

		private void WhileStat(int line)
		{
			FuncState curFunc = CurFunc;
			BlockCnt block = new BlockCnt();
			Lexer.Next();
			int label = Coder.GetLabel(curFunc);
			int list = Cond();
			EnterBlock(curFunc, block, true);
			CheckNext(259);
			Block();
			Coder.JumpTo(curFunc, label);
			CheckMatch(262, 278, line);
			LeaveBlock(curFunc);
			Coder.PatchToHere(curFunc, list);
		}

		private void RepeatStat(int line)
		{
			FuncState curFunc = CurFunc;
			int label = Coder.GetLabel(curFunc);
			BlockCnt block = new BlockCnt();
			BlockCnt blockCnt = new BlockCnt();
			EnterBlock(curFunc, block, true);
			EnterBlock(curFunc, blockCnt, false);
			Lexer.Next();
			StatList();
			CheckMatch(277, 273, line);
			int list = Cond();
			if (blockCnt.HasUpValue)
			{
				Coder.PatchClose(curFunc, list, blockCnt.NumActVar);
			}
			LeaveBlock(curFunc);
			Coder.PatchList(curFunc, list, label);
			LeaveBlock(curFunc);
		}

		private int Exp1()
		{
			ExpDesc expDesc = new ExpDesc();
			Expr(expDesc);
			Coder.Exp2NextReg(CurFunc, expDesc);
			Utl.Assert(expDesc.Kind == ExpKind.VNONRELOC);
			return expDesc.Info;
		}

		private void ForBody(int t, int line, int nvars, bool isnum)
		{
			FuncState curFunc = CurFunc;
			BlockCnt block = new BlockCnt();
			AdjustLocalVars(3);
			CheckNext(259);
			int num = ((!isnum) ? Coder.Jump(curFunc) : Coder.CodeAsBx(curFunc, OpCode.OP_FORPREP, t, -1));
			EnterBlock(curFunc, block, false);
			AdjustLocalVars(nvars);
			Coder.ReserveRegs(curFunc, nvars);
			Block();
			LeaveBlock(curFunc);
			Coder.PatchToHere(curFunc, num);
			int list;
			if (isnum)
			{
				list = Coder.CodeAsBx(curFunc, OpCode.OP_FORLOOP, t, -1);
			}
			else
			{
				Coder.CodeABC(curFunc, OpCode.OP_TFORCALL, t, 0, nvars);
				Coder.FixLine(curFunc, line);
				list = Coder.CodeAsBx(curFunc, OpCode.OP_TFORLOOP, t + 2, -1);
			}
			Coder.PatchList(curFunc, list, num + 1);
			Coder.FixLine(curFunc, line);
		}

		private void ForNum(string varname, int line)
		{
			FuncState curFunc = CurFunc;
			int freeReg = curFunc.FreeReg;
			ActVars.Add(NewLocalVar("(for index)"));
			ActVars.Add(NewLocalVar("(for limit)"));
			ActVars.Add(NewLocalVar("(for step)"));
			ActVars.Add(NewLocalVar(varname));
			CheckNext(61);
			Exp1();
			CheckNext(44);
			Exp1();
			if (TestNext(44))
			{
				Exp1();
			}
			else
			{
				Coder.CodeK(curFunc, curFunc.FreeReg, Coder.NumberK(curFunc, 1.0));
				Coder.ReserveRegs(curFunc, 1);
			}
			ForBody(freeReg, line, 1, true);
		}

		private void ForList(string indexName)
		{
			FuncState curFunc = CurFunc;
			ExpDesc e = new ExpDesc();
			int num = 4;
			int freeReg = curFunc.FreeReg;
			ActVars.Add(NewLocalVar("(for generator)"));
			ActVars.Add(NewLocalVar("(for state)"));
			ActVars.Add(NewLocalVar("(for control)"));
			ActVars.Add(NewLocalVar(indexName));
			while (TestNext(44))
			{
				ActVars.Add(NewLocalVar(CheckName()));
				num++;
			}
			CheckNext(268);
			int lineNumber = Lexer.LineNumber;
			AdjustAssign(3, ExpList(e), e);
			Coder.CheckStack(curFunc, 3);
			ForBody(freeReg, lineNumber, num - 3, false);
		}

		private void ForStat(int line)
		{
			FuncState curFunc = CurFunc;
			BlockCnt block = new BlockCnt();
			EnterBlock(curFunc, block, true);
			Lexer.Next();
			string text = CheckName();
			switch (Lexer.Token.TokenType)
			{
			case 61:
				ForNum(text, line);
				break;
			case 44:
			case 268:
				ForList(text);
				break;
			default:
				Lexer.SyntaxError("'=' or 'in' expected");
				break;
			}
			CheckMatch(262, 264, line);
			LeaveBlock(curFunc);
		}

		private int TestThenBlock(int escapeList)
		{
			FuncState curFunc = CurFunc;
			BlockCnt block = new BlockCnt();
			Lexer.Next();
			ExpDesc expDesc = new ExpDesc();
			Expr(expDesc);
			CheckNext(275);
			int list;
			if (Lexer.Token.TokenType == 266 || Lexer.Token.TokenType == 258)
			{
				Coder.GoIfFalse(CurFunc, expDesc);
				EnterBlock(curFunc, block, false);
				GotoStat(expDesc.ExitTrue);
				SkipNoOpStat();
				if (BlockFollow(false))
				{
					LeaveBlock(curFunc);
					return escapeList;
				}
				list = Coder.Jump(curFunc);
			}
			else
			{
				Coder.GoIfTrue(CurFunc, expDesc);
				EnterBlock(curFunc, block, false);
				list = expDesc.ExitFalse;
			}
			StatList();
			LeaveBlock(curFunc);
			if (Lexer.Token.TokenType == 260 || Lexer.Token.TokenType == 261)
			{
				escapeList = Coder.Concat(curFunc, escapeList, Coder.Jump(curFunc));
			}
			Coder.PatchToHere(curFunc, list);
			return escapeList;
		}

		private void IfStat(int line)
		{
			FuncState curFunc = CurFunc;
			int escapeList = -1;
			escapeList = TestThenBlock(escapeList);
			while (Lexer.Token.TokenType == 261)
			{
				escapeList = TestThenBlock(escapeList);
			}
			if (TestNext(260))
			{
				Block();
			}
			CheckMatch(262, 267, line);
			Coder.PatchToHere(curFunc, escapeList);
		}

		private void LocalFunc()
		{
			ExpDesc expDesc = new ExpDesc();
			FuncState curFunc = CurFunc;
			VarDesc item = NewLocalVar(CheckName());
			ActVars.Add(item);
			AdjustLocalVars(1);
			Body(expDesc, false, Lexer.LineNumber);
			GetLocalVar(curFunc, expDesc.Info).StartPc = curFunc.Pc;
		}

		private void LocalStat()
		{
			int num = 0;
			ExpDesc expDesc = new ExpDesc();
			do
			{
				VarDesc item = NewLocalVar(CheckName());
				ActVars.Add(item);
				num++;
			}
			while (TestNext(44));
			int nexps;
			if (TestNext(61))
			{
				nexps = ExpList(expDesc);
			}
			else
			{
				expDesc.Kind = ExpKind.VVOID;
				nexps = 0;
			}
			AdjustAssign(num, nexps, expDesc);
			AdjustLocalVars(num);
		}

		private bool FuncName(ExpDesc v)
		{
			SingleVar(v);
			while (Lexer.Token.TokenType == 46)
			{
				FieldSel(v);
			}
			if (Lexer.Token.TokenType == 58)
			{
				FieldSel(v);
				return true;
			}
			return false;
		}

		private void FuncStat(int line)
		{
			ExpDesc v = new ExpDesc();
			ExpDesc e = new ExpDesc();
			Lexer.Next();
			bool isMethod = FuncName(v);
			Body(e, isMethod, line);
			Coder.StoreVar(CurFunc, v, e);
			Coder.FixLine(CurFunc, line);
		}

		private void ExprStat()
		{
			LHSAssign lHSAssign = new LHSAssign();
			SuffixedExp(lHSAssign.Exp);
			if (Lexer.Token.TokenType == 61 || Lexer.Token.TokenType == 44)
			{
				lHSAssign.Prev = null;
				Assignment(lHSAssign, 1);
				return;
			}
			if (lHSAssign.Exp.Kind != ExpKind.VCALL)
			{
				Lexer.SyntaxError("syntax error");
			}
			Pointer<Instruction> code = CurFunc.GetCode(lHSAssign.Exp);
			code.Value = code.Value.SETARG_C(1);
		}

		private void RetStat()
		{
			FuncState curFunc = CurFunc;
			int num;
			int num2;
			if (BlockFollow(true) || Lexer.Token.TokenType == 59)
			{
				num = (num2 = 0);
			}
			else
			{
				ExpDesc expDesc = new ExpDesc();
				num2 = ExpList(expDesc);
				if (HasMultiRet(expDesc.Kind))
				{
					Coder.SetMultiRet(curFunc, expDesc);
					if (expDesc.Kind == ExpKind.VCALL && num2 == 1)
					{
						Pointer<Instruction> code = curFunc.GetCode(expDesc);
						code.Value = code.Value.SET_OPCODE(OpCode.OP_TAILCALL);
						Utl.Assert(code.Value.GETARG_A() == curFunc.NumActVar);
					}
					num = curFunc.NumActVar;
					num2 = -1;
				}
				else if (num2 == 1)
				{
					num = Coder.Exp2AnyReg(curFunc, expDesc);
				}
				else
				{
					Coder.Exp2NextReg(curFunc, expDesc);
					num = curFunc.NumActVar;
					Utl.Assert(num2 == curFunc.FreeReg - num);
				}
			}
			Coder.Ret(curFunc, num, num2);
			TestNext(59);
		}

		private void Statement()
		{
			int lineNumber = Lexer.LineNumber;
			EnterLevel();
			switch (Lexer.Token.TokenType)
			{
			case 59:
				Lexer.Next();
				break;
			case 267:
				IfStat(lineNumber);
				break;
			case 278:
				WhileStat(lineNumber);
				break;
			case 259:
				Lexer.Next();
				Block();
				CheckMatch(262, 259, lineNumber);
				break;
			case 264:
				ForStat(lineNumber);
				break;
			case 273:
				RepeatStat(lineNumber);
				break;
			case 265:
				FuncStat(lineNumber);
				break;
			case 269:
				Lexer.Next();
				if (TestNext(265))
				{
					LocalFunc();
				}
				else
				{
					LocalStat();
				}
				break;
			case 285:
				Lexer.Next();
				LabelStat(CheckName(), lineNumber);
				break;
			case 274:
				Lexer.Next();
				RetStat();
				break;
			case 258:
			case 266:
				GotoStat(Coder.Jump(CurFunc));
				break;
			default:
				ExprStat();
				break;
			}
			Utl.Assert(CurFunc.Proto.MaxStackSize >= CurFunc.FreeReg && CurFunc.FreeReg >= CurFunc.NumActVar);
			CurFunc.FreeReg = CurFunc.NumActVar;
			LeaveLevel();
		}

		private string CheckName()
		{
			NameToken nameToken = Lexer.Token as NameToken;
			if (nameToken == null)
			{
				ULDebug.LogError(Lexer.LineNumber + ":" + Lexer.Token);
			}
			string semInfo = nameToken.SemInfo;
			Lexer.Next();
			return semInfo;
		}

		private int SearchVar(FuncState fs, string name)
		{
			for (int num = fs.NumActVar - 1; num >= 0; num--)
			{
				if (name == GetLocalVar(fs, num).VarName)
				{
					return num;
				}
			}
			return -1;
		}

		private void MarkUpvalue(FuncState fs, int level)
		{
			BlockCnt blockCnt = fs.Block;
			while (blockCnt.NumActVar > level)
			{
				blockCnt = blockCnt.Previous;
			}
			blockCnt.HasUpValue = true;
		}

		private ExpKind SingleVarAux(FuncState fs, string name, ExpDesc e, bool flag)
		{
			if (fs == null)
			{
				return ExpKind.VVOID;
			}
			int num = SearchVar(fs, name);
			if (num >= 0)
			{
				InitExp(e, ExpKind.VLOCAL, num);
				if (!flag)
				{
					MarkUpvalue(fs, num);
				}
				return ExpKind.VLOCAL;
			}
			int num2 = SearchUpvalues(fs, name);
			if (num2 < 0)
			{
				if (SingleVarAux(fs.Prev, name, e, false) == ExpKind.VVOID)
				{
					return ExpKind.VVOID;
				}
				num2 = NewUpvalue(fs, name, e);
			}
			InitExp(e, ExpKind.VUPVAL, num2);
			return ExpKind.VUPVAL;
		}

		private void SingleVar(ExpDesc e)
		{
			string text = CheckName();
			if (SingleVarAux(CurFunc, text, e, true) == ExpKind.VVOID)
			{
				ExpDesc expDesc = new ExpDesc();
				SingleVarAux(CurFunc, "_ENV", e, true);
				Utl.Assert(e.Kind == ExpKind.VLOCAL || e.Kind == ExpKind.VUPVAL);
				CodeString(expDesc, text);
				Coder.Indexed(CurFunc, e, expDesc);
			}
		}

		private void AdjustAssign(int nvars, int nexps, ExpDesc e)
		{
			FuncState curFunc = CurFunc;
			int num = nvars - nexps;
			if (HasMultiRet(e.Kind))
			{
				num++;
				if (num < 0)
				{
					num = 0;
				}
				Coder.SetReturns(curFunc, e, num);
				if (num > 1)
				{
					Coder.ReserveRegs(curFunc, num - 1);
				}
			}
			else
			{
				if (e.Kind != ExpKind.VVOID)
				{
					Coder.Exp2NextReg(curFunc, e);
				}
				if (num > 0)
				{
					int freeReg = curFunc.FreeReg;
					Coder.ReserveRegs(curFunc, num);
					Coder.CodeNil(curFunc, freeReg, num);
				}
			}
		}

		private void CheckConflict(LHSAssign lh, ExpDesc v)
		{
			FuncState curFunc = CurFunc;
			int freeReg = curFunc.FreeReg;
			bool flag = false;
			while (lh != null)
			{
				ExpDesc exp = lh.Exp;
				if (exp.Kind == ExpKind.VINDEXED)
				{
					if (exp.Ind.Vt == v.Kind && exp.Ind.T == v.Info)
					{
						flag = true;
						exp.Ind.Vt = ExpKind.VLOCAL;
						exp.Ind.T = freeReg;
					}
					if (v.Kind == ExpKind.VLOCAL && exp.Ind.Idx == v.Info)
					{
						flag = true;
						exp.Ind.Idx = freeReg;
					}
				}
				lh = lh.Prev;
			}
			if (flag)
			{
				OpCode op = ((v.Kind != ExpKind.VLOCAL) ? OpCode.OP_GETUPVAL : OpCode.OP_MOVE);
				Coder.CodeABC(curFunc, op, freeReg, v.Info, 0);
				Coder.ReserveRegs(curFunc, 1);
			}
		}

		private void Assignment(LHSAssign lh, int nvars)
		{
			CheckCondition(ExpKindUtl.VKIsVar(lh.Exp.Kind), "syntax error");
			ExpDesc e = new ExpDesc();
			if (TestNext(44))
			{
				LHSAssign lHSAssign = new LHSAssign();
				lHSAssign.Prev = lh;
				SuffixedExp(lHSAssign.Exp);
				if (lHSAssign.Exp.Kind != ExpKind.VINDEXED)
				{
					CheckConflict(lh, lHSAssign.Exp);
				}
				CheckLimit(CurFunc, nvars + Lua.NumCSharpCalls, 200, "C# levels");
				Assignment(lHSAssign, nvars + 1);
			}
			else
			{
				CheckNext(61);
				int num = ExpList(e);
				if (num == nvars)
				{
					Coder.SetOneRet(CurFunc, e);
					Coder.StoreVar(CurFunc, lh.Exp, e);
					return;
				}
				AdjustAssign(nvars, num, e);
				if (num > nvars)
				{
					CurFunc.FreeReg -= num - nvars;
				}
			}
			InitExp(e, ExpKind.VNONRELOC, CurFunc.FreeReg - 1);
			Coder.StoreVar(CurFunc, lh.Exp, e);
		}

		private int ExpList(ExpDesc e)
		{
			int num = 1;
			Expr(e);
			while (TestNext(44))
			{
				Coder.Exp2NextReg(CurFunc, e);
				Expr(e);
				num++;
			}
			return num;
		}

		private void Expr(ExpDesc e)
		{
			SubExpr(e, 0);
		}

		private BinOpr SubExpr(ExpDesc e, int limit)
		{
			EnterLevel();
			UnOpr unOpr = GetUnOpr(Lexer.Token.TokenType);
			if (unOpr != UnOpr.NOUNOPR)
			{
				int lineNumber = Lexer.LineNumber;
				Lexer.Next();
				SubExpr(e, 8);
				Coder.Prefix(CurFunc, unOpr, e, lineNumber);
			}
			else
			{
				SimpleExp(e);
			}
			BinOpr binOpr = GetBinOpr(Lexer.Token.TokenType);
			while (binOpr != BinOpr.NOBINOPR && GetBinOprLeftPrior(binOpr) > limit)
			{
				int lineNumber2 = Lexer.LineNumber;
				Lexer.Next();
				Coder.Infix(CurFunc, binOpr, e);
				ExpDesc expDesc = new ExpDesc();
				BinOpr binOpr2 = SubExpr(expDesc, GetBinOprRightPrior(binOpr));
				Coder.Posfix(CurFunc, binOpr, e, expDesc, lineNumber2);
				binOpr = binOpr2;
			}
			LeaveLevel();
			return binOpr;
		}

		private bool HasMultiRet(ExpKind k)
		{
			return k == ExpKind.VCALL || k == ExpKind.VVARARG;
		}

		private void ErrorExpected(int token)
		{
			Lexer.SyntaxError(string.Format("{0} expected", ((char)token/*cast due to constrained. prefix*/).ToString()));
		}

		private void CheckMatch(int what, int who, int where)
		{
			if (!TestNext(what))
			{
				if (where == Lexer.LineNumber)
				{
					ErrorExpected(what);
				}
				else
				{
					Lexer.SyntaxError(string.Format("{0} expected (to close {1} at line {2})", ((char)what/*cast due to constrained. prefix*/).ToString(), ((char)who/*cast due to constrained. prefix*/).ToString(), where));
				}
			}
		}

		private void Block()
		{
			FuncState curFunc = CurFunc;
			BlockCnt block = new BlockCnt();
			EnterBlock(curFunc, block, false);
			StatList();
			LeaveBlock(curFunc);
		}

		private void YIndex(ExpDesc v)
		{
			Lexer.Next();
			Expr(v);
			Coder.Exp2Val(CurFunc, v);
			CheckNext(93);
		}

		private void RecField(ConstructorControl cc)
		{
			FuncState curFunc = CurFunc;
			int freeReg = curFunc.FreeReg;
			ExpDesc expDesc = new ExpDesc();
			ExpDesc e = new ExpDesc();
			if (Lexer.Token.TokenType == 288)
			{
				CheckLimit(curFunc, cc.NumRecord, 2147483645, "items in a constructor");
				CodeString(expDesc, CheckName());
			}
			else
			{
				YIndex(expDesc);
			}
			cc.NumRecord++;
			CheckNext(61);
			int b = Coder.Exp2RK(curFunc, expDesc);
			Expr(e);
			Coder.CodeABC(curFunc, OpCode.OP_SETTABLE, cc.ExpTable.Info, b, Coder.Exp2RK(curFunc, e));
			curFunc.FreeReg = freeReg;
		}

		private void CloseListField(FuncState fs, ConstructorControl cc)
		{
			if (cc.ExpLastItem.Kind != ExpKind.VVOID)
			{
				Coder.Exp2NextReg(fs, cc.ExpLastItem);
				cc.ExpLastItem.Kind = ExpKind.VVOID;
				if (cc.NumToStore == 50)
				{
					Coder.SetList(fs, cc.ExpTable.Info, cc.NumArray, cc.NumToStore);
					cc.NumToStore = 0;
				}
			}
		}

		private void LastListField(FuncState fs, ConstructorControl cc)
		{
			if (cc.NumToStore == 0)
			{
				return;
			}
			if (HasMultiRet(cc.ExpLastItem.Kind))
			{
				Coder.SetMultiRet(fs, cc.ExpLastItem);
				Coder.SetList(fs, cc.ExpTable.Info, cc.NumArray, -1);
				cc.NumArray--;
				return;
			}
			if (cc.ExpLastItem.Kind != ExpKind.VVOID)
			{
				Coder.Exp2NextReg(fs, cc.ExpLastItem);
			}
			Coder.SetList(fs, cc.ExpTable.Info, cc.NumArray, cc.NumToStore);
		}

		private void ListField(ConstructorControl cc)
		{
			Expr(cc.ExpLastItem);
			CheckLimit(CurFunc, cc.NumArray, 2147483645, "items in a constructor");
			cc.NumArray++;
			cc.NumToStore++;
		}

		private void Field(ConstructorControl cc)
		{
			switch (Lexer.Token.TokenType)
			{
			case 288:
				if (Lexer.GetLookAhead().TokenType != 61)
				{
					ListField(cc);
				}
				else
				{
					RecField(cc);
				}
				break;
			case 91:
				RecField(cc);
				break;
			default:
				ListField(cc);
				break;
			}
		}

		private int Integer2FloatingPointByte(uint x)
		{
			int num = 0;
			if (x < 8)
			{
				return (int)x;
			}
			while (x >= 16)
			{
				x = x + 1 >> 1;
				num++;
			}
			return (num + 1 << 3) | (int)(x - 8);
		}

		private void Constructor(ExpDesc t)
		{
			FuncState curFunc = CurFunc;
			int lineNumber = Lexer.LineNumber;
			int num = Coder.CodeABC(curFunc, OpCode.OP_NEWTABLE, 0, 0, 0);
			ConstructorControl constructorControl = new ConstructorControl();
			constructorControl.ExpTable = t;
			InitExp(t, ExpKind.VRELOCABLE, num);
			InitExp(constructorControl.ExpLastItem, ExpKind.VVOID, 0);
			Coder.Exp2NextReg(curFunc, t);
			CheckNext(123);
			do
			{
				Utl.Assert(constructorControl.ExpLastItem.Kind == ExpKind.VVOID || constructorControl.NumToStore > 0);
				if (Lexer.Token.TokenType == 125)
				{
					break;
				}
				CloseListField(curFunc, constructorControl);
				Field(constructorControl);
			}
			while (TestNext(44) || TestNext(59));
			CheckMatch(125, 123, lineNumber);
			LastListField(curFunc, constructorControl);
			Instruction value = curFunc.Proto.Code[num];
			value.SETARG_B(Integer2FloatingPointByte((uint)constructorControl.NumArray));
			value.SETARG_C(Integer2FloatingPointByte((uint)constructorControl.NumRecord));
			curFunc.Proto.Code[num] = value;
		}

		private void ParList()
		{
			int num = 0;
			CurFunc.Proto.IsVarArg = false;
			if (Lexer.Token.TokenType != 41)
			{
				do
				{
					switch (Lexer.Token.TokenType)
					{
					case 288:
					{
						VarDesc item = NewLocalVar(CheckName());
						ActVars.Add(item);
						num++;
						break;
					}
					case 280:
						Lexer.Next();
						CurFunc.Proto.IsVarArg = true;
						break;
					default:
						Lexer.SyntaxError("<name> or '...' expected");
						break;
					}
				}
				while (!CurFunc.Proto.IsVarArg && TestNext(44));
			}
			AdjustLocalVars(num);
			CurFunc.Proto.NumParams = CurFunc.NumActVar;
			Coder.ReserveRegs(CurFunc, CurFunc.NumActVar);
		}

		private void Body(ExpDesc e, bool isMethod, int line)
		{
			FuncState funcState = new FuncState();
			BlockCnt block = new BlockCnt();
			funcState.Proto = AddPrototype();
			funcState.Proto.LineDefined = line;
			OpenFunc(funcState, block);
			CheckNext(40);
			if (isMethod)
			{
				VarDesc item = NewLocalVar("self");
				ActVars.Add(item);
				AdjustLocalVars(1);
			}
			ParList();
			CheckNext(41);
			StatList();
			funcState.Proto.LastLineDefined = Lexer.LineNumber;
			CheckMatch(262, 265, line);
			CodeClosure(e);
			CloseFunc();
		}

		private void FuncArgs(ExpDesc e, int line)
		{
			ExpDesc expDesc = new ExpDesc();
			switch (Lexer.Token.TokenType)
			{
			case 40:
				Lexer.Next();
				if (Lexer.Token.TokenType == 41)
				{
					expDesc.Kind = ExpKind.VVOID;
				}
				else
				{
					ExpList(expDesc);
					Coder.SetMultiRet(CurFunc, expDesc);
				}
				CheckMatch(41, 40, line);
				break;
			case 123:
				Constructor(expDesc);
				break;
			case 287:
			{
				StringToken stringToken = Lexer.Token as StringToken;
				CodeString(expDesc, stringToken.SemInfo);
				Lexer.Next();
				break;
			}
			default:
				Lexer.SyntaxError("function arguments expected");
				break;
			}
			Utl.Assert(e.Kind == ExpKind.VNONRELOC);
			int info = e.Info;
			int num;
			if (HasMultiRet(expDesc.Kind))
			{
				num = -1;
			}
			else
			{
				if (expDesc.Kind != ExpKind.VVOID)
				{
					Coder.Exp2NextReg(CurFunc, expDesc);
				}
				num = CurFunc.FreeReg - (info + 1);
			}
			InitExp(e, ExpKind.VCALL, Coder.CodeABC(CurFunc, OpCode.OP_CALL, info, num + 1, 2));
			Coder.FixLine(CurFunc, line);
			CurFunc.FreeReg = info + 1;
		}

		private void PrimaryExp(ExpDesc e)
		{
			switch (Lexer.Token.TokenType)
			{
			case 40:
			{
				int lineNumber = Lexer.LineNumber;
				Lexer.Next();
				Expr(e);
				CheckMatch(41, 40, lineNumber);
				Coder.DischargeVars(CurFunc, e);
				break;
			}
			case 288:
				SingleVar(e);
				break;
			default:
				Lexer.SyntaxError("unexpected symbol");
				break;
			}
		}

		private void SuffixedExp(ExpDesc e)
		{
			FuncState curFunc = CurFunc;
			int lineNumber = Lexer.LineNumber;
			PrimaryExp(e);
			while (true)
			{
				switch (Lexer.Token.TokenType)
				{
				default:
					return;
				case 46:
					FieldSel(e);
					break;
				case 91:
				{
					ExpDesc expDesc2 = new ExpDesc();
					Coder.Exp2AnyRegUp(curFunc, e);
					YIndex(expDesc2);
					Coder.Indexed(curFunc, e, expDesc2);
					break;
				}
				case 58:
				{
					ExpDesc expDesc = new ExpDesc();
					Lexer.Next();
					CodeString(expDesc, CheckName());
					Coder.Self(curFunc, e, expDesc);
					FuncArgs(e, lineNumber);
					break;
				}
				case 40:
				case 123:
				case 287:
					Coder.Exp2NextReg(CurFunc, e);
					FuncArgs(e, lineNumber);
					break;
				}
			}
		}

		private void SimpleExp(ExpDesc e)
		{
			Token token = Lexer.Token;
			switch (token.TokenType)
			{
			case 286:
			{
				NumberToken numberToken = token as NumberToken;
				InitExp(e, ExpKind.VKNUM, 0);
				e.NumberValue = numberToken.SemInfo;
				break;
			}
			case 287:
			{
				StringToken stringToken = token as StringToken;
				CodeString(e, stringToken.SemInfo);
				break;
			}
			case 270:
				InitExp(e, ExpKind.VNIL, 0);
				break;
			case 276:
				InitExp(e, ExpKind.VTRUE, 0);
				break;
			case 263:
				InitExp(e, ExpKind.VFALSE, 0);
				break;
			case 280:
				CheckCondition(CurFunc.Proto.IsVarArg, "cannot use '...' outside a vararg function");
				InitExp(e, ExpKind.VVARARG, Coder.CodeABC(CurFunc, OpCode.OP_VARARG, 0, 1, 0));
				break;
			case 123:
				Constructor(e);
				return;
			case 265:
				Lexer.Next();
				Body(e, false, Lexer.LineNumber);
				return;
			default:
				SuffixedExp(e);
				return;
			}
			Lexer.Next();
		}

		private int SearchUpvalues(FuncState fs, string name)
		{
			List<UpvalDesc> upvalues = fs.Proto.Upvalues;
			for (int i = 0; i < upvalues.Count; i++)
			{
				if (upvalues[i].Name == name)
				{
					return i;
				}
			}
			return -1;
		}

		private int NewUpvalue(FuncState fs, string name, ExpDesc e)
		{
			LuaProto proto = fs.Proto;
			int count = proto.Upvalues.Count;
			UpvalDesc upvalDesc = new UpvalDesc();
			upvalDesc.InStack = e.Kind == ExpKind.VLOCAL;
			upvalDesc.Index = e.Info;
			upvalDesc.Name = name;
			proto.Upvalues.Add(upvalDesc);
			return count;
		}

		private void CodeString(ExpDesc e, string s)
		{
			InitExp(e, ExpKind.VK, Coder.StringK(CurFunc, s));
		}

		private void InitExp(ExpDesc e, ExpKind k, int i)
		{
			e.Kind = k;
			e.Info = i;
			e.ExitTrue = -1;
			e.ExitFalse = -1;
		}
	}
}
