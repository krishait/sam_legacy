using System.IO;

public class ENHANCE_ADDON_CONFIG : DATA_CONFIG
{
	public uint tmpl_type;

	public float[] ratio_addon = new float[120];

	public override void load_data(BinaryReader br)
	{
		tmpl_type = br.ReadUInt32();
		for (int i = 0; i < ratio_addon.Length; i++)
		{
			ratio_addon[i] = br.ReadSingle();
		}
	}
}
