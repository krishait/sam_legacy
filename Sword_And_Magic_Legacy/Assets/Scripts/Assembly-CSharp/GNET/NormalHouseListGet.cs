using GNET.Common;

namespace GNET
{
	public class NormalHouseListGet : Protocol
	{
		public long roleid;

		public int world_id;

		public const int PROTOCOL_TYPE = 1531;

		public NormalHouseListGet()
			: base(1531)
		{
			roleid = 0L;
			world_id = 0;
		}

		public override object Clone()
		{
			NormalHouseListGet normalHouseListGet = new NormalHouseListGet();
			normalHouseListGet.roleid = roleid;
			normalHouseListGet.world_id = world_id;
			return normalHouseListGet;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(world_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref world_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 1024;
		}
	}
}
