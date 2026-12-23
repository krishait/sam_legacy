namespace UEEngine
{
	[UEDisplayName("声音")]
	[UEActionDataTypeName(UEActionDataType.ActionSound)]
	public class UEActionSoundCompData : UEActionData
	{
		private string _SoundPath = string.Empty;

		private float _Volume = 1f;

		private float _Pitch = 1f;

		private bool _Loop;

		private bool _Is3DLevel = true;

		[UEDisplayName("声音片段路径")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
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

		public UEActionSoundCompData()
			: base(UEActionType.ActionSound)
		{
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
			EditSLBinary.SaveString(fs, SoundPath);
			fs.Writer.Write(Volume);
			fs.Writer.Write(Pitch);
			fs.Writer.Write(Loop);
			fs.Writer.Write(Is3DLevel);
			return true;
		}

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			SoundPath = (clone as UEActionSoundCompData).SoundPath;
			Volume = (clone as UEActionSoundCompData).Volume;
			Pitch = (clone as UEActionSoundCompData).Pitch;
			Loop = (clone as UEActionSoundCompData).Loop;
			Is3DLevel = (clone as UEActionSoundCompData).Is3DLevel;
			return true;
		}
	}
}
