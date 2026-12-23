namespace HttpProc
{
	public struct UploadArgs
	{
		public WORK_STATE state;

		public ERROR_CODE error;

		public long totalBytes;

		public long sentBytes;

		public double sendProgress;

		public double sendSpeed;
	}
}
