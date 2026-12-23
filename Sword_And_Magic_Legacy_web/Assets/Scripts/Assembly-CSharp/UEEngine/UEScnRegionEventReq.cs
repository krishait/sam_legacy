using System;

namespace UEEngine
{
	public class UEScnRegionEventReq
	{
		public int PlayerLevel { get; set; }

		public uint BuffIDReq { get; set; }

		public int BuffLvlReq { get; set; }

		public uint TaskIDReq { get; set; }

		public TASK_STATUS TaskStatusReq { get; set; }

		public bool NoRepeatReq { get; set; }

		public RELATION_LOGIC RelLogicReq { get; set; }

		public void CloneData(UEScnRegionEventReq data)
		{
			PlayerLevel = data.PlayerLevel;
			BuffIDReq = data.BuffIDReq;
			BuffLvlReq = data.BuffLvlReq;
			TaskIDReq = data.TaskIDReq;
			TaskStatusReq = data.TaskStatusReq;
			NoRepeatReq = data.NoRepeatReq;
			RelLogicReq = data.RelLogicReq;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			PlayerLevel = fs.Reader.ReadInt32();
			BuffIDReq = fs.Reader.ReadUInt32();
			BuffLvlReq = fs.Reader.ReadInt32();
			TaskIDReq = fs.Reader.ReadUInt32();
			TaskStatusReq = (TASK_STATUS)fs.Reader.ReadUInt32();
			NoRepeatReq = EditSLBinary.LoadBool(fs);
			RelLogicReq = (RELATION_LOGIC)fs.Reader.ReadUInt32();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(PlayerLevel);
			fs.Writer.Write(BuffIDReq);
			fs.Writer.Write(BuffLvlReq);
			fs.Writer.Write(TaskIDReq);
			fs.Writer.Write(Convert.ToUInt32(TaskStatusReq));
			EditSLBinary.SaveBool(fs, NoRepeatReq);
			fs.Writer.Write(Convert.ToUInt32(RelLogicReq));
			return true;
		}
	}
}
