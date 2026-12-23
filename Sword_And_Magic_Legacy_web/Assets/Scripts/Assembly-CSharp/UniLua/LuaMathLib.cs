using System;

namespace UniLua
{
	internal class LuaMathLib
	{
		public const string LIB_NAME = "math";

		private const double RADIANS_PER_DEGREE = Math.PI / 180.0;

		private static Random RandObj;

		public static int OpenLib(ILuaState lua)
		{
			NameFuncPair[] define = new NameFuncPair[28]
			{
				new NameFuncPair("abs", Math_Abs),
				new NameFuncPair("acos", Math_Acos),
				new NameFuncPair("asin", Math_Asin),
				new NameFuncPair("atan2", Math_Atan2),
				new NameFuncPair("atan", Math_Atan),
				new NameFuncPair("ceil", Math_Ceil),
				new NameFuncPair("cosh", Math_Cosh),
				new NameFuncPair("cos", Math_Cos),
				new NameFuncPair("deg", Math_Deg),
				new NameFuncPair("exp", Math_Exp),
				new NameFuncPair("floor", Math_Floor),
				new NameFuncPair("fmod", Math_Fmod),
				new NameFuncPair("frexp", Math_Frexp),
				new NameFuncPair("ldexp", Math_Ldexp),
				new NameFuncPair("log10", Math_Log10),
				new NameFuncPair("log", Math_Log),
				new NameFuncPair("max", Math_Max),
				new NameFuncPair("min", Math_Min),
				new NameFuncPair("modf", Math_Modf),
				new NameFuncPair("pow", Math_Pow),
				new NameFuncPair("rad", Math_Rad),
				new NameFuncPair("random", Math_Random),
				new NameFuncPair("randomseed", Math_RandomSeed),
				new NameFuncPair("sinh", Math_Sinh),
				new NameFuncPair("sin", Math_Sin),
				new NameFuncPair("sqrt", Math_Sqrt),
				new NameFuncPair("tanh", Math_Tanh),
				new NameFuncPair("tan", Math_Tan)
			};
			lua.L_NewLib(define);
			lua.PushNumber(Math.PI);
			lua.SetField(-2, "pi");
			lua.PushNumber(double.MaxValue);
			lua.SetField(-2, "huge");
			RandObj = new Random();
			return 1;
		}

