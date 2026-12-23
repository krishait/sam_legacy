using System.IO;

namespace detour
{
	internal class NavMeshSetHeader
	{
		public int magic;

		public int version;

		public int numTiles;

		public dtNavMeshParams _params;

		public void load(Stream stream)
		{
			Globals.read_int32(stream, ref magic);
			Globals.read_int32(stream, ref version);
			Globals.read_int32(stream, ref numTiles);
			_params = new dtNavMeshParams();
			_params.load(stream);
		}
	}
}
