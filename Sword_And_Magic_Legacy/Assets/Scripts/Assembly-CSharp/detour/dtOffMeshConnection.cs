using System.IO;

namespace detour
{
	public class dtOffMeshConnection
	{
		public float[] pos = new float[6];

		public float rad;

		public ushort poly;

		public byte flags;

		public byte side;

		public uint userId;

		public void load(Stream stream)
		{
			Globals.read_floats(stream, pos, 6);
			Globals.read_float(stream, ref rad);
			Globals.read_uint16(stream, ref poly);
			flags = (byte)stream.ReadByte();
			side = (byte)stream.ReadByte();
			Globals.read_uint32(stream, ref userId);
		}
	}
}
