using GNET.Common;
using GNET.Rpcdata;

namespace GNET
{
	public class LineList : Protocol
	{
		public RpcDataVector<LineInfo> linelist;

		public const int PROTOCOL_TYPE = 12;

		public LineList()
			: base(12)
		{
			linelist = new RpcDataVector<LineInfo>();
		}

		public override object Clone()
		{
			LineList lineList = new LineList();
			lineList.linelist = (RpcDataVector<LineInfo>)linelist.Clone();
			return lineList;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(linelist);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(linelist);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 8192;
		}
	}
}
