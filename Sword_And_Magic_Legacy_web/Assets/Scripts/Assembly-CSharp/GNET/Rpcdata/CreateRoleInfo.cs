using GNET.Common;

namespace GNET.Rpcdata
{
	public class CreateRoleInfo : MarshalData
	{
		public long id;

		public byte gender;

		public byte prof;

		public CreateRoleInfo()
		{
			id = 0L;
			gender = 0;
			prof = 0;
		}

		public override object Clone()
		{
			CreateRoleInfo createRoleInfo = new CreateRoleInfo();
			createRoleInfo.id = id;
			createRoleInfo.gender = gender;
			createRoleInfo.prof = prof;
			return createRoleInfo;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(id);
			os.marshal(gender);
			os.marshal(prof);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref id);
			os.unmarshal(ref gender);
			os.unmarshal(ref prof);
			return os;
		}
	}
}
