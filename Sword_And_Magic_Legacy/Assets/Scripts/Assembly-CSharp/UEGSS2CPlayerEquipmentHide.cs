using GNET.Common;

public class UEGSS2CPlayerEquipmentHide : UEGSCmd
{
	public long player;

	public byte hideMask;

	public UEGSS2CPlayerEquipmentHide()
		: base(21)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		player = os.unmarshal_long();
		hideMask = os.unmarshal_byte();
	}
}
