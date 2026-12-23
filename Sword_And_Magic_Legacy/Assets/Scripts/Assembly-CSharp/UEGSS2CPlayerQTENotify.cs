using GNET.Common;

public class UEGSS2CPlayerQTENotify : UEGSCmd
{
	public long boss_id;

	public bool isEnter;

	public UEGSS2CPlayerQTENotify()
		: base(204)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		boss_id = os.unmarshal_long();
		isEnter = os.unmarshal_byte() == 0;
	}
}
