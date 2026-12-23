using System;
using System.Text;

namespace UniLua
{
	internal static class LuaStrLib
	{
		private class CaptureInfo
		{
			public int Len;

			public int Init;
		}

		private class MatchState
		{
			public ILuaState Lua;

			public int Level;

			public string Src;

			public int SrcInit;

			public int SrcEnd;

			public string Pattern;

			public int PatternEnd;

			public CaptureInfo[] Capture;

			public MatchState()
			{
				Capture = new CaptureInfo[32];
				for (int i = 0; i < 32; i++)
				{
					Capture[i] = new CaptureInfo();
				}
			}
		}

		public const string LIB_NAME = "string";

		private const int CAP_UNFINISHED = -1;

		private const int CAP_POSITION = -2;

		private const int LUA_MAXCAPTURES = 32;

		private const char L_ESC = '%';

		private const string FLAGS = "-+ #0";

		private static readonly char[] SPECIALS;

		static LuaStrLib()
		{
			SPECIALS = "^$*+?.([%-".ToCharArray();
		}

		public static int OpenLib(ILuaState lua)
		{
			NameFuncPair[] define = new NameFuncPair[14]
			{
				new NameFuncPair("byte", Str_Byte),
				new NameFuncPair("char", Str_Char),
				new NameFuncPair("dump", Str_Dump),
				new NameFuncPair("find", Str_Find),
				new NameFuncPair("format", Str_Format),
				new NameFuncPair("gmatch", Str_Gmatch),
				new NameFuncPair("gsub", Str_Gsub),
				new NameFuncPair("len", Str_Len),
				new NameFuncPair("lower", Str_Lower),
				new NameFuncPair("match", Str_Match),
				new NameFuncPair("rep", Str_Rep),
				new NameFuncPair("reverse", Str_Reverse),
				new NameFuncPair("sub", Str_Sub),
				new NameFuncPair("upper", Str_Upper)
			};
			lua.L_NewLib(define);
			CreateMetaTable(lua);
			return 1;
		}

		private static void CreateMetaTable(ILuaState lua)
		{
			lua.CreateTable(0, 1);
			lua.PushString(string.Empty);
			lua.PushValue(-2);
			lua.SetMetaTable(-2);
			lua.Pop(1);
			lua.PushValue(-2);
			lua.SetField(-2, "__index");
			lua.Pop(1);
		}

		private static int PosRelative(int pos, int len)
		{
			if (pos >= 0)
			{
				return pos;
			}
			if (-pos > len)
			{
				return 0;
			}
			return len - -pos + 1;
		}

		private static int Str_Byte(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			int num = PosRelative(lua.L_OptInt(2, 1), text.Length);
			int num2 = PosRelative(lua.L_OptInt(3, num), text.Length);
			if (num < 1)
			{
				num = 1;
			}
			if (num2 > text.Length)
			{
				num2 = text.Length;
			}
			if (num > num2)
			{
				return 0;
			}
			int num3 = num2 - num + 1;
			if (num + num3 <= num2)
			{
				return lua.L_Error("string slice too long");
			}
			lua.L_CheckStack(num3, "string slice too long");
			for (int i = 0; i < num3; i++)
			{
				lua.PushInteger((byte)text[num + i - 1]);
			}
			return num3;
		}

		private static int Str_Char(ILuaState lua)
		{
			int top = lua.GetTop();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 1; i <= top; i++)
			{
				int num = lua.L_CheckInteger(i);
				lua.L_ArgCheck((ushort)num == num, i, "value out of range");
				stringBuilder.Append((char)num);
			}
			lua.PushString(stringBuilder.ToString());
			return 1;
		}

		private static int Str_Dump(ILuaState lua)
		{
			lua.L_CheckType(1, LuaType.LUA_TFUNCTION);
			lua.SetTop(1);
			ByteStringBuilder bsb = new ByteStringBuilder();
			LuaWriter writeFunc = (byte[] bytes, int start, int length) =>
			{
				bsb.Append(bytes, start, length);
				return DumpStatus.OK;
			};
			if (lua.Dump(writeFunc) != DumpStatus.OK)
			{
				return lua.L_Error("unable to dump given function");
			}
			lua.PushString(bsb.ToString());
			return 1;
		}

