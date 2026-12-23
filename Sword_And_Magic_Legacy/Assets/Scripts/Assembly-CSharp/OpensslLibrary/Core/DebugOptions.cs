using System;

namespace OpensslLibrary.Core
{
	[Flags]
	public enum DebugOptions
	{
		Time = 1,
		Thread = 2,
		All = Time | Thread
	}
}
