using GNET.Common;
using UnityEngine;

public class UEGSS2CObjectStopMove : UEGSCmd
{
	public long idObj;

	public Vector3 dest;

	public short speed;

	public byte dir;

	public byte moveMode;

	public UEGSS2CObjectStopMove()
		: base(30)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		idObj = os.unmarshal_long();
		dest.x = os.unmarshal_float();
		dest.y = os.unmarshal_float();
		dest.z = os.unmarshal_float();
		speed = os.unmarshal_short();
		dir = os.unmarshal_byte();
		moveMode = os.unmarshal_byte();
	}
}
