using GNET.Common;

namespace GNET
{
	public class InitCentralCampInfo : Protocol
	{
		public int cluster_id;

		public const int PROTOCOL_TYPE = 1132;

		public InitCentralCampInfo()
			: base(1132)
		{
			cluster_id = 0;
		}

		public override object Clone()
		{
			InitCentralCampInfo initCentralCampInfo = new InitCentralCampInfo();
			initCentralCampInfo.cluster_id = cluster_id;
			return initCentralCampInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(cluster_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref cluster_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 16;
		}
	}
}
