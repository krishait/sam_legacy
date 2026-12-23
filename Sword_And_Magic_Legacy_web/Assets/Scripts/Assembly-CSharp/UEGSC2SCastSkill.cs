using GNET.Common;
using UnityEngine;

public class UEGSC2SCastSkill : UEGSCmd
{
	public ushort skill_id;

	public long target_id;

	public Vector3 pos;

	public Vector3 dir;

	public byte qteLevel;

	public UEGSC2SCastSkill()
		: base(9)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skill_id);
		octetsStreamLE.marshal(target_id);
		octetsStreamLE.marshal(pos.x);
		octetsStreamLE.marshal(pos.y);
		octetsStreamLE.marshal(pos.z);
		octetsStreamLE.marshal(dir.x);
		octetsStreamLE.marshal(dir.y);
		octetsStreamLE.marshal(dir.z);
		octetsStreamLE.marshal(qteLevel);
		return octetsStreamLE;
	}
}
