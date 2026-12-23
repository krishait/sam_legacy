using System.Collections.Generic;
using GNET.Common;

public class UEGSC2SEquipSoulDecompose : UEGSCmd
{
	public struct decompose_info
	{
		public short index;

		public uint tid;
	}

	public List<decompose_info> Infos;

	public UEGSC2SEquipSoulDecompose()
		: base(211)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		if (Infos != null)
		{
			octetsStreamLE.marshal(Infos.Count);
			for (int i = 0; i < Infos.Count; i++)
			{
				octetsStreamLE.marshal(Infos[i].index);
				octetsStreamLE.marshal(Infos[i].tid);
			}
		}
		return octetsStreamLE;
	}
}
