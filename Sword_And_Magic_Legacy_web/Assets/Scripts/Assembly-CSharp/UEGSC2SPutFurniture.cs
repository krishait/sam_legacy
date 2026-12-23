using System.Collections.Generic;
using GNET.Common;

public class UEGSC2SPutFurniture : UEGSCmd
{
	public class PutFurniture
	{
		public int index;

		public int dir;

		public int cellX;

		public int cellZ;

		public int statu;

		public int tid;

		public OctetsStreamLE Marshal(OctetsStreamLE os)
		{
			os.marshal(index);
			os.marshal(dir);
			os.marshal(cellX);
			os.marshal(cellZ);
			os.marshal(statu);
			os.marshal(tid);
			return os;
		}
	}

	public int size;

	public List<PutFurniture> infos = new List<PutFurniture>();

	public UEGSC2SPutFurniture()
		: base(164)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(size);
		for (int i = 0; i < size; i++)
		{
			if (infos[i] != null)
			{
				infos[i].Marshal(octetsStreamLE);
			}
		}
		return octetsStreamLE;
	}
}
