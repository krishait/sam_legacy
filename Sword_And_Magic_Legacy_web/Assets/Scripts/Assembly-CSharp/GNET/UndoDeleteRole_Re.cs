using GNET.Common;

namespace GNET
{
	public class UndoDeleteRole_Re : Protocol
	{
		public int result;

		public long roleid;

		public uint uclient_sid;

		public const int PROTOCOL_TYPE = 30;

		public UndoDeleteRole_Re()
			: base(30)
		{
			result = 0;
			roleid = 0L;
			uclient_sid = 0u;
		}

		public override object Clone()
		{
			UndoDeleteRole_Re undoDeleteRole_Re = new UndoDeleteRole_Re();
			undoDeleteRole_Re.result = result;
			undoDeleteRole_Re.roleid = roleid;
			undoDeleteRole_Re.uclient_sid = uclient_sid;
			return undoDeleteRole_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(roleid);
			os.marshal(uclient_sid);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref roleid);
			os.unmarshal(ref uclient_sid);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 128;
		}
	}
}
