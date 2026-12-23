using GNET.Common;

public class UEGSS2CPlayerSkinData : UEGSCmd
{
	public class SkinIfo
	{
		public ushort unlock_skin_id;

		public long end_time;

		public void UnMarshal(OctetsStreamLE os)
		{
			unlock_skin_id = os.unmarshal_ushort();
			end_time = os.unmarshal_long();
		}
	}

	public ushort count;

	public SkinIfo[] skinInfo;

	public UEGSS2CPlayerSkinData()
		: base(207)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		count = os.unmarshal_ushort();
		skinInfo = new SkinIfo[count];
		for (int i = 0; i < count; i++)
		{
			skinInfo[i] = new SkinIfo();
			skinInfo[i].UnMarshal(os);
		}
	}
}
