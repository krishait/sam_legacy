using GNET.Common;

namespace GNET.Rpcdata
{
	public class MessageInfo : MarshalData
	{
		public long timestamp;

		public long roleid;

		public byte status;

		public byte orientation;

		public byte src_vip;

		public byte emotion;

		public Octets msg;

		public Octets data;

		public MessageInfo()
		{
			timestamp = 0L;
			roleid = 0L;
			status = 0;
			orientation = 0;
			src_vip = 0;
			emotion = 0;
			msg = new Octets();
			data = new Octets();
		}

		public override object Clone()
		{
			MessageInfo messageInfo = new MessageInfo();
			messageInfo.timestamp = timestamp;
			messageInfo.roleid = roleid;
			messageInfo.status = status;
			messageInfo.orientation = orientation;
			messageInfo.src_vip = src_vip;
			messageInfo.emotion = emotion;
			messageInfo.msg = (Octets)msg.Clone();
			messageInfo.data = (Octets)data.Clone();
			return messageInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(timestamp);
			os.marshal(roleid);
			os.marshal(status);
			os.marshal(orientation);
			os.marshal(src_vip);
			os.marshal(emotion);
			os.marshal(msg);
			os.marshal(data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref timestamp);
			os.unmarshal(ref roleid);
			os.unmarshal(ref status);
			os.unmarshal(ref orientation);
			os.unmarshal(ref src_vip);
			os.unmarshal(ref emotion);
			os.unmarshal(msg);
			os.unmarshal(data);
			return os;
		}
	}
}
