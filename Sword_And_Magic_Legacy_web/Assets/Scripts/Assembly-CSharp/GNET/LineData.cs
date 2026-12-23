using GNET.Common;

namespace GNET
{
	public class LineData : Protocol
	{
		public OctetsStreamLE command_data;

		public const int PROTOCOL_TYPE = 100;

		public LineData()
			: base(100)
		{
			command_data = new OctetsStreamLE();
		}

		public override object Clone()
		{
			LineData lineData = new LineData();
			lineData.command_data = (OctetsStreamLE)command_data.Clone();
			return lineData;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(command_data);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(command_data);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 65535;
		}
	}
}
