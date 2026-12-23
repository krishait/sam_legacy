using UnityEngine;

public class DlgChatSkinCell : DlgScrollCell
{
	private enum _ChatSkinCellState
	{
		LOCKED = 0,
		UNLOCKED = 1,
		COUNT = 2
	}

	public GameObject[] skinStates;

	public UILabel TimeLimit;

	public GameObject TimeLimitObj;

	public GameObject UnlockableMark;

	public UISprite ChatSkinSprite;

	public UILabel ChatSkinName;

	public GameObject TimeIcon;

	public UIDataChatSkin BaseConf;

	public void Init(UIDataChatSkin data)
	{
		BaseConf = data;
		if (data == null)
		{
			return;
		}
		UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
		if (userChatSkin != null)
		{
			if (userChatSkin.IsChatSkinUnlockByItem(data.tid) && userChatSkin.IsChatSkinTimed(data.tid))
			{
				if (TimeIcon != null)
				{
					TimeIcon.SetActive(true);
				}
			}
			else if (TimeIcon != null)
			{
				TimeIcon.SetActive(false);
			}
			if (userChatSkin.IsChatSkinUnlock(data.tid))
			{
				_ShowState(_ChatSkinCellState.UNLOCKED);
			}
			else
			{
				_ShowState(_ChatSkinCellState.LOCKED);
				if (userChatSkin.IsChatSkinUnlockByItem(data.tid) && userChatSkin.IsChatSkinTimed(data.tid))
				{
					CHAT_SKIN_CONFIG config = userChatSkin.GetConfig(data.tid);
					if (TimeLimit != null && TimeLimitObj != null)
					{
						TimeLimit.enabled = true;
						TimeLimitObj.SetActive(true);
						string text = string.Format(UEGlobal.GetString("CHAT_SKIN_TIME_LIMIT"), config.dayLimit);
						TimeLimit.text = text;
					}
				}
				else if (TimeLimit != null && TimeLimitObj != null)
				{
					TimeLimitObj.SetActive(false);
					TimeLimit.enabled = false;
				}
			}
		}
		if (ChatSkinName != null)
		{
			CHAT_SKIN_CONFIG config2 = userChatSkin.GetConfig(data.tid);
			ChatSkinName.text = config2.name;
		}
		if (UnlockableMark != null)
		{
			UnlockableMark.SetActive(false);
		}
		if (ChatSkinSprite != null)
		{
			CHAT_SKIN_CONFIG config3 = userChatSkin.GetConfig(data.tid);
			string iconName = UIUtility.GetIconName((uint)config3.skin_path2);
			UEUITools.SetSpriteName(ChatSkinSprite, iconName);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
		if (userChatSkin == null)
		{
			return;
		}
		if (userChatSkin.IsChatSkinUnlockable(BaseConf.tid))
		{
			if (UnlockableMark != null)
			{
				UnlockableMark.SetActive(true);
			}
		}
		else if (UnlockableMark != null)
		{
			UnlockableMark.SetActive(false);
		}
		if (userChatSkin.IsChatSkinNew(BaseConf.tid))
		{
			ShowRedPoint(true, RedPointType.New);
		}
	}

	private void _ShowState(_ChatSkinCellState cellState)
	{
		for (int i = 0; i < 2; i++)
		{
			skinStates[i].SetActive(false);
		}
		skinStates[(int)cellState].SetActive(true);
	}
}
