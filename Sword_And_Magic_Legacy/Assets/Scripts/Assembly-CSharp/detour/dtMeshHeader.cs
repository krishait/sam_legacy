using System.IO;
using System.Runtime.InteropServices;

namespace detour
{
	[StructLayout(LayoutKind.Sequential)]
	public class dtMeshHeader
	{
		public int magic;

		public int version;

		public int x;

		public int y;

		public int layer;

		public uint userId;

		public int polyCount;

		public int vertCount;

		public int maxLinkCount;

		public int detailMeshCount;

		public int detailVertCount;

		public int detailTriCount;

		public int bvNodeCount;

		public int offMeshConCount;

		public int offMeshBase;

		public float walkableHeight;

		public float walkableRadius;

		public float walkableClimb;

		public float[] bmin = new float[3];

		public float[] bmax = new float[3];

		public float bvQuantFactor;

		public void load(Stream stream)
		{
			Globals.read_int32(stream, ref magic);
			Globals.read_int32(stream, ref version);
			Globals.read_int32(stream, ref x);
			Globals.read_int32(stream, ref y);
			Globals.read_int32(stream, ref layer);
			Globals.read_uint32(stream, ref userId);
			Globals.read_int32(stream, ref polyCount);
			Globals.read_int32(stream, ref vertCount);
			Globals.read_int32(stream, ref maxLinkCount);
			Globals.read_int32(stream, ref detailMeshCount);
			Globals.read_int32(stream, ref detailVertCount);
			Globals.read_int32(stream, ref detailTriCount);
			Globals.read_int32(stream, ref bvNodeCount);
			Globals.read_int32(stream, ref offMeshConCount);
			Globals.read_int32(stream, ref offMeshBase);
			Globals.read_float(stream, ref walkableHeight);
			Globals.read_float(stream, ref walkableRadius);
			Globals.read_float(stream, ref walkableClimb);
			Globals.read_floats(stream, bmin, 3);
			Globals.read_floats(stream, bmax, 3);
			Globals.read_float(stream, ref bvQuantFactor);
		}
	}
}
