public class UIDataUnLock : UIDataBase
{
	public string name;

	public int limitId;

	public string dlgName;

	public string btnPath;

	public string errorTip;

	public int lockType;

	public string GetFullName()
	{
		return "dlgName = " + dlgName + ", btnPath = " + btnPath;
	}

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		limitId = ReadInt();
		dlgName = ReadString();
		btnPath = ReadString();
		if (!string.IsNullOrEmpty(btnPath))
		{
			btnPath = btnPath.Replace("&", "/");
		}
		errorTip = ReadStringByID();
		lockType = ReadInt();
		return true;
	}
}
