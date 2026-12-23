using System.IO;

namespace detour
{
	public class dtLink
	{
		public uint _ref;

		public uint next;

		public byte edge;

		public byte side;

		public byte bmin;

		public byte bmax;

		public void load(Stream stream)
		{
			Globals.read_uint32(stream, ref _ref);
			Globals.read_uint32(stream, ref next);
			edge = (byte)stream.ReadByte();
			side = (byte)stream.ReadByte();
			bmin = (byte)stream.ReadByte();
			bmax = (byte)stream.ReadByte();
		}
	}
}
