using GNET.Common;

namespace GNET.Rpcdata
{
	public class CampBoomInfo : MarshalData
	{
		public byte camp_id;

		public uint boom;

		public CampBoomInfo()
		{
			camp_id = 0;
			boom = 0u;
		}

		public override object Clone()
		{
			CampBoomInfo campBoomInfo = new CampBoomInfo();
			campBoomInfo.camp_id = camp_id;
			campBoomInfo.boom = boom;
			return campBoomInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(camp_id);
			os.marshal(boom);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref camp_id);
			os.unmarshal(ref boom);
			return os;
		}
	}
}
