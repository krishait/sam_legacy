using System.Collections.Generic;

namespace UEEngine
{
	public class UEModelSkinData
	{
		public const string Format_SkinModelName = "SkinModelName: ";

		public const string Format_SkinBoneCount = "SkinBoneCount: ";

		public const string msSkinDataExt = ".skin.bytes";

		protected int mVersion;

		protected string mSkinModelName = string.Empty;

		protected List<UEModelSkinBoneName> mBoneNameList = new List<UEModelSkinBoneName>();

		public string SkinModelName
		{
			get
			{
				return mSkinModelName;
			}
			set
			{
				mSkinModelName = value;
			}
		}

		public List<UEModelSkinBoneName> BoneNameList
		{
			get
			{
				return mBoneNameList;
			}
			set
			{
				mBoneNameList = value;
			}
		}

		public void Clear()
		{
			SkinModelName = string.Empty;
			BoneNameList.Clear();
		}

		internal string GetSkinPathName()
		{
			return SkinModelName + "_Android";
		}

		public void CreateSkinBones(string name, string[] list)
		{
			UEModelSkinBoneName uEModelSkinBoneName = new UEModelSkinBoneName();
			uEModelSkinBoneName.Name = name;
			uEModelSkinBoneName.BoneList = list;
			mBoneNameList.Add(uEModelSkinBoneName);
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			mVersion = fs.Reader.ReadInt32();
			if ((long)mVersion < 1L)
			{
				UELogMan.LogError("load SkinBoneName error for old version: " + mVersion);
				return false;
			}
			mSkinModelName = EditSLBinary.LoadString(fs);
			if (mSkinModelName.Contains("Assets&Resources&"))
			{
				mSkinModelName = UEEngineFileUtil.GetResourcePathNameByPath(mSkinModelName);
			}
			int num = fs.Reader.ReadInt32();
			mBoneNameList.Clear();
			for (int i = 0; i < num; i++)
			{
				UEModelSkinBoneName uEModelSkinBoneName = new UEModelSkinBoneName();
				uEModelSkinBoneName.Load(fs, version);
				mBoneNameList.Add(uEModelSkinBoneName);
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(1u);
			EditSLBinary.SaveString(fs, mSkinModelName);
			int count = mBoneNameList.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				mBoneNameList[i].Save(fs);
			}
			return true;
		}
	}
}
