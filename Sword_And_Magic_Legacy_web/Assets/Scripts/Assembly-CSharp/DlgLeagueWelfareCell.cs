using System;
using UnityEngine;

public class DlgLeagueWelfareCell : DlgAwardCell
{
	[Serializable]
	public class CasteSetting
	{
		public LEAGUE_CASTES caste;

		public GameObject[] activeObjs;

		public UIWidget[] colorWidgets;

		public Color casteColor;

		public void ShowObj(bool isShow)
		{
			if (activeObjs == null)
			{
				return;
			}
			for (int i = 0; i < activeObjs.Length; i++)
			{
				if (activeObjs[i] != null)
				{
					activeObjs[i].SetActive(isShow);
				}
			}
		}

		public void ApplyColor()
		{
			if (colorWidgets == null)
			{
				return;
			}
			for (int i = 0; i < colorWidgets.Length; i++)
			{
				if (colorWidgets[i] != null)
				{
					colorWidgets[i].color = casteColor;
				}
			}
		}
	}

	private UESkillLeagueMan.LeagueWelfare mWelfare;

	public UILabel CasteName;

	public DlgButton CostRepuBtn;

	public UILabel RepuLabel;

	public DlgButton AwardItemBtn;

	public GameObject OtherCasteObj;

	public GameObject HostCasteObj;

	public GameObject UngetedObj;

	public GameObject GetedObj;

	public UILabel LeftAwardNumLabel;

	public CasteSetting[] CasteSettings;

	public override void OnInit()
	{
		base.OnInit();
		if (CostRepuBtn != null)
		{
			CostRepuBtn.SetOnClickCallback(CostRepuBtnOnClick);
		}
		if (AwardItemBtn != null)
		{
			AwardItemBtn.SetOnClickCallback(AwardItemBtnOnClick);
		}
		SetEnable(false, false);
	}

	private void AwardItemBtnOnClick()
	{
		ShowAwardHover();
	}

	private void CostRepuBtnOnClick()
	{
		UEC2SCmd.GainLeagueSkillItem();
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague != null)
		{
			UEGrowthyMan.SendGrowthyGuildEvent(GROWTHY_GUILD_TAG.GET_GUILD_BONUS, hostLeague.GetId(), hostLeague.GetLevel());
		}
	}

	public void Init(UESkillLeagueMan.LeagueWelfare welfare)
	{
		mWelfare = welfare;
		if (mWelfare == null)
		{
			return;
		}
		InitAward(AwardType.Item, mWelfare.GetItemCount(), mWelfare.GetItemID());
		if (LeftAwardNumLabel != null)
		{
			LeftAwardNumLabel.text = mWelfare.GetLeftAwardNum().ToString() + "/" + mWelfare.GetTotalAwardNum();
		}
		if (CasteName != null)
		{
			CasteName.text = mWelfare.GetCasteName();
		}
		if (RepuLabel != null)
		{
			RepuLabel.text = mWelfare.GetLeagueRepu().ToString();
		}
		if (CostRepuBtn != null)
		{
			CostRepuBtn.Show();
		}
		if (mWelfare.IsHostWelfare())
		{
			ShowHostCasteObj(true);
			if (UEGlobal.GetSkillLeagueMan().HasGetLeagueAward)
			{
				ShowGetAwardObj(true);
			}
			else
			{
				ShowGetAwardObj(false);
			}
		}
		else
		{
			ShowHostCasteObj(false);
		}
		InitCasteSetting();
	}

	private void InitCasteSetting()
	{
		if (mWelfare == null || CasteSettings == null)
		{
			return;
		}
		for (int i = 0; i < CasteSettings.Length; i++)
		{
			if (CasteSettings[i] != null)
			{
				if (mWelfare.GetCaste() == CasteSettings[i].caste)
				{
					CasteSettings[i].ShowObj(true);
					CasteSettings[i].ApplyColor();
				}
				else
				{
					CasteSettings[i].ShowObj(false);
				}
			}
		}
	}

	private void ShowHostCasteObj(bool isShow)
	{
		if (HostCasteObj != null)
		{
			HostCasteObj.SetActive(isShow);
		}
		if (OtherCasteObj != null)
		{
			OtherCasteObj.SetActive(!isShow);
		}
	}

	private void ShowGetAwardObj(bool isShow)
	{
		if (GetedObj != null)
		{
			GetedObj.SetActive(isShow);
		}
		if (UngetedObj != null)
		{
			UngetedObj.SetActive(!isShow);
		}
	}
}
