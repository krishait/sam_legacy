using GNET.Common;

namespace GNET.Rpcdata
{
	public class RoleItem : MarshalData
	{
		public int id;

		public int location;

		public int pos;

		public int total_count;

		public int mall_count;

		public int max_count;

		public Octets data;

		public int proctype;

		public int client_size;

		public int expire_date;

		public long guid;

		public RoleItem()
		{
			id = 0;
			location = 0;
			pos = 0;
			total_count = 0;
			mall_count = 0;
			max_count = 0;
			data = new Octets();
			proctype = 0;
			client_size = 0;
			expire_date = 0;
			guid = 0L;
		}

		public override object Clone()
		{
			RoleItem roleItem = new RoleItem();
			roleItem.id = id;
			roleItem.location = location;
			roleItem.pos = pos;
			roleItem.total_count = total_count;
			roleItem.mall_count = mall_count;
			roleItem.max_count = max_count;
			roleItem.data = (Octets)data.Clone();
			roleItem.proctype = proctype;
			roleItem.client_size = client_size;
			roleItem.expire_date = expire_date;
			roleItem.guid = guid;
			return roleItem;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(location);
			os.marshal(pos);
			os.marshal(total_count);
			os.marshal(mall_count);
			os.marshal(max_count);
			os.marshal(data);
			os.marshal(proctype);
			os.marshal(client_size);
			os.marshal(expire_date);
			os.marshal(guid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(ref location);
			os.unmarshal(ref pos);
			os.unmarshal(ref total_count);
			os.unmarshal(ref mall_count);
			os.unmarshal(ref max_count);
			os.unmarshal(data);
			os.unmarshal(ref proctype);
			os.unmarshal(ref client_size);
			os.unmarshal(ref expire_date);
			os.unmarshal(ref guid);
			return os;
		}
	}
}
