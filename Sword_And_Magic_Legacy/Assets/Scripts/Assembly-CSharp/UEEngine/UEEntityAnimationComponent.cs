using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEEntityAnimationComponent : UEEntityComponent
	{
		private bool mPause;

		private Dictionary<string, UEAnimationMotion> mStopList = new Dictionary<string, UEAnimationMotion>();

		private List<string> mDelkeys = new List<string>();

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
				return false;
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
	}
}
