using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEObjectAnimation
	{
		private static List<UEAnimTemp> _CacheLst = new List<UEAnimTemp>();

		private static List<string> mPlayLst = new List<string>();

		public static void Destroy()
		{
			if (UEEngineRoot.ResMgrImp != null)
			{
				for (int i = 0; i < _CacheLst.Count; i++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAssetCallback(_CacheLst[i].PathName, OnAnimLoaded);
				}
				for (int j = 0; j < mPlayLst.Count; j++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAsset(mPlayLst[j]);
				}
			}
			_CacheLst.Clear();
			mPlayLst.Clear();
		}

		public static void ClearAnimClip(GameObject obj)
		{
			if (null == obj)
			{
				return;
			}
			Animation component = obj.GetComponent<Animation>();
			if (null == component)
			{
				return;
			}
			for (int i = 0; i < mPlayLst.Count; i++)
			{
				AnimationClip clip = component.GetClip(mPlayLst[i]);
				if (null != clip)
				{
					UEGameObjectUtil.Destroy(clip);
				}
				UEEngineRoot.ResMgrImp.ReleaseAsset(mPlayLst[i]);
			}
			mPlayLst.Clear();
			UEGameObjectUtil.Destroy(component);
		}

		public static bool IsAnimationPlay(GameObject obj, string clippath = "")
		{
			if (obj == null)
			{
				return false;
			}
			UEAnimTemp animTemp = GetAnimTemp(clippath, obj);
			if (animTemp != null)
			{
				return true;
			}
			Animation component = obj.GetComponent<Animation>();
			if (null == component)
			{
				return false;
			}
			if (string.IsNullOrEmpty(clippath))
			{
				return component.isPlaying;
			}
			return component.IsPlaying(UEEngineFileUtil.GetResourcesLoadPathByName(clippath));
		}

		public static bool PlayAnimByPathName(string clippath, GameObject obj, bool restart = false)
		{
			if (string.IsNullOrEmpty(clippath) || null == obj)
			{
				return false;
			}
			Animation animation = obj.GetComponent<Animation>();
			if (null == animation)
			{
				animation = obj.AddComponent<Animation>();
			}
			string resourcesLoadPathByName = UEEngineFileUtil.GetResourcesLoadPathByName(clippath);
			if (animation.GetClip(resourcesLoadPathByName) != null)
			{
				if (restart)
				{
					animation.Stop(resourcesLoadPathByName);
				}
				return animation.Play(resourcesLoadPathByName);
			}
			UEAnimTemp uEAnimTemp = GetAnimTemp(obj);
			if (uEAnimTemp != null)
			{
				if (uEAnimTemp.PathName == clippath)
				{
					return true;
				}
				UEEngineRoot.ResMgr.ReleaseAssetCallback(uEAnimTemp.PathName, OnAnimLoaded);
			}
			else
			{
				uEAnimTemp = new UEAnimTemp();
				_CacheLst.Add(uEAnimTemp);
			}
			uEAnimTemp.Obj = obj;
			uEAnimTemp.PathName = clippath;
			uEAnimTemp.ClipName = resourcesLoadPathByName;
			if (!UEEngineRoot.ResMgr.GetAsset(uEAnimTemp.PathName, OnAnimLoaded))
			{
				_CacheLst.Remove(uEAnimTemp);
				return false;
			}
			return true;
		}

		public static bool StopAnimByPathName(string clippath, GameObject obj)
		{
			UEAnimTemp animTemp = GetAnimTemp(clippath, obj);
			if (animTemp != null)
			{
				_CacheLst.Remove(animTemp);
				UEEngineRoot.ResMgr.ReleaseAssetCallback(clippath, OnAnimLoaded);
				return true;
			}
			if (null == obj)
			{
				return false;
			}
			Animation component = obj.GetComponent<Animation>();
			if (null == component)
			{
				return false;
			}
			string resourcesLoadPathByName = UEEngineFileUtil.GetResourcesLoadPathByName(clippath);
			component.Stop(resourcesLoadPathByName);
			return false;
		}

		protected static void OnAnimLoaded(string name, object animclip)
		{
			List<UEAnimTemp> animInCache = GetAnimInCache(name);
			if (animInCache == null || animInCache.Count == 0)
			{
				UELogMan.LogError("UEObjectAnimation onAnimLoaded cant find animinfo: " + name);
				if (animclip != null)
				{
					UEEngineRoot.ResMgr.ReleaseAsset(name);
				}
				return;
			}
			AnimationClip clip = animclip as AnimationClip;
			for (int i = 0; i < animInCache.Count; i++)
			{
				animInCache[i].PlayAnim(clip);
				_CacheLst.Remove(animInCache[i]);
			}
			if (!mPlayLst.Contains(name))
			{
				mPlayLst.Add(name);
			}
		}

		protected static UEAnimTemp GetAnimTemp(GameObject obj)
		{
			for (int i = 0; i < _CacheLst.Count; i++)
			{
				if (_CacheLst[i].Obj == obj)
				{
					return _CacheLst[i];
				}
			}
			return null;
		}

		protected static UEAnimTemp GetAnimTemp(string clippath, GameObject obj)
		{
			for (int i = 0; i < _CacheLst.Count; i++)
			{
				if (_CacheLst[i].PathName == clippath && _CacheLst[i].Obj == obj)
				{
					return _CacheLst[i];
				}
			}
			return null;
		}

		protected static List<UEAnimTemp> GetAnimInCache(string clippath)
		{
			List<UEAnimTemp> list = new List<UEAnimTemp>();
			for (int i = 0; i < _CacheLst.Count; i++)
			{
				if (_CacheLst[i].PathName == clippath)
				{
					list.Add(_CacheLst[i]);
				}
			}
			return list;
		}
	}
}
