namespace UEEngine
{
	public class UEAttachData : UEModelCompData
	{
		public string HangerName { get; set; }

		public string ParentHangPoint { get; set; }

		public string ChildHangPoint { get; set; }

		public UEAttachData()
			: base(UEMODEL_TYPE.ATTACH)
		{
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
			HangerName = EditSLBinary.LoadString(fs);
			ParentHangPoint = EditSLBinary.LoadString(fs);
			ChildHangPoint = EditSLBinary.LoadString(fs);
			if (version >= 13)
			{
				fs.Reader.ReadSingle();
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
			EditSLBinary.SaveString(fs, HangerName);
			EditSLBinary.SaveString(fs, ParentHangPoint);
			EditSLBinary.SaveString(fs, ChildHangPoint);
			fs.Writer.Write(0f);
			return true;
		}
	}
}
