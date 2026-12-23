using System;
using System.Globalization;

namespace UniLua
{
	internal static class Utl
	{
		private static void Throw(params string[] msgs)
		{
			throw new Exception(string.Join(string.Empty, msgs));
		}

		public static void Assert(bool condition)
		{
			if (!condition)
			{
				Throw("assert failed!");
			}
		}

		public static void Assert(bool condition, string message)
		{
			if (!condition)
			{
				Throw("assert failed! ", message);
			}
		}

		public static void Assert(bool condition, string message, string detailMessage)
		{
			if (!condition)
			{
				Throw("assert failed! ", message, "\n", detailMessage);
			}
		}

		public static void ApiCheck(bool condition, string message)
		{
			Assert(condition, message);
		}

		public static void ApiCheckNumElems(LuaState lua, int n)
		{
			Assert(n < lua.Top.Index - lua.CI.FuncIndex, "not enough elements in the stack");
		}

		public static void InvalidIndex()
		{
			Assert(false, "invalid index");
		}

		private static bool IsNegative(string s, ref int pos)
		{
			if (pos >= s.Length)
			{
				return false;
			}
			switch (s[pos])
			{
			case '-':
				pos++;
				return true;
			case '+':
				pos++;
				break;
			}
			return false;
		}

		private static bool IsXDigit(char c)
		{
			if (char.IsDigit(c))
			{
				return true;
			}
			if ('a' <= c && c <= 'f')
			{
				return true;
			}
			if ('A' <= c && c <= 'F')
			{
				return true;
			}
			return false;
		}

		private static double ReadHexa(string s, ref int pos, double r, out int count)
		{
			count = 0;
			while (pos < s.Length && IsXDigit(s[pos]))
			{
				r = r * 16.0 + (double)int.Parse(s[pos].ToString(), NumberStyles.HexNumber);
				pos++;
				count++;
			}
			return r;
		}

		private static double ReadDecimal(string s, ref int pos, double r, out int count)
		{
			count = 0;
			while (pos < s.Length && char.IsDigit(s[pos]))
			{
				r = r * 10.0 + (double)int.Parse(s[pos].ToString());
				pos++;
				count++;
			}
			return r;
		}

		public static double StrX2Number(string s, ref int curpos)
		{
			int i;
			for (i = curpos; i < s.Length && char.IsWhiteSpace(s[i]); i++)
			{
			}
			bool flag = IsNegative(s, ref i);
			if (i >= s.Length || s[i] != '0' || (s[i + 1] != 'x' && s[i + 1] != 'X'))
			{
				return 0.0;
			}
			i += 2;
			double r = 0.0;
			int count = 0;
			int count2 = 0;
			r = ReadHexa(s, ref i, r, out count);
			if (i < s.Length && s[i] == '.')
			{
				i++;
				r = ReadHexa(s, ref i, r, out count2);
			}
			if (count == 0 && count2 == 0)
			{
				return 0.0;
			}
			count2 *= -4;
			curpos = i;
			if (i < s.Length && (s[i] == 'p' || s[i] == 'P'))
			{
				i++;
				bool flag2 = IsNegative(s, ref i);
				if (i >= s.Length || !char.IsDigit(s[i]))
				{
					goto IL_019a;
				}
				int num = 0;
				for (; i < s.Length && char.IsDigit(s[i]); i++)
				{
					num = num * 10 + int.Parse(s[i].ToString());
				}
				if (flag2)
				{
					num = -num;
				}
				count2 += num;
			}
			curpos = i;
			goto IL_019a;
			IL_019a:
			if (flag)
			{
				r = 0.0 - r;
			}
			return r * Math.Pow(2.0, count2);
		}

		public static double Str2Number(string s, ref int curpos)
		{
			int i;
			for (i = curpos; i < s.Length && char.IsWhiteSpace(s[i]); i++)
			{
			}
			bool flag = IsNegative(s, ref i);
			double r = 0.0;
			int count = 0;
			int count2 = 0;
			r = ReadDecimal(s, ref i, r, out count);
			if (i < s.Length && s[i] == '.')
			{
				i++;
				r = ReadDecimal(s, ref i, r, out count2);
			}
			if (count == 0 && count2 == 0)
			{
				return 0.0;
			}
			count2 = -count2;
			curpos = i;
			double r2 = 0.0;
			if (i < s.Length && (s[i] == 'e' || s[i] == 'E'))
			{
				i++;
				bool flag2 = IsNegative(s, ref i);
				if (i >= s.Length || !char.IsDigit(s[i]))
				{
					goto IL_011e;
				}
				int count3;
				r2 = ReadDecimal(s, ref i, r2, out count3);
				if (flag2)
				{
					r2 = 0.0 - r2;
				}
				count2 += (int)r2;
			}
			curpos = i;
			goto IL_011e;
			IL_011e:
			if (flag)
			{
				r = 0.0 - r;
			}
			return r * Math.Pow(10.0, count2);
		}

		public static string TrimWhiteSpace(string str)
		{
			int i = 0;
			int num = str.Length;
			for (; i < str.Length && char.IsWhiteSpace(str[i]); i++)
			{
			}
			if (i >= num)
			{
				return string.Empty;
			}
			while (num >= 0 && char.IsWhiteSpace(str[num - 1]))
			{
				num--;
			}
			return str.Substring(i, num - i);
		}
	}
}
