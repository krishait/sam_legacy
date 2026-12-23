using GNET.Common;
using GNET.Rpcdata;

public class DlgLeagueRecord : DlgPanel
{
	public DlgScrollView ScrollView;

	private RpcDataVector<LeagueMessageInfo> mMessages;

	public override void OnInit()
	{
		base.OnInit();
		UELeague hostLeague = UEGlobal.GetHostLeague();
		if (hostLeague == null)
		{
			return;
		}
		UELeagueDetail detail = hostLeague.GetDetail();
		if (detail == null)
		{
			return;
		}
		LeagueInfo leagueInfo = detail.GetLeagueInfo();
		if (leagueInfo != null)
		{
			mMessages = leagueInfo.messages;
			if (ScrollView != null && mMessages != null)
			{
				ScrollView.Init(mMessages.Count, OnCreateGridCell);
				ScrollView.UpdateView();
			}
		}
	}

	private void OnCreateGridCell(DlgGridCell cell, int index)
	{
		LeagueMessageInfo message = mMessages[index] as LeagueMessageInfo;
		if (cell != null)
		{
			UILabel componentInChildren = cell.GetComponentInChildren<UILabel>();
			if (componentInChildren != null)
			{
				string text = UELeagueUtils.FormatLeagueMessage(message, true);
				componentInChildren.text = text;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMessages = null;
	}
}
