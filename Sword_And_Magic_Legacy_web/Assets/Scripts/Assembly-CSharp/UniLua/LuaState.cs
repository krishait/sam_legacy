using System;
using System.Collections.Generic;
using System.Text;
using UniLua.Tools;

namespace UniLua
{
	public class LuaState : ILuaState, ILuaAPI, ILuaAuxLib
	{
		private struct LoadParameter
		{
			public LuaState L;

			public ILoadInfo LoadInfo;

			public string Name;

			public string Mode;

			public LoadParameter(LuaState l, ILoadInfo loadinfo, string name, string mode)
			{
				L = l;
				LoadInfo = loadinfo;
				Name = name;
				Mode = mode;
			}
		}

		private struct CallS
		{
			public LuaState L;

			public int FuncIndex;

			public int NumResults;
		}

		private struct UnrollParam
		{
			public LuaState L;
		}

		private struct ResumeParam
		{
			public LuaState L;

			public int firstArg;
		}

		private struct GrowStackParam
		{
			public LuaState L;

			public int size;
		}

		private struct ExecuteEnvironment
		{
			public StkId[] Stack;

			public List<StkId> K;

			public int Base;

			public Instruction I;

			public StkId RA
			{
				get
				{
					return Stack[Base + I.GETARG_A()];
				}
			}

			public StkId RB
			{
				get
				{
					return Stack[Base + I.GETARG_B()];
				}
			}

			public StkId RKB
			{
				get
				{
					return RK(I.GETARG_B());
				}
			}

			public StkId RKC
			{
				get
				{
					return RK(I.GETARG_C());
				}
			}

			public StkId RK(int x)
			{
				return (!Instruction.ISK(x)) ? Stack[Base + x] : K[Instruction.INDEXK(x)];
			}
		}

		private const int ERRORSTACKSIZE = 1000200;

		private static PFuncDelegate<LoadParameter> DG_F_Load;

		private static PFuncDelegate<CallS> DG_F_Call;

		private static PFuncDelegate<UnrollParam> DG_Unroll;

		private static PFuncDelegate<ResumeParam> DG_Resume;

		private static PFuncDelegate<GrowStackParam> DG_GrowStack;

		private const int LEVELS1 = 12;

		private const int LEVELS2 = 10;

		private const int FreeList = 0;

		internal static StkId TheNilValue;

		public StkId[] Stack;

		public StkId Top;

		public int StackSize;

		public int StackLast;

		public CallInfo CI;

		public CallInfo[] BaseCI;

		public GlobalState G;

		public int NumNonYieldable;

		public int NumCSharpCalls;

		public int ErrFunc;

		public bool AllowHook;

		public byte HookMask;

		public int BaseHookCount;

		public int HookCount;

		public LuaHookDelegate Hook;

		public LinkedList<LuaUpvalue> OpenUpval;

		private ILuaAPI API;

		private const int MAXTAGLOOP = 100;

		public ThreadStatus Status { get; set; }

		static LuaState()
		{
			DG_F_Load = F_Load;
			DG_F_Call = F_Call;
			DG_Unroll = UnrollWrap;
			DG_Resume = ResumeWrap;
			DG_GrowStack = GrowStackWrap;
			TheNilValue = new StkId();
			TheNilValue.V.SetNilValue();
		}

		public LuaState(GlobalState g = null)
		{
			API = this;
			NumNonYieldable = 1;
			NumCSharpCalls = 0;
			Hook = null;
			HookMask = 0;
			BaseHookCount = 0;
			AllowHook = true;
			ResetHookCount();
			Status = ThreadStatus.LUA_OK;
			if (g == null)
			{
				G = new GlobalState(this);
				InitRegistry();
			}
			else
			{
				G = g;
			}
			OpenUpval = new LinkedList<LuaUpvalue>();
			ErrFunc = 0;
			InitStack();
		}

		internal void D_Throw(ThreadStatus errCode)
		{
			throw new LuaRuntimeException(errCode);
		}

		private ThreadStatus D_RawRunProtected<T>(PFuncDelegate<T> func, ref T ud)
		{
			int numCSharpCalls = NumCSharpCalls;
			ThreadStatus result = ThreadStatus.LUA_OK;
			try
			{
				func(ref ud);
			}
			catch (LuaRuntimeException ex)
			{
				NumCSharpCalls = numCSharpCalls;
				result = ex.ErrCode;
			}
			NumCSharpCalls = numCSharpCalls;
			return result;
		}

		private void SetErrorObj(ThreadStatus errCode, StkId oldTop)
		{
			switch (errCode)
			{
			case ThreadStatus.LUA_ERRMEM:
				oldTop.V.SetSValue("not enough memory");
				break;
			case ThreadStatus.LUA_ERRERR:
				oldTop.V.SetSValue("error in error handling");
				break;
			default:
				oldTop.V.SetObj(ref Stack[Top.Index - 1].V);
				break;
			}
			Top = Stack[oldTop.Index + 1];
		}

		private ThreadStatus D_PCall<T>(PFuncDelegate<T> func, ref T ud, int oldTopIndex, int errFunc)
		{
			int index = CI.Index;
			bool allowHook = AllowHook;
			int numNonYieldable = NumNonYieldable;
			int errFunc2 = ErrFunc;
			ErrFunc = errFunc;
			ThreadStatus threadStatus = D_RawRunProtected(func, ref ud);
			if (threadStatus != ThreadStatus.LUA_OK)
			{
				F_Close(Stack[oldTopIndex]);
				SetErrorObj(threadStatus, Stack[oldTopIndex]);
				CI = BaseCI[index];
				AllowHook = allowHook;
				NumNonYieldable = numNonYieldable;
			}
			ErrFunc = errFunc2;
			return threadStatus;
		}

		private void D_Call(StkId func, int nResults, bool allowYield)
		{
			if (++NumCSharpCalls >= 200)
			{
				if (NumCSharpCalls == 200)
				{
					G_RunError("CSharp Stack Overflow");
				}
				else if (NumCSharpCalls >= 225)
				{
					D_Throw(ThreadStatus.LUA_ERRERR);
				}
			}
			if (!allowYield)
			{
				NumNonYieldable++;
			}
			if (!D_PreCall(func, nResults))
			{
				V_Execute();
			}
			if (!allowYield)
			{
				NumNonYieldable--;
			}
			NumCSharpCalls--;
		}

		private bool D_PreCall(StkId func, int nResults)
		{
			int index = func.Index;
			if (!func.V.TtIsFunction())
			{
				func = tryFuncTM(func);
				return D_PreCall(func, nResults);
			}
			if (func.V.ClIsLuaClosure())
			{
				LuaLClosureValue luaLClosureValue = func.V.ClLValue();
				Utl.Assert(luaLClosureValue != null);
				LuaProto proto = luaLClosureValue.Proto;
				D_CheckStack(proto.MaxStackSize + proto.NumParams);
				func = Stack[index];
				int i;
				for (i = Top.Index - func.Index - 1; i < proto.NumParams; i++)
				{
					StkId.inc(ref Top).V.SetNilValue();
				}
				int num = (proto.IsVarArg ? AdjustVarargs(proto, i) : (func.Index + 1));
				CI = ExtendCI();
				CI.NumResults = nResults;
				CI.FuncIndex = func.Index;
				CI.BaseIndex = num;
				CI.TopIndex = num + proto.MaxStackSize;
				Utl.Assert(CI.TopIndex <= StackLast);
				CI.SavedPc = new Pointer<Instruction>(proto.Code, 0);
				CI.CallStatus = CallStatus.CIST_LUA;
				Top = Stack[CI.TopIndex];
				return false;
			}
			if (func.V.ClIsCsClosure())
			{
				LuaCsClosureValue luaCsClosureValue = func.V.ClCsValue();
				Utl.Assert(luaCsClosureValue != null);
				D_CheckStack(20);
				func = Stack[index];
				CI = ExtendCI();
				CI.NumResults = nResults;
				CI.FuncIndex = func.Index;
				CI.TopIndex = Top.Index + 20;
				CI.CallStatus = CallStatus.CIST_NONE;
				int num2 = luaCsClosureValue.F(this);
				D_PosCall(Top.Index - num2);
				return true;
			}
			throw new NotImplementedException();
		}

		private int D_PosCall(int firstResultIndex)
		{
			int funcIndex = CI.FuncIndex;
			int numResults = CI.NumResults;
			CI = BaseCI[CI.Index - 1];
			int num = numResults;
			while (num != 0 && firstResultIndex < Top.Index)
			{
				Stack[funcIndex++].V.SetObj(ref Stack[firstResultIndex++].V);
				num--;
			}
			while (num-- > 0)
			{
				Stack[funcIndex++].V.SetNilValue();
			}
			Top = Stack[funcIndex];
			return numResults - -1;
		}

		private CallInfo ExtendCI()
		{
			int num = CI.Index + 1;
			if (num >= BaseCI.Length)
			{
				int num2 = BaseCI.Length * 2;
				CallInfo[] array = new CallInfo[num2];
				int i;
				for (i = 0; i < BaseCI.Length; i++)
				{
					array[i] = BaseCI[i];
					array[i].List = array;
				}
				for (; i < num2; i++)
				{
					CallInfo callInfo = (array[i] = new CallInfo());
					callInfo.List = array;
					callInfo.Index = i;
				}
				BaseCI = array;
				CI = array[CI.Index];
				return array[num];
			}
			return BaseCI[num];
		}

		private int AdjustVarargs(LuaProto p, int actual)
		{
			int numParams = p.NumParams;
			Utl.Assert(actual >= numParams, "AdjustVarargs (actual >= NumFixArgs) is false");
			int num = Top.Index - actual;
			int index = Top.Index;
			for (int i = index; i < index + numParams; i++)
			{
				Stack[i].V.SetObj(ref Stack[num].V);
				Stack[num++].V.SetNilValue();
			}
			Top = Stack[index + numParams];
			return index;
		}

		private StkId tryFuncTM(StkId func)
		{
			StkId stkId = T_GetTMByObj(ref func.V, TMS.TM_CALL);
			if (!stkId.V.TtIsFunction())
			{
				G_TypeError(func, "call");
			}
			for (int num = Top.Index; num > func.Index; num--)
			{
				Stack[num].V.SetObj(ref Stack[num - 1].V);
			}
			IncrTop();
			func.V.SetObj(ref stkId.V);
			return func;
		}

		private void D_CheckStack(int n)
		{
			if (StackLast - Top.Index <= n)
			{
				D_GrowStack(n);
			}
		}

		private void D_GrowStack(int n)
		{
			int num = Stack.Length;
			if (num > 1000000)
			{
				D_Throw(ThreadStatus.LUA_ERRERR);
			}
			int num2 = Top.Index + n + 5;
			int num3 = 2 * num;
			if (num3 > 1000000)
			{
				num3 = 1000000;
			}
			if (num3 < num2)
			{
				num3 = num2;
			}
			if (num3 > 1000000)
			{
				D_ReallocStack(1000200);
				G_RunError("stack overflow");
			}
			else
			{
				D_ReallocStack(num3);
			}
		}

		private void D_ReallocStack(int size)
		{
			Utl.Assert(size <= 1000000 || size == 1000200);
			StkId[] array = new StkId[size];
			int i;
			for (i = 0; i < Stack.Length; i++)
			{
				array[i] = Stack[i];
				array[i].SetList(array);
			}
			for (; i < size; i++)
			{
				array[i] = new StkId();
				array[i].SetList(array);
				array[i].SetIndex(i);
				array[i].V.SetNilValue();
			}
			Top = array[Top.Index];
			Stack = array;
			StackLast = size - 5;
		}

		LuaState ILuaAPI.NewThread()
		{
			LuaState luaState = new LuaState(G);
			Top.V.SetThValue(luaState);
			ApiIncrTop();
			luaState.HookMask = HookMask;
			luaState.BaseHookCount = BaseHookCount;
			luaState.Hook = Hook;
			luaState.ResetHookCount();
			return luaState;
		}

		private void CheckMode(string given, string expected)
		{
			if (given != null && given.IndexOf(expected[0]) == -1)
			{
				O_PushString(string.Format("attempt to load a {0} chunk (mode is '{1}')", expected, given));
				D_Throw(ThreadStatus.LUA_ERRSYNTAX);
			}
		}

		private static void F_Load(ref LoadParameter param)
		{
			LuaState l = param.L;
			int num = param.LoadInfo.PeekByte();
			LuaProto p;
			if (num == "\u001bLua"[0])
			{
				l.CheckMode(param.Mode, "binary");
				p = Undump.LoadBinary(l, param.LoadInfo, param.Name);
			}
			else
			{
				l.CheckMode(param.Mode, "text");
				p = Parser.Parse(l, param.LoadInfo, param.Name);
			}
			LuaLClosureValue luaLClosureValue = new LuaLClosureValue(p);
			Utl.Assert(luaLClosureValue.Upvals.Length == luaLClosureValue.Proto.Upvalues.Count);
			l.Top.V.SetClLValue(luaLClosureValue);
			l.IncrTop();
		}

		ThreadStatus ILuaAPI.Load(ILoadInfo loadinfo, string name, string mode)
		{
			LoadParameter ud = new LoadParameter(this, loadinfo, name, mode);
			ThreadStatus threadStatus = D_PCall(DG_F_Load, ref ud, Top.Index, ErrFunc);
			if (threadStatus == ThreadStatus.LUA_OK)
			{
				StkId stkId = Stack[Top.Index - 1];
				Utl.Assert(stkId.V.TtIsFunction() && stkId.V.ClIsLuaClosure());
				LuaLClosureValue luaLClosureValue = stkId.V.ClLValue();
				if (luaLClosureValue.Upvals.Length == 1)
				{
					StkId stkId2 = G.Registry.V.HValue().GetInt(2);
					luaLClosureValue.Upvals[0].V.V.SetObj(ref stkId2.V);
				}
			}
			return threadStatus;
		}

		DumpStatus ILuaAPI.Dump(LuaWriter writeFunc)
		{
			Utl.ApiCheckNumElems(this, 1);
			StkId stkId = Stack[Top.Index - 1];
			if (!stkId.V.TtIsFunction() || !stkId.V.ClIsLuaClosure())
			{
				return DumpStatus.ERROR;
			}
			LuaLClosureValue luaLClosureValue = stkId.V.ClLValue();
			if (luaLClosureValue == null)
			{
				return DumpStatus.ERROR;
			}
			return DumpState.Dump(luaLClosureValue.Proto, writeFunc, false);
		}

		ThreadStatus ILuaAPI.GetContext(out int context)
		{
			if ((CI.CallStatus & CallStatus.CIST_YIELDED) != CallStatus.CIST_NONE)
			{
				context = CI.Context;
				return CI.Status;
			}
			context = 0;
			return ThreadStatus.LUA_OK;
		}

