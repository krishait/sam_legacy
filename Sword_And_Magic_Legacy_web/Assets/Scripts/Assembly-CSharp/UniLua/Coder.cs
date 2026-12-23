using System;

namespace UniLua
{
	public static class Coder
	{
		public const int NO_JUMP = -1;

		private const int NO_REG = 255;

		private static void FreeReg(FuncState fs, int reg)
		{
			if (!Instruction.ISK(reg) && reg >= fs.NumActVar)
			{
				fs.FreeReg--;
				Utl.Assert(reg == fs.FreeReg);
			}
		}

		private static void FreeExp(FuncState fs, ExpDesc e)
		{
			if (e.Kind == ExpKind.VNONRELOC)
			{
				FreeReg(fs, e.Info);
			}
		}

		private static bool IsNumeral(ExpDesc e)
		{
			return e.Kind == ExpKind.VKNUM && e.ExitTrue == -1 && e.ExitFalse == -1;
		}

		private static bool ConstFolding(OpCode op, ExpDesc e1, ExpDesc e2)
		{
			if (!IsNumeral(e1) || !IsNumeral(e2))
			{
				return false;
			}
			if ((op == OpCode.OP_DIV || op == OpCode.OP_MOD) && e2.NumberValue == 0.0)
			{
				return false;
			}
			switch (op)
			{
			case OpCode.OP_ADD:
				e1.NumberValue += e2.NumberValue;
				break;
			case OpCode.OP_SUB:
				e1.NumberValue -= e2.NumberValue;
				break;
			case OpCode.OP_MUL:
				e1.NumberValue *= e2.NumberValue;
				break;
			case OpCode.OP_DIV:
				e1.NumberValue /= e2.NumberValue;
				break;
			case OpCode.OP_MOD:
				e1.NumberValue %= e2.NumberValue;
				break;
			case OpCode.OP_POW:
				e1.NumberValue = Math.Pow(e1.NumberValue, e2.NumberValue);
				break;
			case OpCode.OP_UNM:
				e1.NumberValue = 0.0 - e1.NumberValue;
				break;
			default:
				throw new Exception("ConstFolding unknown op" + op);
			}
			return true;
		}

		public static void FixLine(FuncState fs, int line)
		{
			fs.Proto.LineInfo[fs.Pc - 1] = line;
		}

		private static void CodeArith(FuncState fs, OpCode op, ExpDesc e1, ExpDesc e2, int line)
		{
			if (!ConstFolding(op, e1, e2))
			{
				int num = ((op != OpCode.OP_UNM && op != OpCode.OP_LEN) ? Exp2RK(fs, e2) : 0);
				int num2 = Exp2RK(fs, e1);
				if (num2 > num)
				{
					FreeExp(fs, e1);
					FreeExp(fs, e2);
				}
				else
				{
					FreeExp(fs, e2);
					FreeExp(fs, e1);
				}
				e1.Info = CodeABC(fs, op, 0, num2, num);
				e1.Kind = ExpKind.VRELOCABLE;
				FixLine(fs, line);
			}
		}

		public static bool TestTMode(OpCode op)
		{
			return OpCodeInfo.GetMode(op).TMode;
		}

		public static bool TestAMode(OpCode op)
		{
			return OpCodeInfo.GetMode(op).AMode;
		}

		private static void FixJump(FuncState fs, int pc, int dest)
		{
			Instruction value = fs.Proto.Code[pc];
			int num = dest - (pc + 1);
			Utl.Assert(dest != -1);
			if (Math.Abs(num) > 131071)
			{
				fs.Lexer.SyntaxError("control structure too long");
			}
			value.SETARG_sBx(num);
			fs.Proto.Code[pc] = value;
		}

		public static int GetLabel(FuncState fs)
		{
			fs.LastTarget = fs.Pc;
			return fs.Pc;
		}

		private static int GetJump(FuncState fs, int pc)
		{
			int aRG_sBx = fs.Proto.Code[pc].GETARG_sBx();
			if (aRG_sBx == -1)
			{
				return -1;
			}
			return pc + 1 + aRG_sBx;
		}

