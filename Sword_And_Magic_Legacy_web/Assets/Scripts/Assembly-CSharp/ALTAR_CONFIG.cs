using System.IO;

public class ALTAR_CONFIG : DATA_CONFIG
{
	public int AltarId;

	public int AwardTaskId;

	public int[] SacrificeIds = new int[300];

	public override void load_data(BinaryReader br)
	{
		AltarId = br.ReadInt32();
		AwardTaskId = br.ReadInt32();
		for (int i = 0; i < SacrificeIds.Length; i++)
		{
			SacrificeIds[i] = br.ReadInt32();
		}
	}
}
