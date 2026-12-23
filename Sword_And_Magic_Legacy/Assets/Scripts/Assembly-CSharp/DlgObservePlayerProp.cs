using System.Collections.Generic;

public class DlgObservePlayerProp : DlgPanel
{
	public DlgSimpleGridView _gridView;

	public DlgCheckBox _check;

	private bool mIsShowdes;

	public override void OnInit()
	{
		base.OnInit();
		_check.SetOnCheckCallback(CheckOnClick);
		_gridView.Init(OnInitCallBack);
	}

	public override void OnShow()
	{
		base.OnShow();
		_gridView.UpdateView();
		_check.SetChecked(true);
	}

	public void OnInitCallBack(DlgGridCell cell, int index)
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
		UEUITools.ResetTween(componentInChildrenByName.gameObject, 1, true);
		UEUITools.ResetTween(componentInChildrenByName2.gameObject, 1, true);
		UEUITools.PlayTween(componentInChildrenByName, 1);
		UEUITools.PlayTween(componentInChildrenByName2, 1);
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
			flag = hostPlayer.ExtProp.propDmg[0] < extProp.propDmg[0];
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[0].ToString());
			componentInChildrenByName.text = extProp.propDmg[0].ToString();
			break;
		case 3:
			flag = hostPlayer.ExtProp.propDmg[1] < extProp.propDmg[1];
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[1].ToString());
			componentInChildrenByName.text = extProp.propDmg[1].ToString();
			break;
		case 4:
			flag = hostPlayer.ExtProp.propDmg[2] < extProp.propDmg[2];
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[2].ToString());
			componentInChildrenByName.text = extProp.propDmg[2].ToString();
			break;
		case 5:
			flag = hostPlayer.ExtProp.propDmg[3] < extProp.propDmg[3];
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[3].ToString());
			componentInChildrenByName.text = extProp.propDmg[3].ToString();
			break;
		case 6:
			flag = hostPlayer.ExtProp.propDmg[4] < extProp.propDmg[4];
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.propDmg[4].ToString());
			componentInChildrenByName.text = extProp.propDmg[4].ToString();
			break;
		case 7:
			flag = hostPlayer.ExtProp.def < extProp.def;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.def.ToString());
			componentInChildrenByName.text = extProp.def.ToString();
			break;
		case 8:
			flag = hostPlayer.ExtProp.attack < extProp.attack;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.attack.ToString());
			componentInChildrenByName.text = extProp.attack.ToString();
			break;
		case 9:
			flag = hostPlayer.ExtProp.armor < extProp.armor;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.armor.ToString());
			componentInChildrenByName.text = extProp.armor.ToString();
			break;
		case 10:
			flag = hostPlayer.ExtProp.luckDmgRate < extProp.luckDmgRate;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.luckDmgRate.ToString());
			componentInChildrenByName.text = extProp.luckDmgRate.ToString();
			break;
		case 11:
			flag = hostPlayer.ExtProp.critRate < extProp.critRate;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.critRate.ToString());
			componentInChildrenByName.text = extProp.critRate.ToString();
			break;
		case 12:
			flag = hostPlayer.ExtProp.impairCritRate < extProp.impairCritRate;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.impairCritRate.ToString());
			componentInChildrenByName.text = extProp.impairCritRate.ToString();
			break;
		case 13:
			flag = hostPlayer.ExtProp.critDmgRatio < extProp.critDmgRatio;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.critDmgRatio * 100f + "%");
			componentInChildrenByName.text = extProp.critDmgRatio * 100f + "%";
			break;
		case 14:
			flag = hostPlayer.ExtProp.impairCritDmgRatio < extProp.impairCritDmgRatio;
			componentInChildrenByName2.text = setLabelColor(flag, hostPlayer.ExtProp.impairCritDmgRatio * 100f + "%");
			componentInChildrenByName.text = extProp.impairCritDmgRatio * 100f + "%";
			break;
		case 15:
			flag = hostPlayer.ExtProp.hpGen[1] < extProp.hpGen[1];
			componentInChildrenByName2.text = setLabelColor(flag, string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), hostPlayer.ExtProp.hpGen[1].ToString()));
			componentInChildrenByName.text = string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), extProp.hpGen[1].ToString());
			break;
		case 16:
			flag = hostPlayer.ExtProp.hpGen[0] < extProp.hpGen[0];
			componentInChildrenByName2.text = setLabelColor(flag, string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), hostPlayer.ExtProp.hpGen[0].ToString()));
			componentInChildrenByName.text = string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), extProp.hpGen[0].ToString());
			break;
		case 17:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.master[0] < extProp.master[0];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(0));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[0]);
			}
			break;
		case 18:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.master[1] < extProp.master[1];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(1));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[1]);
			}
			break;
		case 19:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.master[2] < extProp.master[2];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(2));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[2]);
			}
			break;
		case 20:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.master[3] < extProp.master[3];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(3));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[3]);
			}
			break;
		case 21:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.master[4] < extProp.master[4];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostMatsterStr(4));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.master[4]);
			}
			break;
		case 22:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.resist[0] < extProp.resist[0];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(0));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[0]);
			}
			break;
		case 23:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.resist[1] < extProp.resist[1];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(1));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[1]);
			}
			break;
		case 24:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.resist[2] < extProp.resist[2];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(2));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[2]);
			}
			break;
		case 25:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.resist[3] < extProp.resist[3];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(3));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[3]);
			}
			break;
		case 26:
			if (hostPlayer != null || hostPlayer.ExtProp != null || hostPlayer.ExtProp.master != null)
			{
				flag = hostPlayer.ExtProp.resist[4] < extProp.resist[4];
				componentInChildrenByName2.text = setLabelColor(flag, UEGlobal.GetHostResistStr(4));
				componentInChildrenByName.text = UEGlobal.GetMasterOrResistString(extProp.resist[4]);
			}
			break;
		}
	}

	private void CheckOnClick(bool b)
	{
		mIsShowdes = b;
		ShowDes();
	}

	private string setLabelColor(bool isWeak, string MyProp)
	{
		if (isWeak)
		{
			return "[ff0000]" + MyProp + "[-]";
		}
		return "[00ff00]" + MyProp + "[-]";
	}

	private void ShowDes()
	{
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
			if (componentInChildrenByName != null && componentInChildrenByName2 != null && componentInChildrenByName3 != null)
			{
				if (mIsShowdes)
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
	}
}
