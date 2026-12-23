using System.Collections.Generic;

public class DlgPlayerProp : DlgPanel
{
	public enum PropDisplayMode
	{
		Error = -1,
		Host = 0,
		ElsePlayerCompare = 1,
		Count = 2
	}

	public DlgSimpleGridView _gridView;

	public DlgSimpleGridView _gridView_AttrAttck;

	public DlgSimpleGridView _gridView_AttrDefence;

	public DlgSimpleGridView _gridView_AttrAttckPer;

	public DlgSimpleGridView _gridView_AttrDefencePer;

	public DlgSimpleTabView _tabView;

	private int mSelectedIndex = -1;

	private bool mIsShowValue = true;

	private bool mIsShowAttrAttack = true;

	private bool mIsShowAttrAttackPer = true;

	private PropDisplayMode mCurMode = PropDisplayMode.Error;

	private const int ATTR_ATTACK_INDEX = 1;

	private const int ATTR_DEFENCE_INDEX = 2;

	private const int ATTR_ATTACK_PERCENT_INDEX = 17;

	private const int ATTR_DEFENCE_PERCENT_INDEX = 18;

	public override void OnInit()
	{
		base.OnInit();
		SetDisplayMode(PropDisplayMode.Host);
		_tabView.Init(SelectCellBack);
		_tabView.UpdateView(0);
		UEUITools.ResetTween(base.gameObject, 10, true);
		UEUITools.ResetTween(base.gameObject, 9, true);
		UEUITools.PlayTween(base.gameObject, 9);
		UEUITools.ResetTween(base.gameObject, 12, true);
		UEUITools.ResetTween(base.gameObject, 11, true);
		UEUITools.PlayTween(base.gameObject, 11);
		mIsShowAttrAttack = true;
		mIsShowAttrAttackPer = true;
	}

	public void SetDisplayMode(PropDisplayMode mode)
	{
		if (mCurMode != mode)
		{
			switch (mode)
			{
			case PropDisplayMode.Host:
				mCurMode = PropDisplayMode.Host;
				_gridView.Init(OnInitCallBack, OnSelectCallBack);
				_gridView_AttrAttck.Init(OnAttrAttackInitCallBack);
				_gridView_AttrDefence.Init(OnAttrDefenceInitCallBack);
				_gridView_AttrAttckPer.Init(OnAttrAttackPerInitCallBack);
				_gridView_AttrDefencePer.Init(OnAttrDefencePerInitCallBack);
				break;
			case PropDisplayMode.ElsePlayerCompare:
				mCurMode = PropDisplayMode.ElsePlayerCompare;
				_gridView.Init(OnInitPlayerCompareCallBack, OnSelectCallBack);
				_gridView_AttrAttck.Init(OnAttrAttackCompareInitCallBack);
				_gridView_AttrDefence.Init(OnAttrDefenceCompareInitCallBack);
				_gridView_AttrAttckPer.Init(OnAttrAttackPerCompareInitCallBack);
				_gridView_AttrDefencePer.Init(OnAttrDefencePerCompareInitCallBack);
				break;
			}
		}
	}

	private void SelectCellBack(DlgGridCell cell, int index)
	{
		UEUITools.ResetTween(base.gameObject, 1, true);
		UEUITools.ResetTween(base.gameObject, 2, true);
		switch (index)
		{
		case 0:
			UEUITools.PlayTween(base.gameObject, 1);
			mIsShowValue = true;
			break;
		case 1:
			UEUITools.PlayTween(base.gameObject, 2);
			mIsShowValue = false;
			break;
		}
		ShowDes();
	}

