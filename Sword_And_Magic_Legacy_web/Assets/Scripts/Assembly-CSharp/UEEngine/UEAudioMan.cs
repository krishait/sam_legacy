using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEAudioMan
	{
		public const float DefaultVolumeScale = 1f;

		public const float SURRPRESSTIME = 0.5f;

		public const float SURRPRESSVOLUME = 0.25f;

		private List<UEAudio> mSoundList = new List<UEAudio>();

		private UEAudio mBackGroundSound;

		private UEAudio mQuestSound;

		private UEAudio mUISound;

		private UEAudio mActionSound;

		private Dictionary<UE_SOUND_TYPE, float> _VolumeMap = new Dictionary<UE_SOUND_TYPE, float>();

		private bool mSurrpress;

		public bool IsSpeech { get; set; }

		public bool IsBgmVoiceMuted { get; private set; }

		public bool Surrpress
		{
			get
			{
				return mSurrpress;
			}
		}

		public UEAudioMan()
		{
			mBackGroundSound = new UEAudio(UE_SOUND_TYPE.SOUND_BACKGROUND, "BackGroundSound", this);
			mSoundList.Add(mBackGroundSound);
			mQuestSound = new UEAudio(UE_SOUND_TYPE.SOUND_QUEST, "QuestSound", this);
			mSoundList.Add(mQuestSound);
			mUISound = new UEAudio(UE_SOUND_TYPE.SOUND_UI, "UISound", this);
			mSoundList.Add(mUISound);
			mActionSound = new UEAudio(UE_SOUND_TYPE.SOUND_ACTION, "ActionSound", this);
			mSoundList.Add(mActionSound);
			SetMusicVolume(0.5f);
			SetSoundVolume(1f);
		}

		public void MuteBackgroundMusic(bool mute)
		{
			IsBgmVoiceMuted = mute;
			if (mBackGroundSound != null)
			{
				mBackGroundSound.UnityMute(mute || IsSpeech);
			}
		}

		public void UnityMute(bool mute)
		{
			IsSpeech = mute;
			for (int i = 0; i < mSoundList.Count; i++)
			{
				if (mSoundList[i] == mBackGroundSound)
				{
					mSoundList[i].UnityMute(mute || IsBgmVoiceMuted);
				}
				else
				{
					mSoundList[i].UnityMute(mute);
				}
			}
		}

		public void Mute(bool bmute)
		{
			if (bmute)
			{
				AudioListener.volume = 0f;
				float soundVolume = NGUITools.soundVolume;
				SetSaveScaleVolume(UE_SOUND_TYPE.SOUND_UI, soundVolume);
				NGUITools.soundVolume = 0f;
			}
			else
			{
				AudioListener.volume = 1f;
				float saveVolume = GetSaveVolume(UE_SOUND_TYPE.SOUND_UI);
				NGUITools.soundVolume = saveVolume;
			}
		}

		public void SetMusicVolume(float volume)
		{
			if (!(volume < 0f) && !(volume > 1f))
			{
				SetScaleVolume(UE_SOUND_TYPE.SOUND_BACKGROUND, volume);
			}
		}

		public void SetSoundVolume(float volume)
		{
			if (!(volume < 0f) && !(volume > 1f))
			{
				SetScaleVolume(UE_SOUND_TYPE.SOUND_ACTION, volume);
				SetScaleVolume(UE_SOUND_TYPE.SOUND_UI, volume);
				SetScaleVolume(UE_SOUND_TYPE.SOUND_QUEST, volume);
			}
		}

		public void PlayBackGroundSound(string musicname, float fadein, float fadeout)
		{
			PlayMusicInFade(musicname, fadein, fadeout);
		}

		public UEAudioParam PlayMusicInFade(string musicname, float fadein, float fadeout)
		{
			return mBackGroundSound.PlayMusicInFade(musicname, fadein, fadeout);
		}

		public UEAudioParam PlayMusic(string musicname)
		{
			return mBackGroundSound.PlayMusic(musicname);
		}

		public void StopMusic(string musicname)
		{
			mBackGroundSound.StopMusic(musicname);
		}

		public void StopAllMusic()
		{
			mBackGroundSound.StopAllSound();
		}

		public UEAudioParam PlayUISound(string soundname)
		{
			return PlaySoundByType(soundname, UE_SOUND_TYPE.SOUND_UI, Vector3.zero);
		}

		public UEAudioParam PlaySoundByType(string soundname, UE_SOUND_TYPE type, Vector3 pos)
		{
			UEAudio uEAudio = null;
			switch (type)
			{
			case UE_SOUND_TYPE.SOUND_ACTION:
				uEAudio = mActionSound;
				break;
			case UE_SOUND_TYPE.SOUND_QUEST:
				uEAudio = mQuestSound;
				break;
			case UE_SOUND_TYPE.SOUND_UI:
				uEAudio = mUISound;
				break;
			}
			if (uEAudio == null)
			{
				return null;
			}
			UEAudioClip uEAudioClip = uEAudio.PlaySound(soundname, pos);
			if (uEAudioClip == null)
			{
				return null;
			}
			return uEAudioClip.Param;
		}

		public void StopSound(string soundname, UE_SOUND_TYPE type)
		{
			UEAudio uEAudio = null;
			switch (type)
			{
			case UE_SOUND_TYPE.SOUND_ACTION:
				uEAudio = mActionSound;
				break;
			case UE_SOUND_TYPE.SOUND_QUEST:
				uEAudio = mQuestSound;
				break;
			case UE_SOUND_TYPE.SOUND_UI:
				uEAudio = mUISound;
				break;
			}
			if (uEAudio != null)
			{
				uEAudio.StopSound(soundname);
			}
		}

		internal void BeginSurrpress()
		{
			if (!mSurrpress)
			{
				mSurrpress = true;
				mBackGroundSound.BeginSurrpress(0.5f);
				mUISound.BeginSurrpress(0.5f);
				mActionSound.BeginSurrpress(0.5f);
			}
		}

		internal void EndSurrpress()
		{
			if (mSurrpress)
			{
				mSurrpress = false;
				mBackGroundSound.EndSurrpress(0.5f);
				mUISound.EndSurrpress(0.5f);
				mActionSound.EndSurrpress(0.5f);
			}
		}

		internal void Destroy()
		{
			mSurrpress = false;
			for (int i = 0; i < mSoundList.Count; i++)
			{
				mSoundList[i].Destroy();
			}
			mSoundList.Clear();
			_VolumeMap.Clear();
			mActionSound = null;
			mUISound = null;
			mQuestSound = null;
			mBackGroundSound = null;
		}

		protected void SetScaleVolume(UE_SOUND_TYPE type, float volume)
		{
			SetSaveScaleVolume(type, volume);
			if (type == UE_SOUND_TYPE.SOUND_UI)
			{
				NGUITools.soundVolume = volume;
			}
			SetChannelScale(type, volume);
		}

		protected float GetScaleVolume(UE_SOUND_TYPE type)
		{
			if (_VolumeMap.ContainsKey(type))
			{
				return _VolumeMap[type];
			}
			return 0f;
		}

		protected void SetSaveScaleVolume(UE_SOUND_TYPE type, float volume)
		{
			if (_VolumeMap.ContainsKey(type))
			{
				_VolumeMap[type] = volume;
			}
			else
			{
				_VolumeMap.Add(type, volume);
			}
		}

		protected float GetSaveVolume(UE_SOUND_TYPE type)
		{
			float value = 0f;
			_VolumeMap.TryGetValue(type, out value);
			return value;
		}

		internal void Update()
		{
			for (int i = 0; i < mSoundList.Count; i++)
			{
				mSoundList[i].Update();
			}
			if (mSurrpress && !mQuestSound.HasClipInPlay())
			{
				EndSurrpress();
			}
		}

		private void SetChannelScale(UE_SOUND_TYPE type, float scale)
		{
			for (int i = 0; i < mSoundList.Count; i++)
			{
				if (mSoundList[i].SoundType == type)
				{
					mSoundList[i].SetVolumeScale(scale);
				}
			}
		}
	}
}
