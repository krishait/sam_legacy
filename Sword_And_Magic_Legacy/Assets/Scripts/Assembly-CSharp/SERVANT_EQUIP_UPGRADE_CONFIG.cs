using System.IO;

public class SERVANT_EQUIP_UPGRADE_CONFIG : DATA_CONFIG
{
	public class UpgradeInfo
	{
		public float ratio;

		public int upgrade_item_num;

		public int protect_item_num;

		public float addon_add;

		public float addon_prop_add;

		public float amend_failure_ratio;
	}

	public uint upgrade_item_id;

	public uint protect_item_id;

	public uint bless_config_id;

	public UpgradeInfo[] upgrade_infos = new UpgradeInfo[30];

	public override void load_data(BinaryReader br)
	{
		upgrade_item_id = br.ReadUInt32();
		protect_item_id = br.ReadUInt32();
		bless_config_id = br.ReadUInt32();
		for (int i = 0; i < upgrade_infos.Length; i++)
		{
			upgrade_infos[i] = new UpgradeInfo();
			upgrade_infos[i].ratio = br.ReadSingle();
			upgrade_infos[i].upgrade_item_num = br.ReadInt32();
			upgrade_infos[i].protect_item_num = br.ReadInt32();
			upgrade_infos[i].addon_add = br.ReadSingle();
			upgrade_infos[i].addon_prop_add = br.ReadSingle();
			upgrade_infos[i].amend_failure_ratio = br.ReadSingle();
		}
	}
}
