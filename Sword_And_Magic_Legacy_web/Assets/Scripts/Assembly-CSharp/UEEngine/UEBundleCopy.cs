using System.IO;
using UnityEngine;

namespace UEEngine
{
	public class UEBundleCopy
	{
		public static bool CopyBundle()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return true;
#else
			string srcFolder = Application.dataPath + "/StreamingAssets";
			if (Directory.Exists(UEEngineRoot.PersistentDataPath))
			{
				string[] files = Directory.GetFiles(UEEngineRoot.PersistentDataPath);
				if (files.Length != 0)
				{
					for (int i = 0; i < files.Length; i++)
					{
						UEEngineFileUtil.DelFile(files[i]);
					}
				}
			}
			DeepCopyFolderFiles(srcFolder, UEEngineRoot.PersistentDataPath, "*.unity3d");
			DeepCopyFolderFiles(srcFolder, UEEngineRoot.PersistentDataPath, "*.bundle");
			DeepCopyFolderFiles(srcFolder, UEEngineRoot.PersistentDataPath, "*.bytes");
			return true;
#endif
		}

		public static void DeepCopyFolderFiles(string srcFolder, string dstFolder, string fileName)
		{
			string[] directories = Directory.GetDirectories(srcFolder);
			string[] array = new string[directories.Length + 1];
			array[0] = srcFolder;
			string[] array2 = array;
			foreach (string path in array2)
			{
				string[] files = Directory.GetFiles(path, fileName);
				if (files.Length == 0)
				{
					continue;
				}
				string[] array3 = files;
				foreach (string text in array3)
				{
					FileInfo fileInfo = new FileInfo(text);
					if (fileInfo.Attributes.ToString().IndexOf("ReadOnly") != -1)
					{
						fileInfo.Attributes = FileAttributes.Normal;
					}
					string fileName2 = Path.GetFileName(text);
					File.Copy(text, Path.Combine(dstFolder, fileName2), true);
				}
			}
		}
	}
}
