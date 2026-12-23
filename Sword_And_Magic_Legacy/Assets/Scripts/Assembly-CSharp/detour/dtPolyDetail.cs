using System.IO;

namespace detour
{
	public class dtPolyDetail
	{
		public uint vertBase;

		public uint triBase;

		public byte vertCount;

		public byte triCount;

		public void load(Stream stream)
		{
			Globals.read_uint32(stream, ref vertBase);
			Globals.read_uint32(stream, ref triBase);
			vertCount = (byte)stream.ReadByte();
			triCount = (byte)stream.ReadByte();
			stream.Seek(2L, SeekOrigin.Current);
		}
	}
}
