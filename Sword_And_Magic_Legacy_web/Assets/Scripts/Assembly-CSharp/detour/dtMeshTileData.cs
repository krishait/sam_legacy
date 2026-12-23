using System.IO;

namespace detour
{
	public class dtMeshTileData
	{
		public dtMeshHeader header;

		public float[] verts;

		public dtPoly[] polys;

		public dtLink[] links;

		public dtPolyDetail[] detailMeshes;

		public float[] detailVerts;

		public byte[] detailTris;

		public dtBVNode[] bvTree;

		public dtOffMeshConnection[] offMeshCons;

		public byte[] data;

		public void load(Stream stream)
		{
			header = new dtMeshHeader();
			header.load(stream);
			verts = new float[header.vertCount * 3];
			Globals.read_floats(stream, verts, header.vertCount * 3);
			polys = new dtPoly[header.polyCount];
			for (int i = 0; i < polys.Length; i++)
			{
				polys[i] = new dtPoly();
				polys[i].load(stream);
			}
			links = new dtLink[header.maxLinkCount];
			for (int j = 0; j < links.Length; j++)
			{
				links[j] = new dtLink();
				links[j].load(stream);
			}
			detailMeshes = new dtPolyDetail[header.detailMeshCount];
			for (int k = 0; k < detailMeshes.Length; k++)
			{
				detailMeshes[k] = new dtPolyDetail();
				detailMeshes[k].load(stream);
			}
			detailVerts = new float[header.detailVertCount * 3];
			Globals.read_floats(stream, detailVerts, header.detailVertCount * 3);
			detailTris = new byte[4 * header.detailTriCount];
			stream.Read(detailTris, 0, 4 * header.detailTriCount);
			if (header.bvNodeCount > 0)
			{
				bvTree = new dtBVNode[header.bvNodeCount];
				for (int l = 0; l < bvTree.Length; l++)
				{
					bvTree[l] = new dtBVNode();
					bvTree[l].load(stream);
				}
			}
			offMeshCons = new dtOffMeshConnection[header.offMeshConCount];
			for (int m = 0; m < offMeshCons.Length; m++)
			{
				offMeshCons[m] = new dtOffMeshConnection();
				offMeshCons[m].load(stream);
			}
		}
	}
}
