public class UIDataHorcrux : UIDataBase
{
	public string name;

	public uint tid;

	public string desc;

	public uint horcrux_lattice_tid;

	public int displayType;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		tid = ReadUInt();
		desc = ReadStringByID();
		horcrux_lattice_tid = ReadUInt();
		displayType = ReadInt();
		return true;
	}
}
