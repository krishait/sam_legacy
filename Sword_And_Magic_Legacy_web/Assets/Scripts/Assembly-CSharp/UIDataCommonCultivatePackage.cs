public class UIDataCommonCultivatePackage : UIDataBase
{
	public string name;

	public int storageId;

	public uint packageId;

	public int profMask;

	public int gender;

	public int mountId;

	public int wingId;

	public int servantId;

	public int skinId;

	public int weaponId;

	public int titleId;

	public float scale;

	public float yOffset;

	public int weaponEffectLv;

	public bool isOpenUpgradeItemBuy;

	public bool isOpenAutoUpgrade;

	public bool isOpenAutoUpgradeItemBuy;

	public bool isOpenBreakItemBuy;

	public bool isOpenAutoBreak;

	public bool isOpenAutoBreakItemBuy;

	public int displayType;

	// Claude: v240 column (horcrux shown in the preview); appended as the last column of CommonCultivatePackage.txt
	public int horcruxId;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		storageId = ReadInt();
		packageId = ReadUInt();
		profMask = ReadInt();
		gender = ReadInt();
		mountId = ReadInt();
		wingId = ReadInt();
		servantId = ReadInt();
		skinId = ReadInt();
		weaponId = ReadInt();
		titleId = ReadInt();
		scale = ReadFloat();
		yOffset = ReadFloat();
		weaponEffectLv = ReadInt();
		isOpenUpgradeItemBuy = ReadInt() != 0;
		isOpenAutoUpgrade = ReadInt() != 0;
		isOpenAutoUpgradeItemBuy = ReadInt() != 0;
		isOpenBreakItemBuy = ReadInt() != 0;
		isOpenAutoBreak = ReadInt() != 0;
		isOpenAutoBreakItemBuy = ReadInt() != 0;
		displayType = ReadInt();
		horcruxId = ReadInt();
		return true;
	}
}
