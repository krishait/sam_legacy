namespace detour
{
	public class dtQueryFilter_Empty : dtQueryFilter
	{
		public override bool passFilter(uint _ref, dtMeshTile tile, dtPoly poly)
		{
			return true;
		}
	}
}
