using System;
using UnityEngine;

namespace UEEngine
{
	public class UEScnNpcArea
	{
		public NpcGenAreaType AreaType;

		public int NumGen = 1;

		public Vector3 Pos = Vector3.zero;

		public Vector3 Dir = Vector3.zero;

		public Vector3 Exts = Vector3.zero;

		public NpcCreateType NPCType = NpcCreateType.Monster;

		public int GroupType;

		public bool InitGen = true;

		public int AutoRevive;

		public bool ValidOnce = true;

		public int GenID;

		public int CtrlKey;

		public int LifeTime;

		public int MaxNum = 1;

		public int ExportID;

		public int AttachNum;

		public int BufRegion;

		public int StandAction;

		public int Patrol;

		public bool IsExclusive;

		public string AttachAreaID = "0";

		public uint AreaID;

		protected Vector3 mServerDir = Vector3.zero;

		public void CloneData(UEScnNpcArea data)
		{
			AreaType = data.AreaType;
			NumGen = data.NumGen;
			Pos = data.Pos;
			Dir = data.Dir;
			Exts = data.Exts;
			GroupType = data.GroupType;
			AutoRevive = data.AutoRevive;
			GenID = data.GenID;
			CtrlKey = data.CtrlKey;
			LifeTime = data.LifeTime;
			MaxNum = data.MaxNum;
			ExportID = data.ExportID;
			AttachNum = data.AttachNum;
			BufRegion = data.BufRegion;
			StandAction = data.StandAction;
			Patrol = data.Patrol;
			AttachAreaID = data.AttachAreaID;
			IsExclusive = data.IsExclusive;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version > 1)
			{
				AreaID = fs.Reader.ReadUInt32();
			}
			AreaType = (NpcGenAreaType)fs.Reader.ReadInt32();
			NumGen = fs.Reader.ReadInt32();
			Pos = EditSLBinary.LoadVector3(fs);
			Dir = EditSLBinary.LoadVector3(fs);
			Exts = EditSLBinary.LoadVector3(fs);
			GroupType = fs.Reader.ReadInt32();
			AutoRevive = fs.Reader.ReadInt32();
			CtrlKey = fs.Reader.ReadInt32();
			LifeTime = fs.Reader.ReadInt32();
			MaxNum = fs.Reader.ReadInt32();
			BufRegion = fs.Reader.ReadInt32();
			StandAction = fs.Reader.ReadInt32();
			Patrol = fs.Reader.ReadInt32();
			if (version > 1)
			{
				IsExclusive = Convert.ToBoolean(fs.Reader.ReadInt32());
			}
			ExportID = fs.Reader.ReadInt32();
			LoadStringIDs(fs, version);
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(AreaID);
			fs.Writer.Write((int)AreaType);
			fs.Writer.Write(NumGen);
			EditSLBinary.SaveVector3(fs, Pos);
			EditSLBinary.SaveVector3(fs, Dir);
			EditSLBinary.SaveVector3(fs, Exts);
			fs.Writer.Write(GroupType);
			fs.Writer.Write(AutoRevive);
			fs.Writer.Write(CtrlKey);
			fs.Writer.Write(LifeTime);
			fs.Writer.Write(MaxNum);
			fs.Writer.Write(BufRegion);
			fs.Writer.Write(StandAction);
			fs.Writer.Write(Patrol);
			fs.Writer.Write(Convert.ToInt32(IsExclusive));
			fs.Writer.Write(ExportID);
			SaveStringIDs(fs, AttachAreaID);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(AreaID.GetType().ToString() + ": " + AreaID);
			file.WriteLine(AreaType.GetType().ToString() + ": " + AreaType);
			file.WriteLine(NumGen.GetType().ToString() + ": " + NumGen);
			file.WriteLine(Pos.GetType().ToString() + ": " + Pos);
			file.WriteLine(Dir.GetType().ToString() + ": " + Dir);
			file.WriteLine(Exts.GetType().ToString() + ": " + Exts);
			file.WriteLine(GroupType.GetType().ToString() + ": " + GroupType);
			file.WriteLine(AutoRevive.GetType().ToString() + ": " + AutoRevive);
			file.WriteLine(CtrlKey.GetType().ToString() + ": " + CtrlKey);
			file.WriteLine(LifeTime.GetType().ToString() + ": " + LifeTime);
			file.WriteLine(MaxNum.GetType().ToString() + ": " + MaxNum);
			file.WriteLine(BufRegion.GetType().ToString() + ": " + BufRegion);
			file.WriteLine(StandAction.GetType().ToString() + ": " + StandAction);
			file.WriteLine(Patrol.GetType().ToString() + ": " + Patrol);
			file.WriteLine(IsExclusive.GetType().ToString() + ": " + IsExclusive);
			file.WriteLine(ExportID.GetType().ToString() + ": " + ExportID);
			file.WriteLine(AttachAreaID.GetType().ToString() + ": " + AttachAreaID);
			return true;
		}

		public static string LoadStringIDs(UEBinaryFile fs, uint version)
		{
			string text = string.Empty;
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int num2 = fs.Reader.ReadInt32();
				if (i != 0)
				{
					text += ",";
				}
				text += num2;
			}
			return text;
		}

		public static bool SaveStringIDs(UEBinaryFile fs, string ids)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(ids))
			{
				fs.Writer.Write(0);
				return true;
			}
			string[] array = ids.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 1)
			{
				fs.Writer.Write(0);
				return true;
			}
			int num = Convert.ToInt32(array[0]);
			if (num < 1)
			{
				fs.Writer.Write(num);
				return false;
			}
			if (array.Length - 1 < num)
			{
				fs.Writer.Write(0);
				return false;
			}
			try
			{
				fs.Writer.Write(num);
				for (int i = 1; i < array.Length; i++)
				{
					int value = Convert.ToInt32(array[i]);
					fs.Writer.Write(value);
				}
			}
			catch (Exception ex)
			{
				UELogMan.LogException(ex);
				return false;
			}
			return true;
		}
	}
}
