using GNET.Common;

public class UEGSS2CPlayerFightValue : UEGSCmd
{
	public int self_power;

	public int equip_power;

	public int servant_power;

	public int gem_power;

	public int skill_power;

	public int mount_power;

	public int wing_power;

	public int horcrux_power;

	public int military_power;

	public int common_cultivate_power;

	public int skill_power_for_helper;

	public UEGSS2CPlayerFightValue()
		: base(129)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		self_power = os.unmarshal_int();
		equip_power = os.unmarshal_int();
		servant_power = os.unmarshal_int();
		gem_power = os.unmarshal_int();
		skill_power = os.unmarshal_int();
		mount_power = os.unmarshal_int();
		wing_power = os.unmarshal_int();
		horcrux_power = os.unmarshal_int();
		military_power = os.unmarshal_int();
		common_cultivate_power = os.unmarshal_int();
		skill_power_for_helper = os.unmarshal_int();
	}
}
