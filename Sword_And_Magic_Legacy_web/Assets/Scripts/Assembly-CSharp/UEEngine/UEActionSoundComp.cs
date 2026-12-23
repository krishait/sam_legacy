namespace UEEngine
{
	[UEActionTypeName(UEActionType.ActionSound)]
	[UEDisplayName("声音")]
	public class UEActionSoundComp : UEActionComponent
	{
		private string _SoundPath = string.Empty;

		private float _Volume = 1f;

		private float _Pitch = 1f;

		private bool _Loop;

		private bool _Is3DLevel = true;

		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		[UEDisplayName("声音片段路径")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string SoundPath
		{
			get
			{
				return _SoundPath;
			}
			set
			{
				_SoundPath = value;
			}
		}

		[UEDisplayName("音量(1为正常)")]
		public float Volume
		{
			get
			{
				return _Volume;
			}
			set
			{
				_Volume = value;
			}
		}

		[UEDisplayName("声音加速和缓慢(1为正常速度)")]
		public float Pitch
		{
			get
			{
				return _Pitch;
			}
			set
			{
				_Pitch = value;
			}
		}

		[UEDisplayName("是否循环")]
		public bool Loop
		{
			get
			{
				return _Loop;
			}
			set
			{
				_Loop = value;
			}
		}

		[UEDisplayName("是否3维声音")]
		public bool Is3DLevel
		{
			get
			{
				return _Is3DLevel;
			}
			set
			{
				_Is3DLevel = value;
			}
		}

		public UEActionSoundComp()
			: base(UEActionType.ActionSound)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			if (uEActorEntity == null)
			{
				return false;
			}
			UEAudioParam uEAudioParam = null;
			uEAudioParam = ((!Loop) ? UEEngineRoot.SoundMan.PlaySoundByType(SoundPath, UE_SOUND_TYPE.SOUND_ACTION, base.Entity.Position) : UEEngineRoot.SoundMan.PlayMusic(SoundPath));
			if (uEAudioParam != null)
			{
				uEAudioParam.Volume = Volume;
				uEAudioParam.Pitch = Pitch;
				uEAudioParam.Level3D = (_Is3DLevel ? 1 : 0);
			}
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (Loop && UEEngineRoot.SoundMan != null)
			{
				UEEngineRoot.SoundMan.StopMusic(SoundPath);
			}
		}

		internal override void PreLoad(LOADPRIORITY priority = LOADPRIORITY.NORMAL, ASSET_STAY_TYPE staytype = ASSET_STAY_TYPE.USE_LIFE)
		{
			base.PreLoad(priority, staytype);
			if (!string.IsNullOrEmpty(SoundPath))
			{
				UEEngineRoot.ResMgrImp.PreloadAsset(SoundPath);
			}
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			SoundPath = (clone as UEActionSoundComp).SoundPath;
			Volume = (clone as UEActionSoundComp).Volume;
			Pitch = (clone as UEActionSoundComp).Pitch;
			Loop = (clone as UEActionSoundComp).Loop;
			Is3DLevel = (clone as UEActionSoundComp).Is3DLevel;
			return true;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			SoundPath = EditSLBinary.LoadString(fs);
			if (SoundPath.Contains("Assets&Resources&"))
			{
				SoundPath = UEEngineFileUtil.GetResourcePathNameByPath(SoundPath);
			}
			if (version == 11)
			{
				Volume = UEMathUtil.ConvertToFloat(fs.Reader.ReadInt32());
				Pitch = UEMathUtil.ConvertToFloat(fs.Reader.ReadInt32());
			}
			else
			{
				Volume = fs.Reader.ReadSingle();
				Pitch = fs.Reader.ReadSingle();
			}
			Loop = fs.Reader.ReadBoolean();
			Is3DLevel = fs.Reader.ReadBoolean();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			if (SoundPath.Contains("Assets&Resources&"))
			{
				SoundPath = UEEngineFileUtil.GetResourcePathNameByPath(SoundPath);
			}
			EditSLBinary.SaveString(fs, SoundPath);
			fs.Writer.Write(Volume);
			fs.Writer.Write(Pitch);
			fs.Writer.Write(Loop);
			fs.Writer.Write(Is3DLevel);
			return true;
		}
	}
}
