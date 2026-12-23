using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace fastJSON
{
	internal sealed class JsonParser
	{
		private enum Token
		{
			Colon = 4,
			Comma = 5,
			Curly_Close = 1,
			Curly_Open = 0,
			False = 9,
			None = -1,
			Null = 10,
			Number = 7,
			Squared_Close = 3,
			Squared_Open = 2,
			String = 6,
			True = 8
		}

		private bool _ignorecase;

		private int index;

		private readonly string json;

		private Token lookAheadToken = Token.None;

		private readonly StringBuilder s = new StringBuilder();

		internal JsonParser(string json, bool ignorecase)
		{
			this.json = json;
			_ignorecase = ignorecase;
		}

		private void ConsumeToken()
		{
			lookAheadToken = Token.None;
		}

		private long CreateLong(string s)
		{
			long num = 0L;
			bool flag = false;
			foreach (char c in s)
			{
				switch (c)
				{
				case '-':
					flag = true;
					break;
				case '+':
					flag = false;
					break;
				default:
					num *= 10;
					num += c - 48;
					break;
				}
			}
			if (!flag)
			{
				return num;
			}
			return -num;
		}

		public object Decode()
		{
			return ParseValue();
		}

		private Token LookAhead()
		{
			if (lookAheadToken != Token.None)
			{
				return lookAheadToken;
			}
			return lookAheadToken = NextTokenCore();
		}

		private Token NextToken()
		{
			Token result = ((lookAheadToken == Token.None) ? NextTokenCore() : lookAheadToken);
			lookAheadToken = Token.None;
			return result;
		}

		private Token NextTokenCore()
		{
			do
			{
				switch (json[index])
				{
				case '\t':
				case '\n':
				case '\r':
				case ' ':
					continue;
				}
				break;
			}
			while (++index < json.Length);
			if (index == json.Length)
			{
				throw new Exception("Reached end of string unexpectedly");
			}
			char c = json[index];
			index++;
			switch (c)
			{
			case '{':
				return Token.Curly_Open;
			case '}':
				return Token.Curly_Close;
			case 't':
				if (json.Length - index < 3 || json[index] != 'r' || json[index + 1] != 'u' || json[index + 2] != 'e')
				{
					break;
				}
				index += 3;
				return Token.True;
			case 'n':
				if (json.Length - index >= 3 && json[index] == 'u' && json[index + 1] == 'l' && json[index + 2] == 'l')
				{
					index += 3;
					return Token.Null;
				}
				break;
			case '"':
				return Token.String;
			case '+':
			case '-':
			case '.':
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
				return Token.Number;
			case ',':
				return Token.Comma;
			case ':':
				return Token.Colon;
			case '[':
				return Token.Squared_Open;
			case ']':
				return Token.Squared_Close;
			case 'f':
				if (json.Length - index < 4 || json[index] != 'a' || json[index + 1] != 'l' || json[index + 2] != 's' || json[index + 3] != 'e')
				{
					break;
				}
				index += 4;
				return Token.False;
			}
			throw new Exception("Could not find token at index " + --index);
		}

		private List<object> ParseArray()
		{
			List<object> list = new List<object>();
			ConsumeToken();
			while (true)
			{
				switch (LookAhead())
				{
				case Token.Squared_Close:
					ConsumeToken();
					return list;
				case Token.Comma:
					ConsumeToken();
					break;
				default:
					list.Add(ParseValue());
					break;
				}
			}
		}

		private object ParseNumber()
		{
			ConsumeToken();
			int num = index - 1;
			bool flag = false;
			while (index != json.Length)
			{
				char c = json[index];
				if ((c < '0' || c > '9') && c != '.' && c != '-' && c != '+' && c != 'e' && c != 'E')
				{
					break;
				}
				if (c == '.' || c == 'e' || c == 'E')
				{
					flag = true;
				}
				if (++index == json.Length)
				{
					break;
				}
			}
			if (flag)
			{
				return double.Parse(json.Substring(num, index - num), NumberFormatInfo.InvariantInfo);
			}
			long num2;
			return JSON.CreateLong(out num2, json, num, index - num);
		}

		private Dictionary<string, object> ParseObject()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			ConsumeToken();
			while (true)
			{
				switch (LookAhead())
				{
				case Token.Comma:
					ConsumeToken();
					continue;
				case Token.Curly_Close:
					ConsumeToken();
					return dictionary;
				}
				string text = ParseString();
				if (_ignorecase)
				{
					text = text.ToLower();
				}
				if (NextToken() != Token.Colon)
				{
					throw new Exception("Expected colon at index " + index);
				}
				object value = ParseValue();
				dictionary[text] = value;
			}
		}

		private uint ParseSingleChar(char c1, uint multipliyer)
		{
			uint result = 0u;
			if (c1 >= '0' && c1 <= '9')
			{
				return (uint)(c1 - 48) * multipliyer;
			}
			if (c1 >= 'A' && c1 <= 'F')
			{
				return (uint)((c1 - 65 + 10) * multipliyer);
			}
			if (c1 >= 'a' && c1 <= 'f')
			{
				result = (uint)((c1 - 97 + 10) * multipliyer);
			}
			return result;
		}

		private string ParseString()
		{
			ConsumeToken();
			s.Length = 0;
			int num = -1;
			while (index < json.Length)
			{
				switch (json[index++])
				{
				case '"':
					if (num != -1)
					{
						if (s.Length == 0)
						{
							return json.Substring(num, index - num - 1);
						}
						s.Append(json, num, index - num - 1);
					}
					return s.ToString();
				default:
					if (num == -1)
					{
						num = index - 1;
					}
					continue;
				case '\\':
					break;
				}
				if (index == json.Length)
				{
					break;
				}
				if (num != -1)
				{
					s.Append(json, num, index - num - 1);
					num = -1;
				}
				switch (json[index++])
				{
				case 'r':
					s.Append('\r');
					break;
				case 't':
					s.Append('\t');
					break;
				case 'u':
				{
					int num2 = json.Length - index;
					if (num2 >= 4)
					{
						uint num3 = ParseUnicode(json[index], json[index + 1], json[index + 2], json[index + 3]);
						s.Append((char)num3);
						index += 4;
					}
					break;
				}
				case 'n':
					s.Append('\n');
					break;
				case '"':
					s.Append('"');
					break;
				case '\\':
					s.Append('\\');
					break;
				case '/':
					s.Append('/');
					break;
				case 'b':
					s.Append('\b');
					break;
				case 'f':
					s.Append('\f');
					break;
				}
			}
			throw new Exception("Unexpectedly reached end of string");
		}

		private uint ParseUnicode(char c1, char c2, char c3, char c4)
		{
			uint num = ParseSingleChar(c1, 4096u);
			uint num2 = ParseSingleChar(c2, 256u);
			uint num3 = ParseSingleChar(c3, 16u);
			uint num4 = ParseSingleChar(c4, 1u);
			return num + num2 + num3 + num4;
		}

		private object ParseValue()
		{
			switch (LookAhead())
			{
			case Token.Curly_Open:
				return ParseObject();
			case Token.Squared_Open:
				return ParseArray();
			case Token.String:
				return ParseString();
			case Token.Number:
				return ParseNumber();
			case Token.True:
				ConsumeToken();
				return true;
			case Token.False:
				ConsumeToken();
				return false;
			case Token.Null:
				ConsumeToken();
				return null;
			default:
				throw new Exception("Unrecognized token at index" + index);
			}
		}
	}
}
