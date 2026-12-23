using System.IO;

public class LUCKY_STONE_ESSENCE : DATA_ESSENCE
{
	public float ratio;

	public override void load_data(BinaryReader br)
	{
		ratio = br.ReadSingle();
	}
}
