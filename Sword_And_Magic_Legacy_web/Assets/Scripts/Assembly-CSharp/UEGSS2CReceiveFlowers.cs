using GNET.Common;

public class UEGSS2CReceiveFlowers : UEGSCmd
{
	public long sender_roleid;

	public string sender_name;

	public int recv_flowers;

	public int total_flowers;

	public UEGSS2CReceiveFlowers()
		: base(260)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		sender_roleid = os.unmarshal_long();
		sender_name = os.unmarshal_String("Unicode");
		recv_flowers = os.unmarshal_int();
		total_flowers = os.unmarshal_int();
	}
}
