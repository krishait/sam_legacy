using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEAsset
	{
		public const int AssetReleaseDelayTime = 180;

		private int mReference;

		private object mAsset;

		private float FreeTime;

		private UEBundle mBundle;

		private List<Action<string, object>> mLstCallback = new List<Action<string, object>>();

		internal float LoadTime { get; set; }

		internal string AssetName { get; set; }

		internal object Asset
		{
			get
			{
				return mAsset;
			}
		}

		internal int Reference
		{
			get
			{
				return mReference;
			}
			set
			{
				mReference = value;
				SetTime();
			}
		}

		internal ASSET_STAY_TYPE AssetStayType { get; private set; }

		internal UEAsset(string name, UEBundle bundle)
		{
			AssetName = name;
			mBundle = bundle;
			LoadTime = Time.realtimeSinceStartup;
		}

		internal UEAsset(string name, UnityEngine.Object obj)
		{
			AssetName = name;
			SetAsset(obj);
		}

		internal bool SetAsset(UnityEngine.Object obj)
		{
			if (AssetName.EndsWith(".mod"))
			{
				UEModel uEModel = new UEModel();
				if (!uEModel.LoadDataFromBytes(AssetName, obj))
				{
					mAsset = null;
					return false;
				}
				mAsset = uEModel;
			}
			else if (AssetName.EndsWith(".att"))
			{
				UEAttackAction uEAttackAction = new UEAttackAction(default(UEAttackActionParam));
				if (!uEAttackAction.LoadDataFromBytes(AssetName, obj))
				{
					mAsset = null;
					return false;
				}
				mAsset = uEAttackAction;
			}
			else
			{
				mAsset = obj;
			}
			return true;
		}

		internal string GetBundleName()
		{
			if (mBundle != null)
			{
				return mBundle.BundleName;
			}
			return string.Empty;
		}

		internal void SetStayType(ASSET_STAY_TYPE type)
		{
			if (type > AssetStayType)
			{
				AssetStayType = type;
			}
		}

		internal void AddCallBack(Action<string, object> callback)
		{
			if (callback != null && !mLstCallback.Contains(callback))
			{
				mLstCallback.Add(callback);
			}
		}

		internal void DelCallBack(Action<string, object> callback)
		{
			if (callback != null)
			{
				mLstCallback.Remove(callback);
			}
		}

		internal void CallBack()
		{
			for (int i = 0; i < mLstCallback.Count; i++)
			{
				mLstCallback[i](AssetName, mAsset);
				mReference++;
			}
			mLstCallback.Clear();
		}

		internal object GetAsset(bool hasSet = false)
		{
			if (!hasSet)
			{
				mReference++;
			}
			return mAsset;
		}

		internal void ReleaseAssetReference()
		{
			if (AssetStayType != ASSET_STAY_TYPE.GAME_LIFE)
			{
				if (mReference > 0)
				{
					mReference--;
				}
				SetTime();
			}
		}

		private void SetTime()
		{
			if (mReference <= 0)
			{
				FreeTime = Time.time;
			}
			else
			{
				FreeTime = -1f;
			}
		}

		internal bool CanRelease(bool force, RESOURCE_LOADING_LEVEL level)
		{
			switch (level)
			{
			case RESOURCE_LOADING_LEVEL.SLOW:
				if (AssetStayType == ASSET_STAY_TYPE.GAME_LIFE)
				{
					return false;
				}
				break;
			case RESOURCE_LOADING_LEVEL.FASTEST:
				if (AssetStayType == ASSET_STAY_TYPE.GAME_LIFE || AssetStayType == ASSET_STAY_TYPE.GAME_LIEF_HIGH_PERFORMANCE)
				{
					return false;
				}
				break;
			default:
				if (AssetStayType == ASSET_STAY_TYPE.GAME_LIFE)
				{
					return false;
				}
				break;
			}
			if (force)
			{
				if (AssetStayType == ASSET_STAY_TYPE.SCENE_LIEF)
				{
					return true;
				}
				return mReference <= 0;
			}
			return mReference <= 0 && Time.time - FreeTime >= 180f;
		}

		internal void Release()
		{
			mBundle = null;
			mAsset = null;
			mLstCallback.Clear();
			mReference = 0;
		}

		internal void ReleaseRequest()
		{
		}

		internal void ReleaseAsset()
		{
			mAsset = null;
			mReference = 0;
		}

		internal static void UnLoadUnUsedAssets()
		{
			Resources.UnloadUnusedAssets();
		}
	}
}