		private static Pointer<Instruction> GetJumpControl(FuncState fs, int pc)
		{
			Pointer<Instruction> pointer = new Pointer<Instruction>(fs.Proto.Code, pc);
			if (pc >= 1 && TestTMode((pointer - 1).Value.GET_OPCODE()))
			{
				return pointer - 1;
			}
			return pointer;
		}

		private static bool NeedValue(FuncState fs, int list)
		{
			while (list != -1)
			{
				if (GetJumpControl(fs, list).Value.GET_OPCODE() != OpCode.OP_TESTSET)
				{
					return true;
				}
				list = GetJump(fs, list);
			}
			return false;
		}

		private static bool PatchTestReg(FuncState fs, int node, int reg)
		{
			Pointer<Instruction> jumpControl = GetJumpControl(fs, node);
			if (jumpControl.Value.GET_OPCODE() != OpCode.OP_TESTSET)
			{
				return false;
			}
			if (reg != 255 && reg != jumpControl.Value.GETARG_B())
			{
				jumpControl.Value = jumpControl.Value.SETARG_A(reg);
			}
			else
			{
				jumpControl.Value = Instruction.CreateABC(OpCode.OP_TEST, jumpControl.Value.GETARG_B(), 0, jumpControl.Value.GETARG_C());
			}
			return true;
		}

		private static void RemoveValues(FuncState fs, int list)
		{
			while (list != -1)
			{
				PatchTestReg(fs, list, 255);
				list = GetJump(fs, list);
			}
		}

		private static void PatchListAux(FuncState fs, int list, int vtarget, int reg, int dtarget)
		{
			while (list != -1)
			{
				int jump = GetJump(fs, list);
				if (PatchTestReg(fs, list, reg))
				{
					FixJump(fs, list, vtarget);
				}
				else
				{
					FixJump(fs, list, dtarget);
				}
				list = jump;
			}
		}

		private static void DischargeJpc(FuncState fs)
		{
			PatchListAux(fs, fs.Jpc, fs.Pc, 255, fs.Pc);
			fs.Jpc = -1;
		}

		private static void InvertJump(FuncState fs, ExpDesc e)
		{
			Pointer<Instruction> jumpControl = GetJumpControl(fs, e.Info);
			Utl.Assert(TestTMode(jumpControl.Value.GET_OPCODE()) && jumpControl.Value.GET_OPCODE() != OpCode.OP_TESTSET && jumpControl.Value.GET_OPCODE() != OpCode.OP_TEST);
			jumpControl.Value = jumpControl.Value.SETARG_A((jumpControl.Value.GETARG_A() == 0) ? 1 : 0);
		}

		private static int JumpOnCond(FuncState fs, ExpDesc e, bool cond)
		{
			if (e.Kind == ExpKind.VRELOCABLE)
			{
				Instruction value = fs.GetCode(e).Value;
				if (value.GET_OPCODE() == OpCode.OP_NOT)
				{
					fs.Pc--;
					return CondJump(fs, OpCode.OP_TEST, value.GETARG_B(), 0, (!cond) ? 1 : 0);
				}
			}
			Discharge2AnyReg(fs, e);
			FreeExp(fs, e);
			return CondJump(fs, OpCode.OP_TESTSET, 255, e.Info, cond ? 1 : 0);
		}

		public static void GoIfTrue(FuncState fs, ExpDesc e)
		{
			DischargeVars(fs, e);
			int l;
			switch (e.Kind)
			{
			case ExpKind.VJMP:
				InvertJump(fs, e);
				l = e.Info;
				break;
			case ExpKind.VTRUE:
			case ExpKind.VK:
			case ExpKind.VKNUM:
				l = -1;
				break;
			default:
				l = JumpOnCond(fs, e, false);
				break;
			}
			e.ExitFalse = Concat(fs, e.ExitFalse, l);
			PatchToHere(fs, e.ExitTrue);
			e.ExitTrue = -1;
		}

