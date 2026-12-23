using GNET.Common;

namespace GNET.Rpcdata
{
	public class LeagueCasteNameInfo : MarshalData
	{
		public byte caste;

		public Octets name;

		public LeagueCasteNameInfo()
		{
			caste = 0;
			name = new Octets();
		}

		public override object Clone()
		{
			LeagueCasteNameInfo leagueCasteNameInfo = new LeagueCasteNameInfo();
			leagueCasteNameInfo.caste = caste;
			leagueCasteNameInfo.name = (Octets)name.Clone();
			return leagueCasteNameInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(caste);
			os.marshal(name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref caste);
			os.unmarshal(name);
			return os;
		}
	}
}
