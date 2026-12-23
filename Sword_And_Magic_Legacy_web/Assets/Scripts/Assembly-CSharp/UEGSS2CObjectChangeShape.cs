using GNET.Common;

public class UEGSS2CObjectChangeShape : UEGSCmd
{
	public long object_id;

	public uint shape_tid;

	public UEGSS2CObjectChangeShape()
		: base(38)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		object_id = os.unmarshal_long();
		shape_tid = os.unmarshal_uint();
	}
}
