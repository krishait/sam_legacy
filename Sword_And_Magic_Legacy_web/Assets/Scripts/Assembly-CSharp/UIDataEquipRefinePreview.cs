using System.Collections.Generic;

public class UIDataEquipRefinePreview : UIDataBase
{
	public string name;

	public string[] props;

	public string[] skills;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		props = new string[28];
		for (int i = 0; i < props.Length; i++)
		{
			props[i] = ReadStringByID();
		}
		skills = new string[12];
		for (int j = 0; j < skills.Length; j++)
		{
			skills[j] = ReadStringByID();
		}
		return true;
	}

	public List<string> GetProps()
	{
		List<string> list = new List<string>();
		if (props != null)
		{
			for (int i = 0; i < props.Length; i++)
			{
				if (!string.IsNullOrEmpty(props[i]))
				{
					list.Add(props[i]);
				}
			}
		}
		return list;
	}

	public List<string> GetSkills()
	{
		List<string> list = new List<string>();
		if (skills != null)
		{
			for (int i = 0; i < skills.Length; i++)
			{
				if (!string.IsNullOrEmpty(skills[i]))
				{
					list.Add(skills[i]);
				}
			}
		}
		return list;
	}
}
