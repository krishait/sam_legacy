using UnityEngine;

public class DlgMainSendVoice : DlgChild
{
	public GameObject _world;

	public GameObject _league;

	public GameObject _team;

	public GameObject Battle;

	public GameObject ChaosWar;

	public DlgButton _button;

	private UENetDef.ChatChannel[] _curChannel = new UENetDef.ChatChannel[5]
	{
		UENetDef.ChatChannel.WORLD,
		UENetDef.ChatChannel.TEAM,
		UENetDef.ChatChannel.LEAGUE,
		UENetDef.ChatChannel.BATTLE,
		UENetDef.ChatChannel.CHAOS_WAR
	};

	private UENetDef.ChatChannel mCurChat;

	private bool _isRecording;

	private bool _isFirst;

	public UENetDef.ChatChannel GetCurChannel()
	{
		return mCurChat;
	}

	public override void OnInit()
	{
		base.OnInit();
		if (_button != null)
		{
			_button.SetOnClickCallback(ClickCallBack);
			_button.SetOnLongPressCallback(LongPressCallBack);
			_button.SetOnPressUpCallback(PressUpCallBack);
		}
		InitChanelUI();
	}

	public void InitChanelUI()
	{
		_isFirst = true;
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null)
		{
			mCurChat = UENetDef.ChatChannel.INVALID;
			if (_curChannel != null && _curChannel.Length > 0)
			{
				for (int i = 0; i < _curChannel.Length; i++)
				{
					if (chatMan.CheckChatChannel(_curChannel[i]))
					{
						mCurChat = _curChannel[i];
						break;
					}
				}
			}
			RefreshChannel();
		}
		_isFirst = false;
	}

	public bool IsRecording()
	{
		return _isRecording;
	}

	public void LongPressCallBack()
	{
		if (_isRecording)
		{
			return;
		}
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan == null || mCurChat == UENetDef.ChatChannel.INVALID || !UEGlobal.GetChatMan().CanSendWorldMsg())
		{
			return;
		}
		if (GetCurChannel() == UENetDef.ChatChannel.WORLD && chatMan.GetSendLeftTime() > 0)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("CHAT_TOO_EARLY"), chatMan.GetSendLeftTime()));
			return;
		}
		if (GetCurChannel() == UENetDef.ChatChannel.CROSS && UEGlobal.GetHostTreasure() != null && UEGlobal.GetChatMan() != null)
		{
			long unbindcost = 0L;
			if (!UEGlobal.GetHostTreasure().CheckCash(UEGlobal.GetChatMan().GetCrossChatCostCash(), ref unbindcost, false, true))
			{
				return;
			}
		}
		if (GetCurChannel() == UENetDef.ChatChannel.LEAGUE)
		{
			if (UEGlobal.GetHostLeague() == null)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_NOT_IN_LEAGUE"));
				return;
			}
		}
		else if (GetCurChannel() == UENetDef.ChatChannel.TEAM && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Team == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_NOT_IN_TEAM"));
			return;
		}
		if (YunvaMan._instance.StartAudioRecord(RecrodOverCallBack))
		{
			_isRecording = true;
		}
	}

	public void PressUpCallBack(bool isOnBtn)
	{
		if (_isRecording)
		{
			if (isOnBtn)
			{
				YunvaMan._instance.StopAudioRecord(RecrodOverCallBack);
			}
			else
			{
				YunvaMan._instance.StopAudioRecord(null);
			}
			_isRecording = false;
		}
	}

	public void StopRecording()
	{
		if (_isRecording)
		{
			YunvaMan._instance.StopAudioRecord(null);
			_isRecording = false;
		}
	}

	private void RecrodOverCallBack(bool isSuccess, uint duration, string filePath)
	{
		YunvaMan.RecordOverCallBack(isSuccess, duration, filePath, true);
	}

	// PC hotkey short press: same as a short tap on the button (next chat channel).
	public void SwitchChannel()
	{
		ClickCallBack();
	}

	private void ClickCallBack()
	{
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (_curChannel != null && _curChannel.Length > 0)
		{
			int num = -1;
			bool flag = false;
			for (int i = 0; i < _curChannel.Length; i++)
			{
				if (_curChannel[i] == mCurChat)
				{
					num = i;
				}
				if (num != -1 && i > num && chatMan.CheckChatChannel(_curChannel[i]))
				{
					mCurChat = _curChannel[i];
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (num == -1)
				{
					num = _curChannel.Length;
				}
				for (int j = 0; j < num; j++)
				{
					if (chatMan.CheckChatChannel(_curChannel[j]))
					{
						mCurChat = _curChannel[j];
						flag = true;
						break;
					}
				}
			}
		}
		RefreshChannel();
	}

	private void RefreshChannel()
	{
		if (_world != null)
		{
			_world.SetActive(mCurChat == UENetDef.ChatChannel.WORLD);
		}
		if (_league != null)
		{
			_league.SetActive(mCurChat == UENetDef.ChatChannel.LEAGUE);
		}
		if (_team != null)
		{
			_team.SetActive(mCurChat == UENetDef.ChatChannel.TEAM);
		}
		if (Battle != null)
		{
			Battle.SetActive(mCurChat == UENetDef.ChatChannel.BATTLE);
		}
		if (ChaosWar != null)
		{
			ChaosWar.SetActive(mCurChat == UENetDef.ChatChannel.CHAOS_WAR);
		}
		if (!_isFirst)
		{
			switch (mCurChat)
			{
			case UENetDef.ChatChannel.WORLD:
				UEGlobal.ShowNotify(UEGlobal.GetString("SEND_VOICE_CHANNEL_WORLD"));
				break;
			case UENetDef.ChatChannel.LEAGUE:
				UEGlobal.ShowNotify(UEGlobal.GetString("SEND_VOICE_CHANNEL_LEAGUE"));
				break;
			case UENetDef.ChatChannel.TEAM:
				UEGlobal.ShowNotify(UEGlobal.GetString("SEND_VOICE_CHANNEL_TEAM"));
				break;
			}
		}
	}

	public void SwitchToTeam()
	{
		mCurChat = UENetDef.ChatChannel.TEAM;
		RefreshChannel();
	}
}
