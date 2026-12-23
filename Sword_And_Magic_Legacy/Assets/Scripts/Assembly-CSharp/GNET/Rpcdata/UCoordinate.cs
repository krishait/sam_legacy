using GNET.Common;

namespace GNET.Rpcdata
{
	public class UCoordinate : MarshalData
	{
		public uint world_id;

		public float x;

		public float y;

		public float z;

		public UCoordinate()
		{
			world_id = 0u;
			x = 0f;
			y = 0f;
			z = 0f;
		}

		public override object Clone()
		{
			UCoordinate uCoordinate = new UCoordinate();
			uCoordinate.world_id = world_id;
			uCoordinate.x = x;
			uCoordinate.y = y;
			uCoordinate.z = z;
			return uCoordinate;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(world_id);
			os.marshal(x);
			os.marshal(y);
			os.marshal(z);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref world_id);
			os.unmarshal(ref x);
			os.unmarshal(ref y);
			os.unmarshal(ref z);
			return os;
		}
	}
}
