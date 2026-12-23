using GNET.Common;

namespace GNET.Rpcdata
{
	public class LineInfo : MarshalData
	{
		public int id;

		public Octets name;

		public int load;

		public LineInfo()
		{
			id = 0;
			name = new Octets();
			load = 0;
		}

		public override object Clone()
		{
			LineInfo lineInfo = new LineInfo();
			lineInfo.id = id;
			lineInfo.name = (Octets)name.Clone();
			lineInfo.load = load;
			return lineInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(name);
			os.marshal(load);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(name);
			os.unmarshal(ref load);
			return os;
		}
	}
}
