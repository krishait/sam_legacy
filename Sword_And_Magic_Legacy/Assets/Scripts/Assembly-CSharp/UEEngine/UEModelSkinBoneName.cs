namespace UEEngine
{
	public class UEModelSkinBoneName
	{
		public const string Format_SkinBoneName = "SkinBoneName: ";

		public const string Format_SkinBoneCount = "SkinBoneCount: ";

		public const string Format_SkinBone = "SkinBone: ";

		public string mName = string.Empty;

		public string[] mBoneList;

		[UEDisplayName("蒙皮名字")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string Name { get; set; }

		[UEDisplayName("蒙皮骨骼")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string[] BoneList
		{
			get
			{
				return mBoneList;
			}
			set
			{
				mBoneList = value;
			}
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Name = EditSLBinary.LoadString(fs);
			int num = fs.Reader.ReadInt32();
			BoneList = new string[num];
			for (int i = 0; i < num; i++)
			{
				BoneList[i] = EditSLBinary.LoadString(fs);
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			EditSLBinary.SaveString(fs, Name);
			int num = BoneList.Length;
			fs.Writer.Write(num);
			for (int i = 0; i < num; i++)
			{
				EditSLBinary.SaveString(fs, BoneList[i]);
			}
			return true;
		}
	}
}
