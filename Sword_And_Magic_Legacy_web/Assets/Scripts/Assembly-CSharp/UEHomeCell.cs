using System.Collections.Generic;

public class UEHomeCell
{
	public float height;

	public uint mask;

	public int[] specialFurnitureIDs = new int[2];

	public List<int> otherIds = new List<int>();

	public bool IsFurnitureIdIn(int furnitureId)
	{
		for (int i = 0; i < otherIds.Count; i++)
		{
			if (otherIds[i] == furnitureId)
			{
				return true;
			}
		}
		for (int j = 0; j < specialFurnitureIDs.Length; j++)
		{
			if (specialFurnitureIDs[j] == furnitureId)
			{
				return true;
			}
		}
		return false;
	}
}
