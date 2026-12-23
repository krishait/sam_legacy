using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetMessage_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public long opposite_roleid;

		public RpcDataVector<MessageInfo> messages;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 436;

		public GetMessage_Re()
			: base(436)
		{
			retcode = 0;
			roleid = 0L;
			opposite_roleid = 0L;
			messages = new RpcDataVector<MessageInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetMessage_Re getMessage_Re = new GetMessage_Re();
			getMessage_Re.retcode = retcode;
			getMessage_Re.roleid = roleid;
			getMessage_Re.opposite_roleid = opposite_roleid;
			getMessage_Re.messages = (RpcDataVector<MessageInfo>)messages.Clone();
			getMessage_Re.uclient_sid = uclient_sid;
			return getMessage_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(retcode);
			os.marshal(roleid);
			os.marshal(opposite_roleid);
			os.marshal(messages);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref retcode);
			os.unmarshal(ref roleid);
			os.unmarshal(ref opposite_roleid);
			os.unmarshal(messages);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1048576;
		}
	}
}
