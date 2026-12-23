namespace detour
{
	public class dtQueryData
	{
		public uint status;

		public dtNode lastBestNode;

		public float lastBestNodeCost;

		public uint startRef;

		public uint endRef;

		public float[] startPos = new float[3];

		public float[] endPos = new float[3];

		public dtQueryFilter filter = new dtQueryFilter();
	}
}
