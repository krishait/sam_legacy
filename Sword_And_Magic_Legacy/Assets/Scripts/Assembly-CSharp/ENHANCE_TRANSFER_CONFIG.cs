using System.IO;

public class ENHANCE_TRANSFER_CONFIG : DATA_CONFIG
{
	public class ENHANCE_TRANSFER
	{
		public int gold;

		public float drop1ratio;

		public float drop2ratio;

		public float drop3ratio;

		public void load_data(BinaryReader br)
		{
			gold = br.ReadInt32();
			drop1ratio = br.ReadSingle();
			drop2ratio = br.ReadSingle();
			drop3ratio = br.ReadSingle();
		}
	}

	public ENHANCE_TRANSFER[] equip_transfer = new ENHANCE_TRANSFER[20];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < equip_transfer.Length; i++)
		{
			equip_transfer[i] = new ENHANCE_TRANSFER();
			equip_transfer[i].load_data(br);
		}
	}
}
