using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetAllCampInfo_Re : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<CampBoomInfo> camp_boom_infos;

		public const int PROTOCOL_TYPE = 1108;

		public GetAllCampInfo_Re()
			: base(1108)
		{
			roleid = 0L;
			uclient_sid = 0u;
			camp_boom_infos = new RpcDataVector<CampBoomInfo>();
		}

		public override object Clone()
		{
			GetAllCampInfo_Re getAllCampInfo_Re = new GetAllCampInfo_Re();
			getAllCampInfo_Re.roleid = roleid;
			getAllCampInfo_Re.uclient_sid = uclient_sid;
			getAllCampInfo_Re.camp_boom_infos = (RpcDataVector<CampBoomInfo>)camp_boom_infos.Clone();
			return getAllCampInfo_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(camp_boom_infos);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(camp_boom_infos);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 256;
		}
	}
}
