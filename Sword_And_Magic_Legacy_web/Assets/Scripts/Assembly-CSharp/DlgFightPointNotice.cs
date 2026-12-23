using UnityEngine;

internal class DlgFightPointNotice : DlgPanel
{
	public DlgButton smallButton;

	private UECounter mCntFreshInfo;

	private const uint FRESH_DELTA_TIME = 1000u;

	private const uint CLOSE_TIME = 60000u;

	public override void OnInit()
	{
		base.OnInit();
		if (smallButton != null)
		{
			smallButton.SetOnClickCallback(ShowFightHelpDetail);
		}
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 1000u;
		mCntFreshInfo.Reset();
	}

	public void ShowFightHelpDetail()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgTaskMain dlgTaskMain = UEGlobal.GetUIMan().OpenDialog<DlgTaskMain>();
		if (dlgTaskMain != null)
		{
			dlgTaskMain.ClickTab(DlgTaskMain.TaskTab.FightPower);
		}
		Close();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 60000)
			{
				Close();
				mCntFreshInfo.Reset();
			}
		}
	}
}
