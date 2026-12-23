using UnityEngine;

public class DlgLeagueActivityHelp : DlgPanel
{
	public GameObject[] helps;

	public void ShowHelp(int index)
	{
		if (helps == null)
		{
			return;
		}
		for (int i = 0; i < helps.Length; i++)
		{
			if (helps[i] != null)
			{
				helps[i].gameObject.SetActive(false);
			}
		}
		if (index >= 0 && index < helps.Length && helps[index] != null)
		{
			helps[index].gameObject.SetActive(true);
		}
	}
}
