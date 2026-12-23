using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CEquipSoulDecompose_Re : UEGSCmd
{
	public struct DecomposeInfo
	{
		public uint tid;

		public int num;
	}

	public int retcode;

	public int count;

	public List<DecomposeInfo> Lst = new List<DecomposeInfo>();

	public UEGSS2CEquipSoulDecompose_Re()
		: base(348)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		retcode = os.unmarshal_int();
		count = os.unmarshal_int();
		for (int i = 0; i < count; i++)
		{
			DecomposeInfo item = new DecomposeInfo
			{
				tid = os.unmarshal_uint(),
				num = os.unmarshal_int()
			};
			Lst.Add(item);
		}
	}
}
