using GNET.Common;

namespace GNET
{
	public class GetPlayerBaseInfoCRC_Re : Protocol
	{
		public int result;

		public long roleid;

		public uint uclient_sid;

		public LongVector playerlist;

		public LongVector CRClist;

		public const int PROTOCOL_TYPE = 132;

		public GetPlayerBaseInfoCRC_Re()
			: base(132)
		{
			result = 0;
			roleid = 0L;
			uclient_sid = 0u;
			playerlist = new LongVector();
			CRClist = new LongVector();
		}

		public override object Clone()
		{
			GetPlayerBaseInfoCRC_Re getPlayerBaseInfoCRC_Re = new GetPlayerBaseInfoCRC_Re();
			getPlayerBaseInfoCRC_Re.result = result;
			getPlayerBaseInfoCRC_Re.roleid = roleid;
			getPlayerBaseInfoCRC_Re.uclient_sid = uclient_sid;
			getPlayerBaseInfoCRC_Re.playerlist = (LongVector)playerlist.Clone();
			getPlayerBaseInfoCRC_Re.CRClist = (LongVector)CRClist.Clone();
			return getPlayerBaseInfoCRC_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(playerlist);
			os.marshal(CRClist);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(playerlist);
			os.unmarshal(CRClist);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 4096;
		}
	}
}
