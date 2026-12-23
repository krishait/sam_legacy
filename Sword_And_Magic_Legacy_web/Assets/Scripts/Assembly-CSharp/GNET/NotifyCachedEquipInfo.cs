using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class NotifyCachedEquipInfo : Protocol
	{
		public long roleid;

		public uint uclient_sid;

		public RpcDataVector<RoleItem> equipment;

		public const int PROTOCOL_TYPE = 2001;

		public NotifyCachedEquipInfo()
			: base(2001)
		{
			roleid = 0L;
			uclient_sid = 0u;
			equipment = new RpcDataVector<RoleItem>();
		}

		public override object Clone()
		{
			NotifyCachedEquipInfo notifyCachedEquipInfo = new NotifyCachedEquipInfo();
			notifyCachedEquipInfo.roleid = roleid;
			notifyCachedEquipInfo.uclient_sid = uclient_sid;
			notifyCachedEquipInfo.equipment = (RpcDataVector<RoleItem>)equipment.Clone();
			return notifyCachedEquipInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			os.marshal(uclient_sid);
			os.marshal(equipment);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			os.unmarshal(equipment);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 409600;
		}
	}
}
