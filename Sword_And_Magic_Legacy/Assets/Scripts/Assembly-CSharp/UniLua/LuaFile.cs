using System;
using System.IO;
using UnityEngine;

namespace UniLua
{
	public class LuaFile
	{
		private static PathHook pathhook = (string s) => Path.Combine(Path.Combine(Application.streamingAssetsPath, "LuaRoot"), s);

		public static void SetPathHook(PathHook hook)
		{
			pathhook = hook;
		}

		public static FileLoadInfo OpenFile(string filename)
		{
			string path = pathhook(filename);
			return new FileLoadInfo(File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
		}

		public static bool Readable(string filename)
		{
			string path = pathhook(filename);
			try
			{
				using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
