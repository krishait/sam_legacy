using GNET.Common;

namespace GNET
{
	public class GetPlayerBaseInfoCRC : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public LongVector playerlist;

		public const int PROTOCOL_TYPE = 131;

		public GetPlayerBaseInfoCRC()
			: base(131)
		{
			roleid = 0L;
			uclient_sid = 0u;
			playerlist = new LongVector();
		}

		public override object Clone()
		{
			GetPlayerBaseInfoCRC getPlayerBaseInfoCRC = new GetPlayerBaseInfoCRC();
			getPlayerBaseInfoCRC.roleid = roleid;
			getPlayerBaseInfoCRC.uclient_sid = uclient_sid;
			getPlayerBaseInfoCRC.playerlist = (LongVector)playerlist.Clone();
			return getPlayerBaseInfoCRC;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(playerlist);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(playerlist);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 2048;
		}
	}
}
