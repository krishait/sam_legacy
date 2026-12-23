using GNET.Common;

namespace GNET
{
	public class GetLineList : Protocol
	{
		public long roleid;

		public const int PROTOCOL_TYPE = 33;

		public GetLineList()
			: base(33)
		{
			roleid = 0L;
		}

		public override object Clone()
		{
			GetLineList getLineList = new GetLineList();
			getLineList.roleid = roleid;
			return getLineList;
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
			return size < 0 || size <= 64;
		}
	}
}
