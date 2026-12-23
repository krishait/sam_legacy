namespace UEEngine
{
	public class FadeParam : MaterialParam
	{
		public bool IsFadeIn = true;

		public bool Hide;

		public bool InfluenceChild = true;

		public float Full = 1f;

		public FadeParam(UEEntity entity)
			: base(entity)
		{
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			IsFadeIn = fs.Reader.ReadBoolean();
			Hide = fs.Reader.ReadBoolean();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(IsFadeIn);
			fs.Writer.Write(Hide);
			return true;
		}

		public override bool CanHideEntity()
		{
			if (Hide)
			{
				return true;
			}
			return base.CanHideEntity();
		}

		public override void HideEntity()
		{
			if (Hide)
			{
				if (Entity != null)
				{
					Entity.Visible = false;
				}
				else if (null != MatObj)
				{
					MatObj.SetActive(false);
				}
			}
		}
	}
}
