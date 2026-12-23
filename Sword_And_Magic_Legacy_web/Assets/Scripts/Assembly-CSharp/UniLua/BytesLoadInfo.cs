namespace UniLua
{
	internal class BytesLoadInfo : ILoadInfo
	{
		private byte[] Bytes;

		private int Pos;

		public BytesLoadInfo(byte[] bytes)
		{
			Bytes = bytes;
			Pos = 0;
		}

		public int ReadByte()
		{
			if (Pos >= Bytes.Length)
			{
				return -1;
			}
			return Bytes[Pos++];
		}

		public int PeekByte()
		{
			if (Pos >= Bytes.Length)
			{
				return -1;
			}
			return Bytes[Pos];
		}
	}
}
