using UnityEngine;

public class DlgLeagueWarInfo : DlgPanel
{
	public UITexture WorldMap;

	public UILabel NormalLeftTime;

	public GameObject NormalWarWaitingObj;

	public GameObject NormalWarStartObj;

	public UILabel PurgatoryLeftTime;

	public GameObject PurgatoryWarWaitingObj;

	public GameObject PurgatoryWarStartObj;

	private int mLastSendLeftTimeNormal = -1;

	private int mLastSendLeftTimePurgatory = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (null != WorldMap && null == WorldMap.mainTexture)
		{
			UEGlobal.GetUIAsset("Interface&Atlas&Textures&Texture_Map&world", OnTextureLoaded);
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && null != WorldMap)
		{
			WorldMap.mainTexture = obj as Texture;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (UEGlobal.GetLeagueActivityMan() != null)
		{
			int leagueWarLeftSeconds = UEGlobal.GetLeagueActivityMan().GetLeagueWarLeftSeconds(false);
			if (NormalLeftTime != null && mLastSendLeftTimeNormal != leagueWarLeftSeconds)
			{
				mLastSendLeftTimeNormal = leagueWarLeftSeconds;
				NormalLeftTime.text = UIUtility.TimeToString2(leagueWarLeftSeconds);
			}
			ShowNormalWarWaiting(leagueWarLeftSeconds > 0);
			leagueWarLeftSeconds = UEGlobal.GetLeagueActivityMan().GetLeagueWarLeftSeconds(true);
			if (PurgatoryLeftTime != null && mLastSendLeftTimePurgatory != leagueWarLeftSeconds)
			{
				mLastSendLeftTimePurgatory = leagueWarLeftSeconds;
				PurgatoryLeftTime.text = UIUtility.TimeToString2(leagueWarLeftSeconds);
			}
			ShowPurgatoryWarWaiting(leagueWarLeftSeconds > 0);
		}
	}

	private void ShowNormalWarWaiting(bool isShow)
	{
		if (NormalWarWaitingObj != null)
		{
			NormalWarWaitingObj.SetActive(isShow);
		}
		if (NormalWarStartObj != null)
		{
			NormalWarStartObj.SetActive(!isShow);
		}
	}

	private void ShowPurgatoryWarWaiting(bool isShow)
	{
		if (PurgatoryWarWaitingObj != null)
		{
			PurgatoryWarWaitingObj.SetActive(isShow);
		}
		if (PurgatoryWarStartObj != null)
		{
			PurgatoryWarStartObj.SetActive(!isShow);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (null != WorldMap)
		{
			WorldMap.mainTexture = null;
			UEUITools.ReleaseAsset("Interface&Atlas&Textures&Texture_Map&world", OnTextureLoaded);
		}
	}
}
