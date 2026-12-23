using System.IO;

namespace detour
{
	public class dtBVNode
	{
		public ushort[] bmin = new ushort[3];

		public ushort[] bmax = new ushort[3];

		public int i;

		public void load(Stream stream)
		{
			Globals.read_uint16s(stream, bmin, 3);
			Globals.read_uint16s(stream, bmax, 3);
			Globals.read_int32(stream, ref i);
		}
	}
}
