using GNET.Common;

namespace GNET
{
	public class SelectRole_Re : Protocol
	{
		public int result;

		public int world_tid;

		public float x;

		public float y;

		public float z;

		public int line_id;

		public const int PROTOCOL_TYPE = 9;

		public SelectRole_Re()
			: base(9)
		{
			result = 0;
			world_tid = 0;
			x = 0f;
			y = 0f;
			z = 0f;
			line_id = 0;
		}

		public override object Clone()
		{
			SelectRole_Re selectRole_Re = new SelectRole_Re();
			selectRole_Re.result = result;
			selectRole_Re.world_tid = world_tid;
			selectRole_Re.x = x;
			selectRole_Re.y = y;
			selectRole_Re.z = z;
			selectRole_Re.line_id = line_id;
			return selectRole_Re;
		}

		public override OctetsStream marshal(OctetsStream os)
		{
			os.marshal(result);
			os.marshal(world_tid);
			os.marshal(x);
			os.marshal(y);
			os.marshal(z);
			os.marshal(line_id);
			return os;
		}

		public override OctetsStream unmarshal(OctetsStream os)
		{
			os.unmarshal(ref result);
			os.unmarshal(ref world_tid);
			os.unmarshal(ref x);
			os.unmarshal(ref y);
			os.unmarshal(ref z);
			os.unmarshal(ref line_id);
			return os;
		}

		internal override bool SizePolicy(int size)
		{
			return size < 0 || size <= 8192;
		}
	}
}
