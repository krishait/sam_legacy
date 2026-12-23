using System.Collections.Generic;

public class DlgServantSkill : DlgPanel
{
	public DlgGridView EachPorpView;

	public DlgScrollView ServantSkillView;

	private List<UEHostServant.SERVANT_SKILL> mServantSkills;

	public override void OnInit()
	{
		base.OnInit();
		EachPorpView.Init(5, OnCreatePropertyCell);
		EachPorpView.UpdateView();
		mServantSkills = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().BuildSummonedSkillList());
		if (mServantSkills != null)
		{
			ServantSkillView.Init(mServantSkills.Count, OnCreateServantSkillCell);
		}
		else
		{
			ServantSkillView.Init(0, null);
		}
		ServantSkillView.UpdateView();
	}

	private void OnCreateServantSkillCell(DlgGridCell cell, int index)
	{
		DlgServantSkillCell dlgServantSkillCell = cell as DlgServantSkillCell;
		if (dlgServantSkillCell != null)
		{
			dlgServantSkillCell.InitSkill(mServantSkills[index]);
		}
	}

	private void OnCreatePropertyCell(DlgGridCell cell, int index)
	{
		DlgServantCell dlgServantCell = cell as DlgServantCell;
		if (dlgServantCell != null && UEGlobal.GetHostServant() != null)
		{
			if (index < UEGlobal.GetHostServant().SummonLocationNum)
			{
				UEHostServant.ServantItem summonServant = UEGlobal.GetHostServant().GetSummonServant(index);
				dlgServantCell.Init(summonServant);
			}
			else
			{
				dlgServantCell.Init(null, true);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mServantSkills = null;
	}
}
