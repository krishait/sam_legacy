using GNET.Common;

namespace GNET.Rpcdata
{
	public class VisitorMessage : MarshalData
	{
		public long roleid;

		public Octets name;

		public byte prof;

		public byte gender;

		public Octets content;

		public long time;

		public int world_id;

		public int house_id;

		public byte is_have_gift;

		public VisitorMessage()
		{
			roleid = 0L;
			name = new Octets();
			prof = 0;
			gender = 0;
			content = new Octets();
			time = 0L;
			world_id = 0;
			house_id = 0;
			is_have_gift = 0;
		}

		public override object Clone()
		{
			VisitorMessage visitorMessage = new VisitorMessage();
			visitorMessage.roleid = roleid;
			visitorMessage.name = (Octets)name.Clone();
			visitorMessage.prof = prof;
			visitorMessage.gender = gender;
			visitorMessage.content = (Octets)content.Clone();
			visitorMessage.time = time;
			visitorMessage.world_id = world_id;
			visitorMessage.house_id = house_id;
			visitorMessage.is_have_gift = is_have_gift;
			return visitorMessage;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(content);
			os.marshal(time);
			os.marshal(world_id);
			os.marshal(house_id);
			os.marshal(is_have_gift);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(content);
			os.unmarshal(ref time);
			os.unmarshal(ref world_id);
			os.unmarshal(ref house_id);
			os.unmarshal(ref is_have_gift);
			return os;
		}
	}
}