		private static int Math_Abs(ILuaState lua)
		{
			lua.PushNumber(Math.Abs(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Acos(ILuaState lua)
		{
			lua.PushNumber(Math.Acos(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Asin(ILuaState lua)
		{
			lua.PushNumber(Math.Asin(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Atan2(ILuaState lua)
		{
			lua.PushNumber(Math.Atan2(lua.L_CheckNumber(1), lua.L_CheckNumber(2)));
			return 1;
		}

		private static int Math_Atan(ILuaState lua)
		{
			lua.PushNumber(Math.Atan(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Ceil(ILuaState lua)
		{
			lua.PushNumber(Math.Ceiling(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Cosh(ILuaState lua)
		{
			lua.PushNumber(Math.Cosh(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Cos(ILuaState lua)
		{
			lua.PushNumber(Math.Cos(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Deg(ILuaState lua)
		{
			lua.PushNumber(lua.L_CheckNumber(1) / (Math.PI / 180.0));
			return 1;
		}

		private static int Math_Exp(ILuaState lua)
		{
			lua.PushNumber(Math.Exp(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Floor(ILuaState lua)
		{
			lua.PushNumber(Math.Floor(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Fmod(ILuaState lua)
		{
			lua.PushNumber(Math.IEEERemainder(lua.L_CheckNumber(1), lua.L_CheckNumber(2)));
			return 1;
		}

		private static int Math_Frexp(ILuaState lua)
		{
			double value = lua.L_CheckNumber(1);
			long num = BitConverter.DoubleToInt64Bits(value);
			bool flag = num < 0;
			int num2 = (int)((num >> 52) & 0x7FF);
			long num3 = num & 0xFFFFFFFFFFFFFL;
			if (num2 == 0)
			{
				num2++;
			}
			else
			{
				num3 |= 0x10000000000000L;
			}
			num2 -= 1075;
			if (num3 == 0)
			{
				lua.PushNumber(0.0);
				lua.PushNumber(0.0);
				return 2;
			}
			while ((num3 & 1) == 0)
			{
				num3 >>= 1;
				num2++;
			}
			double num4 = num3;
			double num5 = num2;
			while (num4 >= 1.0)
			{
				num4 /= 2.0;
				num5++;
			}
			if (flag)
			{
				num4 = 0.0 - num4;
			}
			lua.PushNumber(num4);
			lua.PushNumber(num5);
			return 2;
		}

		private static int Math_Ldexp(ILuaState lua)
		{
			lua.PushNumber(lua.L_CheckNumber(1) * Math.Pow(2.0, lua.L_CheckNumber(2)));
			return 1;
		}

		private static int Math_Log10(ILuaState lua)
		{
			lua.PushNumber(Math.Log10(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Log(ILuaState lua)
		{
			double num = lua.L_CheckNumber(1);
			double n;
			if (lua.IsNoneOrNil(2))
			{
				n = Math.Log(num);
			}
			else
			{
				double num2 = lua.L_CheckNumber(2);
				n = ((num2 != 10.0) ? Math.Log(num, num2) : Math.Log10(num));
			}
			lua.PushNumber(n);
			return 1;
		}

		private static int Math_Max(ILuaState lua)
		{
			int top = lua.GetTop();
			double num = lua.L_CheckNumber(1);
			for (int i = 2; i <= top; i++)
			{
				double num2 = lua.L_CheckNumber(i);
				if (num2 > num)
				{
					num = num2;
				}
			}
			lua.PushNumber(num);
			return 1;
		}

		private static int Math_Min(ILuaState lua)
		{
			int top = lua.GetTop();
			double num = lua.L_CheckNumber(1);
			for (int i = 2; i <= top; i++)
			{
				double num2 = lua.L_CheckNumber(i);
				if (num2 < num)
				{
					num = num2;
				}
			}
			lua.PushNumber(num);
			return 1;
		}

		private static int Math_Modf(ILuaState lua)
		{
			double num = lua.L_CheckNumber(1);
			double num2 = Math.Ceiling(num);
			lua.PushNumber(num2);
			lua.PushNumber(num - num2);
			return 2;
		}

		private static int Math_Pow(ILuaState lua)
		{
			lua.PushNumber(Math.Pow(lua.L_CheckNumber(1), lua.L_CheckNumber(2)));
			return 1;
		}

		private static int Math_Rad(ILuaState lua)
		{
			lua.PushNumber(lua.L_CheckNumber(1) * (Math.PI / 180.0));
			return 1;
		}

		private static int Math_Random(ILuaState lua)
		{
			double num = RandObj.NextDouble();
			switch (lua.GetTop())
			{
			case 0:
				lua.PushNumber(num);
				break;
			case 1:
			{
				double num4 = lua.L_CheckNumber(1);
				lua.L_ArgCheck(1.0 <= num4, 1, "interval is empty");
				lua.PushNumber(Math.Floor(num * num4) + 1.0);
				break;
			}
			case 2:
			{
				double num2 = lua.L_CheckNumber(1);
				double num3 = lua.L_CheckNumber(2);
				lua.L_ArgCheck(num2 <= num3, 2, "interval is empty");
				lua.PushNumber(Math.Floor(num * (num3 - num2 + 1.0)) + num2);
				break;
			}
			default:
				return lua.L_Error("wrong number of arguments");
			}
			return 1;
		}

		private static int Math_RandomSeed(ILuaState lua)
		{
			RandObj = new Random((int)lua.L_CheckUnsigned(1));
			RandObj.Next();
			return 0;
		}

		private static int Math_Sinh(ILuaState lua)
		{
			lua.PushNumber(Math.Sinh(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Sin(ILuaState lua)
		{
			lua.PushNumber(Math.Sin(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Sqrt(ILuaState lua)
		{
			lua.PushNumber(Math.Sqrt(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Tanh(ILuaState lua)
		{
			lua.PushNumber(Math.Tanh(lua.L_CheckNumber(1)));
			return 1;
		}

		private static int Math_Tan(ILuaState lua)
		{
			lua.PushNumber(Math.Tan(lua.L_CheckNumber(1)));
			return 1;
		}
	}
}
