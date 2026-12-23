using System;

namespace UEEngine
{
	[UEDisplayName("控制器属性")]
	public class UEScnCtrl
	{
		public int Key;

		public int ControllerID;

		public string Name;

		public int Actived = 1;

		public int WaitTime;

		public int StopTime;

		public bool ActiveTimeInvalid;

		public bool StopTimeInvalid;

		public UEScnCtrlTime ActiveTime = new UEScnCtrlTime();

		public UEScnCtrlTime CStopTime = new UEScnCtrlTime();

		public int ActiveTimeRange;

		public int RepeatActived;

		public UEScnCtrl()
		{
			ActiveTime.Clear();
			CStopTime.Clear();
		}

		public void CloneData(UEScnCtrl data)
		{
			ControllerID = data.ControllerID;
			Name = data.Name;
			Actived = data.Actived;
			WaitTime = data.WaitTime;
			StopTime = data.StopTime;
			ActiveTimeInvalid = data.ActiveTimeInvalid;
			StopTimeInvalid = data.StopTimeInvalid;
			ActiveTime.CloneData(data.ActiveTime);
			CStopTime.CloneData(data.CStopTime);
			ActiveTimeRange = data.ActiveTimeRange;
			RepeatActived = data.RepeatActived;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Key = fs.Reader.ReadInt32();
			ControllerID = fs.Reader.ReadInt32();
			fs.Reader.ReadBytes(128);
			Actived = fs.Reader.ReadInt32();
			WaitTime = fs.Reader.ReadInt32();
			StopTime = fs.Reader.ReadInt32();
			ActiveTimeInvalid = fs.Reader.ReadBoolean();
			StopTimeInvalid = fs.Reader.ReadBoolean();
			ActiveTime.Load(fs, version);
			CStopTime.Load(fs, version);
			ActiveTimeRange = fs.Reader.ReadInt32();
			RepeatActived = fs.Reader.ReadInt32();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(Key);
			fs.Writer.Write(ControllerID);
			fs.Writer.Write(new byte[128]);
			fs.Writer.Write(Actived);
			fs.Writer.Write(WaitTime);
			fs.Writer.Write(StopTime);
			fs.Writer.Write(Convert.ToInt32(!ActiveTimeInvalid));
			fs.Writer.Write(Convert.ToInt32(!StopTimeInvalid));
			ActiveTime.Save(fs);
			CStopTime.Save(fs);
			fs.Writer.Write(ActiveTimeRange);
			fs.Writer.Write(RepeatActived);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(Key.GetType().FullName.ToString() + ": " + Key);
			file.WriteLine(ControllerID.GetType().ToString() + ": " + ControllerID);
			if (!string.IsNullOrEmpty(Name))
			{
				file.WriteLine(Name.GetType().ToString() + ": " + Name);
			}
			else
			{
				file.WriteLine("Name: " + Name);
			}
			file.WriteLine(Actived.GetType().ToString() + ": " + Actived);
			file.WriteLine(WaitTime.GetType().ToString() + ": " + WaitTime);
			file.WriteLine(StopTime.GetType().ToString() + ": " + StopTime);
			file.WriteLine(ActiveTimeInvalid.GetType().ToString() + ": " + ActiveTimeInvalid);
			file.WriteLine(StopTimeInvalid.GetType().ToString() + ": " + StopTimeInvalid);
			ActiveTime.WriteLog(file);
			CStopTime.WriteLog(file);
			file.WriteLine(ActiveTimeRange.GetType().ToString() + ": " + ActiveTimeRange);
			file.WriteLine(RepeatActived.GetType().ToString() + ": " + RepeatActived);
			return true;
		}

		public void Clear()
		{
			Key = 0;
			ControllerID = 0;
			Name = string.Empty;
			Actived = 1;
			WaitTime = 0;
			StopTime = 0;
			ActiveTimeInvalid = false;
			StopTimeInvalid = false;
			ActiveTimeRange = 0;
			RepeatActived = 0;
			ActiveTime.Clear();
			CStopTime.Clear();
		}
	}
}
