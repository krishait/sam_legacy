public class UIDataSpecialDialog : UIDataBase
{
	public string name;

	public int saveOnLoad;

	public int saveOnLoadLevel;

	public bool saveOnLoadIsBigger;

	public int saveOnBtnClose;

	public bool IsSaveOnLoad(int playerLevel)
	{
		if (saveOnLoad > 0)
		{
			if (playerLevel <= 0)
			{
				return true;
			}
			if (saveOnLoadIsBigger)
			{
				return playerLevel >= saveOnLoadLevel;
			}
			return playerLevel <= saveOnLoadLevel;
		}
		return false;
	}

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		saveOnLoad = ReadInt();
		saveOnLoadLevel = ReadInt();
		saveOnLoadIsBigger = ReadInt() == 1;
		saveOnBtnClose = ReadInt();
		return true;
	}
}
