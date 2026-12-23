using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UEEngine;
using UnityEngine;

public class UEEditTextFile : UETextFile
{
	public enum MISS_OPT
	{
		THROW = 0,
		SKIP = 1,
		SETDEFAULT = 2,
		CLEAR_LINE = 3
	}

	private string mLineCache;

	public UEEditTextFile()
	{
	}

	public UEEditTextFile(Encoding encode)
		: base(encode)
	{
	}

	public override bool Open(string path, OPEN_MODE mode)
	{
		if (!base.Open(path, mode))
		{
			return false;
		}
		return true;
	}

	public override void Close()
	{
		ClearLineCache();
		base.Close();
	}

	private void WriteStr(StreamWriter sw, string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			sw.Write(str);
		}
	}

	private bool _IsSpace(char ch)
	{
		return ch == ' ' || ch == '\r' || ch == '\n' || ch == '\t';
	}

	private bool _IsSeperator(char ch)
	{
		return ch == ' ' || ch == ',' || ch == ':' || ch == '\r' || ch == '\n' || ch == '\t' || ch == ')' || ch == ']' || ch == '}';
	}

	private void SkipSpaces(StreamReader sr)
	{
		for (int num = sr.Peek(); num > -1; num = sr.Peek())
		{
			char ch = Convert.ToChar(num);
			if (!_IsSpace(ch))
			{
				break;
			}
			sr.Read();
		}
	}

	private void _SkipSeperator(StreamReader sr)
	{
		for (int num = sr.Peek(); num > -1; num = sr.Peek())
		{
			char ch = Convert.ToChar(num);
			if (!_IsSeperator(ch))
			{
				break;
			}
			sr.Read();
		}
	}

	private bool SkipCharacter(StreamReader sr, char ch)
	{
		int num = sr.Peek();
		if (num > -1 && (ushort)num == ch)
		{
			sr.Read();
			return true;
		}
		return false;
	}

	private string GetWord(StreamReader sr)
	{
		string text = string.Empty;
		_SkipSeperator(sr);
		for (int num = sr.Peek(); num > -1; num = sr.Peek())
		{
			char c = Convert.ToChar(num);
			if (_IsSeperator(c))
			{
				break;
			}
			text += c;
			sr.Read();
		}
		return text;
	}

	private void _SaveKey(StreamWriter sw, string key)
	{
		sw.Write(key + ": ");
	}

	private void LoadKey(StreamReader sr, string key)
	{
		SkipSpaces(sr);
		string word = GetWord(sr);
		if (word != key)
		{
			throw new Exception("LoadKey " + key + " Except with: " + word);
		}
		int num = sr.Read();
		if (num < 0 || (ushort)num != 58)
		{
			throw new Exception("LoadKey " + key + " Except miss \":\"");
		}
	}

	private T _ParseValue<T>(string str)
	{
		T result = default(T);
		if (string.IsNullOrEmpty(str))
		{
			return result;
		}
		if (typeof(T) == typeof(int))
		{
			int num = int.Parse(str);
			result = (T)(object)num;
		}
		else if (typeof(T) == typeof(uint))
		{
			uint num2 = uint.Parse(str);
			result = (T)(object)num2;
		}
		else if (typeof(T) == typeof(short))
		{
			short num3 = short.Parse(str);
			result = (T)(object)num3;
		}
		else if (typeof(T) == typeof(ushort))
		{
			ushort num4 = ushort.Parse(str);
			result = (T)(object)num4;
		}
		else if (typeof(T) == typeof(byte))
		{
			byte b = byte.Parse(str);
			result = (T)(object)b;
		}
		else if (typeof(T) == typeof(sbyte))
		{
			sbyte b2 = sbyte.Parse(str);
			result = (T)(object)b2;
		}
		else if (typeof(T) == typeof(char))
		{
			char c = char.Parse(str);
			result = (T)(object)c;
		}
		else if (typeof(T) == typeof(long))
		{
			long num5 = long.Parse(str);
			result = (T)(object)num5;
		}
		else if (typeof(T) == typeof(ulong))
		{
			ulong num6 = ulong.Parse(str);
			result = (T)(object)num6;
		}
		else if (typeof(T) == typeof(bool))
		{
			bool flag = bool.Parse(str);
			result = (T)(object)flag;
		}
		else if (typeof(T) == typeof(ulong))
		{
			ulong num7 = ulong.Parse(str);
			result = (T)(object)num7;
		}
		else if (typeof(T) == typeof(float))
		{
			float num8 = float.Parse(str);
			result = (T)(object)num8;
		}
		else if (typeof(T) == typeof(double))
		{
			double num9 = double.Parse(str);
			result = (T)(object)num9;
		}
		else if (typeof(T) == typeof(decimal))
		{
			decimal num10 = decimal.Parse(str);
			result = (T)(object)num10;
		}
		return result;
	}

	private bool _SaveValue<T>(StreamWriter sw, string key, T val)
	{
		_SaveKey(sw, key);
		sw.Write(val);
		return true;
	}

	private T _LoadValue<T>(StreamReader sr, string key)
	{
		T val = default(T);
		try
		{
			LoadKey(sr, key);
			return _ParseValue<T>(GetWord(sr));
		}
		catch (Exception)
		{
			throw;
		}
	}

	private StreamReader BuildCurLineReader()
	{
		if (string.IsNullOrEmpty(mLineCache))
		{
			mLineCache = base.Reader.ReadLine();
		}
		return new StreamReader(new MemoryStream(base.CurEncoding.GetBytes(mLineCache)), base.CurEncoding);
	}

	private void ClearLineCache()
	{
		mLineCache = string.Empty;
	}

	public bool SkipLine(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return true;
		}
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				LoadKey(sr, key);
			}
			ClearLineCache();
		}
		catch (Exception)
		{
		}
		return true;
	}

	public void SaveValueLine<T>(string key, T val)
	{
		base.Writer.WriteLine(key + ": " + val.ToString());
	}

	public T LoadValueLine<T>(string key, MISS_OPT opt = MISS_OPT.SKIP, T def = default(T))
	{
		T result = default(T);
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				result = _LoadValue<T>(sr, key);
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				result = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return result;
	}

	public void SaveValueListLine<T>(string key, List<T> lstVal)
	{
		if (lstVal == null)
		{
			return;
		}
		string text = key + ": ";
		text += '{';
		for (int i = 0; i < lstVal.Count; i++)
		{
			text += lstVal[i].ToString();
			if (i < lstVal.Count - 1)
			{
				text += ", ";
			}
		}
		text += "}";
		base.Writer.WriteLine(text);
	}

	public List<T> LoadValueListLine<T>(string key, MISS_OPT opt = MISS_OPT.SKIP, List<T> def = null)
	{
		List<T> list = new List<T>();
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				LoadKey(sr, key);
				SkipSpaces(sr);
				if (!SkipCharacter(sr, '{'))
				{
					throw new Exception(string.Format("LoadValueListLine {0} exception", key));
				}
				string word = GetWord(sr);
				while (!string.IsNullOrEmpty(word))
				{
					list.Add(_ParseValue<T>(word));
				}
				SkipSpaces(sr);
				if (!SkipCharacter(sr, '}'))
				{
					throw new Exception(string.Format("LoadValueListLine {0} exception", key));
				}
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				list = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return list;
	}

	public void SaveNeatLine(string line)
	{
		base.Writer.WriteLine(line);
	}

	public string LoadNeatLine()
	{
		string result = string.Empty;
		try
		{
			using (StreamReader streamReader = BuildCurLineReader())
			{
				result = streamReader.ReadLine();
			}
			ClearLineCache();
		}
		catch (Exception)
		{
		}
		return result;
	}

	public void SaveStrLine(string key, string val)
	{
		if (string.IsNullOrEmpty(key))
		{
			key = string.Empty;
		}
		if (string.IsNullOrEmpty(val))
		{
			val = string.Empty;
		}
		key = key.Replace("\n", string.Empty);
		val = val.Replace("\n", string.Empty);
		base.Writer.WriteLine(string.Format("{0}: \"{1}\"", key, val));
	}

	public string LoadStrLine(string key, MISS_OPT opt = MISS_OPT.SKIP, string def = "")
	{
		string text = string.Empty;
		try
		{
			using (StreamReader streamReader = BuildCurLineReader())
			{
				LoadKey(streamReader, key);
				SkipSpaces(streamReader);
				int num = streamReader.Read();
				if (num < 0 || (ushort)num != 34)
				{
					throw new Exception("LoadStrLine " + key + "Exception");
				}
				for (num = streamReader.Read(); num >= 0; num = streamReader.Read())
				{
					char c = (char)num;
					if (c == '"')
					{
						break;
					}
					text += c;
				}
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				text = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return text;
	}

	public void SaveVector3Line(string key, Vector3 vec)
	{
		string value = key + ": (" + vec.x + ", " + vec.y + ", " + vec.z + ")";
		base.Writer.WriteLine(value);
	}

	public Vector3 LoadVector3Line(string key, MISS_OPT opt = MISS_OPT.SKIP, Vector3 def = default(Vector3))
	{
		Vector3 result = default(Vector3);
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				LoadKey(sr, key);
				SkipSpaces(sr);
				SkipCharacter(sr, '(');
				result.x = float.Parse(GetWord(sr));
				result.y = float.Parse(GetWord(sr));
				result.z = float.Parse(GetWord(sr));
				SkipCharacter(sr, ')');
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				result = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return result;
	}

	public void SaveQuaternionLine(string key, Quaternion qua)
	{
		string value = key + ": (" + qua.x + ", " + qua.y + ", " + qua.z + ", " + qua.w + ")";
		base.Writer.WriteLine(value);
	}

	public Quaternion LoadQuaternionLine(string key, MISS_OPT opt = MISS_OPT.SKIP, Quaternion def = default(Quaternion))
	{
		Quaternion result = default(Quaternion);
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				LoadKey(sr, key);
				SkipSpaces(sr);
				SkipCharacter(sr, '(');
				result.x = float.Parse(GetWord(sr));
				result.y = float.Parse(GetWord(sr));
				result.z = float.Parse(GetWord(sr));
				result.w = float.Parse(GetWord(sr));
				SkipCharacter(sr, ')');
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				result = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return result;
	}

	public void SaveColorLine(string key, Color col)
	{
		string value = key + ": (" + col.r + ", " + col.g + ", " + col.b + ", " + col.a + ")";
		base.Writer.WriteLine(value);
	}

	public Color LoadColoerLine(string key, MISS_OPT opt = MISS_OPT.SKIP, Color def = default(Color))
	{
		Color result = default(Color);
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				LoadKey(sr, key);
				SkipSpaces(sr);
				SkipCharacter(sr, '(');
				result.r = float.Parse(GetWord(sr));
				result.g = float.Parse(GetWord(sr));
				result.b = float.Parse(GetWord(sr));
				result.a = float.Parse(GetWord(sr));
				SkipCharacter(sr, ')');
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				result = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return result;
	}

	public void SaveDateLine(string key, DateTime date)
	{
		string value = key + ": " + date.Year + "," + date.Month + "," + date.Day + " " + date.Hour + ":" + date.Minute + ":" + date.Second;
		base.Writer.WriteLine(value);
	}

	public DateTime LoadDateLine(string key, MISS_OPT opt = MISS_OPT.SKIP, DateTime def = default(DateTime))
	{
		DateTime result = default(DateTime);
		try
		{
			using (StreamReader sr = BuildCurLineReader())
			{
				LoadKey(sr, key);
				SkipSpaces(sr);
				int year = int.Parse(GetWord(sr));
				int month = int.Parse(GetWord(sr));
				int day = int.Parse(GetWord(sr));
				int hour = int.Parse(GetWord(sr));
				int minute = int.Parse(GetWord(sr));
				int second = int.Parse(GetWord(sr));
				result = new DateTime(year, month, day, hour, minute, second);
			}
			ClearLineCache();
		}
		catch (Exception)
		{
			switch (opt)
			{
			case MISS_OPT.THROW:
				throw;
			case MISS_OPT.SETDEFAULT:
				result = def;
				break;
			case MISS_OPT.CLEAR_LINE:
				ClearLineCache();
				break;
			}
		}
		return result;
	}

	public static T ParseValueByStr<T>(string str)
	{
		T result = default(T);
		if (string.IsNullOrEmpty(str))
		{
			return result;
		}
		if (typeof(T) == typeof(int))
		{
			int num = int.Parse(str);
			result = (T)(object)num;
		}
		else if (typeof(T) == typeof(uint))
		{
			uint num2 = uint.Parse(str);
			result = (T)(object)num2;
		}
		else if (typeof(T) == typeof(short))
		{
			short num3 = short.Parse(str);
			result = (T)(object)num3;
		}
		else if (typeof(T) == typeof(ushort))
		{
			ushort num4 = ushort.Parse(str);
			result = (T)(object)num4;
		}
		else if (typeof(T) == typeof(byte))
		{
			byte b = byte.Parse(str);
			result = (T)(object)b;
		}
		else if (typeof(T) == typeof(sbyte))
		{
			sbyte b2 = sbyte.Parse(str);
			result = (T)(object)b2;
		}
		else if (typeof(T) == typeof(char))
		{
			char c = char.Parse(str);
			result = (T)(object)c;
		}
		else if (typeof(T) == typeof(long))
		{
			long num5 = long.Parse(str);
			result = (T)(object)num5;
		}
		else if (typeof(T) == typeof(ulong))
		{
			ulong num6 = ulong.Parse(str);
			result = (T)(object)num6;
		}
		else if (typeof(T) == typeof(bool))
		{
			bool flag = bool.Parse(str);
			result = (T)(object)flag;
		}
		else if (typeof(T) == typeof(ulong))
		{
			ulong num7 = ulong.Parse(str);
			result = (T)(object)num7;
		}
		else if (typeof(T) == typeof(float))
		{
			float num8 = float.Parse(str);
			result = (T)(object)num8;
		}
		else if (typeof(T) == typeof(double))
		{
			double num9 = double.Parse(str);
			result = (T)(object)num9;
		}
		else if (typeof(T) == typeof(decimal))
		{
			decimal num10 = decimal.Parse(str);
			result = (T)(object)num10;
		}
		return result;
	}
}
