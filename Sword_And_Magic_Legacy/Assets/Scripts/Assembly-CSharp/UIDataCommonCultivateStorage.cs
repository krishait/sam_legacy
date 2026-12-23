public class UIDataCommonCultivateStorage : UIDataBase
{
	public string name;

	public uint storageConfigId;

	public bool isOpen;

	public bool isOpenSort;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		storageConfigId = ReadUInt();
		isOpen = ReadInt() != 0;
		isOpenSort = ReadInt() != 0;
		return true;
	}
}
