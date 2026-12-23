using System.IO;

public class MINION_MATERIAL_ESSENCE : DATA_ESSENCE
{
	public int material_param;

	public override void load_data(BinaryReader br)
	{
		material_param = br.ReadInt32();
	}
}
