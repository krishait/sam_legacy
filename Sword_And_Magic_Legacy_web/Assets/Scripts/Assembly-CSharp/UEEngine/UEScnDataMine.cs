namespace UEEngine
{
	public class UEScnDataMine : UEScnData
	{
		public UEScnMineArea Area { get; set; }

		public UEScnMineAIGen AIGen { get; set; }

		public UEScnDataMine()
			: base(ScnDataType.SDT_MINE)
		{
			Area = new UEScnMineArea();
			AIGen = new UEScnMineAIGen();
		}

		public override void CloneData(UEScnData data)
		{
			base.CloneData(data);
			UEScnDataMine uEScnDataMine = data as UEScnDataMine;
			if (uEScnDataMine != null)
			{
				Area.CloneData(uEScnDataMine.Area);
				AIGen.CloneData(uEScnDataMine.AIGen);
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
