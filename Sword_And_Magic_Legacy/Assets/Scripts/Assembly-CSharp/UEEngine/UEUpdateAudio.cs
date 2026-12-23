using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEUpdateAudio
	{
		private const string UPDATE_AUDIO_PATHNAME = "Update/02_(Secret)_Master";

		protected GameObject mSoundObject;

		protected Dictionary<int, UEAudioClip> mChannelMap = new Dictionary<int, UEAudioClip>();

		protected List<int> mRemoveList = new List<int>();

		protected float mVolumeScale = 1f;

		protected UE_SOUND_TYPE mType;

		protected string mLastSound = string.Empty;

		private static UEUpdateAudio mInstance;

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

		public UEUpdateAudio()
		{
			mType = UE_SOUND_TYPE.SOUND_BACKGROUND;
		}

		public static UEUpdateAudio Get()
		{
			if (mInstance == null)
			{
				mInstance = new UEUpdateAudio();
			}
			return mInstance;
		}

		protected void CreateSoundObj()
		{
			if (null == mSoundObject)
			{
				mSoundObject = UEGameObjectUtil.NewGameObject("UpdateAudio");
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
			string resourcesLoadPathByName = UEEngineFileUtil.GetResourcesLoadPathByName(musicname);
			AudioClip audioClip = Resources.Load<AudioClip>(resourcesLoadPathByName);
			if (null != audioClip)
			{
				musicInMap.Play(audioClip, Vector3.zero);
			}
			return musicInMap.Param;
		}

		public UEAudioParam PlayMusic()
		{
			string text = "Update/02_(Secret)_Master";
			UEAudioClip musicInMap = GetMusicInMap(text);
			if (musicInMap != null)
			{
				if (musicInMap.PlayType == AUDIO_PLAY_TYPE.PLAYING)
				{
					return musicInMap.Param;
				}
				musicInMap.Stop();
				mChannelMap.Remove(text.GetHashCode());
			}
			CreateSoundObj();
			musicInMap = PlayMusicImpl(text);
			if (musicInMap == null)
			{
				return null;
			}
			string resourcesLoadPathByName = UEEngineFileUtil.GetResourcesLoadPathByName(text);
			AudioClip audioClip = Resources.Load<AudioClip>(resourcesLoadPathByName);
			if (null != audioClip)
			{
				musicInMap.Play(audioClip, Vector3.zero);
			}
			return musicInMap.Param;
		}

		public void StopMusic()
		{
			string text = "Update/02_(Secret)_Master";
			if (!string.IsNullOrEmpty(text))
			{
				UEAudioClip value = null;
				if (mChannelMap.TryGetValue(text.GetHashCode(), out value))
				{
					value.Stop();
				}
				mChannelMap.Remove(text.GetHashCode());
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
			mInstance = null;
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
			uEAudioParam.VolumeScaleOuter = mVolumeScale;
			UEAudioClip uEAudioClip = new UEAudioClip(audioSource, audioname, uEAudioParam);
			uEAudioClip.PlayType = AUDIO_PLAY_TYPE.LOADING_CLIP;
			mChannelMap.Add(audioname.GetHashCode(), uEAudioClip);
			return uEAudioClip;
		}

		protected void SetDefaultAudioSourceProperty(AudioSource source)
		{
			source.dopplerLevel = 1f;
			source.playOnAwake = false;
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
