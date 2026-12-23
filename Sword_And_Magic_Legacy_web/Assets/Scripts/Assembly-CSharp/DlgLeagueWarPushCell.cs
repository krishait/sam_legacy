public class DlgLeagueWarPushCell : DlgScrollCell
{
	public UILabel MapName;

	public UILabel Line;

	public DlgButton ChooseBtn;

	public DlgButton NavigateBtn;

	private InstanceInfo mInfo;

	public override void OnInit()
	{
		base.OnInit();
		if (ChooseBtn != null)
		{
			ChooseBtn.SetOnClickCallback(ChooseBtnOnClick);
		}
		if (NavigateBtn != null)
		{
			NavigateBtn.SetOnClickCallback(NavigateBtnOnClick);
		}
	}

	public void Init(InstanceInfo info, bool isSelected)
	{
		mInfo = info;
		if (mInfo == null)
		{
			return;
		}
		if (MapName != null)
		{
			MapName.text = mInfo.Name;
		}
		if (Line != null)
		{
			Line.text = UEPlayerUtil.GetLineDesc(mInfo.leagueWarLine);
		}
		if (isSelected)
		{
			if (ChooseBtn != null)
			{
				ChooseBtn.Show(false);
			}
			if (NavigateBtn != null)
			{
				NavigateBtn.Show(true);
			}
		}
		else
		{
			if (ChooseBtn != null)
			{
				ChooseBtn.Show(true);
			}
			if (NavigateBtn != null)
			{
				NavigateBtn.Show(false);
			}
		}
	}

	private void NavigateBtnOnClick()
	{
		DlgLeagueWarPush dialog = UEGlobal.GetUIMan().GetDialog<DlgLeagueWarPush>();
		if (dialog != null)
		{
			dialog.StartNavgate();
			dialog.ShowMapList(false);
		}
	}

	private void ChooseBtnOnClick()
	{
		if (mInfo != null)
		{
			UEC2SDlv.SetLeagueActivity(UELeagueActivityMan.LeagueActivityType.War, mInfo.leagueWarLine, mInfo.InstID);
		}
	}
}