		public static void GoIfFalse(FuncState fs, ExpDesc e)
		{
			DischargeVars(fs, e);
			int l;
			switch (e.Kind)
			{
			case ExpKind.VJMP:
				l = e.Info;
				break;
			case ExpKind.VNIL:
			case ExpKind.VFALSE:
				l = -1;
				break;
			default:
				l = JumpOnCond(fs, e, true);
				break;
			}
			e.ExitTrue = Concat(fs, e.ExitTrue, l);
			PatchToHere(fs, e.ExitFalse);
			e.ExitFalse = -1;
		}

		private static void CodeNot(FuncState fs, ExpDesc e)
		{
			DischargeVars(fs, e);
			switch (e.Kind)
			{
			case ExpKind.VNIL:
			case ExpKind.VFALSE:
				e.Kind = ExpKind.VTRUE;
				break;
			case ExpKind.VTRUE:
			case ExpKind.VK:
			case ExpKind.VKNUM:
				e.Kind = ExpKind.VFALSE;
				break;
			case ExpKind.VJMP:
				InvertJump(fs, e);
				break;
			case ExpKind.VNONRELOC:
			case ExpKind.VRELOCABLE:
				Discharge2AnyReg(fs, e);
				FreeExp(fs, e);
				e.Info = CodeABC(fs, OpCode.OP_NOT, 0, e.Info, 0);
				e.Kind = ExpKind.VRELOCABLE;
				break;
			default:
				throw new Exception("CodeNot unknown e.Kind:" + e.Kind);
			}
			int exitFalse = e.ExitFalse;
			e.ExitFalse = e.ExitTrue;
			e.ExitTrue = exitFalse;
			RemoveValues(fs, e.ExitFalse);
			RemoveValues(fs, e.ExitTrue);
		}

		private static void CodeComp(FuncState fs, OpCode op, int cond, ExpDesc e1, ExpDesc e2)
		{
			int num = Exp2RK(fs, e1);
			int num2 = Exp2RK(fs, e2);
			FreeExp(fs, e2);
			FreeExp(fs, e1);
			if (cond == 0 && op != OpCode.OP_EQ)
			{
				int num3 = num;
				num = num2;
				num2 = num3;
				cond = 1;
			}
			e1.Info = CondJump(fs, op, cond, num, num2);
			e1.Kind = ExpKind.VJMP;
		}

		public static void Prefix(FuncState fs, UnOpr op, ExpDesc e, int line)
		{
			ExpDesc expDesc = new ExpDesc();
			expDesc.ExitTrue = -1;
			expDesc.ExitFalse = -1;
			expDesc.Kind = ExpKind.VKNUM;
			expDesc.NumberValue = 0.0;
			switch (op)
			{
			case UnOpr.MINUS:
				if (IsNumeral(e))
				{
					e.NumberValue = 0.0 - e.NumberValue;
					break;
				}
				Exp2AnyReg(fs, e);
				CodeArith(fs, OpCode.OP_UNM, e, expDesc, line);
				break;
			case UnOpr.NOT:
				CodeNot(fs, e);
				break;
			case UnOpr.LEN:
				Exp2AnyReg(fs, e);
				CodeArith(fs, OpCode.OP_LEN, e, expDesc, line);
				break;
			default:
				throw new Exception("[Coder]Prefix Unknown UnOpr:" + op);
			}
		}

		public static void Infix(FuncState fs, BinOpr op, ExpDesc e)
		{
			switch (op)
			{
			case BinOpr.AND:
				GoIfTrue(fs, e);
				break;
			case BinOpr.OR:
				GoIfFalse(fs, e);
				break;
			case BinOpr.CONCAT:
				Exp2NextReg(fs, e);
				break;
			case BinOpr.ADD:
			case BinOpr.SUB:
			case BinOpr.MUL:
			case BinOpr.DIV:
			case BinOpr.MOD:
			case BinOpr.POW:
				if (!IsNumeral(e))
				{
					Exp2RK(fs, e);
				}
				break;
			default:
				Exp2RK(fs, e);
				break;
			}
		}

