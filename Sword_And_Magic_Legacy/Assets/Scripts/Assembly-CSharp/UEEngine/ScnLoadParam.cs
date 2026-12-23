using System.Collections.Generic;

namespace UEEngine
{
	public struct ScnLoadParam
	{
		public string Path;

		public uint DataSet;

		public SCENE_LOAD_STATE LoadingState;

		public List<UEPreCacheItem> LstCache;

		public bool SkipGC;

		public float BeginTime;

		public ScnLoadParam(string path)
		{
			Path = path;
			DataSet = 0u;
			LoadingState = SCENE_LOAD_STATE.LOADING_BEGIN;
			LstCache = null;
			SkipGC = false;
			BeginTime = 0f;
		}
	}
}
