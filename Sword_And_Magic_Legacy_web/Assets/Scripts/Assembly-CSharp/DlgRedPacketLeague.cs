using System.Collections.Generic;
using UnityEngine;

internal class DlgRedPacketLeague : DlgPanel
{
	public DlgScrollView RedPacketDisplayView;

	private List<RedPacketInfo> LeagueRedPacketInfo;

	private int _CurrentSelectedIndex = -1;

	private DlgRedPacketDisplayCell _CurrentSelectedCell;

	public UITexture Bg;

	public string BgPath = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	public GameObject tips;

	public override void OnInit()
	{
		base.OnInit();
		_CurrentSelectedIndex = -1;
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan != null)
		{
			LeagueRedPacketInfo = redPacketMan.LeagueRedPacket();
			if (RedPacketDisplayView != null)
			{
				RedPacketDisplayView.Init(LeagueRedPacketInfo.Count, OnCreateScrollCell, OnSelectScrollCell);
				RedPacketDisplayView.UpdateView();
			}
			DlgRedPacketReceiver dialog = UEGlobal.GetUIMan().GetDialog<DlgRedPacketReceiver>();
			if (dialog != null)
			{
				dialog.Show(false);
			}
			if (tips != null)
			{
				tips.SetActive(true);
			}
			if (null != Bg && null == Bg.mainTexture)
			{
				UEGlobal.GetUIAsset(BgPath, MapTextureLoaded);
			}
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			Bg.mainTexture = obj as Texture;
		}
	}

	public void UpdateView()
	{
		UERedPacketMan redPacketMan = UEGlobal.GetRedPacketMan();
		if (redPacketMan != null)
		{
			LeagueRedPacketInfo = redPacketMan.LeagueRedPacket();
			if (LeagueRedPacketInfo != null && RedPacketDisplayView != null && _CurrentSelectedIndex >= 0)
			{
				RedPacketDisplayView.SelectCell(_CurrentSelectedIndex);
			}
		}
	}

	public void ShowDetail()
	{
		if (_CurrentSelectedIndex >= 0 && LeagueRedPacketInfo[_CurrentSelectedIndex] != null && LeagueRedPacketInfo[_CurrentSelectedIndex].HasReceived() && LeagueRedPacketInfo[_CurrentSelectedIndex].mReceivedInfo != null)
		{
			DlgRedPacketReceiver dialog = UEGlobal.GetUIMan().GetDialog<DlgRedPacketReceiver>();
			if (dialog != null)
			{
				dialog.Show(true);
			}
			if (dialog != null)
			{
				dialog.Init(LeagueRedPacketInfo[_CurrentSelectedIndex]);
			}
			if (_CurrentSelectedCell != null)
			{
				_CurrentSelectedCell.Init(LeagueRedPacketInfo[_CurrentSelectedIndex]);
			}
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgRedPacketDisplayCell dlgRedPacketDisplayCell = cell as DlgRedPacketDisplayCell;
		if (dlgRedPacketDisplayCell != null)
		{
			dlgRedPacketDisplayCell.Init(LeagueRedPacketInfo[index]);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgRedPacketDisplayCell dlgRedPacketDisplayCell = cell as DlgRedPacketDisplayCell;
		_CurrentSelectedIndex = index;
		_CurrentSelectedCell = dlgRedPacketDisplayCell;
		if (tips != null)
		{
			tips.SetActive(false);
		}
		if (!(dlgRedPacketDisplayCell != null) || dlgRedPacketDisplayCell.mInfo == null)
		{
			return;
		}
		if (!dlgRedPacketDisplayCell.mInfo.HasReceived())
		{
			UEC2SCmd.ReceiveRedPacket(dlgRedPacketDisplayCell.mInfo.mRedPacketID);
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			UEC2SDlv.QueryRedPacketDetailInfo(hostPlayer.CID, dlgRedPacketDisplayCell.mInfo.mRedPacketID);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UEUITools.ReleaseAsset(BgPath, MapTextureLoaded);
	}
}