		public static void Posfix(FuncState fs, BinOpr op, ExpDesc e1, ExpDesc e2, int line)
		{
			switch (op)
			{
			case BinOpr.AND:
				Utl.Assert(e1.ExitTrue == -1);
				DischargeVars(fs, e2);
				e2.ExitFalse = Concat(fs, e2.ExitFalse, e1.ExitFalse);
				e1.CopyFrom(e2);
				break;
			case BinOpr.OR:
				Utl.Assert(e1.ExitFalse == -1);
				DischargeVars(fs, e2);
				e2.ExitTrue = Concat(fs, e2.ExitTrue, e1.ExitTrue);
				e1.CopyFrom(e2);
				break;
			case BinOpr.CONCAT:
			{
				Exp2Val(fs, e2);
				Pointer<Instruction> code = fs.GetCode(e2);
				if (e2.Kind == ExpKind.VRELOCABLE && code.Value.GET_OPCODE() == OpCode.OP_CONCAT)
				{
					Utl.Assert(e1.Info == code.Value.GETARG_B() - 1);
					FreeExp(fs, e1);
					code.Value = code.Value.SETARG_B(e1.Info);
					e1.Kind = ExpKind.VRELOCABLE;
					e1.Info = e2.Info;
				}
				else
				{
					Exp2NextReg(fs, e2);
					CodeArith(fs, OpCode.OP_CONCAT, e1, e2, line);
				}
				break;
			}
			case BinOpr.ADD:
				CodeArith(fs, OpCode.OP_ADD, e1, e2, line);
				break;
			case BinOpr.SUB:
				CodeArith(fs, OpCode.OP_SUB, e1, e2, line);
				break;
			case BinOpr.MUL:
				CodeArith(fs, OpCode.OP_MUL, e1, e2, line);
				break;
			case BinOpr.DIV:
				CodeArith(fs, OpCode.OP_DIV, e1, e2, line);
				break;
			case BinOpr.MOD:
				CodeArith(fs, OpCode.OP_MOD, e1, e2, line);
				break;
			case BinOpr.POW:
				CodeArith(fs, OpCode.OP_POW, e1, e2, line);
				break;
			case BinOpr.EQ:
				CodeComp(fs, OpCode.OP_EQ, 1, e1, e2);
				break;
			case BinOpr.LT:
				CodeComp(fs, OpCode.OP_LT, 1, e1, e2);
				break;
			case BinOpr.LE:
				CodeComp(fs, OpCode.OP_LE, 1, e1, e2);
				break;
			case BinOpr.NE:
				CodeComp(fs, OpCode.OP_EQ, 0, e1, e2);
				break;
			case BinOpr.GT:
				CodeComp(fs, OpCode.OP_LT, 0, e1, e2);
				break;
			case BinOpr.GE:
				CodeComp(fs, OpCode.OP_LE, 0, e1, e2);
				break;
			default:
				Utl.Assert(false);
				break;
			}
		}

		public static int Jump(FuncState fs)
		{
			int jpc = fs.Jpc;
			fs.Jpc = -1;
			int l = CodeAsBx(fs, OpCode.OP_JMP, 0, -1);
			return Concat(fs, l, jpc);
		}

		public static void JumpTo(FuncState fs, int target)
		{
			PatchList(fs, Jump(fs), target);
		}

		public static void Ret(FuncState fs, int first, int nret)
		{
			CodeABC(fs, OpCode.OP_RETURN, first, nret + 1, 0);
		}

		private static int CondJump(FuncState fs, OpCode op, int a, int b, int c)
		{
			CodeABC(fs, op, a, b, c);
			return Jump(fs);
		}

