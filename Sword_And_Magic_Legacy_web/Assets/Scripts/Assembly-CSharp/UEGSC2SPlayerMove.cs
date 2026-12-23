using GNET.Common;
using UEEngine;
using UnityEngine;

public class UEGSC2SPlayerMove : UEGSCmd
{
	public Vector3 pos;

	public int instanceID;

	public ushort flags;

	public ushort use_time;

	public short speed;

	public byte face_dir;

	public UEGSC2SPlayerMove()
		: base(1)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(pos.x);
		octetsStreamLE.marshal(pos.y);
		octetsStreamLE.marshal(pos.z);
		octetsStreamLE.marshal(instanceID);
		octetsStreamLE.marshal(flags);
		octetsStreamLE.marshal(use_time);
		octetsStreamLE.marshal(speed);
		octetsStreamLE.marshal(face_dir);
		return octetsStreamLE;
	}

	public override string ToString()
	{
		return base.ToString() + ", pos:" + pos.ToString() + ", flags:" + flags + ", time:" + use_time + ", speed:" + UEMathUtil.Fix8ToFloat(speed) + ", face:" + UEMathUtil.DecompressDirH(face_dir).ToString();
	}
}
