namespace detour
{
	public class dtQueryFilter
	{
		public float[] m_areaCost = new float[Globals.DT_MAX_AREAS];

		public ushort m_includeFlags;

		public ushort m_excludeFlags;

		public dtQueryFilter(dtQueryFilter f)
		{
			m_includeFlags = f.m_includeFlags;
			m_excludeFlags = f.m_excludeFlags;
			for (int i = 0; i < Globals.DT_MAX_AREAS; i++)
			{
				m_areaCost[i] = f.m_areaCost[i];
			}
		}

		public dtQueryFilter()
		{
			m_includeFlags = ushort.MaxValue;
			m_excludeFlags = 0;
			for (int i = 0; i < Globals.DT_MAX_AREAS; i++)
			{
				m_areaCost[i] = 1f;
			}
		}

		public virtual bool passFilter(uint _ref, dtMeshTile tile, dtPoly poly)
		{
			return (poly.flags & m_includeFlags) != 0 && (poly.flags & m_excludeFlags) == 0;
		}

		public float getCost(float[] pa, float[] pb, uint prevRef, dtMeshTile prevTile, dtPoly prevPoly, uint curRef, dtMeshTile curTile, dtPoly curPoly, uint nextRef, dtMeshTile nextTile, dtPoly nextPoly)
		{
			return Globals.dtVdist(pa, pb) * m_areaCost[curPoly.getArea()];
		}

		public float getAreaCost(int i)
		{
			return m_areaCost[i];
		}

		public void setAreaCost(int i, float cost)
		{
			m_areaCost[i] = cost;
		}

		public ushort getIncludeFlags()
		{
			return m_includeFlags;
		}

		public void setIncludeFlags(ushort flags)
		{
			m_includeFlags = flags;
		}

		public ushort getExcludeFlags()
		{
			return m_excludeFlags;
		}

		public void setExcludeFlags(ushort flags)
		{
			m_excludeFlags = flags;
		}
	}
}
