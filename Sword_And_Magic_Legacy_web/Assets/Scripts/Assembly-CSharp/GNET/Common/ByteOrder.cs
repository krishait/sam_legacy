using System;

namespace GNET.Common
{
	public class ByteOrder
	{
		public static ushort byteorder_16(ushort x)
		{
			if (BitConverter.IsLittleEndian)
			{
				byte[] bytes = BitConverter.GetBytes(x);
				Array.Reverse(bytes);
				return BitConverter.ToUInt16(bytes, 0);
			}
			return x;
		}

		public static uint byteorder_32(uint x)
		{
			if (BitConverter.IsLittleEndian)
			{
				byte[] bytes = BitConverter.GetBytes(x);
				Array.Reverse(bytes);
				return BitConverter.ToUInt32(bytes, 0);
			}
			return x;
		}

		public static ulong byteorder_64(ulong x)
		{
			if (BitConverter.IsLittleEndian)
			{
				byte[] bytes = BitConverter.GetBytes(x);
				Array.Reverse(bytes);
				return BitConverter.ToUInt64(bytes, 0);
			}
			return x;
		}
	}
}
