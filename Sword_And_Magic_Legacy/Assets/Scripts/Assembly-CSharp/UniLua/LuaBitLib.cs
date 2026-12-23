namespace UniLua
{
	internal class LuaBitLib
	{
		public const string LIB_NAME = "bit32";

		private const int LUA_NBITS = 32;

		private const uint ALLONES = uint.MaxValue;

		public static int OpenLib(ILuaState lua)
		{
			NameFuncPair[] define = new NameFuncPair[12]
			{
				new NameFuncPair("arshift", B_ArithShift),
				new NameFuncPair("band", B_And),
				new NameFuncPair("bnot", B_Not),
				new NameFuncPair("bor", B_Or),
				new NameFuncPair("bxor", B_Xor),
				new NameFuncPair("btest", B_Test),
				new NameFuncPair("extract", B_Extract),
				new NameFuncPair("lrotate", B_LeftRotate),
				new NameFuncPair("lshift", B_LeftShift),
				new NameFuncPair("replace", B_Replace),
				new NameFuncPair("rrotate", B_RightRotate),
				new NameFuncPair("rshift", B_RightShift)
			};
			lua.L_NewLib(define);
			return 1;
		}

		private static uint Trim(uint x)
		{
			return x & 0xFFFFFFFFu;
		}

		private static uint Mask(int n)
		{
			return (uint)(~(-2 << n - 1));
		}

		private static int B_Shift(ILuaState lua, uint r, int i)
		{
			if (i < 0)
			{
				i = -i;
				r = Trim(r);
				r = ((i < 32) ? (r >> i) : 0u);
			}
			else
			{
				r = ((i < 32) ? (r << i) : 0u);
				r = Trim(r);
			}
			lua.PushUnsigned(r);
			return 1;
		}

		private static int B_LeftShift(ILuaState lua)
		{
			return B_Shift(lua, lua.L_CheckUnsigned(1), lua.L_CheckInteger(2));
		}

		private static int B_RightShift(ILuaState lua)
		{
			return B_Shift(lua, lua.L_CheckUnsigned(1), -lua.L_CheckInteger(2));
		}

		private static int B_ArithShift(ILuaState lua)
		{
			uint num = lua.L_CheckUnsigned(1);
			int num2 = lua.L_CheckInteger(2);
			if (num2 < 0 || (num & 0x80000000u) == 0)
			{
				return B_Shift(lua, num, -num2);
			}
			num = ((num2 < 32) ? Trim((num >> num2) | ~(uint.MaxValue >> num2)) : uint.MaxValue);
			lua.PushUnsigned(num);
			return 1;
		}

		private static uint AndAux(ILuaState lua)
		{
			int top = lua.GetTop();
			uint num = uint.MaxValue;
			for (int i = 1; i <= top; i++)
			{
				num &= lua.L_CheckUnsigned(i);
			}
			return Trim(num);
		}

		private static int B_And(ILuaState lua)
		{
			uint n = AndAux(lua);
			lua.PushUnsigned(n);
			return 1;
		}

		private static int B_Not(ILuaState lua)
		{
			uint x = ~lua.L_CheckUnsigned(1);
			lua.PushUnsigned(Trim(x));
			return 1;
		}

		private static int B_Or(ILuaState lua)
		{
			int top = lua.GetTop();
			uint num = 0u;
			for (int i = 1; i <= top; i++)
			{
				num |= lua.L_CheckUnsigned(i);
			}
			lua.PushUnsigned(Trim(num));
			return 1;
		}

		private static int B_Xor(ILuaState lua)
		{
			int top = lua.GetTop();
			uint num = 0u;
			for (int i = 1; i <= top; i++)
			{
				num ^= lua.L_CheckUnsigned(i);
			}
			lua.PushUnsigned(Trim(num));
			return 1;
		}

		private static int B_Test(ILuaState lua)
		{
			uint num = AndAux(lua);
			lua.PushBoolean(num != 0);
			return 1;
		}

		private static int FieldArgs(ILuaState lua, int farg, out int width)
		{
			int num = lua.L_CheckInteger(farg);
			int num2 = lua.L_OptInt(farg + 1, 1);
			lua.L_ArgCheck(0 <= num, farg, "field cannot be nagetive");
			lua.L_ArgCheck(0 < num2, farg + 1, "width must be positive");
			if (num + num2 > 32)
			{
				lua.L_Error("trying to access non-existent bits");
			}
			width = num2;
			return num;
		}

		private static int B_Extract(ILuaState lua)
		{
			uint num = lua.L_CheckUnsigned(1);
			int width;
			int num2 = FieldArgs(lua, 2, out width);
			num = (num >> num2) & Mask(width);
			lua.PushUnsigned(num);
			return 1;
		}

		private static int B_Rotate(ILuaState lua, int i)
		{
			uint x = lua.L_CheckUnsigned(1);
			i &= 0x1F;
			x = Trim(x);
			x = (x << i) | (x >> 32 - i);
			lua.PushUnsigned(Trim(x));
			return 1;
		}

		private static int B_LeftRotate(ILuaState lua)
		{
			return B_Rotate(lua, lua.L_CheckInteger(2));
		}

		private static int B_RightRotate(ILuaState lua)
		{
			return B_Rotate(lua, -lua.L_CheckInteger(2));
		}

		private static int B_Replace(ILuaState lua)
		{
			uint num = lua.L_CheckUnsigned(1);
			uint num2 = lua.L_CheckUnsigned(2);
			int width;
			int num3 = FieldArgs(lua, 3, out width);
			uint num4 = Mask(width);
			num2 &= num4;
			num = (num & ~(num4 << num3)) | (num2 << num3);
			lua.PushUnsigned(num);
			return 1;
		}
	}
}
