using GNET.Common;

public class UEGSS2CTitleList : UEGSCmd
{
	public class PlayerTitle
	{
		public int title;

		public long timeout;

		public bool viewed;

		public void UnMarshal(OctetsStreamLE os)
		{
			title = os.unmarshal_int();
			timeout = os.unmarshal_long();
			viewed = os.unmarshal_boolean();
		}
	}

	public int cur_title_id;

	public PlayerTitle[] titles;

	public UEGSS2CTitleList()
		: base(133)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		cur_title_id = os.unmarshal_int();
		uint num = os.unmarshal_uint();
		titles = new PlayerTitle[num];
		for (int i = 0; i < num; i++)
		{
			titles[i] = new PlayerTitle();
			titles[i].UnMarshal(os);
		}
	}
}
