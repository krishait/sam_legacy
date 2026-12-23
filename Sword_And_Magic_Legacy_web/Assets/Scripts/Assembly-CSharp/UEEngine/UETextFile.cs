using System;
using System.IO;
using System.Text;

namespace UEEngine
{
	public class UETextFile : UEFile
	{
		public StreamReader Reader { get; set; }

		public StreamWriter Writer { get; set; }

		public UETextFile()
			: base(FILE_TYPE.TEXT)
		{
		}

		public UETextFile(Encoding encode)
			: base(FILE_TYPE.TEXT, encode)
		{
		}

		public override bool Open(string path, OPEN_MODE mode)
		{
			if (!base.Open(path, mode))
			{
				return false;
			}
			if (mode == OPEN_MODE.OPEN_READ)
			{
				Reader = new StreamReader(mStream, base.CurEncoding);
			}
			else
			{
				Writer = new StreamWriter(mStream, base.CurEncoding);
			}
			return true;
		}

		public override bool OpenMem(byte[] buf, OPEN_MODE mode)
		{
			if (!base.OpenMem(buf, mode))
			{
				return false;
			}
			if (mode == OPEN_MODE.OPEN_READ)
			{
				Reader = new StreamReader(mStream, base.CurEncoding);
			}
			else
			{
				Writer = new StreamWriter(mStream, base.CurEncoding);
			}
			return true;
		}

		public override void Close()
		{
			if (Writer != null)
			{
				Writer.Close();
			}
			if (Reader != null)
			{
				Reader.Close();
			}
			base.Close();
		}

		public void WriteLine(string format)
		{
			Writer.WriteLine(format);
		}

		public string ReadLine(string format = null)
		{
			string empty = string.Empty;
			try
			{
				empty = Reader.ReadLine();
			}
			catch (Exception)
			{
				empty = string.Empty;
			}
			if (!string.IsNullOrEmpty(empty) && !string.IsNullOrEmpty(format))
			{
				empty = empty.Replace(format, string.Empty);
			}
			return empty;
		}
	}
}
