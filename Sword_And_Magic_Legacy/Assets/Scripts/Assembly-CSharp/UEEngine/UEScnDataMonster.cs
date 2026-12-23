namespace UEEngine
{
	public class UEScnDataMonster : UEScnData
	{
		public UEScnNpcArea Area { get; set; }

		public UEScnNpcAIGen AIGen { get; set; }

		public UEScnDataMonster()
			: base(ScnDataType.SDT_MONSTER)
		{
			Area = new UEScnNpcArea();
			AIGen = new UEScnNpcAIGen();
			AIGen.NPCType = NpcCreateType.Monster;
		}

		public override void CloneData(UEScnData data)
		{
			base.CloneData(data);
			UEScnDataMonster uEScnDataMonster = data as UEScnDataMonster;
			if (uEScnDataMonster != null)
			{
				Area.CloneData(uEScnDataMonster.Area);
				AIGen.CloneData(uEScnDataMonster.AIGen);
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version > 3)
			{
				return false;
			}
			Area.Load(fs, version);
			AIGen.Load(fs, version);
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			Area.AreaID = base.ID;
			Area.ExportID = (int)base.ID;
			Area.Save(fs);
			AIGen.Save(fs);
			return true;
		}

		public override bool WriteLog(UETextFile file)
		{
			if (!base.WriteLog(file))
			{
				return false;
			}
			Area.WriteLog(file);
			AIGen.WriteLog(file);
			return true;
		}
	}
}
