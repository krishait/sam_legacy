using GNET.Common;

namespace GNET.Rpcdata
{
	public class RandomRoleName : MarshalData
	{
		public Octets name;

		public RandomRoleName()
		{
			name = new Octets();
		}

		public override object Clone()
		{
			RandomRoleName randomRoleName = new RandomRoleName();
			randomRoleName.name = (Octets)name.Clone();
			return randomRoleName;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(name);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(name);
			return os;
		}
	}
}