	private void ShowDes()
	{
		if (_gridView == null || _gridView_AttrAttck == null || _gridView_AttrDefence == null || _gridView_AttrAttckPer == null || _gridView_AttrDefencePer == null)
		{
			return;
		}
		List<DlgGridCell> cellList = _gridView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList[i].gameObject, "Value");
			UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList[i].gameObject, "Value1");
			UILabel componentInChildrenByName3 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList[i].gameObject, "Value2");
			if (mIsShowValue)
			{
				componentInChildrenByName2.enabled = true;
				componentInChildrenByName3.enabled = true;
				componentInChildrenByName.enabled = false;
			}
			else
			{
				componentInChildrenByName2.enabled = false;
				componentInChildrenByName3.enabled = false;
				componentInChildrenByName.enabled = true;
			}
		}
		List<DlgGridCell> cellList2 = _gridView_AttrAttck.GetCellList();
		if (cellList2 == null)
		{
			return;
		}
		for (int j = 0; j < cellList2.Count; j++)
		{
			UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList2[j].gameObject, "Value");
			UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList2[j].gameObject, "Value1");
			UILabel componentInChildrenByName3 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList2[j].gameObject, "Value2");
			if (mIsShowValue)
			{
				componentInChildrenByName2.enabled = true;
				componentInChildrenByName3.enabled = true;
				componentInChildrenByName.enabled = false;
			}
			else
			{
				componentInChildrenByName2.enabled = false;
				componentInChildrenByName3.enabled = false;
				componentInChildrenByName.enabled = true;
			}
		}
		List<DlgGridCell> cellList3 = _gridView_AttrDefence.GetCellList();
		if (cellList3 == null)
		{
			return;
		}
		for (int k = 0; k < cellList3.Count; k++)
		{
			UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList3[k].gameObject, "Value");
			UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList3[k].gameObject, "Value1");
			UILabel componentInChildrenByName3 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList3[k].gameObject, "Value2");
			if (mIsShowValue)
			{
				componentInChildrenByName2.enabled = true;
				componentInChildrenByName3.enabled = true;
				componentInChildrenByName.enabled = false;
			}
			else
			{
				componentInChildrenByName2.enabled = false;
				componentInChildrenByName3.enabled = false;
				componentInChildrenByName.enabled = true;
			}
		}
		List<DlgGridCell> cellList4 = _gridView_AttrAttckPer.GetCellList();
		if (cellList4 == null)
		{
			return;
		}
		for (int l = 0; l < cellList4.Count; l++)
		{
			UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList4[l].gameObject, "Value");
			UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList4[l].gameObject, "Value1");
			UILabel componentInChildrenByName3 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList4[l].gameObject, "Value2");
			if (mIsShowValue)
			{
				componentInChildrenByName2.enabled = true;
				componentInChildrenByName3.enabled = true;
				componentInChildrenByName.enabled = false;
			}
			else
			{
				componentInChildrenByName2.enabled = false;
				componentInChildrenByName3.enabled = false;
				componentInChildrenByName.enabled = true;
			}
		}
		List<DlgGridCell> cellList5 = _gridView_AttrDefencePer.GetCellList();
		if (cellList5 == null)
		{
			return;
		}
		for (int m = 0; m < cellList5.Count; m++)
		{
			UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList5[m].gameObject, "Value");
			UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList5[m].gameObject, "Value1");
			UILabel componentInChildrenByName3 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cellList5[m].gameObject, "Value2");
			if (mIsShowValue)
			{
				componentInChildrenByName2.enabled = true;
				componentInChildrenByName3.enabled = true;
				componentInChildrenByName.enabled = false;
			}
			else
			{
				componentInChildrenByName2.enabled = false;
				componentInChildrenByName3.enabled = false;
				componentInChildrenByName.enabled = true;
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		_gridView.UpdateView();
		_gridView_AttrAttck.UpdateView();
		_gridView_AttrDefence.UpdateView();
		_gridView_AttrAttckPer.UpdateView();
		_gridView_AttrDefencePer.UpdateView();
	}

	public void OnInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.ExtProp != null)
		{
			UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
			UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
			switch (index)
			{
			case 0:
				componentInChildrenByName.text = hostPlayer.MaxHP.ToString();
				break;
			case 1:
				componentInChildrenByName.text = hostPlayer.ExtProp.dmgLow + "-" + hostPlayer.ExtProp.dmgHigh;
				break;
			case 2:
				componentInChildrenByName.text = hostPlayer.ExtProp.def.ToString();
				break;
			case 3:
				componentInChildrenByName.text = hostPlayer.ExtProp.attack.ToString();
				break;
			case 4:
				componentInChildrenByName.text = hostPlayer.ExtProp.armor.ToString();
				break;
			case 5:
				componentInChildrenByName.text = hostPlayer.ExtProp.luckDmgRate.ToString();
				break;
			case 6:
				componentInChildrenByName.text = hostPlayer.ExtProp.critRate.ToString();
				break;
			case 7:
				componentInChildrenByName.text = hostPlayer.ExtProp.impairCritRate.ToString();
				break;
			case 8:
				componentInChildrenByName.text = hostPlayer.ExtProp.critDmgRatio * 100f + "%";
				break;
			case 9:
				componentInChildrenByName.text = hostPlayer.ExtProp.impairCritDmgRatio * 100f + "%";
				break;
			case 10:
				componentInChildrenByName.text = string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), hostPlayer.ExtProp.hpGen[1].ToString());
				break;
			case 11:
				componentInChildrenByName.text = string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), hostPlayer.ExtProp.hpGen[0].ToString());
				break;
			case 12:
				componentInChildrenByName.text = hostPlayer.ExtProp.strength.ToString();
				break;
			case 13:
				componentInChildrenByName.text = hostPlayer.ExtProp.agility.ToString();
				break;
			case 14:
				componentInChildrenByName.text = hostPlayer.ExtProp.intelligence.ToString();
				break;
			case 15:
				componentInChildrenByName.text = hostPlayer.ExtProp.belief.ToString();
				break;
			case 16:
				componentInChildrenByName.text = hostPlayer.ExtProp.constitution.ToString();
				break;
			case 17:
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(hostPlayer.ExtProp.attack_master);
				break;
			case 18:
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(hostPlayer.ExtProp.attack_resist);
				break;
			case 19:
				componentInChildrenByName.text = hostPlayer.ExtProp.rout.ToString();
				break;
			case 20:
				componentInChildrenByName.text = hostPlayer.ExtProp.block.ToString();
				break;
			case 21:
				componentInChildrenByName.text = hostPlayer.ExtProp.impale.ToString();
				break;
			case 22:
				componentInChildrenByName.text = hostPlayer.ExtProp.fortitude.ToString();
				break;
			}
			componentInChildrenByName2.text = string.Empty;
		}
	}

	public void OnSelectCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.ExtProp != null && index != mSelectedIndex)
		{
			mSelectedIndex = index;
			switch (index)
			{
			case 1:
				mIsShowAttrAttack = true;
				UEUITools.ResetTween(base.gameObject, 10, true);
				UEUITools.ResetTween(base.gameObject, 9, true);
				UEUITools.PlayTween(base.gameObject, 9);
				break;
			case 2:
				mIsShowAttrAttack = false;
				UEUITools.ResetTween(base.gameObject, 10, true);
				UEUITools.ResetTween(base.gameObject, 9, true);
				UEUITools.PlayTween(base.gameObject, 10);
				break;
			case 17:
				mIsShowAttrAttackPer = true;
				UEUITools.ResetTween(base.gameObject, 12, true);
				UEUITools.ResetTween(base.gameObject, 11, true);
				UEUITools.PlayTween(base.gameObject, 11);
				break;
			case 18:
				mIsShowAttrAttackPer = false;
				UEUITools.ResetTween(base.gameObject, 12, true);
				UEUITools.ResetTween(base.gameObject, 11, true);
				UEUITools.PlayTween(base.gameObject, 12);
				break;
			}
		}
	}

	public void OnAttrAttackInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName != null)
		{
			switch (index)
			{
			case 0:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDmg[0].ToString();
				break;
			case 1:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDmg[1].ToString();
				break;
			case 2:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDmg[2].ToString();
				break;
			case 3:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDmg[3].ToString();
				break;
			case 4:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDmg[4].ToString();
				break;
			}
		}
		if (componentInChildrenByName2 != null)
		{
			componentInChildrenByName2.text = string.Empty;
		}
	}

	public void OnAttrDefenceInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName != null)
		{
			switch (index)
			{
			case 0:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDef[0].ToString();
				break;
			case 1:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDef[1].ToString();
				break;
			case 2:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDef[2].ToString();
				break;
			case 3:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDef[3].ToString();
				break;
			case 4:
				componentInChildrenByName.text = hostPlayer.ExtProp.propDef[4].ToString();
				break;
			}
		}
		if (componentInChildrenByName2 != null)
		{
			componentInChildrenByName2.text = string.Empty;
		}
	}

	public void OnAttrAttackPerInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName != null)
		{
			switch (index)
			{
			case 0:
				componentInChildrenByName.text = UEGlobal.GetHostMatsterStr(0);
				break;
			case 1:
				componentInChildrenByName.text = UEGlobal.GetHostMatsterStr(1);
				break;
			case 2:
				componentInChildrenByName.text = UEGlobal.GetHostMatsterStr(2);
				break;
			case 3:
				componentInChildrenByName.text = UEGlobal.GetHostMatsterStr(3);
				break;
			case 4:
				componentInChildrenByName.text = UEGlobal.GetHostMatsterStr(4);
				break;
			}
		}
		if (componentInChildrenByName2 != null)
		{
			componentInChildrenByName2.text = string.Empty;
		}
	}

	public void OnAttrDefencePerInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName != null)
		{
			switch (index)
			{
			case 0:
				componentInChildrenByName.text = UEGlobal.GetHostResistStr(0);
				break;
			case 1:
				componentInChildrenByName.text = UEGlobal.GetHostResistStr(1);
				break;
			case 2:
				componentInChildrenByName.text = UEGlobal.GetHostResistStr(2);
				break;
			case 3:
				componentInChildrenByName.text = UEGlobal.GetHostResistStr(3);
				break;
			case 4:
				componentInChildrenByName.text = UEGlobal.GetHostResistStr(4);
				break;
			}
		}
		if (componentInChildrenByName2 != null)
		{
			componentInChildrenByName2.text = string.Empty;
		}
	}

	public void OnInitPlayerCompareCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UEHostDef.HostProp extProp = UEObserveMan.Get().ExtProp;
		if (extProp == null && UEObserveMan.Get().MaxHP != 0)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		UEUITools.ResetTween(componentInChildrenByName.gameObject, 3, true);
		UEUITools.ResetTween(componentInChildrenByName2.gameObject, 3, true);
		UEUITools.PlayTween(componentInChildrenByName, 3);
		UEUITools.PlayTween(componentInChildrenByName2, 3);
		if (!(componentInChildrenByName == null) && !(componentInChildrenByName2 == null))
		{
			bool flag = false;
			switch (index)
			{
			case 0:
				flag = hostPlayer.MaxHP < UEObserveMan.Get().MaxHP;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.MaxHP.ToString());
				componentInChildrenByName.text = UEObserveMan.Get().MaxHP.ToString();
				break;
			case 1:
				componentInChildrenByName2.text = setLabelColor(hostPlayer.ExtProp.dmgLow < extProp.dmgLow, hostPlayer.ExtProp.dmgLow.ToString()) + "-" + setLabelColor(hostPlayer.ExtProp.dmgHigh < extProp.dmgHigh, hostPlayer.ExtProp.dmgHigh.ToString());
				componentInChildrenByName.text = extProp.dmgLow + "-" + extProp.dmgHigh;
				break;
			case 2:
				flag = hostPlayer.ExtProp.def < extProp.def;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.def.ToString());
				componentInChildrenByName.text = extProp.def.ToString();
				break;
			case 3:
				flag = hostPlayer.ExtProp.attack < extProp.attack;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.attack.ToString());
				componentInChildrenByName.text = extProp.attack.ToString();
				break;
			case 4:
				flag = hostPlayer.ExtProp.armor < extProp.armor;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.armor.ToString());
				componentInChildrenByName.text = extProp.armor.ToString();
				break;
			case 5:
				flag = hostPlayer.ExtProp.luckDmgRate < extProp.luckDmgRate;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.luckDmgRate.ToString());
				componentInChildrenByName.text = extProp.luckDmgRate.ToString();
				break;
			case 6:
				flag = hostPlayer.ExtProp.critRate < extProp.critRate;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.critRate.ToString());
				componentInChildrenByName.text = extProp.critRate.ToString();
				break;
			case 7:
				flag = hostPlayer.ExtProp.impairCritRate < extProp.impairCritRate;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.impairCritRate.ToString());
				componentInChildrenByName.text = extProp.impairCritRate.ToString();
				break;
			case 8:
				flag = hostPlayer.ExtProp.critDmgRatio < extProp.critDmgRatio;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.critDmgRatio * 100f + "%");
				componentInChildrenByName.text = extProp.critDmgRatio * 100f + "%";
				break;
			case 9:
				flag = hostPlayer.ExtProp.impairCritDmgRatio < extProp.impairCritDmgRatio;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.impairCritDmgRatio * 100f + "%");
				componentInChildrenByName.text = extProp.impairCritDmgRatio * 100f + "%";
				break;
			case 10:
				flag = hostPlayer.ExtProp.hpGen[1] < extProp.hpGen[1];
				componentInChildrenByName2.text = setLabelColor(flag, string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), hostPlayer.ExtProp.hpGen[1].ToString()));
				componentInChildrenByName.text = string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), extProp.hpGen[1].ToString());
				break;
			case 11:
				flag = hostPlayer.ExtProp.hpGen[0] < extProp.hpGen[0];
				componentInChildrenByName2.text = setLabelColor(flag, string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), hostPlayer.ExtProp.hpGen[0].ToString()));
				componentInChildrenByName.text = string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), extProp.hpGen[0].ToString());
				break;
			case 12:
				flag = hostPlayer.ExtProp.strength < extProp.strength;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.strength.ToString());
				componentInChildrenByName.text = extProp.strength.ToString();
				break;
			case 13:
				flag = hostPlayer.ExtProp.agility < extProp.agility;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.agility.ToString());
				componentInChildrenByName.text = extProp.agility.ToString();
				break;
			case 14:
				flag = hostPlayer.ExtProp.intelligence < extProp.intelligence;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.intelligence.ToString());
				componentInChildrenByName.text = extProp.intelligence.ToString();
				break;
			case 15:
				flag = hostPlayer.ExtProp.belief < extProp.belief;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.belief.ToString());
				componentInChildrenByName.text = extProp.belief.ToString();
				break;
			case 16:
				flag = hostPlayer.ExtProp.constitution < extProp.constitution;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.constitution.ToString());
				componentInChildrenByName.text = extProp.constitution.ToString();
				break;
			case 17:
				flag = hostPlayer.ExtProp.attack_master < extProp.attack_master;
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetMasterOrResistString(hostPlayer.ExtProp.attack_master));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.attack_master);
				break;
			case 18:
				flag = hostPlayer.ExtProp.attack_resist < extProp.attack_resist;
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetMasterOrResistString(hostPlayer.ExtProp.attack_resist));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.attack_resist);
				break;
			case 19:
				flag = hostPlayer.ExtProp.rout < extProp.rout;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.rout.ToString());
				componentInChildrenByName.text = extProp.rout.ToString();
				break;
			case 20:
				flag = hostPlayer.ExtProp.block < extProp.block;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.block.ToString());
				componentInChildrenByName.text = extProp.block.ToString();
				break;
			case 21:
				flag = hostPlayer.ExtProp.impale < extProp.impale;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.impale.ToString());
				componentInChildrenByName.text = extProp.impale.ToString();
				break;
			case 22:
				flag = hostPlayer.ExtProp.fortitude < extProp.fortitude;
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.fortitude.ToString());
				componentInChildrenByName.text = extProp.fortitude.ToString();
				break;
			}
		}
	}

	private string setLabelColor(bool isWeak, string MyProp)
	{
		if (isWeak)
		{
			return "[ff0000]" + MyProp + "[-]";
		}
		return "[00ff00]" + MyProp + "[-]";
	}

	public void OnAttrAttackCompareInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UEHostDef.HostProp extProp = UEObserveMan.Get().ExtProp;
		if (extProp == null && UEObserveMan.Get().MaxHP != 0)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName == null || componentInChildrenByName2 == null)
		{
			return;
		}
		UEUITools.ResetTween(componentInChildrenByName.gameObject, 3, true);
		UEUITools.ResetTween(componentInChildrenByName2.gameObject, 3, true);
		UEUITools.PlayTween(componentInChildrenByName, 3);
		UEUITools.PlayTween(componentInChildrenByName2, 3);
		bool flag = false;
		if (componentInChildrenByName != null && componentInChildrenByName2 != null)
		{
			switch (index)
			{
			case 0:
				flag = hostPlayer.ExtProp.propDmg[0] < extProp.propDmg[0];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[0].ToString());
				componentInChildrenByName.text = extProp.propDmg[0].ToString();
				break;
			case 1:
				flag = hostPlayer.ExtProp.propDmg[1] < extProp.propDmg[1];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[1].ToString());
				componentInChildrenByName.text = extProp.propDmg[1].ToString();
				break;
			case 2:
				flag = hostPlayer.ExtProp.propDmg[2] < extProp.propDmg[2];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[2].ToString());
				componentInChildrenByName.text = extProp.propDmg[2].ToString();
				break;
			case 3:
				flag = hostPlayer.ExtProp.propDmg[3] < extProp.propDmg[3];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[3].ToString());
				componentInChildrenByName.text = extProp.propDmg[3].ToString();
				break;
			case 4:
				flag = hostPlayer.ExtProp.propDmg[4] < extProp.propDmg[4];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[4].ToString());
				componentInChildrenByName.text = extProp.propDmg[4].ToString();
				break;
			}
		}
	}

	public void OnAttrDefenceCompareInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UEHostDef.HostProp extProp = UEObserveMan.Get().ExtProp;
		if (extProp == null && UEObserveMan.Get().MaxHP != 0)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName == null || componentInChildrenByName2 == null)
		{
			return;
		}
		UEUITools.ResetTween(componentInChildrenByName.gameObject, 3, true);
		UEUITools.ResetTween(componentInChildrenByName2.gameObject, 3, true);
		UEUITools.PlayTween(componentInChildrenByName, 3);
		UEUITools.PlayTween(componentInChildrenByName2, 3);
		bool flag = false;
		if (componentInChildrenByName != null && componentInChildrenByName2 != null)
		{
			switch (index)
			{
			case 0:
				flag = hostPlayer.ExtProp.propDef[0] < extProp.propDef[0];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDef[0].ToString());
				componentInChildrenByName.text = extProp.propDef[0].ToString();
				break;
			case 1:
				flag = hostPlayer.ExtProp.propDef[1] < extProp.propDef[1];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDef[1].ToString());
				componentInChildrenByName.text = extProp.propDef[1].ToString();
				break;
			case 2:
				flag = hostPlayer.ExtProp.propDef[2] < extProp.propDef[2];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDef[2].ToString());
				componentInChildrenByName.text = extProp.propDef[2].ToString();
				break;
			case 3:
				flag = hostPlayer.ExtProp.propDef[3] < extProp.propDef[3];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDef[3].ToString());
				componentInChildrenByName.text = extProp.propDef[3].ToString();
				break;
			case 4:
				flag = hostPlayer.ExtProp.propDef[4] < extProp.propDef[4];
				componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDef[4].ToString());
				componentInChildrenByName.text = extProp.propDef[4].ToString();
				break;
			}
		}
	}

	public void OnAttrAttackPerCompareInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UEHostDef.HostProp extProp = UEObserveMan.Get().ExtProp;
		if (extProp == null && UEObserveMan.Get().MaxHP != 0)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName == null || componentInChildrenByName2 == null)
		{
			return;
		}
		UEUITools.ResetTween(componentInChildrenByName.gameObject, 3, true);
		UEUITools.ResetTween(componentInChildrenByName2.gameObject, 3, true);
		UEUITools.PlayTween(componentInChildrenByName, 3);
		UEUITools.PlayTween(componentInChildrenByName2, 3);
		bool flag = false;
		if (componentInChildrenByName != null && componentInChildrenByName2 != null)
		{
			switch (index)
			{
			case 0:
				flag = hostPlayer.ExtProp.master[0] < extProp.master[0];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(0));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[0]);
				break;
			case 1:
				flag = hostPlayer.ExtProp.master[1] < extProp.master[1];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(1));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[1]);
				break;
			case 2:
				flag = hostPlayer.ExtProp.master[2] < extProp.master[2];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(2));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[2]);
				break;
			case 3:
				flag = hostPlayer.ExtProp.master[3] < extProp.master[3];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(3));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[3]);
				break;
			case 4:
				flag = hostPlayer.ExtProp.master[4] < extProp.master[4];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(4));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[4]);
				break;
			}
		}
	}

	public void OnAttrDefencePerCompareInitCallBack(DlgGridCell cell, int index)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.ExtProp == null)
		{
			return;
		}
		UEHostDef.HostProp extProp = UEObserveMan.Get().ExtProp;
		if (extProp == null && UEObserveMan.Get().MaxHP != 0)
		{
			return;
		}
		UILabel componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value1");
		UILabel componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<UILabel>(cell.gameObject, "Value2");
		if (componentInChildrenByName == null || componentInChildrenByName2 == null)
		{
			return;
		}
		UEUITools.ResetTween(componentInChildrenByName.gameObject, 3, true);
		UEUITools.ResetTween(componentInChildrenByName2.gameObject, 3, true);
		UEUITools.PlayTween(componentInChildrenByName, 3);
		UEUITools.PlayTween(componentInChildrenByName2, 3);
		bool flag = false;
		if (componentInChildrenByName != null && componentInChildrenByName2 != null)
		{
			switch (index)
			{
			case 0:
				flag = hostPlayer.ExtProp.resist[0] < extProp.resist[0];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(0));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[0]);
				break;
			case 1:
				flag = hostPlayer.ExtProp.resist[1] < extProp.resist[1];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(1));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[1]);
				break;
			case 2:
				flag = hostPlayer.ExtProp.resist[2] < extProp.resist[2];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(2));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[2]);
				break;
			case 3:
				flag = hostPlayer.ExtProp.resist[3] < extProp.resist[3];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(3));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[3]);
				break;
			case 4:
				flag = hostPlayer.ExtProp.resist[4] < extProp.resist[4];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(4));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[4]);
				break;
			}
		}
	}
}
