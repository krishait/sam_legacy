using System.IO;
using System.Text;

namespace UEEngine
{
	public class UEBinaryFile : UEFile
	{
		public BinaryReader Reader { get; set; }

		public BinaryWriter Writer { get; set; }

		public UEBinaryFile()
			: base(FILE_TYPE.BINARY)
		{
		}

		public UEBinaryFile(Encoding encode)
			: base(FILE_TYPE.BINARY, encode)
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
				Reader = new BinaryReader(mStream, base.CurEncoding);
			}
			else
			{
				Writer = new BinaryWriter(mStream, base.CurEncoding);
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
				Reader = new BinaryReader(mStream, base.CurEncoding);
			}
			else
			{
				Writer = new BinaryWriter(mStream, base.CurEncoding);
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
	}
}