		public static void PatchList(FuncState fs, int list, int target)
		{
			if (target == fs.Pc)
			{
				PatchToHere(fs, list);
				return;
			}
			Utl.Assert(target < fs.Pc);
			PatchListAux(fs, list, target, 255, target);
		}

		public static void PatchClose(FuncState fs, int list, int level)
		{
			level++;
			while (list != -1)
			{
				int jump = GetJump(fs, list);
				Pointer<Instruction> pointer = new Pointer<Instruction>(fs.Proto.Code, list);
				Utl.Assert(pointer.Value.GET_OPCODE() == OpCode.OP_JMP && (pointer.Value.GETARG_A() == 0 || pointer.Value.GETARG_A() >= level));
				pointer.Value = pointer.Value.SETARG_A(level);
				list = jump;
			}
		}

		public static void PatchToHere(FuncState fs, int list)
		{
			GetLabel(fs);
			fs.Jpc = Concat(fs, fs.Jpc, list);
		}

		public static int Concat(FuncState fs, int l1, int l2)
		{
			if (l2 == -1)
			{
				return l1;
			}
			if (l1 == -1)
			{
				return l2;
			}
			int pc = l1;
			for (int jump = GetJump(fs, pc); jump != -1; jump = GetJump(fs, pc))
			{
				pc = jump;
			}
			FixJump(fs, pc, l2);
			return l1;
		}

		public static int StringK(FuncState fs, string s)
		{
			TValue key = default(TValue);
			key.SetSValue(s);
			return AddK(fs, ref key, ref key);
		}

		public static int NumberK(FuncState fs, double r)
		{
			TValue key = default(TValue);
			key.SetNValue(r);
			return AddK(fs, ref key, ref key);
		}

		private static int BoolK(FuncState fs, bool b)
		{
			TValue key = default(TValue);
			key.SetBValue(b);
			return AddK(fs, ref key, ref key);
		}

		private static int NilK(FuncState fs)
		{
			TValue key = default(TValue);
			key.SetNilValue();
			return AddK(fs, ref key, ref key);
		}

		public static int AddK(FuncState fs, ref TValue key, ref TValue v)
		{
			int value;
			if (fs.H.TryGetValue(key, out value))
			{
				return value;
			}
			value = fs.Proto.K.Count;
			fs.H.Add(key, value);
			StkId stkId = new StkId();
			stkId.V.SetObj(ref v);
			fs.Proto.K.Add(stkId);
			return value;
		}

		public static void Indexed(FuncState fs, ExpDesc t, ExpDesc k)
		{
			t.Ind.T = t.Info;
			t.Ind.Idx = Exp2RK(fs, k);
			t.Ind.Vt = ((t.Kind != ExpKind.VUPVAL) ? ExpKind.VLOCAL : ExpKind.VUPVAL);
			t.Kind = ExpKind.VINDEXED;
		}

		private static bool HasJumps(ExpDesc e)
		{
			return e.ExitTrue != e.ExitFalse;
		}

		private static int CodeLabel(FuncState fs, int a, int b, int jump)
		{
			GetLabel(fs);
			return CodeABC(fs, OpCode.OP_LOADBOOL, a, b, jump);
		}

		private static void Discharge2Reg(FuncState fs, ExpDesc e, int reg)
		{
			DischargeVars(fs, e);
			switch (e.Kind)
			{
			case ExpKind.VNIL:
				CodeNil(fs, reg, 1);
				break;
			case ExpKind.VTRUE:
			case ExpKind.VFALSE:
				CodeABC(fs, OpCode.OP_LOADBOOL, reg, (e.Kind == ExpKind.VTRUE) ? 1 : 0, 0);
				break;
			case ExpKind.VK:
				CodeK(fs, reg, e.Info);
				break;
			case ExpKind.VKNUM:
				CodeK(fs, reg, NumberK(fs, e.NumberValue));
				break;
			case ExpKind.VRELOCABLE:
			{
				Pointer<Instruction> code = fs.GetCode(e);
				code.Value = code.Value.SETARG_A(reg);
				break;
			}
			case ExpKind.VNONRELOC:
				if (reg != e.Info)
				{
					CodeABC(fs, OpCode.OP_MOVE, reg, e.Info, 0);
				}
				break;
			default:
				Utl.Assert(e.Kind == ExpKind.VVOID || e.Kind == ExpKind.VJMP);
				return;
			}
			e.Info = reg;
			e.Kind = ExpKind.VNONRELOC;
		}

