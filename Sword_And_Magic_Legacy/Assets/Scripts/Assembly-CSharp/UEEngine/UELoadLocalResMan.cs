using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UEEngine
{
	public class UELoadLocalResMan
	{
		private const string META_END = ".meta";

		private Dictionary<string, string> mDicFilePath = new Dictionary<string, string>();

		private Dictionary<string, object> mDicFileObject = new Dictionary<string, object>();

		public bool GetAsset(string name, Action<string, object> func)
		{
			if (string.IsNullOrEmpty(name))
			{
				if (func != null)
				{
					func(name, null);
				}
				return false;
			}
			object value = null;
			if (mDicFileObject.TryGetValue(name, out value))
			{
				if (func != null)
				{
					func(name, value);
				}
				return true;
			}
			return false;
		}

		public void LoadAndRegisterAsset()
		{
			string text = UEEngineRoot.PersistentDataPath + "/Resources";
			if (!Directory.Exists(text))
			{
				UELogMan.LogError("ueloadlocalresman. LoadAndRegisterAsset error dir is exist! " + text);
				return;
			}
			List<string> allFileInPath = UEEngineFileUtil.GetAllFileInPath(text);
			if (allFileInPath == null || allFileInPath.Count == 0)
			{
				UELogMan.LogError("ueloadlocalresman. LoadAndRegisterAsset error dir is exist! " + text);
				return;
			}
			for (int i = 0; i < allFileInPath.Count; i++)
			{
				if (!allFileInPath[i].EndsWith(".meta"))
				{
					LoadFile(allFileInPath[i]);
				}
			}
		}

		private bool LoadFile(string filepath)
		{
			string pathNameByPath = UEEngineFileUtil.GetPathNameByPath(filepath);
			bool flag = (filepath.EndsWith(".bytes") ? true : false);
			object obj = null;
			obj = ((!flag) ? ((object)File.ReadAllText(filepath)) : ((object)File.ReadAllBytes(filepath)));
			if (!mDicFileObject.ContainsKey(pathNameByPath))
			{
				mDicFileObject.Add(pathNameByPath, obj);
				return true;
			}
			return false;
		}

		internal bool HasAsset(string assetname)
		{
			string resourcesLoadPathByName = UEEngineFileUtil.GetResourcesLoadPathByName(assetname);
			UnityEngine.Object obj = Resources.Load(resourcesLoadPathByName, typeof(UnityEngine.Object));
			return obj != null;
		}

		internal void Release()
		{
			mDicFileObject.Clear();
			mDicFilePath.Clear();
		}
	}
}
