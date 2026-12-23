public class DlgServantProperty : DlgPanel
{
	public UILabel FightValue;

	public DlgGridView StarView;

	public UILabel AverageLv;

	public UILabel Attack;

	public UILabel Defence;

	public UILabel Hp;

	public DlgGridView EachPorpView;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetHostServant() != null)
		{
			FightValue.text = UEGlobal.GetHostServant().GetSummonedTotalFightPower().ToString();
			if (StarView != null)
			{
				StarView.Init(UEGlobal.GetHostServant().GetSummonedAverageStartNum(), null);
				StarView.UpdateView();
			}
			AverageLv.text = UEGlobal.GetHostServant().GetSummonedAverageLevel().ToString();
			Attack.text = UEGlobal.GetHostServant().GetSummonedTotalAttack().ToString();
			Defence.text = UEGlobal.GetHostServant().GetSummonedTotalDefence().ToString();
			Hp.text = UEGlobal.GetHostServant().GetSummonedTotalHP().ToString();
			EachPorpView.Init(5, OnCreateCell);
			EachPorpView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgServantPropertyCell dlgServantPropertyCell = cell as DlgServantPropertyCell;
		if (dlgServantPropertyCell != null && UEGlobal.GetHostServant() != null)
		{
			if (index < UEGlobal.GetHostServant().SummonLocationNum)
			{
				UEHostServant.ServantItem summonServant = UEGlobal.GetHostServant().GetSummonServant(index);
				dlgServantPropertyCell.Init(summonServant, false);
			}
			else
			{
				dlgServantPropertyCell.Init(null, true);
			}
		}
	}
}
