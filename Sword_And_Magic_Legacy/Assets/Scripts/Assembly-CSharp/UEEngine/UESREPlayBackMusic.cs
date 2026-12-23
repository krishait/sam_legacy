namespace UEEngine
{
	public class UESREPlayBackMusic : UEScnRegionEvent
	{
		public float TransSecond { get; set; }

		public bool ChangeToDefault { get; set; }

		public string BackMusicName { get; set; }

		public UESREPlayBackMusic()
			: base(REGION_EVENT_TYPE.EVENT_PLAY_BACKMUSIC)
		{
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			UESREPlayBackMusic uESREPlayBackMusic = data as UESREPlayBackMusic;
			if (uESREPlayBackMusic != null)
			{
				TransSecond = uESREPlayBackMusic.TransSecond;
				ChangeToDefault = uESREPlayBackMusic.ChangeToDefault;
				BackMusicName = uESREPlayBackMusic.BackMusicName;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			TransSecond = fs.Reader.ReadSingle();
			ChangeToDefault = EditSLBinary.LoadBool(fs);
			BackMusicName = EditSLBinary.LoadString(fs);
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(TransSecond);
			EditSLBinary.SaveBool(fs, ChangeToDefault);
			EditSLBinary.SaveString(fs, BackMusicName);
			return true;
		}
	}
}