		public static void CheckStack(FuncState fs, int n)
		{
			int num = fs.FreeReg + n;
			if (num > fs.Proto.MaxStackSize)
			{
				if (num >= 250)
				{
					fs.Lexer.SyntaxError("function or expression too complex");
				}
				fs.Proto.MaxStackSize = (byte)num;
			}
		}

		public static void ReserveRegs(FuncState fs, int n)
		{
			CheckStack(fs, n);
			fs.FreeReg += n;
		}

		private static void Discharge2AnyReg(FuncState fs, ExpDesc e)
		{
			if (e.Kind != ExpKind.VNONRELOC)
			{
				ReserveRegs(fs, 1);
				Discharge2Reg(fs, e, fs.FreeReg - 1);
			}
		}

		private static void Exp2Reg(FuncState fs, ExpDesc e, int reg)
		{
			Discharge2Reg(fs, e, reg);
			if (e.Kind == ExpKind.VJMP)
			{
				e.ExitTrue = Concat(fs, e.ExitTrue, e.Info);
			}
			if (HasJumps(e))
			{
				int dtarget = -1;
				int dtarget2 = -1;
				if (NeedValue(fs, e.ExitTrue) || NeedValue(fs, e.ExitFalse))
				{
					int list = ((e.Kind != ExpKind.VJMP) ? Jump(fs) : (-1));
					dtarget = CodeLabel(fs, reg, 0, 1);
					dtarget2 = CodeLabel(fs, reg, 1, 0);
					PatchToHere(fs, list);
				}
				int label = GetLabel(fs);
				PatchListAux(fs, e.ExitFalse, label, reg, dtarget);
				PatchListAux(fs, e.ExitTrue, label, reg, dtarget2);
			}
			e.ExitFalse = -1;
			e.ExitTrue = -1;
			e.Info = reg;
			e.Kind = ExpKind.VNONRELOC;
		}

		public static void Exp2NextReg(FuncState fs, ExpDesc e)
		{
			DischargeVars(fs, e);
			FreeExp(fs, e);
			ReserveRegs(fs, 1);
			Exp2Reg(fs, e, fs.FreeReg - 1);
		}

		public static void Exp2Val(FuncState fs, ExpDesc e)
		{
			if (HasJumps(e))
			{
				Exp2AnyReg(fs, e);
			}
			else
			{
				DischargeVars(fs, e);
			}
		}

		public static int Exp2RK(FuncState fs, ExpDesc e)
		{
			Exp2Val(fs, e);
			switch (e.Kind)
			{
			case ExpKind.VNIL:
			case ExpKind.VTRUE:
			case ExpKind.VFALSE:
				if (fs.Proto.K.Count <= 255)
				{
					e.Info = ((e.Kind != ExpKind.VNIL) ? BoolK(fs, e.Kind == ExpKind.VTRUE) : NilK(fs));
					e.Kind = ExpKind.VK;
					return Instruction.RKASK(e.Info);
				}
				break;
			case ExpKind.VK:
			case ExpKind.VKNUM:
				if (e.Kind == ExpKind.VKNUM)
				{
					e.Info = NumberK(fs, e.NumberValue);
					e.Kind = ExpKind.VK;
				}
				if (e.Info <= 255)
				{
					return Instruction.RKASK(e.Info);
				}
				break;
			}
			return Exp2AnyReg(fs, e);
		}

