using System.IO;

public class ADDON_STORAGE_CONFIG : DATA_CONFIG
{
	public struct PACKAGE_PROB
	{
		public int id_package;

		public float package_rate;
	}

	public int num;

	public PACKAGE_PROB[] packages = new PACKAGE_PROB[12];

	public override void load_data(BinaryReader br)
	{
		num = br.ReadInt32();
		for (int i = 0; i < packages.Length; i++)
		{
			packages[i].id_package = br.ReadInt32();
			packages[i].package_rate = br.ReadSingle();
		}
	}
}
