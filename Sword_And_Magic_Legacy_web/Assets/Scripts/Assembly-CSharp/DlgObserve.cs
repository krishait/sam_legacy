using System.Collections.Generic;
using UnityEngine;

internal class DlgObserve : DlgPanel
{
	public DlgButton _playerPropBtn;

	public DlgSimpleGridView _simpleGridView;

	public UILabel _fightPowerLabel;

	public UILabel _NameLabel;

	public UILabel _Profession;

	public UILabel _Level;

	public UILabel _LeagueName;

	public UILabel MilitaryLevelDesc;

	public UISprite MilitarySprite;

	public List<UILabel> AttrLabel = new List<UILabel>();

	public long mElsePlayerID;

	public DlgButton FightPowerCompareBtn;

	private int mMilitaryTitleBigLevel;

	private int mMilitaryTitleSmallLevel;

	public override void OnInit()
	{
		base.OnInit();
		if (_playerPropBtn != null)
		{
			_playerPropBtn.SetOnClickCallback(PlayerPropBtnOnClick);
		}
		if (FightPowerCompareBtn != null)
		{
			FightPowerCompareBtn.SetOnClickCallback(OnClickFightPowerCompare);
		}
		mElsePlayerID = UEObserveMan.Get().ObservePlayerId;
		mMilitaryTitleBigLevel = UEObserveMan.Get().militaryBigLevel;
		mMilitaryTitleSmallLevel = UEObserveMan.Get().militarySmallLevel;
		UpdateShow();
	}

	private void PlayerPropBtnOnClick()
	{
		DlgPlayerProp dlgPlayerProp = UEGlobal.GetUIMan().OpenDialog<DlgPlayerProp>();
		if (dlgPlayerProp != null)
		{
			dlgPlayerProp.SetDisplayMode(DlgPlayerProp.PropDisplayMode.ElsePlayerCompare);
		}
	}

	private void OnClickFightPowerCompare()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgFightPowerCompare>();
	}

	protected override void Tick()
	{
		base.Tick();
		if (!(_LeagueName != null) || UEGlobal.GetLeagueMan() == null)
		{
			return;
		}
		if (UEObserveMan.Get().leagueId == 0)
		{
			_LeagueName.text = UEGlobal.GetString("LEAGUE_OBSERVE_NOT_HAVE");
			_LeagueName.color = Color.white;
			return;
		}
		string leagueName = UEGlobal.GetLeagueMan().GetLeagueName(UEObserveMan.Get().leagueId);
		string arg = string.Empty;
		if (UEObserveMan.Get().leagueCast > 1)
		{
			arg = UELeagueUtils.GetCasteName(UEObserveMan.Get().leagueCast);
		}
		string text = string.Format(UEGlobal.GetString("LEAGUE_NAME_FORMAT"), leagueName, arg);
		_LeagueName.text = text;
		_LeagueName.color = UEGlobal.GetLeagueNameColor(UEObserveMan.Get().leagueId);
	}

	public void UpdateShow()
	{
		UEHostDef.HostProp extProp = UEObserveMan.Get().ExtProp;
		if (extProp != null)
		{
			if (_simpleGridView != null)
			{
				_simpleGridView.Init(OnInitGridCell, OnSelectGridCell);
				_simpleGridView.UpdateView();
			}
			if (_NameLabel != null)
			{
				_NameLabel.text = UEObserveMan.Get().Name;
			}
			if (_fightPowerLabel != null)
			{
				_fightPowerLabel.text = UEObserveMan.Get().Power.ToString();
			}
			if (_Profession != null)
			{
				_Profession.text = UEGlobal.GetString(UEPlayerUtil.GetProfChar(UEObserveMan.Get().Demoinfo.profession));
			}
			if (_Level != null)
			{
				_Level.text = "Lv " + UEObserveMan.Get().level;
			}
			if (AttrLabel != null && AttrLabel.Count > 9)
			{
				AttrLabel[0].text = UEObserveMan.Get().MaxHP.ToString();
				AttrLabel[1].text = extProp.dmgHigh.ToString();
				AttrLabel[2].text = extProp.def.ToString();
				AttrLabel[3].text = extProp.attack.ToString();
				AttrLabel[4].text = extProp.armor.ToString();
				AttrLabel[5].text = extProp.luckDmgRate.ToString();
				AttrLabel[6].text = extProp.critRate.ToString();
				AttrLabel[7].text = extProp.impairCritRate.ToString();
				AttrLabel[8].text = extProp.critDmgRatio * 100f + "%";
				AttrLabel[9].text = extProp.impairCritDmgRatio * 100f + "%";
			}
		}
		if (MilitaryLevelDesc != null)
		{
			MilitaryLevelDesc.text = UEGlobal.GetMilitaryTitleStageLevelDesc(mMilitaryTitleBigLevel, mMilitaryTitleSmallLevel);
		}
		if (MilitarySprite != null)
		{
			UEUITools.SetSpriteName(MilitarySprite, UEGlobal.GetMilitaryTitleIconName(mMilitaryTitleBigLevel, mMilitaryTitleSmallLevel));
		}
	}

	private void OnInitGridCell(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			if (UEObserveMan.Get()._ivtrItems == null || UEObserveMan.Get()._ivtrItems[index] == null)
			{
				component.SetItem(index, DlgInventoryItem.State.Empty);
			}
			else
			{
				component.SetItem(index, DlgInventoryItem.State.Occupied, UEObserveMan.Get()._ivtrItems[index]);
			}
		}
	}

	private void OnSelectGridCell(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			UIUtility.ShowIvtrItemHover(component.IvtrItem);
		}
	}

	public override void Close()
	{
		base.Close();
		UEObserveMan.Get().Release();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		AttrLabel = null;
	}
}
