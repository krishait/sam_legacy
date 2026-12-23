using System.Collections.Generic;

namespace UEEngine
{
	public class UECDBrushCell
	{
		public AABB AABB { get; set; }

		public List<CDBrush> LstCDBrush { get; set; }

		public bool Used { get; set; }

		public void RebuildAABB()
		{
			if (LstCDBrush != null)
			{
				AABB.Clear();
				for (int i = 0; i < LstCDBrush.Count; i++)
				{
					CDBrush cDBrush = LstCDBrush[i];
					AABB.Merge(cDBrush.BoundAABB);
				}
			}
		}
	}
}
