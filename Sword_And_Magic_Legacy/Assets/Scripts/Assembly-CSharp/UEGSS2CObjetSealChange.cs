using GNET.Common;
using UnityEngine;

public class UEGSS2CObjetSealChange : UEGSCmd
{
	public long who;

	public Vector3 pos;

	public ulong objectState;

	public byte isOn;

	public UEGSS2CObjetSealChange()
		: base(60)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		who = os.unmarshal_long();
		pos = default(Vector3);
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		objectState = os.unmarshal_ulong();
		isOn = os.unmarshal_byte();
	}
}
