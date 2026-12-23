using UnityEngine;

public class DlgMedalItem : DlgInventoryItem
{
	public GameObject SelectBg;

	public UEIvtrMedal Medal;

	public void Init(UEIvtrMedal medal, int count = -1)
	{
		Medal = medal;
		SetItem(Medal, count);
	}

	protected override void SetItemContent()
	{
		base.SetItemContent();
		if (Medal != null && _reinforce != null && Medal.reinforceLv > 0 && !Medal.isExperience)
		{
			_reinforce.text = Medal.GetLevelStr();
			_reinforce.gameObject.SetActive(true);
		}
	}

	public void ShowSelectBg(bool show)
	{
		if (SelectBg != null && SelectBg.activeSelf != show)
		{
			SelectBg.SetActive(show);
		}
	}
}
