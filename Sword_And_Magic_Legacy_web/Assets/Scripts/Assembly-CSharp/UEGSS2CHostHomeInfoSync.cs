using GNET.Common;

public class UEGSS2CHostHomeInfoSync : UEGSCmd
{
	public int world_id;

	public int house_id;

	public int tid;

	public int state;

	public int time;

	public float livability;

	public int maintainstate;

	public int house_tid;

	public bool ishavemaid;

	public bool is_have_gift;

	public int comfortLevel;

	public UEGSS2CHostHomeInfoSync()
		: base(307)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		world_id = os.unmarshal_int();
		house_id = os.unmarshal_int();
		tid = os.unmarshal_int();
		state = os.unmarshal_int();
		time = os.unmarshal_int();
		livability = os.unmarshal_float();
		maintainstate = os.unmarshal_int();
		house_tid = os.unmarshal_int();
		ishavemaid = os.unmarshal_boolean();
		is_have_gift = os.unmarshal_boolean();
		comfortLevel = os.unmarshal_int();
	}
}
