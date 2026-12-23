using UnityEngine;

namespace UEEngine
{
	public class UEAudioClip
	{
		private AudioClip mLastClip;

		private UEAudioFadeInfo mFade;

		public string ClipName { get; private set; }

		public UEAudioParam Param { get; private set; }

		public AudioSource AudioSource { get; set; }

		public GameObject AudioSourceObj { get; set; }

		public AUDIO_PLAY_TYPE PlayType { get; set; }

		public bool Surrpress { get; set; }

		public UEAudioClip(AudioSource audioSource, string clipname, UEAudioParam param)
		{
			ClipName = clipname;
			Param = param;
			AudioSource = audioSource;
			AudioSource.rolloffMode = AudioRolloffMode.Linear;
			PlayType = AUDIO_PLAY_TYPE.NONE;
		}

		internal void UnityMute(bool mute)
		{
			if (Param != null)
			{
				Param.Mute = mute;
			}
			if (null != AudioSource)
			{
				AudioSource.mute = mute;
			}
		}

		internal void BeginSurrpress(float time)
		{
			if (Surrpress || PlayType == AUDIO_PLAY_TYPE.FADEINGOUT)
			{
				UELogMan.LogMsg("clip begin surrpress is surrpress or is fadeout: " + ClipName + " Surrpress: " + Surrpress + " playtype: " + PlayType);
			}
			else
			{
				Surrpress = true;
				if (mFade != null)
				{
					StopFade();
				}
				BeginFade(time, 1f, 0.25f);
				UELogMan.LogMsg("clipbegin surrpress: " + ClipName);
			}
		}

		internal void EndSurrpress(float time)
		{
			if (Surrpress)
			{
				Surrpress = false;
				if (mFade != null)
				{
					StopFade();
				}
				BeginFade(time, 0.25f, 1f);
				UELogMan.LogMsg("clip EndSurrpress : " + ClipName + " playtype: " + PlayType);
			}
		}

		public void BeginFade(float fadetime, float beginvolum, float endvolum)
		{
			if (mFade == null && fadetime != 0f && beginvolum != endvolum)
			{
				mFade = new UEAudioFadeInfo(Param);
				mFade.BeginFade(fadetime, beginvolum, endvolum);
			}
		}

		public void StopFade()
		{
			if (mFade != null)
			{
				mFade.StopFade();
				mFade = null;
			}
		}

		public void Update()
		{
			if (PlayType != AUDIO_PLAY_TYPE.PLAYING && PlayType != AUDIO_PLAY_TYPE.FADEINGOUT)
			{
				return;
			}
			if (mFade != null)
			{
				mFade.Update();
				if (mFade.IsFadeOut())
				{
					StopFade();
					if (PlayType == AUDIO_PLAY_TYPE.FADEINGOUT)
					{
						PlayType = AUDIO_PLAY_TYPE.FINISHED;
					}
				}
			}
			if (Param != null && Param.Dirty)
			{
				SetSouceInfo();
			}
			if (null == AudioSource)
			{
				PlayType = AUDIO_PLAY_TYPE.FINISHED;
			}
			else if (!IsClipPlaying())
			{
				PlayType = AUDIO_PLAY_TYPE.FINISHED;
			}
		}

		public void OnDestroy()
		{
			Stop();
		}

		public void Play(AudioClip clip, Vector3 pos)
		{
			if (null == AudioSource || null == clip)
			{
				PlayType = AUDIO_PLAY_TYPE.FINISHED;
				return;
			}
			SetSouceInfo();
			AudioSource.clip = clip;
			AudioSource.gameObject.SetActive(true);
			AudioSource.enabled = true;
			AudioSource.Play();
			if (pos != Vector3.zero)
			{
				AudioSource.transform.position = pos;
			}
			mLastClip = clip;
			if (PlayType == AUDIO_PLAY_TYPE.BEFORE_FADEIN)
			{
				BeginFade(Param.FadeTime, Param.FadeBeginVolum, Param.FadeEndVolum);
			}
			PlayType = AUDIO_PLAY_TYPE.PLAYING;
		}

		public void SetAudioSourcePos(Vector3 pos)
		{
			if (!(null == AudioSource) && !(pos == Vector3.zero))
			{
				AudioSource.transform.position = pos;
			}
		}

		public void Stop()
		{
			StopFade();
			Surrpress = false;
			PlayType = AUDIO_PLAY_TYPE.FINISHED;
			ReleaseAsset();
			if (null != AudioSourceObj)
			{
				UEGameObjectUtil.Destroy(AudioSourceObj);
			}
			else if (null != AudioSource)
			{
				AudioSource.enabled = false;
				AudioSource.mute = false;
				UEGameObjectUtil.Destroy(AudioSource);
			}
			AudioSource = null;
			AudioSourceObj = null;
			mLastClip = null;
		}

		protected void SetSouceInfo()
		{
			if (Param == null || !Param.Dirty)
			{
				return;
			}
			Param.Dirty = false;
			if (!(null == AudioSource))
			{
				if (AudioSource.loop != Param.Loop)
				{
					AudioSource.loop = Param.Loop;
				}
				if (AudioSource.pitch != Param.Pitch)
				{
					AudioSource.pitch = Param.Pitch;
				}
				if (AudioSource.volume != Param.RealVolume)
				{
					AudioSource.volume = Param.RealVolume;
				}
				if (AudioSource.spatialBlend != Param.Level3D)
				{
					AudioSource.spatialBlend = Param.Level3D;
				}
				if (AudioSource.priority != Param.Priority)
				{
					AudioSource.priority = Param.Priority;
				}
				if (AudioSource.minDistance != Param.MinDistance)
				{
					AudioSource.minDistance = Param.MinDistance;
				}
				if (AudioSource.maxDistance != Param.MaxDistance)
				{
					AudioSource.maxDistance = Param.MaxDistance;
				}
				if (AudioSource.mute != Param.Mute)
				{
					AudioSource.mute = Param.Mute;
				}
			}
		}

		protected void ReleaseAsset()
		{
			if (!(null == AudioSource) && !(null == AudioSource.clip))
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(ClipName);
			}
		}

		public bool IsClipPlaying()
		{
			return (bool)AudioSource && AudioSource.isPlaying;
		}
	}
}
