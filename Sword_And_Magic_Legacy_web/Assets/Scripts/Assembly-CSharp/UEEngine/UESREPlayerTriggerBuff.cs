namespace UEEngine
{
	public class UESREPlayerTriggerBuff : UEScnRegionEvent
	{
		public uint BuffSkillID { get; set; }

		public int BuffSkillLvl { get; set; }

		public UESREPlayerTriggerBuff()
			: base(REGION_EVENT_TYPE.EVENT_TRIGGER_BUFF)
		{
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			UESREPlayerTriggerBuff uESREPlayerTriggerBuff = data as UESREPlayerTriggerBuff;
			if (uESREPlayerTriggerBuff != null)
			{
				BuffSkillID = uESREPlayerTriggerBuff.BuffSkillID;
				BuffSkillLvl = uESREPlayerTriggerBuff.BuffSkillLvl;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			BuffSkillID = fs.Reader.ReadUInt32();
			BuffSkillLvl = fs.Reader.ReadInt32();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(BuffSkillID);
			fs.Writer.Write(BuffSkillLvl);
			return true;
		}
	}
}