		private static int ClassEnd(MatchState ms, int p)
		{
			ILuaState lua = ms.Lua;
			switch (ms.Pattern[p++])
			{
			case '%':
				if (p == ms.PatternEnd)
				{
					lua.L_Error("malformed pattern (ends with '%')");
				}
				return p + 1;
			case '[':
				if (ms.Pattern[p] == '^')
				{
					p++;
				}
				do
				{
					if (p == ms.PatternEnd)
					{
						lua.L_Error("malformed pattern (missing ']')");
					}
					if (ms.Pattern[p++] == '%' && p < ms.PatternEnd)
					{
						p++;
					}
				}
				while (ms.Pattern[p] != ']');
				return p + 1;
			default:
				return p;
			}
		}

		private static bool IsXDigit(char c)
		{
			switch (c)
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
				return true;
			default:
				return false;
			}
		}

		private static bool MatchClass(char c, char cl)
		{
			switch (cl)
			{
			case 'a':
				return char.IsLetter(c);
			case 'c':
				return char.IsControl(c);
			case 'd':
				return char.IsDigit(c);
			case 'g':
				throw new NotImplementedException();
			case 'l':
				return char.IsLower(c);
			case 'p':
				return char.IsPunctuation(c);
			case 's':
				return char.IsWhiteSpace(c);
			case 'u':
				return char.IsUpper(c);
			case 'w':
				return char.IsLetterOrDigit(c);
			case 'x':
				return IsXDigit(c);
			case 'z':
				return c == '\0';
			default:
				return cl == c;
			}
		}

		private static bool MatchBreaketClass(MatchState ms, char c, int p, int ec)
		{
			bool flag = true;
			if (ms.Pattern[p + 1] == '^')
			{
				flag = false;
				p++;
			}
			while (++p < ec)
			{
				if (ms.Pattern[p] == '%')
				{
					p++;
					if (MatchClass(c, ms.Pattern[p]))
					{
						return flag;
					}
				}
				else if (ms.Pattern[p + 1] == '-' && p + 2 < ec)
				{
					p += 2;
					if (ms.Pattern[p - 2] <= c && c <= ms.Pattern[p])
					{
						return flag;
					}
				}
				else if (ms.Pattern[p] == c)
				{
					return flag;
				}
			}
			return !flag;
		}

		private static bool SingleMatch(MatchState ms, char c, int p, int ep)
		{
			switch (ms.Pattern[p])
			{
			case '.':
				return true;
			case '%':
				return MatchClass(c, ms.Pattern[p + 1]);
			case '[':
				return MatchBreaketClass(ms, c, p, ep - 1);
			default:
				return ms.Pattern[p] == c;
			}
		}

		private static int MatchBalance(MatchState ms, int s, int p)
		{
			ILuaState lua = ms.Lua;
			if (p >= ms.PatternEnd - 1)
			{
				lua.L_Error("malformed pattern (missing arguments to '%b')");
			}
			if (ms.Src[s] != ms.Pattern[p])
			{
				return -1;
			}
			char c = ms.Pattern[p];
			char c2 = ms.Pattern[p + 1];
			int num = 1;
			while (++s < ms.SrcEnd)
			{
				if (ms.Src[s] == c2)
				{
					if (--num == 0)
					{
						return s + 1;
					}
				}
				else if (ms.Src[s] == c)
				{
					num++;
				}
			}
			return -1;
		}

		private static int MaxExpand(MatchState ms, int s, int p, int ep)
		{
			int i;
			for (i = 0; s + i < ms.SrcEnd && SingleMatch(ms, ms.Src[s + i], p, ep); i++)
			{
			}
			while (i >= 0)
			{
				int num = Match(ms, s + i, ep + 1);
				if (num >= 0)
				{
					return num;
				}
				i--;
			}
			return -1;
		}

		private static int MinExpand(MatchState ms, int s, int p, int ep)
		{
			while (true)
			{
				int num = Match(ms, s, ep + 1);
				if (num >= 0)
				{
					return num;
				}
				if (s >= ms.SrcEnd || !SingleMatch(ms, ms.Src[s], p, ep))
				{
					break;
				}
				s++;
			}
			return -1;
		}

		private static int CaptureToClose(MatchState ms)
		{
			ILuaState lua = ms.Lua;
			int level = ms.Level;
			for (level--; level >= 0; level--)
			{
				if (ms.Capture[level].Len == -1)
				{
					return level;
				}
			}
			return lua.L_Error("invalid pattern capture");
		}

		private static int StartCapture(MatchState ms, int s, int p, int what)
		{
			ILuaState lua = ms.Lua;
			int level = ms.Level;
			if (level >= 32)
			{
				lua.L_Error("too many captures");
			}
			ms.Capture[level].Init = s;
			ms.Capture[level].Len = what;
			ms.Level = level + 1;
			int num = Match(ms, s, p);
			if (num == -1)
			{
				ms.Level--;
			}
			return num;
		}

		private static int EndCapture(MatchState ms, int s, int p)
		{
			int num = CaptureToClose(ms);
			ms.Capture[num].Len = s - ms.Capture[num].Init;
			int num2 = Match(ms, s, p);
			if (num2 == -1)
			{
				ms.Capture[num].Len = -1;
			}
			return num2;
		}

		private static int CheckCapture(MatchState ms, char l)
		{
			ILuaState lua = ms.Lua;
			int num = l - 49;
			if (num < 0 || num >= ms.Level || ms.Capture[num].Len == -1)
			{
				return lua.L_Error("invalid capture index %d", num + 1);
			}
			return num;
		}

		private static int MatchCapture(MatchState ms, int s, char l)
		{
			int num = CheckCapture(ms, l);
			int len = ms.Capture[num].Len;
			if (ms.SrcEnd - s >= len && string.Compare(ms.Src, ms.Capture[num].Init, ms.Src, s, len) == 0)
			{
				return s + len;
			}
			return -1;
		}

		private static int Match(MatchState ms, int s, int p)
		{
			ILuaState lua = ms.Lua;
			while (true)
			{
				if (p == ms.PatternEnd)
				{
					return s;
				}
				switch (ms.Pattern[p])
				{
				case '(':
					if (ms.Pattern[p + 1] == ')')
					{
						return StartCapture(ms, s, p + 2, -2);
					}
					return StartCapture(ms, s, p + 1, -1);
				case ')':
					return EndCapture(ms, s, p + 1);
				case '$':
					if (p + 1 == ms.PatternEnd)
					{
						return (s != ms.SrcEnd) ? (-1) : s;
					}
					break;
				case '%':
					switch (ms.Pattern[p + 1])
					{
					case 'b':
						s = MatchBalance(ms, s, p + 2);
						if (s == -1)
						{
							return -1;
						}
						p += 4;
						continue;
					case 'f':
					{
						p += 2;
						if (ms.Pattern[p] != '[')
						{
							lua.L_Error("missing '[' after '%f' in pattern");
						}
						int num = ClassEnd(ms, p);
						char c = ((s != ms.SrcInit) ? ms.Src[s - 1] : '\0');
						if (MatchBreaketClass(ms, c, p, num - 1) || !MatchBreaketClass(ms, ms.Src[s], p, num - 1))
						{
							return -1;
						}
						p = num;
						continue;
					}
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
						s = MatchCapture(ms, s, ms.Pattern[p + 1]);
						if (s == -1)
						{
							return -1;
						}
						p += 2;
						continue;
					}
					break;
				}
				int num2 = ClassEnd(ms, p);
				bool flag = s < ms.SrcEnd && SingleMatch(ms, ms.Src[s], p, num2);
				if (num2 < ms.PatternEnd)
				{
					switch (ms.Pattern[num2])
					{
					case '?':
						if (flag)
						{
							int num3 = Match(ms, s + 1, num2 + 1);
							if (num3 != -1)
							{
								return num3;
							}
						}
						p = num2 + 1;
						continue;
					case '*':
						return MaxExpand(ms, s, p, num2);
					case '+':
						return (!flag) ? (-1) : MaxExpand(ms, s + 1, p, num2);
					case '-':
						return MinExpand(ms, s, p, num2);
					}
				}
				if (!flag)
				{
					break;
				}
				s++;
				p = num2;
			}
			return -1;
		}

		private static void PushOneCapture(MatchState ms, int i, int start, int end)
		{
			ILuaState lua = ms.Lua;
			if (i >= ms.Level)
			{
				if (i == 0)
				{
					lua.PushString(ms.Src.Substring(start, end - start));
				}
				else
				{
					lua.L_Error("invalid capture index");
				}
				return;
			}
			int len = ms.Capture[i].Len;
			if (len == -1)
			{
				lua.L_Error("unfinished capture");
			}
			if (len == -2)
			{
				lua.PushInteger(ms.Capture[i].Init - ms.SrcInit + 1);
			}
			else
			{
				lua.PushString(ms.Src.Substring(ms.Capture[i].Init, len));
			}
		}

		private static int PushCaptures(ILuaState lua, MatchState ms, int spos, int epos)
		{
			int num = ((ms.Level == 0 && spos >= 0) ? 1 : ms.Level);
			lua.L_CheckStack(num, "too many captures");
			for (int i = 0; i < num; i++)
			{
				PushOneCapture(ms, i, spos, epos);
			}
			return num;
		}

		private static bool NoSpecials(string pattern)
		{
			return pattern.IndexOfAny(SPECIALS) == -1;
		}

		private static int StrFindAux(ILuaState lua, bool find)
		{
			string text = lua.L_CheckString(1);
			string text2 = lua.L_CheckString(2);
			int num = PosRelative(lua.L_OptInt(3, 1), text.Length);
			if (num < 1)
			{
				num = 1;
			}
			else if (num > text.Length + 1)
			{
				lua.PushNil();
				return 1;
			}
			if (find && (lua.ToBoolean(4) || NoSpecials(text2)))
			{
				int num2 = text.IndexOf(text2, num - 1);
				if (num2 >= 0)
				{
					lua.PushInteger(num2 + 1);
					lua.PushInteger(num2 + text2.Length);
					return 2;
				}
			}
			else
			{
				int num3 = num - 1;
				int num4 = 0;
				bool flag = text2[num4] == '^';
				if (flag)
				{
					num4++;
				}
				MatchState matchState = new MatchState();
				matchState.Lua = lua;
				matchState.Src = text;
				matchState.SrcInit = num3;
				matchState.SrcEnd = text.Length;
				matchState.Pattern = text2;
				matchState.PatternEnd = text2.Length;
				do
				{
					matchState.Level = 0;
					int num5 = Match(matchState, num3, num4);
					if (num5 != -1)
					{
						if (find)
						{
							lua.PushInteger(num3 + 1);
							lua.PushInteger(num5);
							return PushCaptures(lua, matchState, -1, 0) + 2;
						}
						return PushCaptures(lua, matchState, num3, num5);
					}
				}
				while (num3++ < matchState.SrcEnd && !flag);
			}
			lua.PushNil();
			return 1;
		}

		private static int Str_Find(ILuaState lua)
		{
			return StrFindAux(lua, true);
		}

		private static int ScanFormat(ILuaState lua, string format, int s, out string form)
		{
			int i;
			for (i = s; i < format.Length && format[i] != 0 && "-+ #0".IndexOf(format[i]) != -1; i++)
			{
			}
			if (i - s > "-+ #0".Length)
			{
				lua.L_Error("invalid format (repeat flags)");
			}
			if (char.IsDigit(format[i]))
			{
				i++;
			}
			if (char.IsDigit(format[i]))
			{
				i++;
			}
			if (format[i] == '.')
			{
				i++;
				if (char.IsDigit(format[i]))
				{
					i++;
				}
				if (char.IsDigit(format[i]))
				{
					i++;
				}
			}
			if (char.IsDigit(format[i]))
			{
				lua.L_Error("invalid format (width of precision too long)");
			}
			form = "%" + format.Substring(s, i - s + 1);
			return i;
		}

		private static int Str_Format(ILuaState lua)
		{
			int top = lua.GetTop();
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			string text = lua.L_CheckString(num);
			int num2 = 0;
			int length = text.Length;
			while (num2 < length)
			{
				if (text[num2] != '%')
				{
					stringBuilder.Append(text[num2++]);
					continue;
				}
				if (text[++num2] == '%')
				{
					stringBuilder.Append(text[num2++]);
					continue;
				}
				if (++num > top)
				{
					lua.L_ArgError(num, "no value");
				}
				string form;
				num2 = ScanFormat(lua, text, num2, out form);
				switch (text[num2++])
				{
				case 'c':
					stringBuilder.Append((char)lua.L_CheckInteger(num));
					break;
				case 'd':
				case 'i':
					stringBuilder.Append(lua.L_CheckInteger(num).ToString());
					break;
				case 'u':
				{
					int num6 = lua.L_CheckInteger(num);
					lua.L_ArgCheck(num6 >= 0, num, "not a non-negative number is proper range");
					stringBuilder.Append(num6.ToString());
					break;
				}
				case 'o':
				{
					int num5 = lua.L_CheckInteger(num);
					lua.L_ArgCheck(num5 >= 0, num, "not a non-negative number is proper range");
					stringBuilder.Append(Convert.ToString(num5, 8));
					break;
				}
				case 'x':
				{
					int num4 = lua.L_CheckInteger(num);
					lua.L_ArgCheck(num4 >= 0, num, "not a non-negative number is proper range");
					stringBuilder.AppendFormat("{0:x}", num4);
					break;
				}
				case 'X':
				{
					int num3 = lua.L_CheckInteger(num);
					lua.L_ArgCheck(num3 >= 0, num, "not a non-negative number is proper range");
					stringBuilder.AppendFormat("{0:X}", num3);
					break;
				}
				case 'E':
				case 'e':
					stringBuilder.AppendFormat("{0:E}", lua.L_CheckNumber(num));
					break;
				case 'f':
					stringBuilder.AppendFormat("{0:F}", lua.L_CheckNumber(num));
					break;
				case 'G':
				case 'g':
					stringBuilder.AppendFormat("{0:G}", lua.L_CheckNumber(num));
					break;
				case 'q':
					AddQuoted(lua, stringBuilder, num);
					break;
				case 's':
					stringBuilder.Append(lua.L_CheckString(num));
					break;
				default:
					return lua.L_Error("invalid option '{0}' to 'format'", text[num2 - 1]);
				}
			}
			lua.PushString(stringBuilder.ToString());
			return 1;
		}

		private static void AddQuoted(ILuaState lua, StringBuilder sb, int arg)
		{
			string text = lua.L_CheckString(arg);
			sb.Append('"');
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				switch (c)
				{
				case '\n':
				case '"':
				case '\\':
					sb.Append('\\').Append(c);
					break;
				default:
					if (!char.IsControl(c))
					{
						sb.Append(c);
						break;
					}
					goto case '\0';
				case '\0':
					if (i + 1 >= text.Length || !char.IsDigit(text[i + 1]))
					{
						sb.AppendFormat("\\{0:D}", (int)c);
					}
					else
					{
						sb.AppendFormat("\\{0:D3}", (int)c);
					}
					break;
				}
			}
			sb.Append('"');
		}

		private static int GmatchAux(ILuaState lua)
		{
			MatchState matchState = new MatchState();
			string text = lua.ToString(lua.UpvalueIndex(1));
			string text2 = lua.ToString(lua.UpvalueIndex(2));
			matchState.Lua = lua;
			matchState.Src = text;
			matchState.SrcInit = 0;
			matchState.SrcEnd = text.Length;
			matchState.Pattern = text2;
			matchState.PatternEnd = text2.Length;
			for (int i = lua.ToInteger(lua.UpvalueIndex(3)); i <= matchState.SrcEnd; i++)
			{
				matchState.Level = 0;
				int num = Match(matchState, i, 0);
				if (num != -1)
				{
					int n = ((num != 0) ? num : (num + 1));
					lua.PushInteger(n);
					lua.Replace(lua.UpvalueIndex(3));
					return PushCaptures(lua, matchState, i, num);
				}
			}
			return 0;
		}

		private static int Str_Gmatch(ILuaState lua)
		{
			lua.L_CheckString(1);
			lua.L_CheckString(2);
			lua.SetTop(2);
			lua.PushInteger(0);
			lua.PushCSharpClosure(GmatchAux, 3);
			return 1;
		}

		private static void Add_S(MatchState ms, StringBuilder b, int s, int e)
		{
			string text = ms.Lua.ToString(3);
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] != '%')
				{
					b.Append(text[i]);
					continue;
				}
				i++;
				if (!char.IsDigit(text[i]))
				{
					b.Append(text[i]);
					continue;
				}
				if (text[i] == '0')
				{
					b.Append(ms.Src.Substring(s, e - s));
					continue;
				}
				PushOneCapture(ms, text[i] - 49, s, e);
				b.Append(ms.Lua.ToString(-1));
			}
		}

		private static void Add_Value(MatchState ms, StringBuilder b, int s, int e)
		{
			ILuaState lua = ms.Lua;
			switch (lua.Type(3))
			{
			case LuaType.LUA_TNUMBER:
			case LuaType.LUA_TSTRING:
				Add_S(ms, b, s, e);
				return;
			case LuaType.LUA_TFUNCTION:
			{
				lua.PushValue(3);
				int numArgs = PushCaptures(lua, ms, s, e);
				lua.Call(numArgs, 1);
				break;
			}
			case LuaType.LUA_TTABLE:
				PushOneCapture(ms, 0, s, e);
				lua.GetTable(3);
				break;
			}
			if (!lua.ToBoolean(-1))
			{
				lua.Pop(1);
				b.Append(ms.Src.Substring(s, e - s));
			}
			else if (!lua.IsString(-1))
			{
				lua.L_Error("invalid replacement value (a %s)", lua.L_TypeName(-1));
			}
			else
			{
				b.Append(lua.ToString(-1));
			}
		}

		private static int Str_Gsub(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			int length = text.Length;
			string text2 = lua.L_CheckString(2);
			LuaType luaType = lua.Type(3);
			int num = lua.L_OptInt(4, length + 1);
			int num2 = 0;
			if (text2[0] == '^')
			{
				text2 = text2.Substring(1);
				num2 = 1;
			}
			int num3 = 0;
			MatchState matchState = new MatchState();
			StringBuilder stringBuilder = new StringBuilder(length);
			lua.L_ArgCheck(luaType == LuaType.LUA_TNUMBER || luaType == LuaType.LUA_TSTRING || luaType == LuaType.LUA_TFUNCTION || luaType == LuaType.LUA_TTABLE, 3, "string/function/table expected");
			matchState.Lua = lua;
			matchState.Src = text;
			matchState.SrcInit = 0;
			matchState.SrcEnd = length;
			matchState.Pattern = text2;
			matchState.PatternEnd = text2.Length;
			int num4 = 0;
			while (num3 < num)
			{
				matchState.Level = 0;
				int num5 = Match(matchState, num4, 0);
				if (num5 != -1)
				{
					num3++;
					Add_Value(matchState, stringBuilder, num4, num5);
				}
				if (num5 != -1 && num5 > num4)
				{
					num4 = num5;
				}
				else
				{
					if (num4 >= matchState.SrcEnd)
					{
						break;
					}
					char value = text[num4];
					num4++;
					stringBuilder.Append(value);
				}
				if (num2 != 0)
				{
					break;
				}
			}
			stringBuilder.Append(text.Substring(num4, matchState.SrcEnd - num4));
			lua.PushString(stringBuilder.ToString());
			lua.PushInteger(num3);
			return 2;
		}

		private static int Str_Len(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			lua.PushInteger(text.Length);
			return 1;
		}

		private static int Str_Lower(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			lua.PushString(text.ToLower());
			return 1;
		}

		private static int Str_Match(ILuaState lua)
		{
			return StrFindAux(lua, false);
		}

		private static int Str_Rep(ILuaState lua)
		{
			throw new NotImplementedException();
		}

		private static int Str_Reverse(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			for (int num = text.Length - 1; num >= 0; num--)
			{
				stringBuilder.Append(text[num]);
			}
			lua.PushString(stringBuilder.ToString());
			return 1;
		}

		private static int Str_Sub(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			int num = PosRelative(lua.L_CheckInteger(2), text.Length);
			int num2 = PosRelative(lua.L_OptInt(3, -1), text.Length);
			if (num < 1)
			{
				num = 1;
			}
			if (num2 > text.Length)
			{
				num2 = text.Length;
			}
			if (num <= num2)
			{
				lua.PushString(text.Substring(num - 1, num2 - num + 1));
			}
			else
			{
				lua.PushString(string.Empty);
			}
			return 1;
		}

		private static int Str_Upper(ILuaState lua)
		{
			string text = lua.L_CheckString(1);
			lua.PushString(text.ToUpper());
			return 1;
		}
	}
}
