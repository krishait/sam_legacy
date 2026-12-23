namespace UEEngine
{
	public class UEScnNpcAIGen
	{
		public uint TID = 1u;

		public int Num = 1;

		public int Refresh;

		public int Aggressive;

		public float OffsetTrn;

		public int FacHelper;

		public int FacAccept;

		public int DefFacHelper;

		public int DefFacAccept;

		public int PathID;

		public int LoopType;

		public int SpeedFlag;

		public int DeadTime;

		public NpcCreateType NPCType = NpcCreateType.Monster;

		public void CloneData(UEScnNpcAIGen data)
		{
			TID = data.TID;
			Num = data.Num;
			Refresh = data.Refresh;
			Aggressive = data.Aggressive;
			OffsetTrn = data.OffsetTrn;
			FacHelper = data.FacHelper;
			FacAccept = data.FacAccept;
			DefFacHelper = data.DefFacHelper;
			DefFacAccept = data.DefFacAccept;
			PathID = data.PathID;
			LoopType = data.LoopType;
			SpeedFlag = data.SpeedFlag;
			DeadTime = data.DeadTime;
			NPCType = data.NPCType;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			TID = fs.Reader.ReadUInt32();
			Num = fs.Reader.ReadInt32();
			Refresh = fs.Reader.ReadInt32();
			Aggressive = fs.Reader.ReadInt32();
			OffsetTrn = fs.Reader.ReadInt32();
			FacHelper = fs.Reader.ReadInt32();
			FacAccept = fs.Reader.ReadInt32();
			DefFacHelper = fs.Reader.ReadInt32();
			DefFacAccept = fs.Reader.ReadInt32();
			PathID = fs.Reader.ReadInt32();
			LoopType = fs.Reader.ReadInt32();
			SpeedFlag = fs.Reader.ReadInt32();
			DeadTime = fs.Reader.ReadInt32();
			NPCType = (NpcCreateType)fs.Reader.ReadInt32();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(TID);
			fs.Writer.Write(Num);
			fs.Writer.Write(Refresh);
			fs.Writer.Write(Aggressive);
			fs.Writer.Write(OffsetTrn);
			fs.Writer.Write(FacHelper);
			fs.Writer.Write(FacAccept);
			fs.Writer.Write(DefFacHelper);
			fs.Writer.Write(DefFacAccept);
			fs.Writer.Write(PathID);
			fs.Writer.Write(LoopType);
			fs.Writer.Write(SpeedFlag);
			fs.Writer.Write(DeadTime);
			fs.Writer.Write((int)NPCType);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(TID.ToString() + ": " + TID);
			file.WriteLine(Num.ToString() + ": " + Num);
			file.WriteLine(Refresh.ToString() + ": " + Refresh);
			file.WriteLine(Aggressive.ToString() + ": " + Aggressive);
			file.WriteLine(OffsetTrn.ToString() + ": " + OffsetTrn);
			file.WriteLine(FacHelper.ToString() + ": " + FacHelper);
			file.WriteLine(FacAccept.ToString() + ": " + FacAccept);
			file.WriteLine(DefFacHelper.ToString() + ": " + DefFacHelper);
			file.WriteLine(DefFacAccept.ToString() + ": " + DefFacAccept);
			file.WriteLine(PathID.ToString() + ": " + PathID);
			file.WriteLine(LoopType.ToString() + ": " + LoopType);
			file.WriteLine(SpeedFlag.ToString() + ": " + SpeedFlag);
			file.WriteLine(DeadTime.ToString() + ": " + DeadTime);
			file.WriteLine(NPCType.ToString() + ": " + NPCType);
			return true;
		}
	}
}