		public static int Exp2AnyReg(FuncState fs, ExpDesc e)
		{
			DischargeVars(fs, e);
			if (e.Kind == ExpKind.VNONRELOC)
			{
				if (!HasJumps(e))
				{
					return e.Info;
				}
				if (e.Info >= fs.NumActVar)
				{
					Exp2Reg(fs, e, e.Info);
					return e.Info;
				}
			}
			Exp2NextReg(fs, e);
			return e.Info;
		}

		public static void Exp2AnyRegUp(FuncState fs, ExpDesc e)
		{
			if (e.Kind != ExpKind.VUPVAL || HasJumps(e))
			{
				Exp2AnyReg(fs, e);
			}
		}

		public static void DischargeVars(FuncState fs, ExpDesc e)
		{
			switch (e.Kind)
			{
			case ExpKind.VLOCAL:
				e.Kind = ExpKind.VNONRELOC;
				break;
			case ExpKind.VUPVAL:
				e.Info = CodeABC(fs, OpCode.OP_GETUPVAL, 0, e.Info, 0);
				e.Kind = ExpKind.VRELOCABLE;
				break;
			case ExpKind.VINDEXED:
			{
				OpCode op = OpCode.OP_GETTABUP;
				FreeReg(fs, e.Ind.Idx);
				if (e.Ind.Vt == ExpKind.VLOCAL)
				{
					FreeReg(fs, e.Ind.T);
					op = OpCode.OP_GETTABLE;
				}
				e.Info = CodeABC(fs, op, 0, e.Ind.T, e.Ind.Idx);
				e.Kind = ExpKind.VRELOCABLE;
				break;
			}
			case ExpKind.VCALL:
			case ExpKind.VVARARG:
				SetOneRet(fs, e);
				break;
			case ExpKind.VJMP:
			case ExpKind.VRELOCABLE:
				break;
			}
		}

		public static void SetReturns(FuncState fs, ExpDesc e, int nResults)
		{
			if (e.Kind == ExpKind.VCALL)
			{
				Pointer<Instruction> code = fs.GetCode(e);
				code.Value = code.Value.SETARG_C(nResults + 1);
			}
			else if (e.Kind == ExpKind.VVARARG)
			{
				Pointer<Instruction> code2 = fs.GetCode(e);
				code2.Value = code2.Value.SETARG_B(nResults + 1).SETARG_A(fs.FreeReg);
				ReserveRegs(fs, 1);
			}
		}

		public static void SetMultiRet(FuncState fs, ExpDesc e)
		{
			SetReturns(fs, e, -1);
		}

		public static void SetOneRet(FuncState fs, ExpDesc e)
		{
			if (e.Kind == ExpKind.VCALL)
			{
				e.Kind = ExpKind.VNONRELOC;
				e.Info = fs.GetCode(e).Value.GETARG_A();
			}
			else if (e.Kind == ExpKind.VVARARG)
			{
				Pointer<Instruction> code = fs.GetCode(e);
				code.Value = code.Value.SETARG_B(2);
				e.Kind = ExpKind.VRELOCABLE;
			}
		}

		public static void StoreVar(FuncState fs, ExpDesc v, ExpDesc e)
		{
			switch (v.Kind)
			{
			case ExpKind.VLOCAL:
				FreeExp(fs, e);
				Exp2Reg(fs, e, v.Info);
				break;
			case ExpKind.VUPVAL:
			{
				int a = Exp2AnyReg(fs, e);
				CodeABC(fs, OpCode.OP_SETUPVAL, a, v.Info, 0);
				break;
			}
			case ExpKind.VINDEXED:
			{
				OpCode op = ((v.Ind.Vt != ExpKind.VLOCAL) ? OpCode.OP_SETTABUP : OpCode.OP_SETTABLE);
				int c = Exp2RK(fs, e);
				CodeABC(fs, op, v.Ind.T, v.Ind.Idx, c);
				break;
			}
			default:
				throw new NotImplementedException("invalid var kind to store");
			}
			FreeExp(fs, e);
		}

