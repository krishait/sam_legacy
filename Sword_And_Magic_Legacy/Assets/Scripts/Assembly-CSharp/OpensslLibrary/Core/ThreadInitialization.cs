namespace OpensslLibrary.Core
{
	public class ThreadInitialization
	{
		public static void InitializeThreads()
		{
			Native.InitializeThreads();
		}

		public static void UninitializeThreads()
		{
			Native.UninitializeThreads();
		}
	}
}
