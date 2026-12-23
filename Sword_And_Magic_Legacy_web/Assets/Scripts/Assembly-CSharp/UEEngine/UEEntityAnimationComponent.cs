using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEEntityAnimationComponent : UEEntityComponent
	{
		private bool mPause;

		private Dictionary<string, UEAnimationMotion> mStopList = new Dictionary<string, UEAnimationMotion>();

		private List<string> mDelkeys = new List<string>();

		private Dictionary<string, UEAnimationParam> mPendingAsyncAnims = new Dictionary<string, UEAnimationParam>();

		private List<string> mPendingAsyncAssetPaths = new List<string>();

		private Animation EntityAnimation
		{
			get
			{
				if (base.Entity == null)
				{
					return null;
				}
				return base.Entity.Animation;
			}
		}

		public AnimationState this[string name]
		{
			get
			{
				if (!IsAnimValid())
				{
					return null;
				}
				return EntityAnimation[name];
			}
		}

		public Dictionary<string, UEAnimationMotion> AnimMotion
		{
			get
			{
				return mStopList;
			}
		}

		public void PauseAnimation(bool bpause = true)
		{
			if (UEEngineRoot.IsEditor && bpause != mPause)
			{
				if (bpause)
				{
					EntityAnimation.enabled = false;
				}
				else
				{
					EntityAnimation.enabled = true;
				}
				mPause = bpause;
			}
		}

		internal override void Update()
		{
			base.Update();
			if (!mPause)
			{
				UpdateStopAnim();
			}
		}

		public override void LateUpdate()
		{
			base.LateUpdate();
		}

		private void UpdateStopAnim()
		{
			if (mStopList.Count <= 0)
			{
				return;
			}
			mDelkeys.Clear();
			Dictionary<string, UEAnimationMotion>.Enumerator enumerator = mStopList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Update();
				if (enumerator.Current.Value.IsStoped())
				{
					mDelkeys.Add(enumerator.Current.Key);
				}
			}
			for (int i = 0; i < mDelkeys.Count; i++)
			{
				UEAnimationMotion value = null;
				if (mStopList.TryGetValue(mDelkeys[i], out value))
				{
					StopAnimation(mDelkeys[i]);
					value.Release();
					mStopList.Remove(mDelkeys[i]);
				}
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (UEEngineRoot.ResMgrImp != null)
			{
				for (int i = 0; i < mPendingAsyncAssetPaths.Count; i++)
				{
					UEEngineRoot.ResMgrImp.ReleaseAssetCallback(mPendingAsyncAssetPaths[i], OnAsyncAnimClipLoaded);
				}
			}
			mPendingAsyncAssetPaths.Clear();
			mPendingAsyncAnims.Clear();
			Dictionary<string, UEAnimationMotion>.Enumerator enumerator = mStopList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Release();
			}
			mStopList.Clear();
		}

		public bool PlayAnimation(string clipname, PlayMode mode = PlayMode.StopSameLayer)
		{
			if (string.IsNullOrEmpty(clipname))
			{
				return false;
			}
			if (mPause || !IsClipAnimVaild(clipname))
			{
				return false;
			}
			return EntityAnimation.Play(clipname, mode);
		}

		public bool StopAnimation(string clipname)
		{
			if (string.IsNullOrEmpty(clipname))
			{
				return false;
			}
			if (!IsClipAnimVaild(clipname))
			{
				return false;
			}
			EntityAnimation.Stop(clipname);
			return true;
		}

		public bool PlayActionAnimation(UEAnimationParam param)
		{
			if (string.IsNullOrEmpty(param.ClipName))
			{
				return false;
			}
			UEAnimationParam origParam = param;
			UEModel component = base.Entity.GetComponent<UEModel>();
			if (component == null)
			{
				return false;
			}
			UEModelAnimationData animDataByName = component.GetAnimDataByName(param.ClipName);
			if (animDataByName == null)
			{
				return false;
			}
			if (!animDataByName.SetAnimDataState())
			{
				UELogMan.LogMsg("set anim error: " + param.ClipName);
				string animAssetPath = animDataByName.AnimName;
				if (!string.IsNullOrEmpty(animAssetPath) && UEEngineRoot.ResMgrImp != null && UEEngineRoot.ResMgrImp.HasAsset(animAssetPath))
				{
					mPendingAsyncAnims[animDataByName.AnimDataClipName] = origParam;
					string normPath = NormalizeAssetName(animAssetPath);
					bool alreadyPending = false;
					for (int k = 0; k < mPendingAsyncAssetPaths.Count; k++)
					{
						if (string.Equals(mPendingAsyncAssetPaths[k], normPath, System.StringComparison.OrdinalIgnoreCase))
						{
							alreadyPending = true;
							break;
						}
					}
					if (!alreadyPending)
					{
						mPendingAsyncAssetPaths.Add(normPath);
						UEEngineRoot.ResMgrImp.GetAsset(animAssetPath, OnAsyncAnimClipLoaded, base.Entity.Priority, base.Entity.StayType);
					}
				}
				return false;
			}
			if (!string.IsNullOrEmpty(animDataByName.AnimDataClipName))
			{
				mPendingAsyncAnims.Remove(animDataByName.AnimDataClipName);
			}
			bool flag = true;
			for (int num = animDataByName.AnimList.Count - 1; num >= 0; num--)
			{
				param.ClipName = animDataByName.AnimList[num].ClipName;
				param.FadeLength = animDataByName.AnimList[num].FadeTime;
				param.Weight = animDataByName.AnimList[num].Weight;
				flag &= PlayAnimationByParam(param);
			}
			return flag;
		}

		public bool StopActionAnimation(string clipname)
		{
			if (string.Empty == clipname || base.Entity == null)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(clipname))
			{
				mPendingAsyncAnims.Remove(clipname);
			}
			UEModel component = base.Entity.GetComponent<UEModel>();
			if (component == null)
			{
				return false;
			}
			UEModelAnimation uEModelComponent = component.GetUEModelComponent<UEModelAnimation>();
			if (uEModelComponent == null)
			{
				return false;
			}
			UEModelAnimationClipData uEModelAnimationClipData = null;
			for (int i = 0; i < uEModelComponent.ClipData.Count; i++)
			{
				if (uEModelComponent.ClipData[i].AnimDataClipName.Equals(clipname))
				{
					UEModelAnimationData uEModelAnimationData = uEModelComponent.ClipData[i];
					for (int j = 0; j < uEModelAnimationData.AnimList.Count; j++)
					{
						StopLoopAnim(uEModelAnimationData.AnimList[j].ClipName);
					}
				}
			}
			return true;
		}

		internal bool SynchronousMotion(UEAnimationParam param)
		{
			if (string.IsNullOrEmpty(param.ClipName))
			{
				return false;
			}
			UEModel component = base.Entity.GetComponent<UEModel>();
			if (component == null)
			{
				return false;
			}
			UEModelAnimationData animDataByName = component.GetAnimDataByName(param.ClipName);
			if (animDataByName == null)
			{
				return false;
			}
			bool flag = true;
			UEAnimationMotion value = null;
			for (int num = animDataByName.AnimList.Count - 1; num >= 0; num--)
			{
				param.ClipName = animDataByName.AnimList[num].ClipName;
				param.FadeLength = 0f;
				param.Weight = animDataByName.AnimList[num].Weight;
				flag = (!mStopList.TryGetValue(animDataByName.AnimList[num].ClipName, out value) || !value.IsPlaying()) && (flag & PlayAnimationByParam(param));
			}
			return flag;
		}

		public bool ResetActionAnimSpeed(string clipname, float speed)
		{
			if (string.IsNullOrEmpty(clipname) || float.IsInfinity(speed))
			{
				return false;
			}
			UEAnimationParam pendingParam;
			if (mPendingAsyncAnims.TryGetValue(clipname, out pendingParam))
			{
				pendingParam.PlaySpeed = speed;
				mPendingAsyncAnims[clipname] = pendingParam;
			}
			UEModel component = base.Entity.GetComponent<UEModel>();
			if (component == null)
			{
				return false;
			}
			UEModelAnimation modelAnimation = component.ModelAnimation;
			if (modelAnimation == null)
			{
				return false;
			}
			UEModelAnimationData uEModelAnimationData = null;
			for (int i = 0; i < modelAnimation.ClipData.Count; i++)
			{
				if (modelAnimation.ClipData[i].AnimDataClipName == clipname)
				{
					uEModelAnimationData = modelAnimation.ClipData[i];
					break;
				}
			}
			if (uEModelAnimationData == null)
			{
				return false;
			}
			bool result = true;
			for (int j = 0; j < uEModelAnimationData.AnimList.Count; j++)
			{
				UEAnimationMotion value = null;
				if (mStopList.TryGetValue(uEModelAnimationData.AnimList[j].ClipName, out value))
				{
					value.SetSpeed(speed);
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		private bool PlayAnimationByParam(UEAnimationParam param)
		{
			if (!IsClipAnimVaild(param.ClipName))
			{
				return false;
			}
			EntityAnimation.CrossFade(param.ClipName, param.FadeLength, param.mode);
			AnimationState animationState = EntityAnimation[param.ClipName];
			if (null != animationState)
			{
				param.UpdateAnimState(animationState);
				UEAnimationMotion value = null;
				if (!mStopList.TryGetValue(param.ClipName, out value))
				{
					value = new UEAnimationMotion(param.ClipName, animationState);
					mStopList.Add(param.ClipName, value);
				}
				else
				{
					value.ResetState(animationState);
				}
				value.IsLoop = animationState.wrapMode == WrapMode.Loop;
			}
			return null != animationState;
		}

		private void StopLoopAnim(string clipname)
		{
			UEAnimationMotion value = null;
			if (mStopList.TryGetValue(clipname, out value))
			{
				value.StopAnimation();
			}
		}

		private void CrossFadeOfTime(string name, float fadeLength = 0.3f, float weight = 1f, int time = 0, PlayMode mode = PlayMode.StopSameLayer)
		{
			if (!mPause && IsClipAnimVaild(name))
			{
				float time2 = SetClipSpeed(name, time);
				EntityAnimation.CrossFade(name, fadeLength, mode);
				SetClipSpeed(name, time2);
			}
		}

		private void CrossFadeQueuedOfTime(string name, float fadeLength = 0.3f, float weight = 1f, int time = 0, float cliptime = 0f, QueueMode queue = QueueMode.PlayNow, PlayMode mode = PlayMode.StopSameLayer)
		{
			if (mPause || !IsClipAnimVaild(name))
			{
				return;
			}
			SetClipSpeed(name, time);
			AnimationState animationState = EntityAnimation.CrossFadeQueued(name, fadeLength, queue, mode);
			if (!(null != animationState))
			{
				return;
			}
			if (weight > 0f && weight <= 1f)
			{
				animationState.weight = weight;
			}
			if (time > 0)
			{
				animationState.speed = animationState.length / (float)time;
			}
			if (cliptime > 0f)
			{
				animationState.normalizedTime = cliptime;
			}
			if (animationState.wrapMode == WrapMode.Loop)
			{
				UEAnimationMotion value = null;
				if (!mStopList.TryGetValue(name, out value))
				{
					value = new UEAnimationMotion(name, animationState);
					mStopList.Add(name, value);
				}
				else
				{
					value.ResetState(animationState);
				}
			}
		}

		public bool IsPlaying(string name = "")
		{
			if (!IsAnimValid())
			{
				return false;
			}
			if (name == string.Empty)
			{
				return EntityAnimation.isPlaying;
			}
			return EntityAnimation.IsPlaying(name);
		}

		private bool IsClipAnimVaild(string name)
		{
			if (IsAnimValid() && null != EntityAnimation.GetClip(name))
			{
				return true;
			}
			return false;
		}

		private float SetClipSpeed(string name, float time)
		{
			float result = 0f;
			AnimationState animationState = EntityAnimation[name];
			if (null != animationState && time > 0f)
			{
				result = animationState.length;
				animationState.speed = animationState.length / time;
			}
			return result;
		}

		private bool IsAnimValid()
		{
			if (EntityAnimation == null)
			{
				return false;
			}
			if (base.Entity.ResStatus != ResStatus.OK)
			{
				return false;
			}
			return true;
		}

		private static string NormalizeAssetName(string assetname)
		{
			if (string.IsNullOrEmpty(assetname))
			{
				return string.Empty;
			}
			if (assetname.Contains("Assets&Resources&"))
			{
				return UEEngineFileUtil.GetResourcePathNameByPath(assetname);
			}
			return assetname;
		}

		internal void OnAsyncClipReady(string animDataClipName)
		{
			if (string.IsNullOrEmpty(animDataClipName))
			{
				return;
			}
			UEAnimationParam pendingParam;
			if (mPendingAsyncAnims.TryGetValue(animDataClipName, out pendingParam))
			{
				mPendingAsyncAnims.Remove(animDataClipName);
				if (base.Entity != null && base.Entity.IsLoaded())
				{
					PlayActionAnimation(pendingParam);
				}
			}
		}

		private void OnAsyncAnimClipLoaded(string name, object obj)
		{
			if (UEEngineRoot.ResMgrImp != null && !string.IsNullOrEmpty(name))
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			}
			string norm = NormalizeAssetName(name);
			for (int i = mPendingAsyncAssetPaths.Count - 1; i >= 0; i--)
			{
				if (string.Equals(mPendingAsyncAssetPaths[i], norm, System.StringComparison.OrdinalIgnoreCase))
				{
					mPendingAsyncAssetPaths.RemoveAt(i);
				}
			}
			UEModel component = (base.Entity != null) ? base.Entity.GetComponent<UEModel>() : null;
			UEModelAnimation modelAnim = (component != null) ? component.ModelAnimation : null;
			if (null == (obj as AnimationClip) || base.Entity == null || !base.Entity.IsLoaded() || modelAnim == null || modelAnim.ClipData == null)
			{
				if (modelAnim != null && modelAnim.ClipData != null)
				{
					for (int i = 0; i < modelAnim.ClipData.Count; i++)
					{
						UEModelAnimationData d = modelAnim.ClipData[i];
						if (d != null && !string.IsNullOrEmpty(d.AnimDataClipName) && string.Equals(NormalizeAssetName(d.AnimName), norm, System.StringComparison.OrdinalIgnoreCase))
						{
							mPendingAsyncAnims.Remove(d.AnimDataClipName);
						}
					}
				}
				return;
			}
			for (int i = 0; i < modelAnim.ClipData.Count; i++)
			{
				UEModelAnimationData data = modelAnim.ClipData[i];
				if (data != null && string.Equals(NormalizeAssetName(data.AnimName), norm, System.StringComparison.OrdinalIgnoreCase))
				{
					if (data.SetAnimDataState())
					{
						OnAsyncClipReady(data.AnimDataClipName);
					}
				}
			}
		}
	}
}
