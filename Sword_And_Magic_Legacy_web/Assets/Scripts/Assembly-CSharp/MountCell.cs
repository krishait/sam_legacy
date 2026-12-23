using System.Collections.Generic;

public class MountCell
{
	public int level;

	public bool islock;

	public int mountID;

	public bool isMaxStage;

	public string name;

	public bool isActive;

	public bool isTimeActive;

	public List<uint> mount_slot;

	public List<int> mount_equip_id;

	public MountCell()
	{
		isTimeActive = false;
	}
}
