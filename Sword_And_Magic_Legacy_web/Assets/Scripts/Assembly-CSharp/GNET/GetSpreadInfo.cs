using GNET.Common;

namespace GNET
{
	public class GetSpreadInfo : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 2006;

		public GetSpreadInfo()
			: base(2006)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			GetSpreadInfo getSpreadInfo = new GetSpreadInfo();
			getSpreadInfo.roleid = roleid;
			return getSpreadInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(roleid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref roleid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
