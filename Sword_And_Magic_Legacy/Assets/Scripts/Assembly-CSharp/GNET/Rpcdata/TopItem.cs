using GNET.Common;

namespace GNET.Rpcdata
{
	public class TopItem : MarshalData
	{
		public long roleid;

		public Octets name;

		public int oldrank;

		public byte prof;

		public byte gender;

		public long value;

		public long value2;

		public byte vip_level;

		public long show1;

		public long show2;

		public Octets extdata;

		public TopItem()
		{
			roleid = 0L;
			name = new Octets();
			oldrank = 0;
			prof = 0;
			gender = 0;
			value = 0L;
			value2 = 0L;
			vip_level = 0;
			show1 = 0L;
			show2 = 0L;
			extdata = new Octets();
		}

		public override object Clone()
		{
			TopItem topItem = new TopItem();
			topItem.roleid = roleid;
			topItem.name = (Octets)name.Clone();
			topItem.oldrank = oldrank;
			topItem.prof = prof;
			topItem.gender = gender;
			topItem.value = value;
			topItem.value2 = value2;
			topItem.vip_level = vip_level;
			topItem.show1 = show1;
			topItem.show2 = show2;
			topItem.extdata = (Octets)extdata.Clone();
			return topItem;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(name);
			os.marshal(oldrank);
			os.marshal(prof);
			os.marshal(gender);
			os.marshal(value);
			os.marshal(value2);
			os.marshal(vip_level);
			os.marshal(show1);
			os.marshal(show2);
			os.marshal(extdata);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(name);
			os.unmarshal(ref oldrank);
			os.unmarshal(ref prof);
			os.unmarshal(ref gender);
			os.unmarshal(ref value);
			os.unmarshal(ref value2);
			os.unmarshal(ref vip_level);
			os.unmarshal(ref show1);
			os.unmarshal(ref show2);
			os.unmarshal(extdata);
			return os;
		}
	}
}
