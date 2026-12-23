using System.Collections.Generic;
using GNET.Common;

public class UEGSC2SBuyFurniture : UEGSCmd
{
	public class BuyInfo
	{
		public int dir;

		public int cellX;

		public int cellZ;

		public int statu;

		public int tid;

		public int previewId = -1;

		public OctetsStreamLE Marshal(OctetsStreamLE os)
		{
			os.marshal(dir);
			os.marshal(cellX);
			os.marshal(cellZ);
			os.marshal(statu);
			os.marshal(tid);
			os.marshal(previewId);
			return os;
		}
	}

	public int buyType;

	public int size;

	public List<BuyInfo> info = new List<BuyInfo>();

	public UEGSC2SBuyFurniture()
		: base(163)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(buyType);
		octetsStreamLE.marshal(size);
		for (int i = 0; i < size; i++)
		{
			if (info[i] != null)
			{
				info[i].Marshal(octetsStreamLE);
			}
		}
		return octetsStreamLE;
	}
}
