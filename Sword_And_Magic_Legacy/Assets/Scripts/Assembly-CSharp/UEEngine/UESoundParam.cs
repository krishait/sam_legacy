using System.Text.RegularExpressions;

namespace UEEngine
{
	[UEDisplayName("声音属性")]
	public class UESoundParam
	{
		private string mSoundPath = string.Empty;

		private float mVolume = 1f;

		private float mPitch = 1f;

		private bool mLoop;

		private bool mIs3DLevel = true;

		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("声音片段路径")]
		public string SoundPath
		{
			get
			{
				return mSoundPath;
			}
			set
			{
				mSoundPath = value;
			}
		}

		[UEDisplayName("音量(1为正常)")]
		public float Volume
		{
			get
			{
				return mVolume;
			}
			set
			{
				mVolume = value;
			}
		}

		[UEDisplayName("声音加速和缓慢(1为正常速度)")]
		public float Pitch
		{
			get
			{
				return mPitch;
			}
			set
			{
				mPitch = value;
			}
		}

		[UEDisplayName("声音是否循环")]
		public bool Loop
		{
			get
			{
				return mLoop;
			}
			set
			{
				mLoop = value;
			}
		}

		[UEDisplayName("声音是否3维声音")]
		public bool Is3DLevel
		{
			get
			{
				return mIs3DLevel;
			}
			set
			{
				mIs3DLevel = value;
			}
		}

		public void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			if (!string.IsNullOrEmpty(SoundPath))
			{
				UEEngineRoot.ResMgrImp.PreloadAsset(SoundPath);
			}
		}

		public bool PlaySound(UEEntity entity)
		{
			if (entity == null || string.IsNullOrEmpty(SoundPath))
			{
				return true;
			}
			if (!UEEngineRoot.ResMgrImp.HasAsset(SoundPath))
			{
				return false;
			}
			UEAudioParam uEAudioParam = null;
			uEAudioParam = ((!Loop) ? UEEngineRoot.SoundMan.PlaySoundByType(SoundPath, UE_SOUND_TYPE.SOUND_ACTION, entity.Position) : UEEngineRoot.SoundMan.PlayMusic(SoundPath));
			if (uEAudioParam != null)
			{
				uEAudioParam.Level3D = (Is3DLevel ? 1 : 0);
				uEAudioParam.Volume = Volume;
			}
			return true;
		}

		public void StopSound()
		{
			if (Loop)
			{
				UEEngineRoot.SoundMan.StopMusic(SoundPath);
			}
		}

		public bool IsChinese(string CString)
		{
			return Regex.IsMatch(CString, "^[\\u4e00-\\u9fa5]+$");
		}

		internal bool CloneData(UESoundParam audio)
		{
			if (audio == null)
			{
				return false;
			}
			SoundPath = audio.SoundPath;
			Loop = audio.Loop;
			Volume = audio.Volume;
			Pitch = audio.Pitch;
			Is3DLevel = audio.Is3DLevel;
			return true;
		}

		internal bool Save(UEBinaryFile fs)
		{
			if (fs == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, SoundPath);
			fs.Writer.Write(Loop);
			fs.Writer.Write(Volume);
			fs.Writer.Write(Pitch);
			fs.Writer.Write(Is3DLevel);
			return true;
		}

		internal bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null)
			{
				return false;
			}
			SoundPath = EditSLBinary.LoadString(fs);
			Loop = fs.Reader.ReadBoolean();
			Volume = fs.Reader.ReadSingle();
			Pitch = fs.Reader.ReadSingle();
			Is3DLevel = fs.Reader.ReadBoolean();
			return true;
		}
	}
}
