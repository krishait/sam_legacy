using System;

namespace UniLua
{
	internal class UndumpException : Exception
	{
		public string Why;

		public UndumpException(string why)
		{
			Why = why;
		}
	}
}
