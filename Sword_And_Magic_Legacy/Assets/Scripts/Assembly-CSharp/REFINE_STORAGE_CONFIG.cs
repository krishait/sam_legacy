using System.IO;

public class REFINE_STORAGE_CONFIG : DATA_CONFIG
{
	public struct PROP
	{
		public int id_tmpl;

		public float rate_tmpl;
	}

	public int num;

	public PROP[] packages = new PROP[24];

	public override void load_data(BinaryReader br)
	{
		num = br.ReadInt32();
		for (int i = 0; i < packages.Length; i++)
		{
			packages[i].id_tmpl = br.ReadInt32();
			packages[i].rate_tmpl = br.ReadSingle();
		}
	}
}
