using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class GetNewMessage_Re : Protocol
	{
		public int retcode;

		public long roleid;

		public long opposite_roleid;

		public RpcDataVector<MessageInfo> messages;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 438;

		public GetNewMessage_Re()
			: base(438)
		{
			retcode = 0;
			roleid = 0L;
			opposite_roleid = 0L;
			messages = new RpcDataVector<MessageInfo>();
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			GetNewMessage_Re getNewMessage_Re = new GetNewMessage_Re();
			getNewMessage_Re.retcode = retcode;
			getNewMessage_Re.roleid = roleid;
			getNewMessage_Re.opposite_roleid = opposite_roleid;
			getNewMessage_Re.messages = (RpcDataVector<MessageInfo>)messages.Clone();
			getNewMessage_Re.uclient_sid = uclient_sid;
			return getNewMessage_Re;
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
