using System.Collections.Generic;

namespace UEEngine
{
	public class UEScnNpcHeader
	{
		private Dictionary<ScnDataType, List<UEScnData>> mDic = new Dictionary<ScnDataType, List<UEScnData>>();

		private List<UEScnCtrl> mCtrlLst = new List<UEScnCtrl>();

		public int Version;

		public int NumMonster;

		public int NumNpc;

		public int NumResArea;

		public int NumDynObj;

		public int NumCtrl;

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Version = fs.Reader.ReadInt32();
			NumMonster = fs.Reader.ReadInt32();
			NumNpc = fs.Reader.ReadInt32();
			NumResArea = fs.Reader.ReadInt32();
			NumDynObj = fs.Reader.ReadInt32();
			NumCtrl = fs.Reader.ReadInt32();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(Version);
			fs.Writer.Write(NumMonster);
			fs.Writer.Write(NumNpc);
			fs.Writer.Write(NumResArea);
			fs.Writer.Write(NumDynObj);
			fs.Writer.Write(NumCtrl);
			return true;
		}

		public bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(Version.GetType().ToString() + ": " + Version);
			file.WriteLine(NumMonster.GetType().ToString() + ": " + NumMonster);
			file.WriteLine(NumNpc.GetType().ToString() + ": " + NumNpc);
			file.WriteLine(NumResArea.GetType().ToString() + ": " + NumResArea);
			file.WriteLine(NumDynObj.GetType().ToString() + ": " + NumDynObj);
			file.WriteLine(NumCtrl.GetType().ToString() + ": " + NumCtrl);
			return true;
		}

		public bool LoadScnData(UEBinaryFile file, UETextFile tfile)
		{
			mDic.Clear();
			mCtrlLst.Clear();
			Load(file, 3u);
			LoadMultiData<UEScnDataMonster>(ScnDataType.SDT_MONSTER, file);
			LoadMultiData<UEScnDataNpc>(ScnDataType.SDT_SERVNPC, file);
			LoadMultiData<UEScnDataMine>(ScnDataType.SDT_MINE, file);
			List<UEScnCtrl> list = new List<UEScnCtrl>();
			for (int i = 0; i < NumCtrl; i++)
			{
				UEScnCtrl uEScnCtrl = new UEScnCtrl();
				if (!uEScnCtrl.Load(file, (uint)Version))
				{
					return false;
				}
				mCtrlLst.Add(uEScnCtrl);
			}
			WriteLog(tfile);
			WriteLogForData(ScnDataType.SDT_MONSTER, tfile);
			WriteLogForData(ScnDataType.SDT_SERVNPC, tfile);
			WriteLogForData(ScnDataType.SDT_MINE, tfile);
			tfile.WriteLine("type: " + ScnDataType.SDT_CONTROL);
			for (int j = 0; j < mCtrlLst.Count; j++)
			{
				mCtrlLst[j].WriteLog(tfile);
			}
			return true;
		}

		public bool LoadMultiData<T>(ScnDataType type, UEBinaryFile file) where T : UEScnData, new()
		{
			int num = 0;
			switch (type)
			{
			case ScnDataType.SDT_MONSTER:
				num = NumMonster;
				break;
			case ScnDataType.SDT_MINE:
				num = NumResArea;
				break;
			case ScnDataType.SDT_SERVNPC:
				num = NumNpc;
				break;
			case ScnDataType.SDT_DYNOBJ:
				num = NumDynObj;
				break;
			}
			List<UEScnData> list = new List<UEScnData>();
			for (int i = 0; i < num; i++)
			{
				T item = new T();
				if (!item.Load(file, (uint)Version))
				{
					return false;
				}
				list.Add(item);
			}
			mDic.Add(type, list);
			return true;
		}

		public bool WriteLogForData(ScnDataType type, UETextFile file)
		{
			List<UEScnData> value = new List<UEScnData>();
			if (!mDic.TryGetValue(type, out value))
			{
				return false;
			}
			file.WriteLine("type: " + type);
			foreach (UEScnData item in value)
			{
				item.WriteLog(file);
			}
			file.WriteLine(string.Empty);
			return true;
		}
	}
}
