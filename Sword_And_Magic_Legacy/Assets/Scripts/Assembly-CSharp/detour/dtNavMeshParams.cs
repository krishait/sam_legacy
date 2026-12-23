using System.IO;

namespace detour
{
	public class dtNavMeshParams
	{
		public float[] orig = new float[3];

		public float tileWidth;

		public float tileHeight;

		public int maxTiles;

		public int maxPolys;

		public void load(Stream stream)
		{
			Globals.read_floats(stream, orig, 3);
			Globals.read_float(stream, ref tileWidth);
			Globals.read_float(stream, ref tileHeight);
			Globals.read_int32(stream, ref maxTiles);
			Globals.read_int32(stream, ref maxPolys);
		}
	}
}
