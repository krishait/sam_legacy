using GNET.Common;
using UnityEngine;

public class UEGSS2CReceiveExp : UEGSCmd
{
	public class ReasonType
	{
		public const int KILL_MONSTER = 2;

		public const int TASK = 4;

		public const int COMPENSATE_EXP = 24;
	}

	public enum ExpType
	{
		NORMAL_EXP = 0,
		STORE_EXP = 1,
		TRANSFROM_STORE_EXP = 2
	}

	public int exp;

	public byte expType;

	public int reason;

	public int param;

	public Vector3 pos;

	public UEGSS2CReceiveExp()
		: base(31)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		exp = os.unmarshal_int();
		expType = os.unmarshal_byte();
		reason = os.unmarshal_byte();
		param = os.unmarshal_int();
		if (reason == 2)
		{
			pos.x = os.unmarshal_float();
			pos.z = os.unmarshal_float();
			pos.y = UEGlobal.GetCurWorld().GetGroundHeight(pos) + 2f;
		}
	}
}
