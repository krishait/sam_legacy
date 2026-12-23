using GNET.Common;
using UnityEngine;

public class UEGSS2CNotifyHostPos : UEGSCmd
{
	public class NotifyReason
	{
		public const byte ENTER_WORLD = 0;

		public const byte TELEPORT = 1;

		public const byte CORRECT_POS = 2;

		public const byte PATHMOVE_CORRECT_POS = 3;
	}

	public Vector3 pos;

	public byte dir;

	public int inst_id;

	public byte reason;

	public UEGSS2CNotifyHostPos()
		: base(9)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		pos.x = os.unmarshal_float();
		pos.y = os.unmarshal_float();
		pos.z = os.unmarshal_float();
		dir = os.unmarshal_byte();
		inst_id = os.unmarshal_int();
		reason = os.unmarshal_byte();
	}
}
