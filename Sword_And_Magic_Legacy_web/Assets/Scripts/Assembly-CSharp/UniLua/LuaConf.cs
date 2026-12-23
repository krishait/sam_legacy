using System.IO;

namespace UniLua
{
	public static class LuaConf
	{
		public const int LUAI_BITSINT = 32;

		public const int LUAI_MAXSTACK = 1000000;

		public const int LUAI_FIRSTPSEUDOIDX = -1001000;

		public const string LUA_SIGNATURE = "\u001bLua";

		public static string LUA_DIRSEP
		{
			get
			{
				return Path.DirectorySeparatorChar.ToString();
			}
		}
	}
}
