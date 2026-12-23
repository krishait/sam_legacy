using GNET.Common;

namespace GNET
{
	public class LineList_Re : Protocol
	{
		public sbyte reserved;

		public const int PROTOCOL_TYPE = 13;

		public LineList_Re()
			: base(13)
		{
			reserved = 0;
		}

		public override object Clone()
		{
			LineList_Re lineList_Re = new LineList_Re();
			lineList_Re.reserved = reserved;
			return lineList_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(reserved);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref reserved);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 16;
		}
	}
}
