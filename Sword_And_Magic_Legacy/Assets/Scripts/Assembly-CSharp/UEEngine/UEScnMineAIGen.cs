namespace UEEngine
{
	[UEDisplayName("矿物属性")]
	public class UEScnMineAIGen
	{
		public int ResType;

		public int Template;

		public int Refresh;

		public int Number = 1;

		public float HeiOff;

		public void CloneData(UEScnMineAIGen data)
		{
			ResType = data.ResType;
			Template = data.Template;
			Refresh = data.Refresh;
			Number = data.Number;
			HeiOff = data.HeiOff;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			ResType = fs.Reader.ReadInt32();
			Template = fs.Reader.ReadInt32();
			Refresh = fs.Reader.ReadInt32();
			Number = fs.Reader.ReadInt32();
			HeiOff = fs.Reader.ReadInt32();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(ResType);
			fs.Writer.Write(Template);
			fs.Writer.Write(Refresh);
			fs.Writer.Write(Number);
			fs.Writer.Write(HeiOff);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(ResType.GetType().ToString() + ": " + ResType);
			file.WriteLine(Template.GetType().ToString() + ": " + Template);
			file.WriteLine(Refresh.GetType().ToString() + ": " + Refresh);
			file.WriteLine(Number.GetType().ToString() + ": " + Number);
			file.WriteLine(HeiOff.GetType().ToString() + ": " + HeiOff);
			return true;
		}
	}
}
