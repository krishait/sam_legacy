using GNET.Common;
using UEEngine;
using UnityEngine;

public class UEGSS2CObjectMove : UEGSCmd
{
	public long id;

	public Vector3 pos;

	public ushort flags;

	public ushort use_time;

	public short speed;

	public byte face_dir;

	public UEGSS2CObjectMove()
		: base(10)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		id = os.unmarshal_long();
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		flags = os.unmarshal_ushort();
		use_time = os.unmarshal_ushort();
		speed = os.unmarshal_short();
		face_dir = os.unmarshal_byte();
	}

	public override string ToString()
	{
		return base.ToString() + ", id:" + id + ", pos:" + pos.ToString() + ", flags:" + flags + ", time:" + use_time + ", speed:" + UEMathUtil.Fix8ToFloat(speed) + ", face:" + UEMathUtil.DecompressDirH(face_dir).ToString();
	}
}
