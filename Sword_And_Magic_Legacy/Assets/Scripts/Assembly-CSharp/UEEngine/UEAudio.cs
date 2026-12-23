using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEAudio
	{
		protected GameObject mSoundObject;

		protected Dictionary<int, UEAudioClip> mChannelMap = new Dictionary<int, UEAudioClip>();

		protected List<int> mRemoveList = new List<int>();

		protected float mVolumeScale = 1f;

		protected UE_SOUND_TYPE mType;

		protected string mLastSound = string.Empty;

		protected UEAudioMan mParent;

		public float VolumeScale
		{
			get
			{
				return mVolumeScale;
			}
			set
			{
				mVolumeScale = value;
			}
		}

		public UE_SOUND_TYPE SoundType
		{
			get
			{
				return mType;
			}
		}

		public UEAudio(UE_SOUND_TYPE type, string audioname, UEAudioMan parent)
		{
			mParent = parent;
			mType = type;
			mSoundObject = UEGameObjectUtil.NewGameObject(audioname);
			if (Application.isPlaying)
			{
				Object.DontDestroyOnLoad(mSoundObject);
			}
		}

		public UEAudioParam PlayMusicInFade(string musicname, float fadein, float fadeout)
		{
			UEAudioClip musicInMap = GetMusicInMap(musicname);
			if (musicInMap != null)
			{
				if (musicInMap.PlayType == AUDIO_PLAY_TYPE.PLAYING)
				{
					return musicInMap.Param;
				}
				musicInMap.Stop();
				mChannelMap.Remove(musicname.GetHashCode());
			}
			UEAudioClip clipInMap = GetClipInMap(mLastSound);
			if (clipInMap != null)
			{
				clipInMap.PlayType = AUDIO_PLAY_TYPE.FADEINGOUT;
				if (fadeout > 0f)
				{
					if (clipInMap.Surrpress)
					{
						clipInMap.StopFade();
					}
					clipInMap.BeginFade(fadeout, clipInMap.Param.VolumeScale, 0f);
				}
				else
				{
					clipInMap.PlayType = AUDIO_PLAY_TYPE.FINISHED;
				}
			}
			musicInMap = PlayMusicImpl(musicname);
			if (musicInMap == null)
			{
				return null;
			}
			musicInMap.PlayType = AUDIO_PLAY_TYPE.BEFORE_FADEIN;
			musicInMap.Param.FadeTime = fadein;
			musicInMap.Param.FadeBeginVolum = 0f;
			musicInMap.Param.FadeEndVolum = 1f;
			mLastSound = musicname;
			UEEngineRoot.ResMgrImp.GetAsset(musicname, OnLoadSoundInLoop, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.GAME_LIFE);
			return musicInMap.Param;
		}

		public UEAudioParam PlayMusic(string musicname)
		{
			UEAudioClip musicInMap = GetMusicInMap(musicname);
			if (musicInMap != null)
			{
				if (musicInMap.PlayType == AUDIO_PLAY_TYPE.PLAYING)
				{
					return musicInMap.Param;
				}
				musicInMap.Stop();
				mChannelMap.Remove(musicname.GetHashCode());
			}
			musicInMap = PlayMusicImpl(musicname);
			if (musicInMap == null)
			{
				return null;
			}
			UEEngineRoot.ResMgrImp.GetAsset(musicname, OnLoadSoundInLoop, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.GAME_LIFE);
			return musicInMap.Param;
		}

		public UEAudioClip PlaySound(string audioname, Vector3 pos)
		{
			UEAudioClip uEAudioClip = null;
			if (null == mSoundObject || string.IsNullOrEmpty(audioname))
			{
				return null;
			}
			return PlaySoundImpl(audioname, pos);
		}

		public void StopMusic(string audioname)
		{
			if (!string.IsNullOrEmpty(audioname))
			{
				UEAudioClip value = null;
				if (mChannelMap.TryGetValue(audioname.GetHashCode(), out value))
				{
					value.Stop();
				}
				mChannelMap.Remove(audioname.GetHashCode());
			}
		}

		public void StopSound(string soundname)
		{
			if (!string.IsNullOrEmpty(soundname))
			{
				UEAudioClip clipInMap = GetClipInMap(soundname);
				if (clipInMap != null)
				{
					clipInMap.Stop();
					mChannelMap.Remove(clipInMap.GetHashCode());
				}
			}
		}

		public void StopAllSound()
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Stop();
			}
			mChannelMap.Clear();
		}

		internal void UnityMute(bool mute)
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.UnityMute(mute);
			}
		}

		internal void BeginSurrpress(float time)
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				value.BeginSurrpress(time);
			}
		}

		internal void EndSurrpress(float time)
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				value.EndSurrpress(time);
			}
		}

		internal bool HasClipInPlay()
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				if (value.PlayType == AUDIO_PLAY_TYPE.PLAYING)
				{
					return true;
				}
			}
			return false;
		}

		protected UEAudioClip GetMusicInMap(string name)
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				if (value.ClipName == name)
				{
					return value;
				}
			}
			return null;
		}

		protected UEAudioClip GetClipInMap(string name)
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				if (value.ClipName == name && value.PlayType == AUDIO_PLAY_TYPE.PLAYING)
				{
					return value;
				}
			}
			return null;
		}

		public void SetVolumeScale(float scale)
		{
			if (mVolumeScale != scale)
			{
				mVolumeScale = scale;
			}
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Param.VolumeScaleOuter = mVolumeScale;
			}
		}

		public virtual void Destroy()
		{
			ClearChannel();
			if (null != mSoundObject)
			{
				UEGameObjectUtil.Destroy(mSoundObject);
				mSoundObject = null;
			}
		}

		public void Update()
		{
			mRemoveList.Clear();
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				value.Update();
				if (value.PlayType == AUDIO_PLAY_TYPE.FINISHED)
				{
					value.Stop();
					mRemoveList.Add(enumerator.Current.Key);
				}
			}
			if (mRemoveList.Count != 0)
			{
				for (int i = 0; i < mRemoveList.Count; i++)
				{
					mChannelMap.Remove(mRemoveList[i]);
				}
			}
		}

		protected void ClearChannel()
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				value.Stop();
			}
			mChannelMap.Clear();
		}

		protected UEAudioClip PlayMusicImpl(string audioname)
		{
			AudioSource audioSource = mSoundObject.AddComponent<AudioSource>();
			SetDefaultAudioSourceProperty(audioSource);
			UEAudioParam uEAudioParam = new UEAudioParam();
			uEAudioParam.Reset();
			uEAudioParam.Loop = true;
			if (mParent != null)
			{
				uEAudioParam.Mute = mParent.IsSpeech || mParent.IsBgmVoiceMuted;
			}
			uEAudioParam.VolumeScaleOuter = mVolumeScale;
			UEAudioClip uEAudioClip = new UEAudioClip(audioSource, audioname, uEAudioParam);
			uEAudioClip.PlayType = AUDIO_PLAY_TYPE.LOADING_CLIP;
			mChannelMap.Add(audioname.GetHashCode(), uEAudioClip);
			return uEAudioClip;
		}

		protected UEAudioClip PlaySoundImpl(string soundname, Vector3 pos)
		{
			GameObject gameObject = mSoundObject;
			if (pos != Vector3.zero)
			{
				gameObject = UEGameObjectUtil.NewGameObject("sound_" + soundname);
				gameObject.transform.parent = mSoundObject.transform;
				gameObject.transform.position = pos;
			}
			AudioSource audioSource = gameObject.AddComponent<AudioSource>();
			SetDefaultAudioSourceProperty(audioSource);
			UEAudioParam uEAudioParam = new UEAudioParam();
			uEAudioParam.Reset();
			uEAudioParam.Loop = false;
			if (mParent != null)
			{
				uEAudioParam.Mute = mParent.IsSpeech;
			}
			uEAudioParam.VolumeScaleOuter = mVolumeScale;
			UEAudioClip uEAudioClip = new UEAudioClip(audioSource, soundname, uEAudioParam);
			if (pos != Vector3.zero)
			{
				uEAudioClip.AudioSourceObj = gameObject;
			}
			uEAudioClip.PlayType = AUDIO_PLAY_TYPE.LOADING_CLIP;
			mChannelMap.Add(uEAudioClip.GetHashCode(), uEAudioClip);
			UEEngineRoot.ResMgrImp.GetAsset(soundname, OnLoadSoundInOnce, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.GAME_LIFE);
			return uEAudioClip;
		}

		protected void SetDefaultAudioSourceProperty(AudioSource source)
		{
			source.dopplerLevel = 1f;
			source.playOnAwake = false;
		}

		protected void OnLoadSoundInLoop(string name, object obj)
		{
			AudioClip audioClip = obj as AudioClip;
			UEAudioClip value = null;
			if (mChannelMap.TryGetValue(name.GetHashCode(), out value))
			{
				if (audioClip == null)
				{
					UEEngineRoot.ResMgrImp.ReleaseAsset(name);
					value.Stop();
				}
				else
				{
					value.Play(audioClip, Vector3.zero);
				}
			}
			else
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			}
		}

		protected void OnLoadSoundInOnce(string name, object obj)
		{
			AudioClip audioClip = obj as AudioClip;
			UEAudioClip noPlayClip = GetNoPlayClip(name);
			if (noPlayClip != null)
			{
				if (null == audioClip)
				{
					UEEngineRoot.ResMgrImp.ReleaseAsset(name);
					noPlayClip.Stop();
					return;
				}
				if (mType == UE_SOUND_TYPE.SOUND_QUEST && mParent != null)
				{
					mParent.BeginSurrpress();
				}
				noPlayClip.Play(audioClip, Vector3.zero);
				if ((mType == UE_SOUND_TYPE.SOUND_ACTION || mType == UE_SOUND_TYPE.SOUND_UI) && mParent != null && mParent.Surrpress)
				{
					noPlayClip.Surrpress = true;
					noPlayClip.Param.VolumeScale = 0.25f;
				}
			}
			else
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(name);
			}
		}

		protected UEAudioClip GetNoPlayClip(string name)
		{
			Dictionary<int, UEAudioClip>.Enumerator enumerator = mChannelMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEAudioClip value = enumerator.Current.Value;
				if (value.ClipName == name && (value.PlayType == AUDIO_PLAY_TYPE.LOADING_CLIP || value.PlayType == AUDIO_PLAY_TYPE.BEFORE_FADEIN))
				{
					return value;
				}
			}
			return null;
		}
	}
}