		void ILuaAPI.Call(int numArgs, int numResults)
		{
			API.CallK(numArgs, numResults, 0, null);
		}

		void ILuaAPI.CallK(int numArgs, int numResults, int context, CSharpFunctionDelegate continueFunc)
		{
			Utl.ApiCheck(continueFunc == null || !CI.IsLua, "cannot use continuations inside hooks");
			Utl.ApiCheckNumElems(this, numArgs + 1);
			Utl.ApiCheck(Status == ThreadStatus.LUA_OK, "cannot do calls on non-normal thread");
			CheckResults(numArgs, numResults);
			StkId func = Stack[Top.Index - (numArgs + 1)];
			if (continueFunc != null && NumNonYieldable == 0)
			{
				CI.ContinueFunc = continueFunc;
				CI.Context = context;
				D_Call(func, numResults, true);
			}
			else
			{
				D_Call(func, numResults, false);
			}
			AdjustResults(numResults);
		}

		private static void F_Call(ref CallS ud)
		{
			CallS callS = ud;
			callS.L.D_Call(callS.L.Stack[callS.FuncIndex], callS.NumResults, false);
		}

		private void CheckResults(int numArgs, int numResults)
		{
			Utl.ApiCheck(numResults == -1 || CI.TopIndex - Top.Index >= numResults - numArgs, "results from function overflow current stack size");
		}

		private void AdjustResults(int numResults)
		{
			if (numResults == -1 && CI.TopIndex < Top.Index)
			{
				CI.TopIndex = Top.Index;
			}
		}

		ThreadStatus ILuaAPI.PCall(int numArgs, int numResults, int errFunc)
		{
			return API.PCallK(numArgs, numResults, errFunc, 0, null);
		}

		ThreadStatus ILuaAPI.PCallK(int numArgs, int numResults, int errFunc, int context, CSharpFunctionDelegate continueFunc)
		{
			Utl.ApiCheck(continueFunc == null || !CI.IsLua, "cannot use continuations inside hooks");
			Utl.ApiCheckNumElems(this, numArgs + 1);
			Utl.ApiCheck(Status == ThreadStatus.LUA_OK, "cannot do calls on non-normal thread");
			CheckResults(numArgs, numResults);
			int errFunc2;
			if (errFunc == 0)
			{
				errFunc2 = 0;
			}
			else
			{
				StkId addr;
				if (!Index2Addr(errFunc, out addr))
				{
					Utl.InvalidIndex();
				}
				errFunc2 = addr.Index;
			}
			CallS ud = new CallS
			{
				L = this,
				FuncIndex = Top.Index - (numArgs + 1)
			};
			ThreadStatus result;
			if (continueFunc == null || NumNonYieldable > 0)
			{
				ud.NumResults = numResults;
				result = D_PCall(DG_F_Call, ref ud, ud.FuncIndex, errFunc2);
			}
			else
			{
				int index = CI.Index;
				CI.ContinueFunc = continueFunc;
				CI.Context = context;
				CI.ExtraIndex = ud.FuncIndex;
				CI.OldAllowHook = AllowHook;
				CI.OldErrFunc = ErrFunc;
				ErrFunc = errFunc2;
				CI.CallStatus |= CallStatus.CIST_YPCALL;
				D_Call(Stack[ud.FuncIndex], numResults, true);
				CallInfo callInfo = BaseCI[index];
				callInfo.CallStatus &= (CallStatus)(-17);
				ErrFunc = callInfo.OldErrFunc;
				result = ThreadStatus.LUA_OK;
			}
			AdjustResults(numResults);
			return result;
		}

		private void FinishCSharpCall()
		{
			CallInfo cI = CI;
			Utl.Assert(cI.ContinueFunc != null);
			Utl.Assert(NumNonYieldable == 0);
			AdjustResults(cI.NumResults);
			if ((cI.CallStatus & CallStatus.CIST_STAT) == 0)
			{
				cI.Status = ThreadStatus.LUA_YIELD;
			}
			Utl.Assert(cI.Status != ThreadStatus.LUA_OK);
			cI.CallStatus = (cI.CallStatus & (CallStatus)(-49)) | CallStatus.CIST_YIELDED;
			int num = cI.ContinueFunc(this);
			Utl.ApiCheckNumElems(this, num);
			D_PosCall(Top.Index - num);
		}

		private void Unroll()
		{
			while (CI.Index != 0)
			{
				if (!CI.IsLua)
				{
					FinishCSharpCall();
					continue;
				}
				V_FinishOp();
				V_Execute();
			}
		}

		private static void UnrollWrap(ref UnrollParam param)
		{
			param.L.Unroll();
		}

		private void ResumeError(string msg, int firstArg)
		{
			Top = Stack[firstArg];
			Top.V.SetSValue(msg);
			IncrTop();
			D_Throw(ThreadStatus.LUA_RESUME_ERROR);
		}

		private CallInfo FindPCall()
		{
			for (int num = CI.Index; num >= 0; num--)
			{
				CallInfo callInfo = BaseCI[num];
				if ((callInfo.CallStatus & CallStatus.CIST_YPCALL) != CallStatus.CIST_NONE)
				{
					return callInfo;
				}
			}
			return null;
		}

		private bool Recover(ThreadStatus status)
		{
			CallInfo callInfo = FindPCall();
			if (callInfo == null)
			{
				return false;
			}
			StkId stkId = Stack[callInfo.ExtraIndex];
			F_Close(stkId);
			SetErrorObj(status, stkId);
			CI = callInfo;
			AllowHook = callInfo.OldAllowHook;
			NumNonYieldable = 0;
			ErrFunc = callInfo.OldErrFunc;
			callInfo.CallStatus |= CallStatus.CIST_STAT;
			callInfo.Status = status;
			return true;
		}

		private void Resume(int firstArg)
		{
			int numCSharpCalls = NumCSharpCalls;
			CallInfo cI = CI;
			if (numCSharpCalls >= 200)
			{
				ResumeError("C stack overflow", firstArg);
			}
			if (Status == ThreadStatus.LUA_OK)
			{
				if (cI.Index > 0)
				{
					ResumeError("cannot resume non-suspended coroutine", firstArg);
				}
				if (!D_PreCall(Stack[firstArg - 1], -1))
				{
					V_Execute();
				}
			}
			else if (Status != ThreadStatus.LUA_YIELD)
			{
				ResumeError("cannot resume dead coroutine", firstArg);
			}
			else
			{
				Status = ThreadStatus.LUA_OK;
				cI.FuncIndex = cI.ExtraIndex;
				if (cI.IsLua)
				{
					V_Execute();
				}
				else
				{
					if (cI.ContinueFunc != null)
					{
						cI.Status = ThreadStatus.LUA_YIELD;
						cI.CallStatus |= CallStatus.CIST_YIELDED;
						int num = cI.ContinueFunc(this);
						Utl.ApiCheckNumElems(this, num);
						firstArg = Top.Index - num;
					}
					D_PosCall(firstArg);
				}
				Unroll();
			}
			Utl.Assert(numCSharpCalls == NumCSharpCalls);
		}

		private static void ResumeWrap(ref ResumeParam param)
		{
			param.L.Resume(param.firstArg);
		}

		ThreadStatus ILuaAPI.Resume(ILuaState from, int numArgs)
		{
			LuaState luaState = from as LuaState;
			NumCSharpCalls = ((luaState == null) ? 1 : (luaState.NumCSharpCalls + 1));
			NumNonYieldable = 0;
			Utl.ApiCheckNumElems(this, (Status != ThreadStatus.LUA_OK) ? numArgs : (numArgs + 1));
			ResumeParam ud = new ResumeParam
			{
				L = this,
				firstArg = Top.Index - numArgs
			};
			ThreadStatus threadStatus = D_RawRunProtected(DG_Resume, ref ud);
			if (threadStatus == ThreadStatus.LUA_RESUME_ERROR)
			{
				threadStatus = ThreadStatus.LUA_ERRRUN;
			}
			else
			{
				while (threadStatus != ThreadStatus.LUA_OK && threadStatus != ThreadStatus.LUA_YIELD)
				{
					if (Recover(threadStatus))
					{
						UnrollParam ud2 = new UnrollParam
						{
							L = this
						};
						threadStatus = D_RawRunProtected(DG_Unroll, ref ud2);
						continue;
					}
					Status = threadStatus;
					SetErrorObj(threadStatus, Top);
					CI.TopIndex = Top.Index;
					break;
				}
				Utl.Assert(threadStatus == Status);
			}
			NumNonYieldable = 1;
			NumCSharpCalls--;
			Utl.Assert(NumCSharpCalls == ((luaState != null) ? luaState.NumCSharpCalls : 0));
			return threadStatus;
		}

		int ILuaAPI.Yield(int numResults)
		{
			return API.YieldK(numResults, 0, null);
		}

		int ILuaAPI.YieldK(int numResults, int context, CSharpFunctionDelegate continueFunc)
		{
			CallInfo cI = CI;
			Utl.ApiCheckNumElems(this, numResults);
			if (NumNonYieldable > 0)
			{
				if (this != G.MainThread)
				{
					G_RunError("attempt to yield across metamethod/C-call boundary");
				}
				else
				{
					G_RunError("attempt to yield from outside a coroutine");
				}
			}
			Status = ThreadStatus.LUA_YIELD;
			cI.ExtraIndex = cI.FuncIndex;
			if (cI.IsLua)
			{
				Utl.ApiCheck(continueFunc == null, "hooks cannot continue after yielding");
			}
			else
			{
				cI.ContinueFunc = continueFunc;
				if (cI.ContinueFunc != null)
				{
					cI.Context = context;
				}
				cI.FuncIndex = Top.Index - (numResults + 1);
				D_Throw(ThreadStatus.LUA_YIELD);
			}
			Utl.Assert((cI.CallStatus & CallStatus.CIST_HOOKED) != 0);
			return 0;
		}

		int ILuaAPI.AbsIndex(int index)
		{
			return (index <= 0 && index > -1001000) ? (Top.Index - CI.FuncIndex + index) : index;
		}

		int ILuaAPI.GetTop()
		{
			return Top.Index - (CI.FuncIndex + 1);
		}

		void ILuaAPI.SetTop(int index)
		{
			if (index >= 0)
			{
				Utl.ApiCheck(index <= StackLast - (CI.FuncIndex + 1), "new top too large");
				int num = CI.FuncIndex + 1 + index;
				for (int i = Top.Index; i < num; i++)
				{
					Stack[i].V.SetNilValue();
				}
				Top = Stack[num];
			}
			else
			{
				Utl.ApiCheck(-(index + 1) <= Top.Index - (CI.FuncIndex + 1), "invalid new top");
				Top = Stack[Top.Index + index + 1];
			}
		}

		void ILuaAPI.Remove(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			for (int i = addr.Index + 1; i < Top.Index; i++)
			{
				Stack[i - 1].V.SetObj(ref Stack[i].V);
			}
			Top = Stack[Top.Index - 1];
		}

		void ILuaAPI.Insert(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			for (int num = Top.Index; num > addr.Index; num--)
			{
				Stack[num].V.SetObj(ref Stack[num - 1].V);
			}
			addr.V.SetObj(ref Top.V);
		}

		private void MoveTo(StkId fr, int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			addr.V.SetObj(ref fr.V);
		}

		void ILuaAPI.Replace(int index)
		{
			Utl.ApiCheckNumElems(this, 1);
			MoveTo(Stack[Top.Index - 1], index);
			Top = Stack[Top.Index - 1];
		}

		void ILuaAPI.Copy(int fromIndex, int toIndex)
		{
			StkId addr;
			if (!Index2Addr(fromIndex, out addr))
			{
				Utl.InvalidIndex();
			}
			MoveTo(addr, toIndex);
		}

		void ILuaAPI.XMove(ILuaState to, int n)
		{
			LuaState luaState = to as LuaState;
			if (this != luaState)
			{
				Utl.ApiCheckNumElems(this, n);
				Utl.ApiCheck(G == luaState.G, "moving among independent states");
				Utl.ApiCheck(luaState.CI.TopIndex - luaState.Top.Index >= n, "not enough elements to move");
				int num = Top.Index - n;
				Top = Stack[num];
				for (int i = 0; i < n; i++)
				{
					StkId.inc(ref luaState.Top).V.SetObj(ref Stack[num + i].V);
				}
			}
		}

		private void GrowStack(int size)
		{
			D_GrowStack(size);
		}

		private static void GrowStackWrap(ref GrowStackParam param)
		{
			param.L.GrowStack(param.size);
		}

		bool ILuaAPI.CheckStack(int size)
		{
			bool flag = false;
			if (StackLast - Top.Index > size)
			{
				flag = true;
			}
			else
			{
				int num = Top.Index + 5;
				if (num > 1000000 - size)
				{
					flag = false;
				}
				else
				{
					GrowStackParam ud = new GrowStackParam
					{
						L = this,
						size = size
					};
					flag = D_RawRunProtected(DG_GrowStack, ref ud) == ThreadStatus.LUA_OK;
				}
			}
			if (flag && CI.TopIndex < Top.Index + size)
			{
				CI.TopIndex = Top.Index + size;
			}
			return flag;
		}

		int ILuaAPI.Error()
		{
			Utl.ApiCheckNumElems(this, 1);
			G_ErrorMsg();
			return 0;
		}

		int ILuaAPI.UpvalueIndex(int i)
		{
			return -1001000 - i;
		}

		private string AuxUpvalue(StkId addr, int n, out StkId val)
		{
			val = null;
			if (!addr.V.TtIsFunction())
			{
				return null;
			}
			if (addr.V.ClIsLuaClosure())
			{
				LuaLClosureValue luaLClosureValue = addr.V.ClLValue();
				LuaProto proto = luaLClosureValue.Proto;
				if (1 > n || n > proto.Upvalues.Count)
				{
					return null;
				}
				val = luaLClosureValue.Upvals[n - 1].V;
				string name = proto.Upvalues[n - 1].Name;
				return (name != null) ? name : string.Empty;
			}
			if (addr.V.ClIsCsClosure())
			{
				LuaCsClosureValue luaCsClosureValue = addr.V.ClCsValue();
				if (1 > n || n > luaCsClosureValue.Upvals.Length)
				{
					return null;
				}
				val = luaCsClosureValue.Upvals[n - 1];
				return string.Empty;
			}
			return null;
		}

		string ILuaAPI.GetUpvalue(int funcIndex, int n)
		{
			StkId addr;
			if (!Index2Addr(funcIndex, out addr))
			{
				return null;
			}
			StkId val;
			string text = AuxUpvalue(addr, n, out val);
			if (text == null)
			{
				return null;
			}
			Top.V.SetObj(ref val.V);
			ApiIncrTop();
			return text;
		}

