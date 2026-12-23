namespace UniLua
{
	internal class StringLoadInfo : ILoadInfo
	{
		private string Str;

		private int Pos;

		public StringLoadInfo(string s)
		{
			Str = s;
			Pos = 0;
		}

		public int ReadByte()
		{
			if (Pos >= Str.Length)
			{
				return -1;
			}
			return Str[Pos++];
		}

		public int PeekByte()
		{
			if (Pos >= Str.Length)
			{
				return -1;
			}
			return Str[Pos];
		}
	}
}
