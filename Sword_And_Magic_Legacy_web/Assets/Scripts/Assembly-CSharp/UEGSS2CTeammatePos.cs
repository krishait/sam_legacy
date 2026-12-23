using GNET.Common;
using UnityEngine;

public class UEGSS2CTeammatePos : UEGSCmd
{
	public long team_id;

	public long id;

	public Vector3 pos;

	public int inst_id;

	public UEGSS2CTeammatePos()
		: base(113)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		team_id = os.unmarshal_long();
		id = os.unmarshal_long();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		inst_id = os.unmarshal_int();
	}
}
