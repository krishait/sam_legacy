using System.IO;

public class MOUNT_EQUIP_UPGRADE_CONFIG : DATA_CONFIG
{
	public int[] need_exp = new int[200];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < need_exp.Length; i++)
		{
			need_exp[i] = br.ReadInt32();
		}
	}
}
