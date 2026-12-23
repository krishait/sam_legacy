namespace HttpProc
{
	public struct DownloadArgs
	{
		public WORK_STATE state;

		public ERROR_CODE error;

		public long totalBytes;

		public long receivedBytes;

		public double ReceiveProgress;

		public int curReceivedBytes;

		public double receiveSpeed;
	}
}
