using System.Collections.Generic;

namespace UEEngine
{
	public class UESkeletonData : UEModelCompData
	{
		protected List<UEModelMixBoneData> mMixData = new List<UEModelMixBoneData>();

		protected string mMixBoneName = string.Empty;

		public UESkeletonData()
			: base(UEMODEL_TYPE.SKELETON)
		{
			mMixData.Add(new UEModelMixBoneData());
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			mMixData.Clear();
			int num = fs.Reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				UEModelMixBoneData uEModelMixBoneData = new UEModelMixBoneData();
				uEModelMixBoneData.Load(fs, version);
				mMixData.Add(uEModelMixBoneData);
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			int count = mMixData.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				mMixData[i].Save(fs);
			}
			return true;
		}
	}
}
