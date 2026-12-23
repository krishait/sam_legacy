using UEEngine;

public class DlgArenaBestRanking : DlgPanel
{
	public UILabel _newHighPvPLv;

	public UILabel _awardCashCount;

	public DlgButton _confirmBtn;

	public DlgButton ShareBtn;

	public void Init(int newHighLv, int awardCount)
	{
		if (_newHighPvPLv != null)
		{
			_newHighPvPLv.text = newHighLv.ToString();
		}
		if (_awardCashCount != null)
		{
			_awardCashCount.text = awardCount.ToString();
		}
		if (_confirmBtn != null)
		{
			_confirmBtn.SetOnClickCallback(OnClickCallBack);
		}
		if (ShareBtn != null)
		{
			if (SDKMan.GetInstance().CanShare())
			{
				ShareBtn.gameObject.SetActive(true);
				ShareBtn.SetOnClickCallback(OnShareClicked);
			}
			else
			{
				ShareBtn.gameObject.SetActive(false);
			}
		}
	}

	private void OnClickCallBack()
	{
		UEC2SCmd.CmdPlayerLeaveOfflineArena();
	}

	private void OnShareClicked()
	{
		UEUITools.CaptureScreenByWay(UEConfig.ScreenShotType.SST_FULL);
		string path;
		if (UEUITools.GetScreenShotPathByWay(UEConfig.ScreenShotType.SST_FULL, out path))
		{
			SDKMan.GetInstance().Share(string.Empty, string.Empty, path);
		}
		else
		{
			UELogMan.LogError("Cannot Find the Screen Shot File path of " + UEConfig.ScreenShotType.SST_FULL);
		}
	}
}
