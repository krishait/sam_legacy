namespace OpensslLibrary.X509
{
	public class SimpleSerialNumber : ISequenceNumber
	{
		private int seq;

		public SimpleSerialNumber()
		{
			seq = 0;
		}

		public SimpleSerialNumber(int seed)
		{
			seq = seed;
		}

		public int Next()
		{
			return ++seq;
		}
	}
}
