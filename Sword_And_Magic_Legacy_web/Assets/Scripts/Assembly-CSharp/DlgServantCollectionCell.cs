using UEServantDef;
using UnityEngine;

public class DlgServantCollectionCell : DlgServantCell
{
	public GameObject CanSummonObj;

	public UILabel KeyValue;

	public DlgButton ActiveBtn;

	public GameObject CanUpgradeObj;

	public UISlider StarProgressBar;

	public Transform EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public GameObject CanNotStarUpGrade;

	public DlgButton UpgradeBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (ActiveBtn != null)
		{
			ActiveBtn.SetOnClickCallback(ActiveBtnOnClick);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(UpgradeBtnOnClick);
		}
		ShowCanSummon();
		ShowActive();
	}

	public void ShowCanSummon()
	{
		if (CanSummonObj != null)
		{
			CanSummonObj.SetActive(CanSummon());
		}
	}

	public void ShowActive()
	{
		SetGray(!Item.Actived);
	}

	public bool CanSummon()
	{
		if (Item == null)
		{
			return false;
		}
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return false;
		}
		return hostServant.GetFreeSummonSlot() != -1 && Item.Actived && Item.GetSummonSlot() < 0;
	}

	public override void SetItemContent()
	{
		base.SetItemContent();
		if (Item == null)
		{
			return;
		}
		UEHostServant hostServant = UEGlobal.GetHostServant();
		if (hostServant == null)
		{
			return;
		}
		bool flag = Item.CanActive() || Item.CanUpgrade();
		if (KeyValue != null)
		{
			KeyValue.text = GetKeyValue(hostServant.CurSortType);
			KeyValue.gameObject.SetActive(!flag);
		}
		if (StarProgressBar != null)
		{
			StarProgressBar.value = (float)Item.GetCurStoneCount() / (float)Item.GetUpgradeCostStoneCount();
			StarProgressBar.gameObject.SetActive(!flag && (hostServant.CurSortType == SORT_TYPE.SORT_BY_DEFAULT || hostServant.CurSortType == SORT_TYPE.SORT_BY_STAR));
		}
		if (CanUpgradeObj != null)
		{
			ShowRedPoint(Item.CanUpgrade());
			CanUpgradeObj.SetActive(Item.CanUpgrade());
		}
		if (CanNotStarUpGrade != null)
		{
			CanNotStarUpGrade.SetActive(Item.IsUpgradeStarToMax());
		}
		if (hostServant.CurSortType == SORT_TYPE.SORT_BY_DEFAULT || hostServant.CurSortType == SORT_TYPE.SORT_BY_STAR)
		{
			if (KeyValue != null)
			{
				KeyValue.gameObject.SetActive(!Item.CanUpgrade() && !Item.IsUpgradeStarToMax());
			}
			if (StarProgressBar != null)
			{
				StarProgressBar.gameObject.SetActive(!Item.CanUpgrade() && !Item.IsUpgradeStarToMax());
			}
		}
		else
		{
			if (StarProgressBar != null)
			{
				StarProgressBar.gameObject.SetActive(false);
			}
			if (KeyValue != null && CanUpgradeObj != null && CanNotStarUpGrade != null)
			{
				KeyValue.gameObject.SetActive(!CanUpgradeObj.activeSelf && !CanNotStarUpGrade.activeSelf);
			}
		}
		if (ActiveBtn != null)
		{
			ActiveBtn.Show(Item.CanActive());
			if (StarProgressBar != null && KeyValue != null && Item.CanActive())
			{
				StarProgressBar.gameObject.SetActive(false);
				KeyValue.gameObject.SetActive(false);
			}
		}
	}

	private string GetKeyValue(SORT_TYPE CurSortType)
	{
		switch (CurSortType)
		{
		case SORT_TYPE.SORT_BY_ATTACK:
			return string.Format(UEGlobal.GetString("SERVANT_ATTACK"), Item.GetShowAttack());
		case SORT_TYPE.SORT_BY_DEFENCE:
			return string.Format(UEGlobal.GetString("SERVANT_DEFENCE"), Item.GetShowDefence());
		case SORT_TYPE.SORT_BY_HP:
			return string.Format(UEGlobal.GetString("SERVANT_HP"), Item.GetShowHP());
		case SORT_TYPE.SORT_BY_FIGHTPOWER:
			return string.Format(UEGlobal.GetString("SERVANT_FIGHTPOWER"), Item.GetShowFightPower());
		case SORT_TYPE.SORT_BY_DEFAULT:
		case SORT_TYPE.SORT_BY_STAR:
			if (!Item.Actived)
			{
				return string.Format(UEGlobal.GetString("SERVANT_ACTIVE_PROGRESS"), UIUtility.GetProgressText(Item.GetCurStoneCount(), Item.GetUpgradeCostStoneCount()));
			}
			return string.Format(UEGlobal.GetString("SERVANT_UPGRADE_PROGRESS"), UIUtility.GetProgressText(Item.GetCurStoneCount(), Item.GetUpgradeCostStoneCount()));
		default:
			return null;
		}
	}

	private void ActiveBtnOnClick()
	{
		if (Item != null && Item.BaseConf != null)
		{
			UEC2SCmd.CmdServantUpgrade(Item.BaseConf.id);
		}
		UEGlobal.AddUIEffect(EffectPath, EffectNode);
	}

	private void UpgradeBtnOnClick()
	{
		if (Item != null && Item.BaseConf != null)
		{
			DlgServantCollection dialog = UEGlobal.GetUIMan().GetDialog<DlgServantCollection>();
			if (dialog != null)
			{
				dialog.OpenServantInfo(this);
			}
		}
	}
}
