using System;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("矿物区域属性")]
	public class UEScnMineArea
	{
		public int NumRes = 1;

		public Vector3 Pos;

		public Vector3 Dir = Vector3.zero;

		public Vector3 Exts = new Vector3(3f, 0f, 3f);

		public bool InitGen = true;

		public int AutoRevive;

		public bool ValidOnce = true;

		public int GenID;

		public int CtrlKey;

		public int MaxNum = 1;

		public int ExportID;

		public int AttachNum;

		public string AttachAreaID = "0";

		public void CloneData(UEScnMineArea data)
		{
			NumRes = data.NumRes;
			Pos = data.Pos;
			Dir = data.Dir;
			Exts = data.Exts;
			InitGen = data.InitGen;
			AutoRevive = data.AutoRevive;
			ValidOnce = data.ValidOnce;
			GenID = data.GenID;
			CtrlKey = data.CtrlKey;
			MaxNum = data.MaxNum;
			ExportID = data.ExportID;
			AttachNum = data.AttachNum;
			AttachAreaID = data.AttachAreaID;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			NumRes = fs.Reader.ReadInt32();
			Pos = EditSLBinary.LoadVector3(fs);
			Dir = EditSLBinary.LoadVector3(fs);
			Exts.x = fs.Reader.ReadSingle();
			Exts.z = fs.Reader.ReadSingle();
			InitGen = Convert.ToBoolean(fs.Reader.ReadInt32());
			AutoRevive = fs.Reader.ReadInt32();
			ValidOnce = Convert.ToBoolean(fs.Reader.ReadInt32());
			CtrlKey = fs.Reader.ReadInt32();
			MaxNum = fs.Reader.ReadInt32();
			ExportID = fs.Reader.ReadInt32();
			if (version >= 3)
			{
				AttachAreaID = UEScnNpcArea.LoadStringIDs(fs, version);
			}
			else
			{
				LoadAttachAreaID(fs, version);
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(NumRes);
			EditSLBinary.SaveVector3(fs, Pos);
			EditSLBinary.SaveVector3(fs, Dir);
			fs.Writer.Write(Exts.x);
			fs.Writer.Write(Exts.z);
			fs.Writer.Write(Convert.ToInt32(InitGen));
			fs.Writer.Write(AutoRevive);
			fs.Writer.Write(Convert.ToInt32(ValidOnce));
			fs.Writer.Write(CtrlKey);
			fs.Writer.Write(MaxNum);
			fs.Writer.Write(ExportID);
			UEScnNpcArea.SaveStringIDs(fs, AttachAreaID);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(NumRes.GetType().ToString() + ": " + NumRes);
			file.WriteLine(Pos.GetType().ToString() + ": " + Pos);
			file.WriteLine(Dir.GetType().ToString() + ": " + Dir);
			file.WriteLine(Exts.x.GetType().ToString() + ": " + Exts.x);
			file.WriteLine(Exts.z.GetType().ToString() + ": " + Exts.z);
			file.WriteLine(InitGen.GetType().ToString() + ": " + InitGen);
			file.WriteLine(AutoRevive.GetType().ToString() + ": " + AutoRevive);
			file.WriteLine(ValidOnce.GetType().ToString() + ": " + ValidOnce);
			file.WriteLine(CtrlKey.GetType().ToString() + ": " + CtrlKey);
			file.WriteLine(MaxNum.GetType().ToString() + ": " + MaxNum);
			file.WriteLine(ExportID.GetType().ToString() + ": " + ExportID);
			file.WriteLine(AttachAreaID.GetType().ToString() + ": " + AttachAreaID);
			return true;
		}

		private bool LoadAttachAreaID(UEBinaryFile fs, uint version)
		{
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				fs.Reader.ReadInt32();
			}
			return true;
		}

		private bool SaveAttachAreaID(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(AttachAreaID))
			{
				fs.Writer.Write(0);
				return true;
			}
			string[] array = AttachAreaID.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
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
