public class UIDataSwitchProf : UIDataBase
{
	public string name;

	public int prof;

	public int branchLeft;

	public string branchNameLeft;

	public string branchDesLeft;

	public int skinLeft;

	public int weaponLeft;

	public string animationLeft;

	public int branchRight;

	public string branchNameRight;

	public string branchDesRight;

	public int skinRight;

	public int weaponRight;

	public string animationRight;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		prof = ReadInt();
		branchLeft = ReadInt();
		branchNameLeft = ReadStringByID();
		branchDesLeft = ReadStringByID();
		skinLeft = ReadInt();
		weaponLeft = ReadInt();
		animationLeft = ReadString();
		branchRight = ReadInt();
		branchNameRight = ReadStringByID();
		branchDesRight = ReadStringByID();
		skinRight = ReadInt();
		weaponRight = ReadInt();
		animationRight = ReadString();
		return true;
	}
}