		public static void Self(FuncState fs, ExpDesc e, ExpDesc key)
		{
			Exp2AnyReg(fs, e);
			int info = e.Info;
			FreeExp(fs, e);
			e.Info = fs.FreeReg;
			e.Kind = ExpKind.VNONRELOC;
			ReserveRegs(fs, 2);
			CodeABC(fs, OpCode.OP_SELF, e.Info, info, Exp2RK(fs, key));
			FreeExp(fs, key);
		}

		public static void SetList(FuncState fs, int t, int nelems, int tostore)
		{
			int num = (nelems - 1) / 50 + 1;
			int b = ((tostore != -1) ? tostore : 0);
			Utl.Assert(tostore != 0);
			if (num <= 511)
			{
				CodeABC(fs, OpCode.OP_SETLIST, t, b, num);
			}
			else if (num <= 67108863)
			{
				CodeABC(fs, OpCode.OP_SETLIST, t, b, 0);
				CodeExtraArg(fs, num);
			}
			else
			{
				fs.Lexer.SyntaxError("constructor too long");
			}
			fs.FreeReg = t + 1;
		}

		public static void CodeNil(FuncState fs, int from, int n)
		{
			int num = from + n - 1;
			if (fs.Pc > fs.LastTarget)
			{
				Pointer<Instruction> pointer = new Pointer<Instruction>(fs.Proto.Code, fs.Pc - 1);
				if (pointer.Value.GET_OPCODE() == OpCode.OP_LOADNIL)
				{
					int aRG_A = pointer.Value.GETARG_A();
					int num2 = aRG_A + pointer.Value.GETARG_B();
					if ((aRG_A <= from && from <= num2 + 1) || (from <= aRG_A && aRG_A <= num + 1))
					{
						if (aRG_A < from)
						{
							from = aRG_A;
						}
						if (num2 > num)
						{
							num = num2;
						}
						pointer.Value = pointer.Value.SETARG_A(from);
						pointer.Value = pointer.Value.SETARG_B(num - from);
						return;
					}
				}
			}
			CodeABC(fs, OpCode.OP_LOADNIL, from, n - 1, 0);
		}

		private static int CodeExtraArg(FuncState fs, int a)
		{
			Utl.Assert(a <= 67108863);
			return Code(fs, Instruction.CreateAx(OpCode.OP_EXTRAARG, a));
		}

		public static int CodeK(FuncState fs, int reg, int k)
		{
			if (k <= 262143)
			{
				return CodeABx(fs, OpCode.OP_LOADK, reg, (uint)k);
			}
			int result = CodeABx(fs, OpCode.OP_LOADKX, reg, 0u);
			CodeExtraArg(fs, k);
			return result;
		}

		public static int CodeAsBx(FuncState fs, OpCode op, int a, int sBx)
		{
			return CodeABx(fs, op, a, (uint)(sBx + 131071));
		}

		public static int CodeABx(FuncState fs, OpCode op, int a, uint bc)
		{
			OpCodeMode mode = OpCodeInfo.GetMode(op);
			Utl.Assert(mode.OpMode == OpMode.iABx || mode.OpMode == OpMode.iAsBx);
			Utl.Assert(mode.CMode == OpArgMask.OpArgN);
			Utl.Assert((a < 255) & (bc <= 262143));
			return Code(fs, Instruction.CreateABx(op, a, bc));
		}

		public static int CodeABC(FuncState fs, OpCode op, int a, int b, int c)
		{
			return Code(fs, Instruction.CreateABC(op, a, b, c));
		}

		public static int Code(FuncState fs, Instruction i)
		{
			DischargeJpc(fs);
			while (fs.Proto.Code.Count <= fs.Pc)
			{
				fs.Proto.Code.Add(new Instruction(2147483645u));
			}
			fs.Proto.Code[fs.Pc] = i;
			while (fs.Proto.LineInfo.Count <= fs.Pc)
			{
				fs.Proto.LineInfo.Add(2147483645);
			}
			fs.Proto.LineInfo[fs.Pc] = fs.Lexer.LastLine;
			return fs.Pc++;
		}
	}
}
