using System.IO;

public class FURNITURE_UPGRADE_CONFIG : DATA_CONFIG
{
	public class UpgradeConfig
	{
		public class FurnitureCost
		{
			public struct Cost
			{
				public uint tid;

				public int count;
			}

			public Cost[] cost = new Cost[2];

			public void load_data(BinaryReader br)
			{
				for (int i = 0; i < cost.Length; i++)
				{
					cost[i] = default(Cost);
					cost[i].tid = br.ReadUInt32();
					cost[i].count = br.ReadInt32();
				}
			}
		}

		public uint furniture;

		public FurnitureCost[] costLst = new FurnitureCost[4];

		public void load_data(BinaryReader br)
		{
			furniture = br.ReadUInt32();
			for (int i = 0; i < costLst.Length; i++)
			{
				costLst[i] = new FurnitureCost();
				costLst[i].load_data(br);
			}
		}
	}

	public const int UPGRADE_MAX_LEVEL = 4;

	public UpgradeConfig[] mconfig = new UpgradeConfig[4];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < mconfig.Length; i++)
		{
			mconfig[i] = new UpgradeConfig();
			mconfig[i].load_data(br);
		}
	}
}
