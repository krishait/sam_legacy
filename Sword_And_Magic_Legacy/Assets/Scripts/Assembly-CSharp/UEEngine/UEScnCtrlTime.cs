namespace UEEngine
{
	public class UEScnCtrlTime
	{
		public int Year = -1;

		public int Month = -1;

		public int Week = -1;

		public int Day = -1;

		public int Hours = -1;

		public int Minutes;

		public void CloneData(UEScnCtrlTime data)
		{
			Year = data.Year;
			Month = data.Month;
			Week = data.Week;
			Day = data.Day;
			Hours = data.Hours;
			Minutes = data.Minutes;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Year = fs.Reader.ReadInt32();
			Month = fs.Reader.ReadInt32();
			Week = fs.Reader.ReadInt32();
			Day = fs.Reader.ReadInt32();
			Hours = fs.Reader.ReadInt32();
			Minutes = fs.Reader.ReadInt32();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(Year);
			fs.Writer.Write(Month);
			fs.Writer.Write(Week);
			fs.Writer.Write(Day);
			fs.Writer.Write(Hours);
			fs.Writer.Write(Minutes);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(Year.GetType().ToString() + ": " + Year);
			file.WriteLine(Month.GetType().ToString() + ": " + Month);
			file.WriteLine(Week.GetType().ToString() + ": " + Week);
			file.WriteLine(Day.GetType().ToString() + ": " + Day);
			file.WriteLine(Hours.GetType().ToString() + ": " + Hours);
			file.WriteLine(Minutes.GetType().ToString() + ": " + Minutes);
			return true;
		}

		public void Clear()
		{
			Year = -1;
			Month = -1;
			Week = -1;
			Day = -1;
			Hours = -1;
			Minutes = 0;
		}
	}
}
