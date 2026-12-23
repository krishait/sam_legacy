using System;
using System.Text;

namespace UniLua
{
	public class BinaryBytesReader
	{
		private ILoadInfo LoadInfo;

		public int SizeOfSizeT;

		public BinaryBytesReader(ILoadInfo loadinfo)
		{
			LoadInfo = loadinfo;
			SizeOfSizeT = 0;
		}

		public byte[] ReadBytes(int count)
		{
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				int num = LoadInfo.ReadByte();
				if (num == -1)
				{
					throw new UndumpException("truncated");
				}
				array[i] = (byte)num;
			}
			return array;
		}

		public int ReadInt()
		{
			byte[] value = ReadBytes(4);
			return BitConverter.ToInt32(value, 0);
		}

		public uint ReadUInt()
		{
			byte[] value = ReadBytes(4);
			return BitConverter.ToUInt32(value, 0);
		}

		public int ReadSizeT()
		{
			if (SizeOfSizeT <= 0)
			{
				throw new Exception("sizeof(size_t) is not valid:" + SizeOfSizeT);
			}
			byte[] value = ReadBytes(SizeOfSizeT);
			ulong num;
			switch (SizeOfSizeT)
			{
			case 4:
				num = BitConverter.ToUInt32(value, 0);
				break;
			case 8:
				num = BitConverter.ToUInt64(value, 0);
				break;
			default:
				throw new NotImplementedException();
			}
			if (num > int.MaxValue)
			{
				throw new NotImplementedException();
			}
			return (int)num;
		}

		public double ReadDouble()
		{
			byte[] value = ReadBytes(8);
			return BitConverter.ToDouble(value, 0);
		}

		public byte ReadByte()
		{
			int num = LoadInfo.ReadByte();
			if (num == -1)
			{
				throw new UndumpException("truncated");
			}
			return (byte)num;
		}

		public string ReadString()
		{
			int num = ReadSizeT();
			if (num == 0)
			{
				return null;
			}
			byte[] bytes = ReadBytes(num);
			return Encoding.UTF8.GetString(bytes, 0, num - 1);
		}
	}
}
