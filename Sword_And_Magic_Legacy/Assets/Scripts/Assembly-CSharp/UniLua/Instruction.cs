using System;

namespace UniLua
{
	public struct Instruction
	{
		public uint Value;

		public const int SIZE_C = 9;

		public const int SIZE_B = 9;

		public const int SIZE_Bx = 18;

		public const int SIZE_A = 8;

		public const int SIZE_Ax = 26;

		public const int SIZE_OP = 6;

		public const int POS_OP = 0;

		public const int POS_A = 6;

		public const int POS_C = 14;

		public const int POS_B = 23;

		public const int POS_Bx = 14;

		public const int POS_Ax = 6;

		public const int MAXARG_Bx = 262143;

		public const int MAXARG_sBx = 131071;

		public const int MAXARG_Ax = 67108863;

		public const int MAXARG_A = 255;

		public const int MAXARG_B = 511;

		public const int MAXARG_C = 511;

		public const int BITRK = 256;

		public const int MAXINDEXRK = 255;

		public Instruction(uint val)
		{
			Value = val;
		}

		public static explicit operator Instruction(uint val)
		{
			return new Instruction(val);
		}

		public static explicit operator uint(Instruction i)
		{
			return i.Value;
		}

		public override string ToString()
		{
			OpCode oPCODE = GET_OPCODE();
			int aRG_A = GETARG_A();
			int aRG_B = GETARG_B();
			int aRG_C = GETARG_C();
			int aRG_Ax = GETARG_Ax();
			int aRG_Bx = GETARG_Bx();
			int aRG_sBx = GETARG_sBx();
			OpCodeMode mode = OpCodeInfo.GetMode(oPCODE);
			switch (mode.OpMode)
			{
			case OpMode.iABC:
			{
				string text2 = string.Format("{0,-9} {1}", oPCODE, aRG_A);
				if (mode.BMode != OpArgMask.OpArgN)
				{
					text2 = text2 + " " + ((!ISK(aRG_B)) ? aRG_B : MYK(INDEXK(aRG_B)));
				}
				if (mode.CMode != OpArgMask.OpArgN)
				{
					text2 = text2 + " " + ((!ISK(aRG_C)) ? aRG_C : MYK(INDEXK(aRG_C)));
				}
				return text2;
			}
			case OpMode.iABx:
			{
				string text = string.Format("{0,-9} {1}", oPCODE, aRG_A);
				if (mode.BMode == OpArgMask.OpArgK)
				{
					text = text + " " + MYK(aRG_Bx);
				}
				else if (mode.BMode == OpArgMask.OpArgU)
				{
					text = text + " " + aRG_Bx;
				}
				return text;
			}
			case OpMode.iAsBx:
				return string.Format("{0,-9} {1} {2}", oPCODE, aRG_A, aRG_sBx);
			case OpMode.iAx:
				return string.Format("{0,-9} {1}", oPCODE, MYK(aRG_Ax));
			default:
				throw new NotImplementedException();
			}
		}

		public static int RKASK(int x)
		{
			return x | 0x100;
		}

		public static bool ISK(int x)
		{
			return (x & 0x100) != 0;
		}

		public static int INDEXK(int r)
		{
			return r & -257;
		}

		public static int MYK(int x)
		{
			return -1 - x;
		}

		public static uint MASK1(int size, int pos)
		{
			return (uint)(~(-1 << size) << pos);
		}

		public static uint MASK0(int size, int pos)
		{
			return ~MASK1(size, pos);
		}

		public OpCode GET_OPCODE()
		{
			return (OpCode)((Value >> 0) & MASK1(6, 0));
		}

		public Instruction SET_OPCODE(OpCode op)
		{
			Value = (Value & MASK0(6, 0)) | ((uint)((int)op << 0) & MASK1(6, 0));
			return this;
		}

		public int GETARG(int pos, int size)
		{
			return (int)((Value >> pos) & MASK1(size, 0));
		}

		public Instruction SETARG(int value, int pos, int size)
		{
			Value = (Value & MASK0(size, pos)) | ((uint)(value << pos) & MASK1(size, pos));
			return this;
		}

		public int GETARG_A()
		{
			return GETARG(6, 8);
		}

		public Instruction SETARG_A(int value)
		{
			return SETARG(value, 6, 8);
		}

		public int GETARG_B()
		{
			return GETARG(23, 9);
		}

		public Instruction SETARG_B(int value)
		{
			return SETARG(value, 23, 9);
		}

		public int GETARG_C()
		{
			return GETARG(14, 9);
		}

		public Instruction SETARG_C(int value)
		{
			return SETARG(value, 14, 9);
		}

		public int GETARG_Bx()
		{
			return GETARG(14, 18);
		}

		public Instruction SETARG_Bx(int value)
		{
			return SETARG(value, 14, 18);
		}

		public int GETARG_Ax()
		{
			return GETARG(6, 26);
		}

		public Instruction SETARG_Ax(int value)
		{
			return SETARG(value, 6, 26);
		}

		public int GETARG_sBx()
		{
			return GETARG_Bx() - 131071;
		}

		public Instruction SETARG_sBx(int value)
		{
			return SETARG_Bx(value + 131071);
		}

		public static Instruction CreateABC(OpCode op, int a, int b, int c)
		{
			return (Instruction)(uint)(((int)op << 0) | (a << 6) | (b << 23) | (c << 14));
		}

		public static Instruction CreateABx(OpCode op, int a, uint bc)
		{
			return (Instruction)((uint)(((int)op << 0) | (a << 6)) | (bc << 14));
		}

		public static Instruction CreateAx(OpCode op, int a)
		{
			return (Instruction)(uint)(((int)op << 0) | (a << 6));
		}
	}
}
