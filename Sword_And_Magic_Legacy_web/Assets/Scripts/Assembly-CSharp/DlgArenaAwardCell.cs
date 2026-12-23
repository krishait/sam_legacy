using UnityEngine;

public class DlgArenaAwardCell : DlgScrollCell
{
	public UILabel _range;

	public UILabel _diamondCount;

	public UILabel _moneyCount;

	public GameObject _bg1;

	public GameObject _bg2;

	public DlgButton TokenBtn;

	public void Init(string rangeDes, int diamondCount, int moneyCount, int index)
	{
		base.Index = index;
		if (index % 2 == 0)
		{
			if (_bg1 != null)
			{
				_bg1.SetActive(true);
			}
			if (_bg2 != null)
			{
				_bg2.SetActive(false);
			}
		}
		else
		{
			if (_bg1 != null)
			{
				_bg1.SetActive(false);
			}
			if (_bg2 != null)
			{
				_bg2.SetActive(true);
			}
		}
		if (_range != null)
		{
			_range.text = rangeDes;
		}
		if (_diamondCount != null)
		{
			_diamondCount.text = diamondCount.ToString();
		}
		if (_moneyCount != null)
		{
			_moneyCount.text = moneyCount.ToString();
		}
		if (TokenBtn != null)
		{
			TokenBtn.SetOnClickCallback(TokenBtnClickHandler);
		}
	}

	private void TokenBtnClickHandler()
	{
		UIUtility.ShowIvtrItemHover(1890u);
	}
}
