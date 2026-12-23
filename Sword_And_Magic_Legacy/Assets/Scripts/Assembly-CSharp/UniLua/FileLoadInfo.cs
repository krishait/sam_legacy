using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace UniLua
{
	public class FileLoadInfo : ILoadInfo, IDisposable
	{
		private const string UTF8_BOM = "ï»¿";

		private FileStream Stream;

		private StreamReader Reader;

		private Queue<char> Buf;

		public FileLoadInfo(FileStream stream)
		{
			Stream = stream;
			Reader = new StreamReader(Stream, Encoding.UTF8);
			Buf = new Queue<char>();
		}

		public int ReadByte()
		{
			if (Buf.Count > 0)
			{
				return Buf.Dequeue();
			}
			return Reader.Read();
		}

		public int PeekByte()
		{
			if (Buf.Count > 0)
			{
				return Buf.Peek();
			}
			int num = Reader.Read();
			if (num == -1)
			{
				return num;
			}
			Save((char)num);
			return num;
		}

		public void Dispose()
		{
			Reader.Dispose();
			Stream.Dispose();
		}

		private void Save(char b)
		{
			Buf.Enqueue(b);
		}

		private void Clear()
		{
			Buf.Clear();
		}

		public void SkipComment()
		{
			int num = Reader.Read();
			switch (num)
			{
			case 35:
				do
				{
					num = Reader.Read();
				}
				while (num != -1 && num != 10);
				Save('\n');
				break;
			default:
				Save((char)num);
				break;
			case -1:
				break;
			}
		}
	}
}