		string ILuaAPI.SetUpvalue(int funcIndex, int n)
		{
			StkId addr;
			if (!Index2Addr(funcIndex, out addr))
			{
				return null;
			}
			Utl.ApiCheckNumElems(this, 1);
			StkId val;
			string text = AuxUpvalue(addr, n, out val);
			if (text == null)
			{
				return null;
			}
			Top = Stack[Top.Index - 1];
			val.V.SetObj(ref Top.V);
			return text;
		}

		void ILuaAPI.CreateTable(int narray, int nrec)
		{
			LuaTable luaTable = new LuaTable(this);
			Top.V.SetHValue(luaTable);
			ApiIncrTop();
			if (narray > 0 || nrec > 0)
			{
				luaTable.Resize(narray, nrec);
			}
		}

		void ILuaAPI.NewTable()
		{
			API.CreateTable(0, 0);
		}

		bool ILuaAPI.Next(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				throw new Exception("table expected");
			}
			LuaTable luaTable = addr.V.HValue();
			if (luaTable == null)
			{
				throw new Exception("table expected");
			}
			StkId key = Stack[Top.Index - 1];
			if (luaTable.Next(key, Top))
			{
				ApiIncrTop();
				return true;
			}
			Top = Stack[Top.Index - 1];
			return false;
		}

