using System.IO;

namespace detour
{
	internal class NavMeshTileHeader
	{
		public uint tileRef;

		public int dataSize;

		public void load(Stream stream)
		{
			Globals.read_uint32(stream, ref tileRef);
			Globals.read_int32(stream, ref dataSize);
		}
	}
}
