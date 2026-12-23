using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace UniLua
{
	public class LLex
	{
		public const char EOZ = '\uffff';

		private LuaState Lua;

		private int Current;

		public int LineNumber;

		public int LastLine;

		private ILoadInfo LoadInfo;

		public string Source;

		public Token Token;

		private Token LookAhead;

		private StringBuilder _Saved;

		private static Dictionary<string, TK> ReservedWordDict;

		private StringBuilder Saved
		{
			get
			{
				if (_Saved == null)
				{
					_Saved = new StringBuilder();
				}
				return _Saved;
			}
		}

		static LLex()
		{
			ReservedWordDict = new Dictionary<string, TK>();
			ReservedWordDict.Add("and", TK.AND);
			ReservedWordDict.Add("break", TK.BREAK);
			ReservedWordDict.Add("do", TK.DO);
			ReservedWordDict.Add("else", TK.ELSE);
			ReservedWordDict.Add("elseif", TK.ELSEIF);
			ReservedWordDict.Add("end", TK.END);
			ReservedWordDict.Add("false", TK.FALSE);
			ReservedWordDict.Add("for", TK.FOR);
			ReservedWordDict.Add("function", TK.FUNCTION);
			ReservedWordDict.Add("goto", TK.GOTO);
			ReservedWordDict.Add("if", TK.IF);
			ReservedWordDict.Add("in", TK.IN);
			ReservedWordDict.Add("local", TK.LOCAL);
			ReservedWordDict.Add("nil", TK.NIL);
			ReservedWordDict.Add("not", TK.NOT);
			ReservedWordDict.Add("or", TK.OR);
			ReservedWordDict.Add("repeat", TK.REPEAT);
			ReservedWordDict.Add("return", TK.RETURN);
			ReservedWordDict.Add("then", TK.THEN);
			ReservedWordDict.Add("true", TK.TRUE);
			ReservedWordDict.Add("until", TK.UNTIL);
			ReservedWordDict.Add("while", TK.WHILE);
		}

		public LLex(ILuaState lua, ILoadInfo loadinfo, string name)
		{
			Lua = (LuaState)lua;
			LoadInfo = loadinfo;
			LineNumber = 1;
			LastLine = 1;
			Token = null;
			LookAhead = null;
			_Saved = null;
			Source = name;
			_Next();
		}

		public void Next()
		{
			LastLine = LineNumber;
			if (LookAhead != null)
			{
				Token = LookAhead;
				LookAhead = null;
			}
			else
			{
				Token = _Lex();
			}
		}

		public Token GetLookAhead()
		{
			Utl.Assert(LookAhead == null);
			LookAhead = _Lex();
			return LookAhead;
		}

		private void _Next()
		{
			int num = LoadInfo.ReadByte();
			Current = ((num != -1) ? num : 65535);
		}

		private void _SaveAndNext()
		{
			Saved.Append((char)Current);
			_Next();
		}

		private void _Save(char c)
		{
			Saved.Append(c);
		}

		private string _GetSavedString()
		{
			return Saved.ToString();
		}

		private void _ClearSaved()
		{
			_Saved = null;
		}

		private bool _CurrentIsNewLine()
		{
			return Current == 10 || Current == 13;
		}

		private bool _CurrentIsDigit()
		{
			return char.IsDigit((char)Current);
		}

		private bool _CurrentIsXDigit()
		{
			return _CurrentIsDigit() || (65 <= Current && Current <= 70) || (97 <= Current && Current <= 102);
		}

		private bool _CurrentIsSpace()
		{
			return char.IsWhiteSpace((char)Current);
		}

		private bool _CurrentIsAlpha()
		{
			return char.IsLetter((char)Current);
		}

		private bool _IsReserved(string identifier, out TK type)
		{
			return ReservedWordDict.TryGetValue(identifier, out type);
		}

		public bool IsReservedWord(string name)
		{
			return ReservedWordDict.ContainsKey(name);
		}

		private void _IncLineNumber()
		{
			int current = Current;
			_Next();
			if (_CurrentIsNewLine() && Current != current)
			{
				_Next();
			}
			if (++LineNumber >= int.MaxValue)
			{
				_Error("chunk has too many lines");
			}
		}

		private string _ReadLongString(int sep)
		{
			_SaveAndNext();
			if (_CurrentIsNewLine())
			{
				_IncLineNumber();
			}
			while (true)
			{
				switch (Current)
				{
				case 65535:
					_LexError(_GetSavedString(), "unfinished long string/comment", 289);
					break;
				case 91:
					if (_SkipSep() == sep)
					{
						_SaveAndNext();
						if (sep == 0)
						{
							_LexError(_GetSavedString(), "nesting of [[...]] is deprecated", 289);
						}
					}
					break;
				case 93:
					if (_SkipSep() == sep)
					{
						_SaveAndNext();
						string text = _GetSavedString();
						return text.Substring(2 + sep, text.Length - 2 * (2 + sep));
					}
					break;
				case 10:
				case 13:
					_Save('\n');
					_IncLineNumber();
					break;
				default:
					_SaveAndNext();
					break;
				}
			}
		}

		private void _EscapeError(string info, string msg)
		{
			_LexError("\\" + info, msg, 287);
		}

		private byte _ReadHexEscape()
		{
			int num = 0;
			char[] array = new char[3] { 'x', '\0', '\0' };
			for (int i = 1; i < 3; i++)
			{
				_Next();
				array[i] = (char)Current;
				if (!_CurrentIsXDigit())
				{
					_EscapeError(new string(array, 0, i + 1), "hexadecimal digit expected");
				}
				num = (num << 4) + int.Parse(Current.ToString(), NumberStyles.HexNumber);
			}
			return (byte)num;
		}

		private byte _ReadDecEscape()
		{
			int num = 0;
			char[] array = new char[3];
			int num2 = 0;
			for (num2 = 0; num2 < 3; num2++)
			{
				if (!_CurrentIsDigit())
				{
					break;
				}
				array[num2] = (char)Current;
				num = num * 10 + Current - 48;
				_Next();
			}
			if (num > 255)
			{
				_EscapeError(new string(array, 0, num2), "decimal escape too large");
			}
			return (byte)num;
		}

		private string _ReadString()
		{
			int current = Current;
			_Next();
			while (Current != current)
			{
				switch (Current)
				{
				case 65535:
					_Error("unfinished string");
					break;
				case 10:
				case 13:
					_Error("unfinished string");
					break;
				case 92:
				{
					_Next();
					byte b;
					switch (Current)
					{
					case 97:
						b = 7;
						break;
					case 98:
						b = 8;
						break;
					case 102:
						b = 12;
						break;
					case 110:
						b = 10;
						break;
					case 114:
						b = 13;
						break;
					case 116:
						b = 9;
						break;
					case 118:
						b = 11;
						break;
					case 120:
						b = _ReadHexEscape();
						break;
					case 10:
					case 13:
						_Save('\n');
						_IncLineNumber();
						goto end_IL_001d;
					case 34:
					case 39:
					case 92:
						b = (byte)Current;
						break;
					case 122:
						_Next();
						while (_CurrentIsSpace())
						{
							if (_CurrentIsNewLine())
							{
								_IncLineNumber();
							}
							else
							{
								_Next();
							}
						}
						goto end_IL_001d;
					default:
						if (!_CurrentIsDigit())
						{
							_EscapeError(Current.ToString(), "invalid escape sequence");
						}
						b = _ReadDecEscape();
						_Save((char)b);
						goto end_IL_001d;
					case 65535:
						goto end_IL_001d;
					}
					_Save((char)b);
					_Next();
					break;
				}
				default:
					{
						_SaveAndNext();
						break;
					}
					end_IL_001d:
					break;
				}
			}
			_Next();
			return _GetSavedString();
		}

		private double _ReadNumber()
		{
			char[] array = new char[2] { 'E', 'e' };
			Utl.Assert(_CurrentIsDigit());
			int current = Current;
			_SaveAndNext();
			if (current == 48 && (Current == 88 || Current == 120))
			{
				array = new char[2] { 'P', 'p' };
				_SaveAndNext();
			}
			while (true)
			{
				if (Current == array[0] || Current == array[1])
				{
					_SaveAndNext();
					if (Current == 43 || Current == 45)
					{
						_SaveAndNext();
					}
				}
				if (_CurrentIsXDigit() || Current == 46)
				{
					_SaveAndNext();
					continue;
				}
				break;
			}
			string text = _GetSavedString();
			double result;
			if (LuaState.O_Str2Decimal(text, out result))
			{
				return result;
			}
			_Error("malformed number: " + text);
			return 0.0;
		}

		private void _Error(string error)
		{
			Lua.O_PushString(string.Format("{0}:{1}: {2}", Source, LineNumber, error));
			Lua.D_Throw(ThreadStatus.LUA_ERRSYNTAX);
		}

		private void _LexError(string info, string msg, int tokenType)
		{
			_Error(msg + ":" + info);
		}

		public void SyntaxError(string msg)
		{
			_Error(msg);
		}

		private int _SkipSep()
		{
			int num = 0;
			int current = Current;
			_SaveAndNext();
			while (Current == 61)
			{
				_SaveAndNext();
				num++;
			}
			return (Current != current) ? (-num - 1) : num;
		}

		private Token _Lex()
		{
			_ClearSaved();
			while (true)
			{
				switch (Current)
				{
				case 10:
				case 13:
					_IncLineNumber();
					continue;
				case 45:
					_Next();
					if (Current != 45)
					{
						return new LiteralToken(45);
					}
					_Next();
					if (Current == 91)
					{
						int num2 = _SkipSep();
						_ClearSaved();
						if (num2 >= 0)
						{
							_ReadLongString(num2);
							_ClearSaved();
							continue;
						}
					}
					while (!_CurrentIsNewLine() && Current != 65535)
					{
						_Next();
					}
					continue;
				case 91:
				{
					int num = _SkipSep();
					if (num >= 0)
					{
						string seminfo = _ReadLongString(num);
						return new StringToken(seminfo);
					}
					if (num == -1)
					{
						return new LiteralToken(91);
					}
					_Error("invalid long string delimiter");
					continue;
				}
				case 61:
					_Next();
					if (Current != 61)
					{
						return new LiteralToken(61);
					}
					_Next();
					return new TypedToken(TK.EQ);
				case 60:
					_Next();
					if (Current != 61)
					{
						return new LiteralToken(60);
					}
					_Next();
					return new TypedToken(TK.LE);
				case 62:
					_Next();
					if (Current != 61)
					{
						return new LiteralToken(62);
					}
					_Next();
					return new TypedToken(TK.GE);
				case 126:
					_Next();
					if (Current != 61)
					{
						return new LiteralToken(126);
					}
					_Next();
					return new TypedToken(TK.NE);
				case 58:
					_Next();
					if (Current != 58)
					{
						return new LiteralToken(58);
					}
					_Next();
					return new TypedToken(TK.DBCOLON);
				case 34:
				case 39:
					return new StringToken(_ReadString());
				case 46:
					_SaveAndNext();
					if (Current == 46)
					{
						_SaveAndNext();
						if (Current == 46)
						{
							_SaveAndNext();
							return new TypedToken(TK.DOTS);
						}
						return new TypedToken(TK.CONCAT);
					}
					if (!_CurrentIsDigit())
					{
						return new LiteralToken(46);
					}
					return new NumberToken(_ReadNumber());
				case 65535:
					return new TypedToken(TK.EOS);
				}
				if (_CurrentIsSpace())
				{
					_Next();
					continue;
				}
				if (_CurrentIsDigit())
				{
					return new NumberToken(_ReadNumber());
				}
				if (_CurrentIsAlpha() || Current == 95)
				{
					do
					{
						_SaveAndNext();
					}
					while (_CurrentIsAlpha() || _CurrentIsDigit() || Current == 95);
					string text = _GetSavedString();
					TK type;
					if (_IsReserved(text, out type))
					{
						return new TypedToken(type);
					}
					return new NameToken(text);
				}
				int current = Current;
				_Next();
				return new LiteralToken(current);
			}
		}
	}
}
