using System;
using System.Text;

namespace GNET.Common
{
	public class Octets : ICloneable, IComparable
	{
		private static readonly int DEFAULT_SIZE = 128;

		private static Encoding DEFAULT_CHARSET = Encoding.GetEncoding("ISO-8859-1");

		public byte[] buffer;

		private int count;

		public Octets()
		{
			reserve(DEFAULT_SIZE);
		}

		public Octets(int size)
		{
			reserve(size);
		}

		public Octets(Octets rhs)
		{
			replace(rhs);
		}

		public Octets(byte[] rhs)
		{
			replace(rhs);
		}

		public Octets(string str)
		{
			replace(DEFAULT_CHARSET.GetBytes(str));
		}

		private Octets(byte[] bytes, int length)
		{
			buffer = bytes;
			count = length;
		}

		public Octets(byte[] rhs, int pos, int size)
		{
			replace(rhs, pos, size);
		}

		public Octets(Octets rhs, int pos, int size)
		{
			replace(rhs, pos, size);
		}

		private byte[] roundup(int size)
		{
			int num = 16;
			while (size > num)
			{
				num <<= 1;
			}
			return new byte[num];
		}

		public void reserve(int size)
		{
			if (buffer == null)
			{
				buffer = roundup(size);
			}
			else if (size > buffer.Length)
			{
				byte[] destinationArray = roundup(size);
				Array.Copy(buffer, 0, destinationArray, 0, count);
				buffer = destinationArray;
			}
		}

		public Octets replace(byte[] data, int pos, int size)
		{
			reserve(size);
			Array.Copy(data, pos, buffer, 0, size);
			count = size;
			return this;
		}

		public Octets replace(Octets data, int pos, int size)
		{
			return replace(data.buffer, pos, size);
		}

		public Octets replace(byte[] data)
		{
			return replace(data, 0, data.Length);
		}

		public Octets replace(Octets data)
		{
			return replace(data.buffer, 0, data.count);
		}

		public static Octets wrap(byte[] bytes, int length)
		{
			return new Octets(bytes, length);
		}

		public static Octets wrap(byte[] bytes)
		{
			return wrap(bytes, bytes.Length);
		}

		public static Octets wrap(string str, string encoding)
		{
			try
			{
				return wrap(Encoding.GetEncoding(encoding).GetBytes(str));
			}
			catch (ArgumentException ex)
			{
				throw ex;
			}
		}

		public Octets resize(int size)
		{
			reserve(size);
			count = size;
			return this;
		}

		public int size()
		{
			return count;
		}

		public int capacity()
		{
			return buffer.Length;
		}

		public Octets clear()
		{
			count = 0;
			return this;
		}

		public Octets swap(Octets rhs)
		{
			int num = count;
			count = rhs.count;
			rhs.count = num;
			byte[] array = rhs.buffer;
			rhs.buffer = buffer;
			buffer = array;
			return this;
		}

		public Octets push_back(byte data)
		{
			reserve(count + 1);
			buffer[count++] = data;
			return this;
		}

		public Octets erase(int from, int to)
		{
			Array.Copy(buffer, to, buffer, from, count - to);
			count -= to - from;
			return this;
		}

		public Octets insert(int from, byte[] data, int pos, int size)
		{
			reserve(count + size);
			Array.Copy(buffer, from, buffer, from + size, count - from);
			Array.Copy(data, pos, buffer, from, size);
			count += size;
			return this;
		}

		public Octets insert(int from, Octets data, int pos, int size)
		{
			return insert(from, data.buffer, pos, size);
		}

		public Octets insert(int from, byte[] data)
		{
			return insert(from, data, 0, data.Length);
		}

		public Octets insert(int from, Octets data)
		{
			return insert(from, data.buffer, 0, data.size());
		}

		public object Clone()
		{
			return new Octets(this);
		}

		public int CompareTo(Octets rhs)
		{
			if (rhs == null)
			{
				return 1;
			}
			int num = count - rhs.count;
			if (num != 0)
			{
				return num;
			}
			byte[] array = buffer;
			byte[] array2 = rhs.buffer;
			for (int i = 0; i < count; i++)
			{
				int num2 = array[i] - array2[i];
				if (num2 != 0)
				{
					return num2;
				}
			}
			return 0;
		}

		public int CompareTo(object o)
		{
			return CompareTo((Octets)o);
		}

		public override bool Equals(object o)
		{
			if (this == o)
			{
				return true;
			}
			return CompareTo(o) == 0;
		}

		public override int GetHashCode()
		{
			if (buffer == null)
			{
				return 0;
			}
			int num = 1;
			for (int i = 0; i < count; i++)
			{
				num = 31 * num + buffer[i];
			}
			return num;
		}

		public override string ToString()
		{
			return getString();
		}

		public byte[] getBytes()
		{
			byte[] array = new byte[count];
			Array.Copy(buffer, 0, array, 0, count);
			return array;
		}

		public byte[] array()
		{
			return buffer;
		}

		public byte getByte(int pos)
		{
			return buffer[pos];
		}

		public void setByte(int pos, byte b)
		{
			buffer[pos] = b;
		}

		public string getString(int pos, int len)
		{
			return DEFAULT_CHARSET.GetString(buffer, pos, len);
		}

		public string getString()
		{
			return getString(0, count);
		}

		public string getString(int pos, int len, string encoding)
		{
			try
			{
				return Encoding.GetEncoding(encoding).GetString(buffer, pos, len).TrimEnd(default(char));
			}
			catch (SystemException ex)
			{
				throw new SystemException(ex.Message);
			}
		}

		public string getString(string encoding)
		{
			return getString(0, count, encoding);
		}

		public void setString(string str)
		{
			buffer = DEFAULT_CHARSET.GetBytes(str);
			count = buffer.Length;
		}

		public void dump()
		{
			for (int i = 0; i < size(); i++)
			{
				Console.Write(buffer[i] + " ");
			}
			Console.WriteLine(string.Empty);
		}

		public static void setDefaultCharset(string name)
		{
			DEFAULT_CHARSET = Encoding.GetEncoding(name);
		}

		public static void main(string[] arg)
		{
			Octets octets = new Octets(Encoding.Default.GetBytes("ddd"));
			octets.replace(Encoding.Default.GetBytes("abc"));
			octets.replace(Encoding.Default.GetBytes("defghijklmn"));
			try
			{
				octets.replace(Encoding.UTF8.GetBytes("0123456789"));
			}
			catch (Exception ex)
			{
				throw ex;
			}
			octets.insert(octets.size(), Encoding.Default.GetBytes("abc"));
			octets.insert(octets.size(), Encoding.Default.GetBytes("def"));
			Console.WriteLine(octets.getString());
			Console.WriteLine("size = " + octets.size());
			Octets data = new Octets(Encoding.Default.GetBytes("ABC"));
			octets.insert(octets.size(), data);
			Console.WriteLine(Encoding.Default.GetString(octets.getBytes()));
			Octets octets2 = (Octets)octets.Clone();
			Console.WriteLine(Encoding.Default.GetString(octets.getBytes()));
		}
	}
}