		void ILuaAPI.RawGetI(int index, int n)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.ApiCheck(false, "table expected");
			}
			LuaTable luaTable = addr.V.HValue();
			Utl.ApiCheck(luaTable != null, "table expected");
			Top.V.SetObj(ref luaTable.GetInt(n).V);
			ApiIncrTop();
		}

		string ILuaAPI.DebugGetInstructionHistory()
		{
			return "DEBUG_RECORD_INS not defined";
		}

		void ILuaAPI.RawGet(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				throw new Exception("table expected");
			}
			if (!addr.V.TtIsTable())
			{
				throw new Exception("table expected");
			}
			LuaTable luaTable = addr.V.HValue();
			StkId stkId = Stack[Top.Index - 1];
			stkId.V.SetObj(ref luaTable.Get(ref stkId.V).V);
		}

		void ILuaAPI.RawSetI(int index, int n)
		{
			Utl.ApiCheckNumElems(this, 1);
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			Utl.ApiCheck(addr.V.TtIsTable(), "table expected");
			LuaTable luaTable = addr.V.HValue();
			luaTable.SetInt(n, ref Stack[Top.Index - 1].V);
			Top = Stack[Top.Index - 1];
		}

		void ILuaAPI.RawSet(int index)
		{
			Utl.ApiCheckNumElems(this, 2);
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			Utl.ApiCheck(addr.V.TtIsTable(), "table expected");
			LuaTable luaTable = addr.V.HValue();
			luaTable.Set(ref Stack[Top.Index - 2].V, ref Stack[Top.Index - 1].V);
			Top = Stack[Top.Index - 2];
		}

		void ILuaAPI.GetField(int index, string key)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			Top.V.SetSValue(key);
			StkId top = Top;
			ApiIncrTop();
			V_GetTable(addr, top, top);
		}

		void ILuaAPI.SetField(int index, string key)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			StkId.inc(ref Top).V.SetSValue(key);
			V_SetTable(addr, Stack[Top.Index - 1], Stack[Top.Index - 2]);
			Top = Stack[Top.Index - 2];
		}

		void ILuaAPI.GetTable(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			StkId stkId = Stack[Top.Index - 1];
			V_GetTable(addr, stkId, stkId);
		}

		void ILuaAPI.SetTable(int index)
		{
			Utl.ApiCheckNumElems(this, 2);
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			StkId key = Stack[Top.Index - 2];
			StkId val = Stack[Top.Index - 1];
			V_SetTable(addr, key, val);
			Top = Stack[Top.Index - 2];
		}

		void ILuaAPI.Concat(int n)
		{
			Utl.ApiCheckNumElems(this, n);
			if (n >= 2)
			{
				V_Concat(n);
			}
			else if (n == 0)
			{
				Top.V.SetSValue(string.Empty);
				ApiIncrTop();
			}
		}

		LuaType ILuaAPI.Type(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				return LuaType.LUA_TNONE;
			}
			return (LuaType)addr.V.Tt;
		}

		internal static string TypeName(LuaType t)
		{
			switch (t)
			{
			case LuaType.LUA_TNIL:
				return "nil";
			case LuaType.LUA_TBOOLEAN:
				return "boolean";
			case LuaType.LUA_TLIGHTUSERDATA:
				return "userdata";
			case LuaType.LUA_TUINT64:
				return "UInt64";
			case LuaType.LUA_TNUMBER:
				return "number";
			case LuaType.LUA_TSTRING:
				return "string";
			case LuaType.LUA_TTABLE:
				return "table";
			case LuaType.LUA_TFUNCTION:
				return "function";
			case LuaType.LUA_TUSERDATA:
				return "userdata";
			case LuaType.LUA_TTHREAD:
				return "thread";
			case LuaType.LUA_TPROTO:
				return "proto";
			case LuaType.LUA_TUPVAL:
				return "upval";
			default:
				return "no value";
			}
		}

		string ILuaAPI.TypeName(LuaType t)
		{
			return TypeName(t);
		}

		internal string ObjTypeName(ref TValue v)
		{
			return TypeName((LuaType)v.Tt);
		}

		internal void O_PushString(string s)
		{
			Top.V.SetSValue(s);
			IncrTop();
		}

		bool ILuaAPI.IsNil(int index)
		{
			return API.Type(index) == LuaType.LUA_TNIL;
		}

		bool ILuaAPI.IsNone(int index)
		{
			return API.Type(index) == LuaType.LUA_TNONE;
		}

		bool ILuaAPI.IsNoneOrNil(int index)
		{
			LuaType luaType = API.Type(index);
			return luaType == LuaType.LUA_TNONE || luaType == LuaType.LUA_TNIL;
		}

		bool ILuaAPI.IsString(int index)
		{
			LuaType luaType = API.Type(index);
			return luaType == LuaType.LUA_TSTRING || luaType == LuaType.LUA_TNUMBER;
		}

		bool ILuaAPI.IsTable(int index)
		{
			return API.Type(index) == LuaType.LUA_TTABLE;
		}

		bool ILuaAPI.IsFunction(int index)
		{
			return API.Type(index) == LuaType.LUA_TFUNCTION;
		}

		bool ILuaAPI.Compare(int index1, int index2, LuaEq op)
		{
			StkId addr;
			if (!Index2Addr(index1, out addr))
			{
				Utl.InvalidIndex();
			}
			StkId addr2;
			if (!Index2Addr(index2, out addr2))
			{
				Utl.InvalidIndex();
			}
			switch (op)
			{
			case LuaEq.LUA_OPEQ:
				return EqualObj(ref addr.V, ref addr2.V, false);
			case LuaEq.LUA_OPLT:
				return V_LessThan(addr, addr2);
			case LuaEq.LUA_OPLE:
				return V_LessEqual(addr, addr2);
			default:
				Utl.ApiCheck(false, "invalid option");
				return false;
			}
		}

		bool ILuaAPI.RawEqual(int index1, int index2)
		{
			StkId addr;
			if (!Index2Addr(index1, out addr))
			{
				return false;
			}
			StkId addr2;
			if (!Index2Addr(index2, out addr2))
			{
				return false;
			}
			return V_RawEqualObj(ref addr.V, ref addr2.V);
		}

		int ILuaAPI.RawLen(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			switch (addr.V.Tt)
			{
			case 4:
			{
				string text = addr.V.SValue();
				return (text != null) ? text.Length : 0;
			}
			case 7:
				return addr.V.RawUValue().Length;
			case 5:
				return addr.V.HValue().Length;
			default:
				return 0;
			}
		}

		void ILuaAPI.Len(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			V_ObjLen(Top, addr);
			ApiIncrTop();
		}

		void ILuaAPI.PushNil()
		{
			Top.V.SetNilValue();
			ApiIncrTop();
		}

		void ILuaAPI.PushBoolean(bool b)
		{
			Top.V.SetBValue(b);
			ApiIncrTop();
		}

		void ILuaAPI.PushNumber(double n)
		{
			Top.V.SetNValue(n);
			ApiIncrTop();
		}

		void ILuaAPI.PushInteger(int n)
		{
			Top.V.SetNValue(n);
			ApiIncrTop();
		}

		void ILuaAPI.PushUnsigned(uint n)
		{
			Top.V.SetNValue(n);
			ApiIncrTop();
		}

		string ILuaAPI.PushString(string s)
		{
			if (s == null)
			{
				API.PushNil();
				return null;
			}
			Top.V.SetSValue(s);
			ApiIncrTop();
			return s;
		}

		void ILuaAPI.PushCSharpFunction(CSharpFunctionDelegate f)
		{
			API.PushCSharpClosure(f, 0);
		}

		void ILuaAPI.PushCSharpClosure(CSharpFunctionDelegate f, int n)
		{
			if (n == 0)
			{
				Top.V.SetClCsValue(new LuaCsClosureValue(f));
			}
			else
			{
				Utl.ApiCheckNumElems(this, n);
				Utl.ApiCheck(n <= 255, "upvalue index too large");
				LuaCsClosureValue luaCsClosureValue = new LuaCsClosureValue(f, n);
				int num = Top.Index - n;
				Top = Stack[num];
				for (int i = 0; i < n; i++)
				{
					luaCsClosureValue.Upvals[i].V.SetObj(ref Stack[num + i].V);
				}
				Top.V.SetClCsValue(luaCsClosureValue);
			}
			ApiIncrTop();
		}

		void ILuaAPI.PushValue(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			Top.V.SetObj(ref addr.V);
			ApiIncrTop();
		}

		void ILuaAPI.PushGlobalTable()
		{
			API.RawGetI(-1001000, 2);
		}

		void ILuaAPI.PushLightUserData(object o)
		{
			Top.V.SetPValue(o);
			ApiIncrTop();
		}

		void ILuaAPI.PushUInt64(ulong o)
		{
			Top.V.SetUInt64Value(o);
			ApiIncrTop();
		}

		bool ILuaAPI.PushThread()
		{
			Top.V.SetThValue(this);
			ApiIncrTop();
			return G.MainThread == this;
		}

		void ILuaAPI.Pop(int n)
		{
			API.SetTop(-n - 1);
		}

		bool ILuaAPI.GetMetaTable(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			LuaTable luaTable;
			switch (addr.V.Tt)
			{
			case 5:
			{
				LuaTable luaTable2 = addr.V.HValue();
				luaTable = luaTable2.MetaTable;
				break;
			}
			case 7:
			{
				LuaUserDataValue luaUserDataValue = addr.V.RawUValue();
				luaTable = luaUserDataValue.MetaTable;
				break;
			}
			default:
				luaTable = G.MetaTables[addr.V.Tt];
				break;
			}
			if (luaTable == null)
			{
				return false;
			}
			Top.V.SetHValue(luaTable);
			ApiIncrTop();
			return true;
		}

		bool ILuaAPI.SetMetaTable(int index)
		{
			Utl.ApiCheckNumElems(this, 1);
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				Utl.InvalidIndex();
			}
			StkId stkId = Stack[Top.Index - 1];
			LuaTable luaTable;
			if (stkId.V.TtIsNil())
			{
				luaTable = null;
			}
			else
			{
				Utl.ApiCheck(stkId.V.TtIsTable(), "table expected");
				luaTable = stkId.V.HValue();
			}
			switch (addr.V.Tt)
			{
			case 5:
			{
				LuaTable luaTable2 = addr.V.HValue();
				luaTable2.MetaTable = luaTable;
				break;
			}
			case 7:
			{
				LuaUserDataValue luaUserDataValue = addr.V.RawUValue();
				luaUserDataValue.MetaTable = luaTable;
				break;
			}
			default:
				G.MetaTables[addr.V.Tt] = luaTable;
				break;
			}
			Top = Stack[Top.Index - 1];
			return true;
		}

		void ILuaAPI.GetGlobal(string name)
		{
			StkId t = G.Registry.V.HValue().GetInt(2);
			StkId.inc(ref Top).V.SetSValue(name);
			V_GetTable(t, Stack[Top.Index - 1], Stack[Top.Index - 1]);
		}

		void ILuaAPI.SetGlobal(string name)
		{
			StkId t = G.Registry.V.HValue().GetInt(2);
			StkId.inc(ref Top).V.SetSValue(name);
			V_SetTable(t, Stack[Top.Index - 1], Stack[Top.Index - 2]);
			Top = Stack[Top.Index - 2];
		}

		string ILuaAPI.ToString(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				return null;
			}
			if (addr.V.TtIsString())
			{
				return addr.V.OValue as string;
			}
			if (!V_ToString(ref addr.V))
			{
				return null;
			}
			if (!Index2Addr(index, out addr))
			{
				return null;
			}
			Utl.Assert(addr.V.TtIsString());
			return addr.V.OValue as string;
		}

		double ILuaAPI.ToNumberX(int index, out bool isnum)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				isnum = false;
				return 0.0;
			}
			if (addr.V.TtIsNumber())
			{
				isnum = true;
				return addr.V.NValue;
			}
			if (addr.V.TtIsString())
			{
				TValue n = default(TValue);
				if (V_ToNumber(addr, ref n))
				{
					isnum = true;
					return n.NValue;
				}
			}
			isnum = false;
			return 0.0;
		}

		double ILuaAPI.ToNumber(int index)
		{
			bool isnum;
			return API.ToNumberX(index, out isnum);
		}

		int ILuaAPI.ToIntegerX(int index, out bool isnum)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				isnum = false;
				return 0;
			}
			if (addr.V.TtIsNumber())
			{
				isnum = true;
				return (int)addr.V.NValue;
			}
			if (addr.V.TtIsString())
			{
				TValue n = default(TValue);
				if (V_ToNumber(addr, ref n))
				{
					isnum = true;
					return (int)n.NValue;
				}
			}
			isnum = false;
			return 0;
		}

		int ILuaAPI.ToInteger(int index)
		{
			bool isnum;
			return API.ToIntegerX(index, out isnum);
		}

		uint ILuaAPI.ToUnsignedX(int index, out bool isnum)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				isnum = false;
				return 0u;
			}
			if (addr.V.TtIsNumber())
			{
				isnum = true;
				return (uint)addr.V.NValue;
			}
			if (addr.V.TtIsString())
			{
				TValue n = default(TValue);
				if (V_ToNumber(addr, ref n))
				{
					isnum = true;
					return (uint)n.NValue;
				}
			}
			isnum = false;
			return 0u;
		}

		uint ILuaAPI.ToUnsigned(int index)
		{
			bool isnum;
			return API.ToUnsignedX(index, out isnum);
		}

		bool ILuaAPI.ToBoolean(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				return false;
			}
			return !IsFalse(ref addr.V);
		}

		ulong ILuaAPI.ToUInt64X(int index, out bool isnum)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				isnum = false;
				return 0uL;
			}
			if (!addr.V.TtIsUInt64())
			{
				isnum = false;
				return 0uL;
			}
			isnum = true;
			return addr.V.UInt64Value;
		}

		ulong ILuaAPI.ToUInt64(int index)
		{
			bool isnum;
			return API.ToUInt64X(index, out isnum);
		}

		object ILuaAPI.ToObject(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				return null;
			}
			return addr.V.OValue;
		}

		object ILuaAPI.ToUserData(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				return null;
			}
			switch (addr.V.Tt)
			{
			case 7:
				throw new NotImplementedException();
			case 2:
				return addr.V.OValue;
			case 9:
				return addr.V.UInt64Value;
			default:
				return null;
			}
		}

		ILuaState ILuaAPI.ToThread(int index)
		{
			StkId addr;
			if (!Index2Addr(index, out addr))
			{
				return null;
			}
			return (!addr.V.TtIsThread()) ? null : (addr.V.OValue as ILuaState);
		}

		private bool Index2Addr(int index, out StkId addr)
		{
			CallInfo cI = CI;
			if (index > 0)
			{
				int num = cI.FuncIndex + index;
				Utl.ApiCheck(index <= cI.TopIndex - (cI.FuncIndex + 1), "unacceptable index");
				if (num >= Top.Index)
				{
					addr = null;
					return false;
				}
				addr = Stack[num];
				return true;
			}
			if (index > -1001000)
			{
				Utl.ApiCheck(index != 0 && -index <= Top.Index - (cI.FuncIndex + 1), "invalid index");
				addr = Stack[Top.Index + index];
				return true;
			}
			if (index == -1001000)
			{
				addr = G.Registry;
				return true;
			}
			index = -1001000 - index;
			Utl.ApiCheck(index <= 256, "upvalue index too large");
			StkId stkId = Stack[cI.FuncIndex];
			Utl.Assert(stkId.V.TtIsFunction());
			if (stkId.V.ClIsLcsClosure())
			{
				addr = null;
				return false;
			}
			Utl.Assert(stkId.V.ClIsCsClosure());
			LuaCsClosureValue luaCsClosureValue = stkId.V.ClCsValue();
			if (index > luaCsClosureValue.Upvals.Length)
			{
				addr = null;
				return false;
			}
			addr = luaCsClosureValue.Upvals[index - 1];
			return true;
		}

		public void L_Where(int level)
		{
			LuaDebug luaDebug = new LuaDebug();
			if (API.GetStack(level, luaDebug))
			{
				GetInfo("Sl", luaDebug);
				if (luaDebug.CurrentLine > 0)
				{
					API.PushString(string.Format("{0}:{1}: ", luaDebug.ShortSrc, luaDebug.CurrentLine));
					return;
				}
			}
			API.PushString(string.Empty);
		}

		public int L_Error(string fmt, params object[] args)
		{
			L_Where(1);
			API.PushString(string.Format(fmt, args));
			API.Concat(2);
			return API.Error();
		}

		public void L_CheckStack(int size, string msg)
		{
			if (!API.CheckStack(size + 20))
			{
				if (msg != null)
				{
					L_Error(string.Format("stack overflow ({0})", msg));
				}
				else
				{
					L_Error("stack overflow");
				}
			}
		}

		public void L_CheckAny(int narg)
		{
			if (API.Type(narg) == LuaType.LUA_TNONE)
			{
				L_ArgError(narg, "value expected");
			}
		}

		public double L_CheckNumber(int narg)
		{
			bool isnum;
			double result = API.ToNumberX(narg, out isnum);
			if (!isnum)
			{
				TagError(narg, LuaType.LUA_TNUMBER);
			}
			return result;
		}

		public ulong L_CheckUInt64(int narg)
		{
			bool isnum;
			ulong result = API.ToUInt64X(narg, out isnum);
			if (!isnum)
			{
				TagError(narg, LuaType.LUA_TUINT64);
			}
			return result;
		}

		public int L_CheckInteger(int narg)
		{
			bool isnum;
			int result = API.ToIntegerX(narg, out isnum);
			if (!isnum)
			{
				TagError(narg, LuaType.LUA_TNUMBER);
			}
			return result;
		}

		public string L_CheckString(int narg)
		{
			string text = API.ToString(narg);
			if (text == null)
			{
				TagError(narg, LuaType.LUA_TSTRING);
			}
			return text;
		}

		public uint L_CheckUnsigned(int narg)
		{
			bool isnum;
			uint result = API.ToUnsignedX(narg, out isnum);
			if (!isnum)
			{
				TagError(narg, LuaType.LUA_TNUMBER);
			}
			return result;
		}

		public T L_Opt<T>(Func<int, T> f, int n, T def)
		{
			LuaType luaType = API.Type(n);
			if (luaType == LuaType.LUA_TNONE || luaType == LuaType.LUA_TNIL)
			{
				return def;
			}
			return f(n);
		}

		public int L_OptInt(int narg, int def)
		{
			LuaType luaType = API.Type(narg);
			if (luaType == LuaType.LUA_TNONE || luaType == LuaType.LUA_TNIL)
			{
				return def;
			}
			return L_CheckInteger(narg);
		}

		public string L_OptString(int narg, string def)
		{
			LuaType luaType = API.Type(narg);
			if (luaType == LuaType.LUA_TNONE || luaType == LuaType.LUA_TNIL)
			{
				return def;
			}
			return L_CheckString(narg);
		}

		private int TypeError(int index, string typeName)
		{
			string text = string.Format("{0} expected, got {1}", typeName, L_TypeName(index));
			API.PushString(text);
			return L_ArgError(index, text);
		}

		private void TagError(int index, LuaType t)
		{
			TypeError(index, API.TypeName(t));
		}

		public void L_CheckType(int index, LuaType t)
		{
			if (API.Type(index) != t)
			{
				TagError(index, t);
			}
		}

		public void L_ArgCheck(bool cond, int narg, string extraMsg)
		{
			if (!cond)
			{
				L_ArgError(narg, extraMsg);
			}
		}

		public int L_ArgError(int narg, string extraMsg)
		{
			LuaDebug luaDebug = new LuaDebug();
			if (!API.GetStack(0, luaDebug))
			{
				return L_Error("bad argument {0} ({1})", narg, extraMsg);
			}
			GetInfo("n", luaDebug);
			if (luaDebug.NameWhat == "method")
			{
				narg--;
				if (narg == 0)
				{
					return L_Error("calling '{0}' on bad self", luaDebug.Name);
				}
			}
			if (luaDebug.Name == null)
			{
				luaDebug.Name = ((!PushGlobalFuncName(luaDebug)) ? "?" : API.ToString(-1));
			}
			return L_Error("bad argument {0} to '{1}' ({2})", narg, luaDebug.Name, extraMsg);
		}

		public string L_TypeName(int index)
		{
			return API.TypeName(API.Type(index));
		}

		public bool L_GetMetaField(int obj, string name)
		{
			if (!API.GetMetaTable(obj))
			{
				return false;
			}
			API.PushString(name);
			API.RawGet(-2);
			if (API.IsNil(-1))
			{
				API.Pop(2);
				return false;
			}
			API.Remove(-2);
			return true;
		}

		public bool L_CallMeta(int obj, string name)
		{
			obj = API.AbsIndex(obj);
			if (!L_GetMetaField(obj, name))
			{
				return false;
			}
			API.PushValue(obj);
			API.Call(1, 1);
			return true;
		}

		private void PushFuncName(LuaDebug ar)
		{
			if (ar.NameWhat.Length > 0 && ar.NameWhat[0] != 0)
			{
				API.PushString(string.Format("function '{0}'", ar.Name));
			}
			else if (ar.What.Length > 0 && ar.What[0] == 'm')
			{
				API.PushString("main chunk");
			}
			else if (ar.What.Length > 0 && ar.What[0] == 'C')
			{
				if (PushGlobalFuncName(ar))
				{
					API.PushString(string.Format("function '{0}'", API.ToString(-1)));
					API.Remove(-2);
				}
				else
				{
					API.PushString("?");
				}
			}
			else
			{
				API.PushString(string.Format("function <{0}:{1}>", ar.ShortSrc, ar.LineDefined));
			}
		}

		private int CountLevels()
		{
			LuaDebug ar = new LuaDebug();
			int num = 1;
			int num2 = 1;
			while (API.GetStack(num2, ar))
			{
				num = num2;
				num2 *= 2;
			}
			while (num < num2)
			{
				int num3 = (num + num2) / 2;
				if (API.GetStack(num3, ar))
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
			}
			return num2 - 1;
		}

		public void L_Traceback(ILuaState otherLua, string msg, int level)
		{
			LuaState luaState = otherLua as LuaState;
			LuaDebug luaDebug = new LuaDebug();
			int top = API.GetTop();
			int num = luaState.CountLevels();
			int num2 = ((num > 22) ? 12 : 0);
			if (msg != null)
			{
				API.PushString(string.Format("{0}\n", msg));
			}
			API.PushString("stack traceback:");
			while (otherLua.GetStack(level++, luaDebug))
			{
				if (level == num2)
				{
					API.PushString("\n\t...");
					level = num - 10;
					continue;
				}
				luaState.GetInfo("Slnt", luaDebug);
				API.PushString(string.Format("\n\t{0}:", luaDebug.ShortSrc));
				if (luaDebug.CurrentLine > 0)
				{
					API.PushString(string.Format("{0}:", luaDebug.CurrentLine));
				}
				API.PushString(" in ");
				PushFuncName(luaDebug);
				if (luaDebug.IsTailCall)
				{
					API.PushString("\n\t(...tail calls...)");
				}
				API.Concat(API.GetTop() - top);
			}
			API.Concat(API.GetTop() - top);
		}

		public int L_Len(int index)
		{
			API.Len(index);
			bool isnum;
			int result = API.ToIntegerX(-1, out isnum);
			if (!isnum)
			{
				L_Error("object length is not a number");
			}
			API.Pop(1);
			return result;
		}

		public ThreadStatus L_LoadBuffer(string s, string name)
		{
			return L_LoadBufferX(s, name, null);
		}

		public ThreadStatus L_LoadBufferX(string s, string name, string mode)
		{
			StringLoadInfo loadinfo = new StringLoadInfo(s);
			return API.Load(loadinfo, name, mode);
		}

		public ThreadStatus L_LoadBytes(byte[] bytes, string name)
		{
			BytesLoadInfo loadinfo = new BytesLoadInfo(bytes);
			return API.Load(loadinfo, name, null);
		}

		private ThreadStatus ErrFile(string what, int fnameindex)
		{
			return ThreadStatus.LUA_ERRFILE;
		}

		public ThreadStatus L_LoadFile(string filename)
		{
			return L_LoadFileX(filename, null);
		}

		public ThreadStatus L_LoadFileX(string filename, string mode)
		{
			ThreadStatus result = ThreadStatus.LUA_OK;
			if (filename == null)
			{
				throw new NotImplementedException();
			}
			int index = API.GetTop() + 1;
			API.PushString("@" + filename);
			try
			{
				using (FileLoadInfo fileLoadInfo = LuaFile.OpenFile(filename))
				{
					fileLoadInfo.SkipComment();
					result = API.Load(fileLoadInfo, API.ToString(-1), mode);
				}
			}
			catch (LuaRuntimeException ex)
			{
				API.PushString(string.Format("cannot open {0}: {1}", filename, ex.Message));
				return ThreadStatus.LUA_ERRFILE;
			}
			API.Remove(index);
			return result;
		}

		public ThreadStatus L_LoadString(string s)
		{
			return L_LoadBuffer(s, s);
		}

		public ThreadStatus L_DoString(string s)
		{
			ThreadStatus threadStatus = L_LoadString(s);
			if (threadStatus != ThreadStatus.LUA_OK)
			{
				return threadStatus;
			}
			return API.PCall(0, -1, 0);
		}

		public ThreadStatus L_DoFile(string filename)
		{
			ThreadStatus threadStatus = L_LoadFile(filename);
			if (threadStatus != ThreadStatus.LUA_OK)
			{
				return threadStatus;
			}
			return API.PCall(0, -1, 0);
		}

		public string L_Gsub(string src, string pattern, string rep)
		{
			string text = src.Replace(pattern, rep);
			API.PushString(text);
			return text;
		}

		public string L_ToString(int index)
		{
			if (!L_CallMeta(index, "__tostring"))
			{
				switch (API.Type(index))
				{
				case LuaType.LUA_TNUMBER:
				case LuaType.LUA_TSTRING:
					API.PushValue(index);
					break;
				case LuaType.LUA_TBOOLEAN:
					API.PushString((!API.ToBoolean(index)) ? "false" : "true");
					break;
				case LuaType.LUA_TNIL:
					API.PushString("nil");
					break;
				default:
					API.PushString(string.Format("{0}: {1:X}", L_TypeName(index), API.ToObject(index).GetHashCode()));
					break;
				}
			}
			return API.ToString(-1);
		}

		public void L_OpenLibs()
		{
			NameFuncPair[] array = new NameFuncPair[12]
			{
				new NameFuncPair("_G", LuaBaseLib.OpenLib),
				new NameFuncPair("package", LuaPkgLib.OpenLib),
				new NameFuncPair("coroutine", LuaCoroLib.OpenLib),
				new NameFuncPair("table", LuaTableLib.OpenLib),
				new NameFuncPair("io", LuaIOLib.OpenLib),
				new NameFuncPair("os", LuaOSLib.OpenLib),
				new NameFuncPair("string", LuaStrLib.OpenLib),
				new NameFuncPair("bit32", LuaBitLib.OpenLib),
				new NameFuncPair("math", LuaMathLib.OpenLib),
				new NameFuncPair("debug", LuaDebugLib.OpenLib),
				new NameFuncPair("ffi.cs", LuaFFILib.OpenLib),
				new NameFuncPair("enc", LuaEncLib.OpenLib)
			};
			for (int i = 0; i < array.Length; i++)
			{
				L_RequireF(array[i].Name, array[i].Func, true);
				API.Pop(1);
			}
		}

		public void L_RequireF(string moduleName, CSharpFunctionDelegate openFunc, bool global)
		{
			API.PushCSharpFunction(openFunc);
			API.PushString(moduleName);
			API.Call(1, 1);
			L_GetSubTable(-1001000, "_LOADED");
			API.PushValue(-2);
			API.SetField(-2, moduleName);
			API.Pop(1);
			if (global)
			{
				API.PushValue(-1);
				API.SetGlobal(moduleName);
			}
		}

		public int L_GetSubTable(int index, string fname)
		{
			API.GetField(index, fname);
			if (API.IsTable(-1))
			{
				return 1;
			}
			API.Pop(1);
			index = API.AbsIndex(index);
			API.NewTable();
			API.PushValue(-1);
			API.SetField(index, fname);
			return 0;
		}

		public void L_NewLibTable(NameFuncPair[] define)
		{
			API.CreateTable(0, define.Length);
		}

		public void L_NewLib(NameFuncPair[] define)
		{
			L_NewLibTable(define);
			L_SetFuncs(define, 0);
		}

		public void L_SetFuncs(NameFuncPair[] define, int nup)
		{
			L_CheckStack(nup, "too many upvalues");
			for (int i = 0; i < define.Length; i++)
			{
				for (int j = 0; j < nup; j++)
				{
					API.PushValue(-nup);
				}
				API.PushCSharpClosure(define[i].Func, nup);
				API.SetField(-(nup + 2), define[i].Name);
			}
			API.Pop(nup);
		}

		private bool FindField(int objIndex, int level)
		{
			if (level == 0 || !API.IsTable(-1))
			{
				return false;
			}
			API.PushNil();
			while (API.Next(-2))
			{
				if (API.Type(-2) == LuaType.LUA_TSTRING)
				{
					if (API.RawEqual(objIndex, -1))
					{
						API.Pop(1);
						return true;
					}
					if (FindField(objIndex, level - 1))
					{
						API.Remove(-2);
						API.PushString(".");
						API.Insert(-2);
						API.Concat(3);
						return true;
					}
				}
				API.Pop(1);
			}
			return false;
		}

		private bool PushGlobalFuncName(LuaDebug ar)
		{
			int top = API.GetTop();
			GetInfo("f", ar);
			API.PushGlobalTable();
			if (FindField(top + 1, 2))
			{
				API.Copy(-1, top + 1);
				API.Pop(2);
				return true;
			}
			API.SetTop(top);
			return false;
		}

		public int L_Ref(int t)
		{
			if (API.IsNil(-1))
			{
				API.Pop(1);
				return -1;
			}
			t = API.AbsIndex(t);
			API.RawGetI(t, 0);
			int num = API.ToInteger(-1);
			API.Pop(1);
			if (num != 0)
			{
				API.RawGetI(t, num);
				API.RawSetI(t, 0);
			}
			else
			{
				num = API.RawLen(t) + 1;
			}
			API.RawSetI(t, num);
			return num;
		}

		public void L_Unref(int t, int reference)
		{
			if (reference >= 0)
			{
				t = API.AbsIndex(t);
				API.RawGetI(t, 0);
				API.RawSetI(t, reference);
				API.PushInteger(reference);
				API.RawSetI(t, 0);
			}
		}

		bool ILuaAPI.GetStack(int level, LuaDebug ar)
		{
			if (level < 0)
			{
				return false;
			}
			int num = CI.Index;
			while (level > 0 && num > 0)
			{
				level--;
				num--;
			}
			bool result = false;
			if (level == 0 && num > 0)
			{
				result = true;
				ar.ActiveCIIndex = num;
			}
			return result;
		}

		public int GetInfo(string what, LuaDebug ar)
		{
			int num = 0;
			CallInfo callInfo;
			StkId stkId;
			if (what[num] == '>')
			{
				callInfo = null;
				stkId = Stack[Top.Index - 1];
				Utl.ApiCheck(stkId.V.TtIsFunction(), "function expected");
				num++;
				Top = Stack[Top.Index - 1];
			}
			else
			{
				callInfo = BaseCI[ar.ActiveCIIndex];
				stkId = Stack[callInfo.FuncIndex];
				Utl.Assert(Stack[callInfo.FuncIndex].V.TtIsFunction());
			}
			int result = AuxGetInfo(what, ar, stkId, callInfo);
			if (what.Contains("f"))
			{
				Top.V.SetObj(ref stkId.V);
				IncrTop();
			}
			if (what.Contains("L"))
			{
				CollectValidLines(stkId);
			}
			return result;
		}

		private int AuxGetInfo(string what, LuaDebug ar, StkId func, CallInfo ci)
		{
			int result = 1;
			for (int i = 0; i < what.Length; i++)
			{
				switch (what[i])
				{
				case 'S':
					FuncInfo(ar, func);
					break;
				case 'l':
					ar.CurrentLine = ((ci == null || !ci.IsLua) ? (-1) : GetCurrentLine(ci));
					break;
				case 'u':
					Utl.Assert(func.V.TtIsFunction());
					if (func.V.ClIsLuaClosure())
					{
						LuaLClosureValue luaLClosureValue = func.V.ClLValue();
						ar.NumUps = luaLClosureValue.Upvals.Length;
						ar.IsVarArg = luaLClosureValue.Proto.IsVarArg;
						ar.NumParams = luaLClosureValue.Proto.NumParams;
						break;
					}
					if (func.V.ClIsCsClosure())
					{
						LuaCsClosureValue luaCsClosureValue = func.V.ClCsValue();
						ar.NumUps = luaCsClosureValue.Upvals.Length;
						ar.IsVarArg = true;
						ar.NumParams = 0;
						break;
					}
					throw new NotImplementedException();
				case 't':
					ar.IsTailCall = ci != null && (ci.CallStatus & CallStatus.CIST_TAIL) != 0;
					break;
				case 'n':
				{
					CallInfo callInfo = BaseCI[ci.Index - 1];
					if (ci != null && (ci.CallStatus & CallStatus.CIST_TAIL) == 0 && callInfo.IsLua)
					{
						ar.NameWhat = GetFuncName(callInfo, out ar.Name);
					}
					else
					{
						ar.NameWhat = null;
					}
					if (ar.NameWhat == null)
					{
						ar.NameWhat = string.Empty;
						ar.Name = null;
					}
					break;
				}
				default:
					result = 0;
					break;
				case 'L':
				case 'f':
					break;
				}
			}
			return result;
		}

		private void CollectValidLines(StkId func)
		{
			Utl.Assert(func.V.TtIsFunction());
			if (func.V.ClIsLuaClosure())
			{
				LuaLClosureValue luaLClosureValue = func.V.ClLValue();
				LuaProto proto = luaLClosureValue.Proto;
				List<int> lineInfo = proto.LineInfo;
				LuaTable luaTable = new LuaTable(this);
				Top.V.SetHValue(luaTable);
				IncrTop();
				TValue val = default(TValue);
				val.SetBValue(true);
				for (int i = 0; i < lineInfo.Count; i++)
				{
					luaTable.SetInt(lineInfo[i], ref val);
				}
			}
			else
			{
				if (!func.V.ClIsCsClosure())
				{
					throw new NotImplementedException();
				}
				Top.V.SetNilValue();
				IncrTop();
			}
		}

		private string GetFuncName(CallInfo ci, out string name)
		{
			LuaProto proto = GetCurrentLuaFunc(ci).Proto;
			int currentPc = ci.CurrentPc;
			Instruction instruction = proto.Code[currentPc];
			TMS tm;
			switch (instruction.GET_OPCODE())
			{
			case OpCode.OP_CALL:
			case OpCode.OP_TAILCALL:
				return GetObjName(proto, currentPc, instruction.GETARG_A(), out name);
			case OpCode.OP_TFORCALL:
				name = "for iterator";
				return "for iterator";
			case OpCode.OP_GETTABUP:
			case OpCode.OP_GETTABLE:
			case OpCode.OP_SELF:
				tm = TMS.TM_INDEX;
				break;
			case OpCode.OP_SETTABUP:
			case OpCode.OP_SETTABLE:
				tm = TMS.TM_NEWINDEX;
				break;
			case OpCode.OP_EQ:
				tm = TMS.TM_EQ;
				break;
			case OpCode.OP_ADD:
				tm = TMS.TM_ADD;
				break;
			case OpCode.OP_SUB:
				tm = TMS.TM_SUB;
				break;
			case OpCode.OP_MUL:
				tm = TMS.TM_MUL;
				break;
			case OpCode.OP_DIV:
				tm = TMS.TM_DIV;
				break;
			case OpCode.OP_MOD:
				tm = TMS.TM_MOD;
				break;
			case OpCode.OP_POW:
				tm = TMS.TM_POW;
				break;
			case OpCode.OP_UNM:
				tm = TMS.TM_UNM;
				break;
			case OpCode.OP_LEN:
				tm = TMS.TM_LEN;
				break;
			case OpCode.OP_LT:
				tm = TMS.TM_LT;
				break;
			case OpCode.OP_LE:
				tm = TMS.TM_LE;
				break;
			case OpCode.OP_CONCAT:
				tm = TMS.TM_CONCAT;
				break;
			default:
				name = null;
				return null;
			}
			name = GetTagMethodName(tm);
			return "metamethod";
		}

		private void FuncInfo(LuaDebug ar, StkId func)
		{
			Utl.Assert(func.V.TtIsFunction());
			if (func.V.ClIsLuaClosure())
			{
				LuaLClosureValue luaLClosureValue = func.V.ClLValue();
				LuaProto proto = luaLClosureValue.Proto;
				ar.Source = ((!string.IsNullOrEmpty(proto.Source)) ? proto.Source : "=?");
				ar.LineDefined = proto.LineDefined;
				ar.LastLineDefined = proto.LastLineDefined;
				ar.What = ((ar.LineDefined != 0) ? "Lua" : "main");
			}
			else
			{
				if (!func.V.ClIsCsClosure())
				{
					throw new NotImplementedException();
				}
				ar.Source = "=[C#]";
				ar.LineDefined = -1;
				ar.LastLineDefined = -1;
				ar.What = "C#";
			}
			if (ar.Source.Length > 60)
			{
				ar.ShortSrc = ar.Source.Substring(0, 60);
			}
			else
			{
				ar.ShortSrc = ar.Source;
			}
		}

		private void AddInfo(string msg)
		{
			if (CI.IsLua)
			{
				int currentLine = GetCurrentLine(CI);
				string text = GetCurrentLuaFunc(CI).Proto.Source;
				if (text == null)
				{
					text = "?";
				}
				O_PushString(string.Format("{0}:{1}: {2}", text, currentLine, msg));
			}
		}

		internal void G_RunError(string fmt, params object[] args)
		{
			AddInfo(string.Format(fmt, args));
			G_ErrorMsg();
		}

		private void G_ErrorMsg()
		{
			if (ErrFunc != 0)
			{
				StkId stkId = RestoreStack(ErrFunc);
				if (!stkId.V.TtIsFunction())
				{
					D_Throw(ThreadStatus.LUA_ERRERR);
				}
				StkId stkId2 = Stack[Top.Index - 1];
				Top.V.SetObj(ref stkId2.V);
				stkId2.V.SetObj(ref stkId.V);
				IncrTop();
				D_Call(stkId2, 1, false);
			}
			D_Throw(ThreadStatus.LUA_ERRRUN);
		}

		private string UpvalName(LuaProto p, int uv)
		{
			return "(UpvalName:NotImplemented)";
		}

		private string GetUpvalueName(CallInfo ci, StkId o, out string name)
		{
			StkId stkId = Stack[ci.FuncIndex];
			Utl.Assert(stkId.V.TtIsFunction() && stkId.V.ClIsLuaClosure());
			LuaLClosureValue luaLClosureValue = stkId.V.ClLValue();
			for (int i = 0; i < luaLClosureValue.Upvals.Length; i++)
			{
				if (luaLClosureValue.Upvals[i].V == o)
				{
					name = UpvalName(luaLClosureValue.Proto, i);
					return "upvalue";
				}
			}
			name = null;
			return null;
		}

		private void KName(LuaProto proto, int pc, int c, out string name)
		{
			if (Instruction.ISK(c))
			{
				StkId stkId = proto.K[Instruction.INDEXK(c)];
				if (stkId.V.TtIsString())
				{
					name = stkId.V.SValue();
					return;
				}
			}
			else
			{
				string objName = GetObjName(proto, pc, c, out name);
				if (objName == "constant")
				{
					return;
				}
			}
			name = "?";
		}

		private int FindSetReg(LuaProto proto, int lastpc, int reg)
		{
			int result = -1;
			for (int i = 0; i < lastpc; i++)
			{
				Instruction instruction = proto.Code[i];
				OpCode oPCODE = instruction.GET_OPCODE();
				int aRG_A = instruction.GETARG_A();
				switch (oPCODE)
				{
				case OpCode.OP_LOADNIL:
				{
					int aRG_B = instruction.GETARG_B();
					if (aRG_A <= reg && reg <= aRG_A + aRG_B)
					{
						result = i;
					}
					break;
				}
				case OpCode.OP_TFORCALL:
					if (reg >= aRG_A + 2)
					{
						result = i;
					}
					break;
				case OpCode.OP_CALL:
				case OpCode.OP_TAILCALL:
					if (reg >= aRG_A)
					{
						result = i;
					}
					break;
				case OpCode.OP_JMP:
				{
					int aRG_sBx = instruction.GETARG_sBx();
					int num = i + 1 + aRG_sBx;
					if (i < num && num <= lastpc)
					{
						i += aRG_sBx;
					}
					break;
				}
				case OpCode.OP_TEST:
					if (reg == aRG_A)
					{
						result = i;
					}
					break;
				default:
					if (Coder.TestAMode(oPCODE) && reg == aRG_A)
					{
						result = i;
					}
					break;
				}
			}
			return result;
		}

		private string GetObjName(LuaProto proto, int lastpc, int reg, out string name)
		{
			name = F_GetLocalName(proto, reg + 1, lastpc);
			if (name != null)
			{
				return "local";
			}
			int num = FindSetReg(proto, lastpc, reg);
			if (num != -1)
			{
				Instruction instruction = proto.Code[num];
				OpCode oPCODE = instruction.GET_OPCODE();
				int num2;
				int index;
				StkId stkId;
				switch (oPCODE)
				{
				case OpCode.OP_MOVE:
				{
					int aRG_B = instruction.GETARG_B();
					if (aRG_B < instruction.GETARG_A())
					{
						return GetObjName(proto, num, aRG_B, out name);
					}
					break;
				}
				case OpCode.OP_GETTABUP:
				case OpCode.OP_GETTABLE:
				{
					int aRG_C2 = instruction.GETARG_C();
					int aRG_B2 = instruction.GETARG_B();
					string text = ((oPCODE != OpCode.OP_GETTABLE) ? UpvalName(proto, aRG_B2) : F_GetLocalName(proto, aRG_B2 + 1, num));
					KName(proto, num, aRG_C2, out name);
					return (!(text == "_ENV")) ? "field" : "global";
				}
				case OpCode.OP_GETUPVAL:
					name = UpvalName(proto, instruction.GETARG_B());
					return "upvalue";
				case OpCode.OP_LOADK:
					num2 = instruction.GETARG_Bx();
					goto IL_014a;
				case OpCode.OP_LOADKX:
					num2 = proto.Code[num + 1].GETARG_Ax();
					goto IL_014a;
				case OpCode.OP_SELF:
					{
						int aRG_C = instruction.GETARG_C();
						KName(proto, num, aRG_C, out name);
						return "method";
					}
					IL_014a:
					index = num2;
					stkId = proto.K[index];
					if (stkId.V.TtIsString())
					{
						name = stkId.V.SValue();
						return "constant";
					}
					break;
				}
			}
			return null;
		}

		private bool IsInStack(CallInfo ci, StkId o)
		{
			return false;
		}

		private void G_SimpleTypeError(ref TValue o, string op)
		{
			string text = ObjTypeName(ref o);
			G_RunError("attempt to {0} a {1} value", op, text);
		}

		private void G_TypeError(StkId o, string op)
		{
			CallInfo cI = CI;
			string name = null;
			string text = null;
			string text2 = ObjTypeName(ref o.V);
			if (cI.IsLua)
			{
				text = GetUpvalueName(cI, o, out name);
				if (text != null && IsInStack(cI, o))
				{
					LuaLClosureValue luaLClosureValue = Stack[cI.FuncIndex].V.ClLValue();
					text = GetObjName(luaLClosureValue.Proto, cI.CurrentPc, o.Index - cI.BaseIndex, out name);
				}
			}
			if (text != null)
			{
				G_RunError("attempt to {0} {1} '{2}' (a {3} value)", op, text, name, text2);
			}
			else
			{
				G_RunError("attempt to {0} a {1} value", op, text2);
			}
		}

		private void G_ArithError(StkId p1, StkId p2)
		{
			TValue n = default(TValue);
			if (!V_ToNumber(p1, ref n))
			{
				p2 = p1;
			}
			G_TypeError(p2, "perform arithmetic on");
		}

		private void G_OrderError(StkId p1, StkId p2)
		{
			string text = ObjTypeName(ref p1.V);
			string text2 = ObjTypeName(ref p2.V);
			if (text == text2)
			{
				G_RunError("attempt to compare two {0} values", text);
			}
			else
			{
				G_RunError("attempt to compare {0} with {1}", text, text2);
			}
		}

		private void G_ConcatError(StkId p1, StkId p2)
		{
		}

		private LuaUpvalue F_FindUpval(StkId level)
		{
			LinkedListNode<LuaUpvalue> linkedListNode = OpenUpval.First;
			LinkedListNode<LuaUpvalue> linkedListNode2 = null;
			while (linkedListNode != null)
			{
				LuaUpvalue value = linkedListNode.Value;
				if (value.V.Index < level.Index)
				{
					break;
				}
				LinkedListNode<LuaUpvalue> next = linkedListNode.Next;
				if (value.V == level)
				{
					return value;
				}
				linkedListNode2 = linkedListNode;
				linkedListNode = next;
			}
			LuaUpvalue luaUpvalue = new LuaUpvalue();
			luaUpvalue.V = level;
			if (linkedListNode2 == null)
			{
				OpenUpval.AddFirst(luaUpvalue);
			}
			else
			{
				OpenUpval.AddAfter(linkedListNode2, luaUpvalue);
			}
			return luaUpvalue;
		}

		private void F_Close(StkId level)
		{
			LinkedListNode<LuaUpvalue> linkedListNode = OpenUpval.First;
			while (linkedListNode != null)
			{
				LuaUpvalue value = linkedListNode.Value;
				if (value.V.Index < level.Index)
				{
					break;
				}
				LinkedListNode<LuaUpvalue> next = linkedListNode.Next;
				OpenUpval.Remove(linkedListNode);
				linkedListNode = next;
				value.Value.V.SetObj(ref value.V.V);
				value.V = value.Value;
			}
		}

		private string F_GetLocalName(LuaProto proto, int localNumber, int pc)
		{
			for (int i = 0; i < proto.LocVars.Count && proto.LocVars[i].StartPc <= pc; i++)
			{
				if (pc < proto.LocVars[i].EndPc)
				{
					localNumber--;
					if (localNumber == 0)
					{
						return proto.LocVars[i].VarName;
					}
				}
			}
			return null;
		}

		public static bool O_Str2Decimal(string s, out double result)
		{
			result = 0.0;
			if (s.Contains("n") || s.Contains("N"))
			{
				return false;
			}
			int i = 0;
			if (s.Contains("x") || s.Contains("X"))
			{
				result = Utl.StrX2Number(s, ref i);
			}
			else
			{
				result = Utl.Str2Number(s, ref i);
			}
			if (i == 0)
			{
				return false;
			}
			for (; i < s.Length && char.IsWhiteSpace(s[i]); i++)
			{
			}
			return i == s.Length;
		}

		private static double O_Arith(LuaOp op, double v1, double v2)
		{
			switch (op)
			{
			case LuaOp.LUA_OPADD:
				return v1 + v2;
			case LuaOp.LUA_OPSUB:
				return v1 - v2;
			case LuaOp.LUA_OPMUL:
				return v1 * v2;
			case LuaOp.LUA_OPDIV:
				return v1 / v2;
			case LuaOp.LUA_OPMOD:
				return v1 % v2;
			case LuaOp.LUA_OPPOW:
				return Math.Pow(v1, v2);
			case LuaOp.LUA_OPUNM:
				return 0.0 - v1;
			default:
				throw new NotImplementedException();
			}
		}

		private bool IsFalse(ref TValue v)
		{
			if (v.TtIsNil())
			{
				return true;
			}
			if (v.TtIsBoolean() && !v.BValue())
			{
				return true;
			}
			return false;
		}

		private bool ToString(ref TValue o)
		{
			if (o.TtIsString())
			{
				return true;
			}
			return V_ToString(ref o);
		}

		internal LuaLClosureValue GetCurrentLuaFunc(CallInfo ci)
		{
			if (ci.IsLua)
			{
				return Stack[ci.FuncIndex].V.ClLValue();
			}
			return null;
		}

		internal int GetCurrentLine(CallInfo ci)
		{
			Utl.Assert(ci.IsLua);
			LuaLClosureValue luaLClosureValue = Stack[ci.FuncIndex].V.ClLValue();
			return luaLClosureValue.Proto.GetFuncLine(ci.CurrentPc);
		}

		private void IncrTop()
		{
			StkId.inc(ref Top);
			D_CheckStack(0);
		}

		private StkId RestoreStack(int index)
		{
			return Stack[index];
		}

		private void ApiIncrTop()
		{
			StkId.inc(ref Top);
			Utl.ApiCheck(Top.Index <= CI.TopIndex, "stack overflow");
		}

		private void InitStack()
		{
			Stack = new StkId[40];
			StackSize = 40;
			StackLast = 35;
			for (int i = 0; i < 40; i++)
			{
				StkId stkId = new StkId();
				Stack[i] = stkId;
				stkId.SetList(Stack);
				stkId.SetIndex(i);
				stkId.V.SetNilValue();
			}
			Top = Stack[0];
			BaseCI = new CallInfo[8];
			for (int j = 0; j < 8; j++)
			{
				CallInfo callInfo = new CallInfo();
				BaseCI[j] = callInfo;
				callInfo.List = BaseCI;
				callInfo.Index = j;
			}
			CI = BaseCI[0];
			CI.FuncIndex = Top.Index;
			StkId.inc(ref Top).V.SetNilValue();
			CI.TopIndex = Top.Index + 20;
		}

		private void InitRegistry()
		{
			TValue val = default(TValue);
			G.Registry.V.SetHValue(new LuaTable(this));
			val.SetThValue(this);
			G.Registry.V.HValue().SetInt(1, ref val);
			val.SetHValue(new LuaTable(this));
			G.Registry.V.HValue().SetInt(2, ref val);
		}

		private string DumpStackToString(int baseIndex, string tag = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format("===================================================================== DumpStack: {0}", tag)).Append("\n");
			stringBuilder.Append(string.Format("== BaseIndex: {0}", baseIndex)).Append("\n");
			stringBuilder.Append(string.Format("== Top.Index: {0}", Top.Index)).Append("\n");
			stringBuilder.Append(string.Format("== CI.Index: {0}", CI.Index)).Append("\n");
			stringBuilder.Append(string.Format("== CI.TopIndex: {0}", CI.TopIndex)).Append("\n");
			stringBuilder.Append(string.Format("== CI.Func.Index: {0}", CI.FuncIndex)).Append("\n");
			for (int i = 0; i < Stack.Length || i <= Top.Index; i++)
			{
				bool flag = Top.Index == i;
				bool flag2 = baseIndex == i;
				bool flag3 = i < Stack.Length;
				string text = ((!flag && !flag2) ? string.Empty : string.Format("<--------------------- {0}{1}", (!flag2) ? string.Empty : "[BASE]", (!flag) ? string.Empty : "[TOP]"));
				string value = string.Format("======== {0}/{1} > {2} {3}", i - baseIndex, i, (!flag3) ? string.Empty : Stack[i].ToString(), text);
				stringBuilder.Append(value).Append("\n");
			}
			return stringBuilder.ToString();
		}

		public void DumpStack(int baseIndex, string tag = "")
		{
		}

		private void ResetHookCount()
		{
			HookCount = BaseHookCount;
		}

		private string GetTagMethodName(TMS tm)
		{
			switch (tm)
			{
			case TMS.TM_INDEX:
				return "__index";
			case TMS.TM_NEWINDEX:
				return "__newindex";
			case TMS.TM_GC:
				return "__gc";
			case TMS.TM_MODE:
				return "__mode";
			case TMS.TM_LEN:
				return "__len";
			case TMS.TM_EQ:
				return "__eq";
			case TMS.TM_ADD:
				return "__add";
			case TMS.TM_SUB:
				return "__sub";
			case TMS.TM_MUL:
				return "__mul";
			case TMS.TM_DIV:
				return "__div";
			case TMS.TM_MOD:
				return "__mod";
			case TMS.TM_POW:
				return "__pow";
			case TMS.TM_UNM:
				return "__unm";
			case TMS.TM_LT:
				return "__lt";
			case TMS.TM_LE:
				return "__le";
			case TMS.TM_CONCAT:
				return "__concat";
			case TMS.TM_CALL:
				return "__call";
			default:
				throw new NotImplementedException();
			}
		}

		private StkId T_GetTM(LuaTable mt, TMS tm)
		{
			if (mt == null)
			{
				return null;
			}
			StkId str = mt.GetStr(GetTagMethodName(tm));
			if (str.V.TtIsNil())
			{
				mt.NoTagMethodFlags |= (uint)(1 << (int)tm);
				return null;
			}
			return str;
		}

		private StkId T_GetTMByObj(ref TValue o, TMS tm)
		{
			LuaTable luaTable = null;
			switch (o.Tt)
			{
			case 5:
			{
				LuaTable luaTable2 = o.HValue();
				luaTable = luaTable2.MetaTable;
				break;
			}
			case 7:
			{
				LuaUserDataValue luaUserDataValue = o.RawUValue();
				luaTable = luaUserDataValue.MetaTable;
				break;
			}
			default:
				luaTable = G.MetaTables[o.Tt];
				break;
			}
			return (luaTable == null) ? TheNilValue : luaTable.GetStr(GetTagMethodName(tm));
		}

		private void V_Execute()
		{
			CallInfo callInfo = CI;
			ExecuteEnvironment executeEnvironment = default(ExecuteEnvironment);
			while (true)
			{
				Utl.Assert(callInfo == CI);
				LuaLClosureValue luaLClosureValue = Stack[callInfo.FuncIndex].V.ClLValue();
				executeEnvironment.Stack = Stack;
				executeEnvironment.K = luaLClosureValue.Proto.K;
				executeEnvironment.Base = callInfo.BaseIndex;
				while (true)
				{
					Instruction i = (executeEnvironment.I = callInfo.SavedPc.ValueInc);
					StkId rA = executeEnvironment.RA;
					switch (i.GET_OPCODE())
					{
					case OpCode.OP_MOVE:
					{
						StkId rB2 = executeEnvironment.RB;
						rA.V.SetObj(ref rB2.V);
						continue;
					}
					case OpCode.OP_LOADK:
					{
						StkId stkId7 = executeEnvironment.K[i.GETARG_Bx()];
						rA.V.SetObj(ref stkId7.V);
						continue;
					}
					case OpCode.OP_LOADKX:
					{
						Utl.Assert(callInfo.SavedPc.Value.GET_OPCODE() == OpCode.OP_EXTRAARG);
						StkId stkId6 = executeEnvironment.K[callInfo.SavedPc.ValueInc.GETARG_Ax()];
						rA.V.SetObj(ref stkId6.V);
						continue;
					}
					case OpCode.OP_LOADBOOL:
						rA.V.SetBValue(i.GETARG_B() != 0);
						if (i.GETARG_C() != 0)
						{
							callInfo.SavedPc.Index++;
						}
						continue;
					case OpCode.OP_LOADNIL:
					{
						int aRG_B = i.GETARG_B();
						int index2 = rA.Index;
						do
						{
							Stack[index2++].V.SetNilValue();
						}
						while (aRG_B-- > 0);
						continue;
					}
					case OpCode.OP_GETUPVAL:
					{
						int aRG_B2 = i.GETARG_B();
						rA.V.SetObj(ref luaLClosureValue.Upvals[aRG_B2].V.V);
						continue;
					}
					case OpCode.OP_GETTABUP:
					{
						int aRG_B6 = i.GETARG_B();
						StkId rKC7 = executeEnvironment.RKC;
						V_GetTable(luaLClosureValue.Upvals[aRG_B6].V, rKC7, rA);
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_GETTABLE:
					{
						StkId rB7 = executeEnvironment.RB;
						StkId rKC5 = executeEnvironment.RKC;
						StkId val = rA;
						V_GetTable(rB7, rKC5, val);
						continue;
					}
					case OpCode.OP_SETTABUP:
					{
						int aRG_A = i.GETARG_A();
						StkId rKB9 = executeEnvironment.RKB;
						StkId rKC11 = executeEnvironment.RKC;
						V_SetTable(luaLClosureValue.Upvals[aRG_A].V, rKB9, rKC11);
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_SETUPVAL:
					{
						int aRG_B9 = i.GETARG_B();
						LuaUpvalue luaUpvalue = luaLClosureValue.Upvals[aRG_B9];
						luaUpvalue.V.V.SetObj(ref rA.V);
						continue;
					}
					case OpCode.OP_SETTABLE:
					{
						StkId rKB3 = executeEnvironment.RKB;
						StkId rKC3 = executeEnvironment.RKC;
						V_SetTable(rA, rKB3, rKC3);
						continue;
					}
					case OpCode.OP_NEWTABLE:
					{
						int aRG_B7 = i.GETARG_B();
						int aRG_C2 = i.GETARG_C();
						LuaTable luaTable2 = new LuaTable(this);
						rA.V.SetHValue(luaTable2);
						if (aRG_B7 > 0 || aRG_C2 > 0)
						{
							luaTable2.Resize(aRG_B7, aRG_C2);
						}
						continue;
					}
					case OpCode.OP_SELF:
					{
						StkId stkId = Stack[rA.Index + 1];
						StkId rB = executeEnvironment.RB;
						stkId.V.SetObj(ref rB.V);
						V_GetTable(rB, executeEnvironment.RKC, rA);
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_ADD:
					{
						StkId rKB6 = executeEnvironment.RKB;
						StkId rKC8 = executeEnvironment.RKC;
						if (rKB6.V.TtIsNumber() && rKC8.V.TtIsNumber())
						{
							rA.V.SetNValue(rKB6.V.NValue + rKC8.V.NValue);
						}
						else
						{
							V_Arith(rA, rKB6, rKC8, TMS.TM_ADD);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_SUB:
					{
						StkId rKB5 = executeEnvironment.RKB;
						StkId rKC6 = executeEnvironment.RKC;
						if (rKB5.V.TtIsNumber() && rKC6.V.TtIsNumber())
						{
							rA.V.SetNValue(rKB5.V.NValue - rKC6.V.NValue);
						}
						else
						{
							V_Arith(rA, rKB5, rKC6, TMS.TM_SUB);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_MUL:
					{
						StkId rKB2 = executeEnvironment.RKB;
						StkId rKC2 = executeEnvironment.RKC;
						if (rKB2.V.TtIsNumber() && rKC2.V.TtIsNumber())
						{
							rA.V.SetNValue(rKB2.V.NValue * rKC2.V.NValue);
						}
						else
						{
							V_Arith(rA, rKB2, rKC2, TMS.TM_MUL);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_DIV:
					{
						StkId rKB8 = executeEnvironment.RKB;
						StkId rKC10 = executeEnvironment.RKC;
						if (rKB8.V.TtIsNumber() && rKC10.V.TtIsNumber())
						{
							rA.V.SetNValue(rKB8.V.NValue / rKC10.V.NValue);
						}
						else
						{
							V_Arith(rA, rKB8, rKC10, TMS.TM_DIV);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_MOD:
					{
						StkId rKB7 = executeEnvironment.RKB;
						StkId rKC9 = executeEnvironment.RKC;
						if (rKB7.V.TtIsNumber() && rKC9.V.TtIsNumber())
						{
							rA.V.SetNValue(rKB7.V.NValue % rKC9.V.NValue);
						}
						else
						{
							V_Arith(rA, rKB7, rKC9, TMS.TM_MOD);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_POW:
					{
						StkId rKB4 = executeEnvironment.RKB;
						StkId rKC4 = executeEnvironment.RKC;
						if (rKB4.V.TtIsNumber() && rKC4.V.TtIsNumber())
						{
							rA.V.SetNValue(Math.Pow(rKB4.V.NValue, rKC4.V.NValue));
						}
						else
						{
							V_Arith(rA, rKB4, rKC4, TMS.TM_POW);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_UNM:
					{
						StkId rB5 = executeEnvironment.RB;
						if (rB5.V.TtIsNumber())
						{
							rA.V.SetNValue(0.0 - rB5.V.NValue);
							continue;
						}
						V_Arith(rA, rB5, rB5, TMS.TM_UNM);
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_NOT:
					{
						StkId rB6 = executeEnvironment.RB;
						rA.V.SetBValue(IsFalse(ref rB6.V));
						continue;
					}
					case OpCode.OP_LEN:
						V_ObjLen(rA, executeEnvironment.RB);
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					case OpCode.OP_CONCAT:
					{
						int aRG_B4 = i.GETARG_B();
						int aRG_C = i.GETARG_C();
						Top = Stack[executeEnvironment.Base + aRG_C + 1];
						V_Concat(aRG_C - aRG_B4 + 1);
						executeEnvironment.Base = callInfo.BaseIndex;
						rA = executeEnvironment.RA;
						StkId rB3 = executeEnvironment.RB;
						rA.V.SetObj(ref rB3.V);
						Top = Stack[callInfo.TopIndex];
						continue;
					}
					case OpCode.OP_JMP:
						V_DoJump(callInfo, i, 0);
						continue;
					case OpCode.OP_EQ:
					{
						StkId rKB = executeEnvironment.RKB;
						StkId rKC = executeEnvironment.RKC;
						bool flag = i.GETARG_A() != 0;
						if (rKB.V == rKC.V != flag)
						{
							callInfo.SavedPc.Index++;
						}
						else
						{
							V_DoNextJump(callInfo);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_LT:
					{
						bool flag3 = i.GETARG_A() != 0;
						if (V_LessThan(executeEnvironment.RKB, executeEnvironment.RKC) != flag3)
						{
							callInfo.SavedPc.Index++;
						}
						else
						{
							V_DoNextJump(callInfo);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_LE:
					{
						bool flag2 = i.GETARG_A() != 0;
						if (V_LessEqual(executeEnvironment.RKB, executeEnvironment.RKC) != flag2)
						{
							callInfo.SavedPc.Index++;
						}
						else
						{
							V_DoNextJump(callInfo);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_TEST:
						if ((i.GETARG_C() == 0) ? (!IsFalse(ref rA.V)) : IsFalse(ref rA.V))
						{
							callInfo.SavedPc.Index++;
						}
						else
						{
							V_DoNextJump(callInfo);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					case OpCode.OP_TESTSET:
					{
						StkId rB4 = executeEnvironment.RB;
						if ((i.GETARG_C() == 0) ? (!IsFalse(ref rB4.V)) : IsFalse(ref rB4.V))
						{
							callInfo.SavedPc.Index++;
						}
						else
						{
							rA.V.SetObj(ref rB4.V);
							V_DoNextJump(callInfo);
						}
						executeEnvironment.Base = callInfo.BaseIndex;
						continue;
					}
					case OpCode.OP_CALL:
					{
						int aRG_B3 = i.GETARG_B();
						int num7 = i.GETARG_C() - 1;
						if (aRG_B3 != 0)
						{
							Top = Stack[rA.Index + aRG_B3];
						}
						if (D_PreCall(rA, num7))
						{
							if (num7 >= 0)
							{
								Top = Stack[callInfo.TopIndex];
							}
							executeEnvironment.Base = callInfo.BaseIndex;
							continue;
						}
						callInfo = CI;
						callInfo.CallStatus |= CallStatus.CIST_REENTRY;
						break;
					}
					case OpCode.OP_TAILCALL:
					{
						int aRG_B8 = i.GETARG_B();
						if (aRG_B8 != 0)
						{
							Top = Stack[rA.Index + aRG_B8];
						}
						Utl.Assert(i.GETARG_C() - 1 == -1);
						if (D_PreCall(rA, -1))
						{
							executeEnvironment.Base = callInfo.BaseIndex;
							continue;
						}
						CallInfo cI = CI;
						CallInfo callInfo2 = BaseCI[CI.Index - 1];
						StkId stkId8 = Stack[cI.FuncIndex];
						StkId stkId9 = Stack[callInfo2.FuncIndex];
						LuaLClosureValue luaLClosureValue2 = stkId8.V.ClLValue();
						LuaLClosureValue luaLClosureValue3 = stkId9.V.ClLValue();
						int num10 = cI.BaseIndex + luaLClosureValue2.Proto.NumParams;
						if (luaLClosureValue.Proto.P.Count > 0)
						{
							F_Close(Stack[executeEnvironment.Base]);
						}
						int index5 = stkId8.Index;
						int index6 = stkId9.Index;
						while (index5 < num10)
						{
							Stack[index6++].V.SetObj(ref Stack[index5++].V);
						}
						callInfo2.BaseIndex = stkId9.Index + (cI.BaseIndex - stkId8.Index);
						callInfo2.TopIndex = stkId9.Index + (Top.Index - stkId8.Index);
						Top = Stack[callInfo2.TopIndex];
						callInfo2.SavedPc = cI.SavedPc;
						callInfo2.CallStatus |= CallStatus.CIST_TAIL;
						callInfo = (CI = callInfo2);
						luaLClosureValue3 = stkId9.V.ClLValue();
						Utl.Assert(Top.Index == callInfo2.BaseIndex + luaLClosureValue3.Proto.MaxStackSize);
						break;
					}
					case OpCode.OP_RETURN:
					{
						int aRG_B5 = i.GETARG_B();
						if (aRG_B5 != 0)
						{
							Top = Stack[rA.Index + aRG_B5 - 1];
						}
						if (luaLClosureValue.Proto.P.Count > 0)
						{
							F_Close(Stack[executeEnvironment.Base]);
						}
						aRG_B5 = D_PosCall(rA.Index);
						if ((callInfo.CallStatus & CallStatus.CIST_REENTRY) == 0)
						{
							return;
						}
						callInfo = CI;
						if (aRG_B5 != 0)
						{
							Top = Stack[callInfo.TopIndex];
						}
						break;
					}
					case OpCode.OP_FORLOOP:
					{
						StkId stkId3 = Stack[rA.Index + 1];
						StkId stkId4 = Stack[rA.Index + 2];
						StkId stkId5 = Stack[rA.Index + 3];
						double nValue = stkId4.V.NValue;
						double num9 = rA.V.NValue + nValue;
						double nValue2 = stkId3.V.NValue;
						if ((!(0.0 < nValue)) ? (nValue2 <= num9) : (num9 <= nValue2))
						{
							callInfo.SavedPc.Index += i.GETARG_sBx();
							rA.V.SetNValue(num9);
							stkId5.V.SetNValue(num9);
						}
						continue;
					}
					case OpCode.OP_FORPREP:
					{
						TValue n = default(TValue);
						TValue n2 = default(TValue);
						TValue n3 = default(TValue);
						StkId obj = Stack[rA.Index + 1];
						StkId obj2 = Stack[rA.Index + 2];
						if (!V_ToNumber(rA, ref n))
						{
							G_RunError("'for' initial value must be a number");
						}
						if (!V_ToNumber(obj, ref n2))
						{
							G_RunError("'for' limit must be a number");
						}
						if (!V_ToNumber(obj2, ref n3))
						{
							G_RunError("'for' step must be a number");
						}
						rA.V.SetNValue(n.NValue - n3.NValue);
						callInfo.SavedPc.Index += i.GETARG_sBx();
						continue;
					}
					case OpCode.OP_TFORCALL:
					{
						int index4 = rA.Index;
						int num8 = rA.Index + 3;
						Stack[num8 + 2].V.SetObj(ref Stack[index4 + 2].V);
						Stack[num8 + 1].V.SetObj(ref Stack[index4 + 1].V);
						Stack[num8].V.SetObj(ref Stack[index4].V);
						StkId func = Stack[num8];
						Top = Stack[num8 + 3];
						D_Call(func, i.GETARG_C(), true);
						executeEnvironment.Base = callInfo.BaseIndex;
						Top = Stack[callInfo.TopIndex];
						i = (executeEnvironment.I = callInfo.SavedPc.ValueInc);
						rA = executeEnvironment.RA;
						DumpStack(executeEnvironment.Base, string.Empty);
						Utl.Assert(i.GET_OPCODE() == OpCode.OP_TFORLOOP);
						goto case OpCode.OP_TFORLOOP;
					}
					case OpCode.OP_TFORLOOP:
					{
						StkId stkId2 = Stack[rA.Index + 1];
						if (!stkId2.V.TtIsNil())
						{
							rA.V.SetObj(ref stkId2.V);
							callInfo.SavedPc += i.GETARG_sBx();
						}
						continue;
					}
					case OpCode.OP_SETLIST:
					{
						int num4 = i.GETARG_B();
						int num5 = i.GETARG_C();
						if (num4 == 0)
						{
							num4 = Top.Index - rA.Index - 1;
						}
						if (num5 == 0)
						{
							Utl.Assert(callInfo.SavedPc.Value.GET_OPCODE() == OpCode.OP_EXTRAARG);
							num5 = callInfo.SavedPc.ValueInc.GETARG_Ax();
						}
						LuaTable luaTable = rA.V.HValue();
						Utl.Assert(luaTable != null);
						int num6 = (num5 - 1) * 50 + num4;
						int index3 = rA.Index;
						while (num4 > 0)
						{
							luaTable.SetInt(num6--, ref Stack[index3 + num4].V);
							num4--;
						}
						Top = Stack[callInfo.TopIndex];
						continue;
					}
					case OpCode.OP_CLOSURE:
					{
						LuaProto p = luaLClosureValue.Proto.P[i.GETARG_Bx()];
						V_PushClosure(p, luaLClosureValue.Upvals, executeEnvironment.Base, rA);
						continue;
					}
					case OpCode.OP_VARARG:
					{
						int num = i.GETARG_B() - 1;
						int num2 = executeEnvironment.Base - callInfo.FuncIndex - luaLClosureValue.Proto.NumParams - 1;
						if (num < 0)
						{
							num = num2;
							D_CheckStack(num2);
							rA = executeEnvironment.RA;
							Top = Stack[rA.Index + num2];
						}
						int index = rA.Index;
						int num3 = executeEnvironment.Base - num2;
						for (int j = 0; j < num; j++)
						{
							if (j < num2)
							{
								Stack[index++].V.SetObj(ref Stack[num3++].V);
							}
							else
							{
								Stack[index++].V.SetNilValue();
							}
						}
						continue;
					}
					case OpCode.OP_EXTRAARG:
						Utl.Assert(false);
						V_NotImplemented(i);
						continue;
					default:
						V_NotImplemented(i);
						continue;
					}
					break;
				}
			}
		}

		private void V_NotImplemented(Instruction i)
		{
			ULDebug.LogError("[VM] ==================================== Not Implemented Instruction: " + i);
		}

		private StkId FastTM(LuaTable et, TMS tm)
		{
			if (et == null)
			{
				return null;
			}
			if ((et.NoTagMethodFlags & (uint)(1 << (int)tm)) != 0)
			{
				return null;
			}
			return T_GetTM(et, tm);
		}

		private void V_GetTable(StkId t, StkId key, StkId val)
		{
			for (int i = 0; i < 100; i++)
			{
				StkId stkId2;
				if (t.V.TtIsTable())
				{
					LuaTable luaTable = t.V.HValue();
					StkId stkId = luaTable.Get(ref key.V);
					if (!stkId.V.TtIsNil())
					{
						val.V.SetObj(ref stkId.V);
						return;
					}
					stkId2 = FastTM(luaTable.MetaTable, TMS.TM_INDEX);
					if (stkId2 == null)
					{
						val.V.SetObj(ref stkId.V);
						return;
					}
				}
				else
				{
					stkId2 = T_GetTMByObj(ref t.V, TMS.TM_INDEX);
					if (stkId2.V.TtIsNil())
					{
						G_SimpleTypeError(ref t.V, "index");
					}
				}
				if (stkId2.V.TtIsFunction())
				{
					CallTM(ref stkId2.V, ref t.V, ref key.V, val, true);
					return;
				}
				t = stkId2;
			}
			G_RunError("loop in gettable");
		}

		private void V_SetTable(StkId t, StkId key, StkId val)
		{
			for (int i = 0; i < 100; i++)
			{
				StkId stkId2;
				if (t.V.TtIsTable())
				{
					LuaTable luaTable = t.V.HValue();
					StkId stkId = luaTable.Get(ref key.V);
					if (!stkId.V.TtIsNil())
					{
						luaTable.Set(ref key.V, ref val.V);
						return;
					}
					stkId2 = FastTM(luaTable.MetaTable, TMS.TM_NEWINDEX);
					if (stkId2 == null)
					{
						luaTable.Set(ref key.V, ref val.V);
						return;
					}
				}
				else
				{
					stkId2 = T_GetTMByObj(ref t.V, TMS.TM_NEWINDEX);
					if (stkId2.V.TtIsNil())
					{
						G_SimpleTypeError(ref t.V, "index");
					}
				}
				if (stkId2.V.TtIsFunction())
				{
					CallTM(ref stkId2.V, ref t.V, ref key.V, val, false);
					return;
				}
				t = stkId2;
			}
			G_RunError("loop in settable");
		}

		private void V_PushClosure(LuaProto p, LuaUpvalue[] encup, int stackBase, StkId ra)
		{
			LuaLClosureValue luaLClosureValue = new LuaLClosureValue(p);
			ra.V.SetClLValue(luaLClosureValue);
			for (int i = 0; i < p.Upvalues.Count; i++)
			{
				if (p.Upvalues[i].InStack)
				{
					luaLClosureValue.Upvals[i] = F_FindUpval(Stack[stackBase + p.Upvalues[i].Index]);
				}
				else
				{
					luaLClosureValue.Upvals[i] = encup[p.Upvalues[i].Index];
				}
			}
		}

		private void V_ObjLen(StkId ra, StkId rb)
		{
			StkId stkId = null;
			LuaTable luaTable = rb.V.HValue();
			if (luaTable != null)
			{
				stkId = FastTM(luaTable.MetaTable, TMS.TM_LEN);
				if (stkId == null)
				{
					ra.V.SetNValue(luaTable.Length);
					return;
				}
			}
			else
			{
				string text = rb.V.SValue();
				if (text != null)
				{
					ra.V.SetNValue(text.Length);
					return;
				}
				stkId = T_GetTMByObj(ref rb.V, TMS.TM_LEN);
				if (stkId.V.TtIsNil())
				{
					G_TypeError(rb, "get length of");
				}
			}
			CallTM(ref stkId.V, ref rb.V, ref rb.V, ra, true);
		}

		private void V_Concat(int total)
		{
			Utl.Assert(total >= 2);
			do
			{
				StkId top = Top;
				int i = 2;
				StkId stkId = Stack[top.Index - 2];
				StkId stkId2 = Stack[top.Index - 1];
				if ((!stkId.V.TtIsString() && !stkId.V.TtIsNumber()) || !ToString(ref stkId2.V))
				{
					if (!CallBinTM(stkId, stkId2, stkId, TMS.TM_CONCAT))
					{
						G_ConcatError(stkId, stkId2);
					}
				}
				else if (stkId2.V.SValue().Length == 0)
				{
					ToString(ref stkId.V);
				}
				else if (stkId.V.TtIsString() && stkId.V.SValue().Length == 0)
				{
					stkId.V.SetObj(ref stkId2.V);
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (i = 0; i < total; i++)
					{
						StkId stkId3 = Stack[top.Index - (i + 1)];
						if (stkId3.V.TtIsString())
						{
							stringBuilder.Insert(0, stkId3.V.SValue());
							continue;
						}
						if (stkId3.V.TtIsNumber())
						{
							stringBuilder.Insert(0, stkId3.V.NValue.ToString());
							continue;
						}
						break;
					}
					StkId stkId4 = Stack[top.Index - i];
					stkId4.V.SetSValue(stringBuilder.ToString());
				}
				total -= i - 1;
				Top = Stack[Top.Index - (i - 1)];
			}
			while (total > 1);
		}

		private void V_DoJump(CallInfo ci, Instruction i, int e)
		{
			int aRG_A = i.GETARG_A();
			if (aRG_A > 0)
			{
				F_Close(Stack[ci.BaseIndex + (aRG_A - 1)]);
			}
			ci.SavedPc += i.GETARG_sBx() + e;
		}

		private void V_DoNextJump(CallInfo ci)
		{
			Instruction value = ci.SavedPc.Value;
			V_DoJump(ci, value, 1);
		}

		private bool V_ToNumber(StkId obj, ref TValue n)
		{
			if (obj.V.TtIsNumber())
			{
				n.SetNValue(obj.V.NValue);
				return true;
			}
			double result;
			if (obj.V.TtIsString() && O_Str2Decimal(obj.V.SValue(), out result))
			{
				n.SetNValue(result);
				return true;
			}
			return false;
		}

		private bool V_ToString(ref TValue v)
		{
			if (!v.TtIsNumber())
			{
				return false;
			}
			v.SetSValue(v.NValue.ToString());
			return true;
		}

		private LuaOp TMS2OP(TMS op)
		{
			switch (op)
			{
			case TMS.TM_ADD:
				return LuaOp.LUA_OPADD;
			case TMS.TM_SUB:
				return LuaOp.LUA_OPSUB;
			case TMS.TM_MUL:
				return LuaOp.LUA_OPMUL;
			case TMS.TM_DIV:
				return LuaOp.LUA_OPDIV;
			case TMS.TM_POW:
				return LuaOp.LUA_OPPOW;
			case TMS.TM_UNM:
				return LuaOp.LUA_OPUNM;
			default:
				throw new NotImplementedException();
			}
		}

		private void CallTM(ref TValue f, ref TValue p1, ref TValue p2, StkId p3, bool hasres)
		{
			int index = p3.Index;
			StkId top = Top;
			StkId.inc(ref Top).V.SetObj(ref f);
			StkId.inc(ref Top).V.SetObj(ref p1);
			StkId.inc(ref Top).V.SetObj(ref p2);
			if (!hasres)
			{
				StkId.inc(ref Top).V.SetObj(ref p3.V);
			}
			D_CheckStack(0);
			D_Call(top, hasres ? 1 : 0, CI.IsLua);
			if (hasres)
			{
				Top = Stack[Top.Index - 1];
				Stack[index].V.SetObj(ref Top.V);
			}
		}

		private bool CallBinTM(StkId p1, StkId p2, StkId res, TMS tm)
		{
			StkId stkId = T_GetTMByObj(ref p1.V, tm);
			if (stkId.V.TtIsNil())
			{
				stkId = T_GetTMByObj(ref p2.V, tm);
			}
			if (stkId.V.TtIsNil())
			{
				return false;
			}
			CallTM(ref stkId.V, ref p1.V, ref p2.V, res, true);
			return true;
		}

		private void V_Arith(StkId ra, StkId rb, StkId rc, TMS op)
		{
			TValue n = default(TValue);
			TValue n2 = default(TValue);
			if (V_ToNumber(rb, ref n) && V_ToNumber(rc, ref n2))
			{
				double nValue = O_Arith(TMS2OP(op), n.NValue, n2.NValue);
				ra.V.SetNValue(nValue);
			}
			else if (!CallBinTM(rb, rc, ra, op))
			{
				G_ArithError(rb, rc);
			}
		}

		private bool CallOrderTM(StkId p1, StkId p2, TMS tm, out bool error)
		{
			if (!CallBinTM(p1, p2, Top, tm))
			{
				error = true;
				return false;
			}
			error = false;
			return !IsFalse(ref Top.V);
		}

		private bool V_LessThan(StkId lhs, StkId rhs)
		{
			if (lhs.V.TtIsNumber() && rhs.V.TtIsNumber())
			{
				return lhs.V.NValue < rhs.V.NValue;
			}
			if (lhs.V.TtIsString() && rhs.V.TtIsString())
			{
				return string.Compare(lhs.V.SValue(), rhs.V.SValue()) < 0;
			}
			bool error;
			bool result = CallOrderTM(lhs, rhs, TMS.TM_LT, out error);
			if (error)
			{
				G_OrderError(lhs, rhs);
				return false;
			}
			return result;
		}

		private bool V_LessEqual(StkId lhs, StkId rhs)
		{
			if (lhs.V.TtIsNumber() && rhs.V.TtIsNumber())
			{
				return lhs.V.NValue <= rhs.V.NValue;
			}
			if (lhs.V.TtIsString() && rhs.V.TtIsString())
			{
				return string.Compare(lhs.V.SValue(), rhs.V.SValue()) <= 0;
			}
			bool error;
			bool result = CallOrderTM(lhs, rhs, TMS.TM_LE, out error);
			if (!error)
			{
				return result;
			}
			result = CallOrderTM(rhs, lhs, TMS.TM_LT, out error);
			if (!error)
			{
				return result;
			}
			G_OrderError(lhs, rhs);
			return false;
		}

		private void V_FinishOp()
		{
			int index = CI.Index;
			int baseIndex = CI.BaseIndex;
			Instruction value = (CI.SavedPc - 1).Value;
			OpCode oPCODE = value.GET_OPCODE();
			switch (oPCODE)
			{
			case OpCode.OP_GETTABUP:
			case OpCode.OP_GETTABLE:
			case OpCode.OP_SELF:
			case OpCode.OP_ADD:
			case OpCode.OP_SUB:
			case OpCode.OP_MUL:
			case OpCode.OP_DIV:
			case OpCode.OP_MOD:
			case OpCode.OP_POW:
			case OpCode.OP_UNM:
			case OpCode.OP_LEN:
			{
				StkId stkId4 = Stack[baseIndex + value.GETARG_A()];
				Top = Stack[Top.Index - 1];
				stkId4.V.SetObj(ref Stack[Top.Index].V);
				break;
			}
			case OpCode.OP_EQ:
			case OpCode.OP_LT:
			case OpCode.OP_LE:
			{
				bool flag = !IsFalse(ref Stack[Top.Index - 1].V);
				Top = Stack[Top.Index - 1];
				Utl.Assert(!Instruction.ISK(value.GETARG_B()));
				if (oPCODE == OpCode.OP_LE && T_GetTMByObj(ref Stack[baseIndex + value.GETARG_B()].V, TMS.TM_LE).V.TtIsNil())
				{
					flag = !flag;
				}
				CallInfo callInfo2 = BaseCI[index];
				Utl.Assert(callInfo2.SavedPc.Value.GET_OPCODE() == OpCode.OP_JMP);
				if ((flag ? 1 : 0) != value.GETARG_A() && value.GETARG_A() == 0 == flag)
				{
					callInfo2.SavedPc.Index++;
				}
				break;
			}
			case OpCode.OP_CONCAT:
			{
				StkId stkId = Stack[Top.Index - 1];
				int aRG_B = value.GETARG_B();
				int num = stkId.Index - 1 - (baseIndex + aRG_B);
				StkId stkId2 = Stack[stkId.Index - 2];
				stkId2.V.SetObj(ref stkId.V);
				if (num > 1)
				{
					Top = Stack[Top.Index - 1];
					V_Concat(num);
				}
				CallInfo callInfo4 = BaseCI[index];
				StkId stkId3 = Stack[callInfo4.BaseIndex + value.GETARG_A()];
				stkId3.V.SetObj(ref Stack[Top.Index - 1].V);
				Top = Stack[callInfo4.TopIndex];
				break;
			}
			case OpCode.OP_TFORCALL:
			{
				CallInfo callInfo3 = BaseCI[index];
				Utl.Assert(callInfo3.SavedPc.Value.GET_OPCODE() == OpCode.OP_TFORLOOP);
				Top = Stack[callInfo3.TopIndex];
				break;
			}
			case OpCode.OP_CALL:
				if (value.GETARG_C() - 1 >= 0)
				{
					CallInfo callInfo = BaseCI[index];
					Top = Stack[callInfo.TopIndex];
				}
				break;
			case OpCode.OP_SETTABUP:
			case OpCode.OP_SETTABLE:
			case OpCode.OP_TAILCALL:
				break;
			default:
				Utl.Assert(false);
				break;
			}
		}

		internal bool V_RawEqualObj(ref TValue t1, ref TValue t2)
		{
			return t1.Tt == t2.Tt && V_EqualObject(ref t1, ref t2, true);
		}

		private bool EqualObj(ref TValue t1, ref TValue t2, bool rawEq)
		{
			return t1.Tt == t2.Tt && V_EqualObject(ref t1, ref t2, rawEq);
		}

		private StkId GetEqualTM(LuaTable mt1, LuaTable mt2, TMS tm)
		{
			StkId stkId = FastTM(mt1, tm);
			if (stkId == null)
			{
				return null;
			}
			if (mt1 == mt2)
			{
				return stkId;
			}
			StkId stkId2 = FastTM(mt2, tm);
			if (stkId2 == null)
			{
				return null;
			}
			if (V_RawEqualObj(ref stkId.V, ref stkId2.V))
			{
				return stkId;
			}
			return null;
		}

		private bool V_EqualObject(ref TValue t1, ref TValue t2, bool rawEq)
		{
			Utl.Assert(t1.Tt == t2.Tt);
			StkId stkId = null;
			switch (t1.Tt)
			{
			case 0:
				return true;
			case 3:
				return t1.NValue == t2.NValue;
			case 9:
				return t1.UInt64Value == t2.UInt64Value;
			case 1:
				return t1.BValue() == t2.BValue();
			case 4:
				return t1.SValue() == t2.SValue();
			case 7:
			{
				LuaUserDataValue luaUserDataValue = t1.RawUValue();
				LuaUserDataValue luaUserDataValue2 = t2.RawUValue();
				if (luaUserDataValue.Value == luaUserDataValue2.Value)
				{
					return true;
				}
				if (rawEq)
				{
					return false;
				}
				stkId = GetEqualTM(luaUserDataValue.MetaTable, luaUserDataValue2.MetaTable, TMS.TM_EQ);
				break;
			}
			case 5:
			{
				LuaTable luaTable = t1.HValue();
				LuaTable luaTable2 = t2.HValue();
				if (object.ReferenceEquals(luaTable, luaTable2))
				{
					return true;
				}
				if (rawEq)
				{
					return false;
				}
				stkId = GetEqualTM(luaTable.MetaTable, luaTable2.MetaTable, TMS.TM_EQ);
				break;
			}
			default:
				return t1.OValue == t2.OValue;
			}
			if (stkId == null)
			{
				return false;
			}
			CallTM(ref stkId.V, ref t1, ref t2, Top, true);
			return !IsFalse(ref Top.V);
		}
	}
}
