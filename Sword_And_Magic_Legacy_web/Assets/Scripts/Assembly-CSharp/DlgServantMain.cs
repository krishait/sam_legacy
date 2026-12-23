using System.Collections.Generic;

public class DlgServantMain : DlgPanel
{
	public DlgButton SkillBtn;

	public DlgButton FightPropertyBtn;

	public DlgScrollView ServantSkillMsgView;

	public UILabel FightValue;

	public DlgGridView StarView;

	public UILabel AverageLv;

	public UILabel Attack;

	public UILabel Defence;

	public UILabel Hp;

	private UEHostServant mHostServant;

	private List<UEHostServant.SERVANT_SKILL> mServantSkills;

	public override void OnPostInit()
	{
		base.OnPostInit();
		if (FightPropertyBtn != null)
		{
			FightPropertyBtn.SetOnClickCallback(FightPropertyBtnOnClick);
		}
		if (SkillBtn != null)
		{
			SkillBtn.SetOnClickCallback(SkillBtnOnClick);
		}
		UpdateView();
		if (UEGlobal.GetHostServant() != null && UEGlobal.GetHostServant().GetCurSummonNum() > 0)
		{
			DlgServantSummonSlot dialog = GetDialog<DlgServantSummonSlot>();
			if (dialog != null)
			{
				dialog.SelectFirstServant();
			}
		}
	}

	public void UpdateView()
	{
		if (GetHostServant() != null)
		{
			mServantSkills = GetHostServant().BuildSummonedSkillList();
			if (mServantSkills != null)
			{
				ServantSkillMsgView.Init(mServantSkills.Count, OnCreateServantSkillCell);
			}
			else
			{
				ServantSkillMsgView.Init(0, null);
			}
			ServantSkillMsgView.UpdateView();
			DlgServantSummonSlot dialog = GetDialog<DlgServantSummonSlot>();
			if (dialog != null)
			{
				dialog.UpdateView();
			}
			FightValue.text = GetHostServant().GetSummonedTotalFightPower().ToString();
			if (StarView != null)
			{
				StarView.Init(GetHostServant().GetSummonedAverageStartNum(), null);
				StarView.UpdateView();
			}
			if (AverageLv != null)
			{
				AverageLv.text = GetHostServant().GetSummonedAverageLevel().ToString();
			}
			if (Attack != null)
			{
				Attack.text = GetHostServant().GetSummonedTotalAttack().ToString();
			}
			if (Defence != null)
			{
				Defence.text = GetHostServant().GetSummonedTotalDefence().ToString();
			}
			if (Hp != null)
			{
				Hp.text = GetHostServant().GetSummonedTotalHP().ToString();
			}
		}
	}

	private void FightPropertyBtnOnClick()
	{
		DlgServantPropertyMain dlgServantPropertyMain = UEGlobal.GetUIMan().OpenDialog<DlgServantPropertyMain>();
		if (dlgServantPropertyMain != null)
		{
			dlgServantPropertyMain.ShowMain();
		}
	}

	private void SkillBtnOnClick()
	{
		DlgServantPropertyMain dlgServantPropertyMain = UEGlobal.GetUIMan().OpenDialog<DlgServantPropertyMain>();
		if (!(dlgServantPropertyMain != null))
		{
		}
	}

	private void OnCreateServantSkillCell(DlgGridCell cell, int index)
	{
		UEHostServant.SERVANT_SKILL sERVANT_SKILL = mServantSkills[index];
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = UESkill.GetSkillName(sERVANT_SKILL.SkillID);
		}
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		if (cellComponent2 != null)
		{
			if (sERVANT_SKILL.Level > 0)
			{
				cellComponent2.text = UIUtility.GetLevelText(sERVANT_SKILL.Level);
			}
			else
			{
				cellComponent2.text = UEGlobal.GetString("SERVANT_SKILL_UNACTIVED");
			}
		}
	}

	protected override void BackButtonOnClick()
	{
	}

	private UEHostServant GetHostServant()
	{
		return UEGlobal.GetHostServant();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mServantSkills = null;
	}
}
