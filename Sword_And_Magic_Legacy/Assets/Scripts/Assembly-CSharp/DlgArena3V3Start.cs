using System.Collections.Generic;
using UnityEngine;

public class DlgArena3V3Start : DlgPanel
{
	public GameObject Wating;

	public new GameObject Start;

	public UILabel TimeLabel;

	public UILabel[] MemberNames;

	public UISprite[] MemberIcons;

	public UILabel[] EnemyNames;

	public UISprite[] EnemyIcons;

	private DYNAMIC_INSTANCE_CONFIG mConfig;

	private bool isSetPlayerInfo;

	private int mCountDownTime;

	private int mPlayTime = 2;

	public override void OnInit()
	{
		base.OnInit();
		if (Wating != null)
		{
			Wating.SetActive(true);
		}
		if (Start != null)
		{
			Start.SetActive(false);
		}
		if (TimeLabel != null)
		{
			TimeLabel.gameObject.SetActive(false);
		}
		mConfig = UEDataUtil.GetDungeonConfig(4301u);
		isSetPlayerInfo = false;
	}

	public void UpdataInfo(UEGSS2CArenaStart.battle_info[] info, int cutDown)
	{
		mCountDownTime = cutDown;
		List<UEGSS2CArenaStart.battle_info> list = new List<UEGSS2CArenaStart.battle_info>();
		List<UEGSS2CArenaStart.battle_info> list2 = new List<UEGSS2CArenaStart.battle_info>();
		byte b = 0;
		for (int i = 0; i < info.Length; i++)
		{
			if (info[i].roleId == UEGlobal.GetHostPlayerID())
			{
				b = info[i].battle_faction;
				break;
			}
		}
		for (int j = 0; j < info.Length; j++)
		{
			if (info[j].battle_faction == b)
			{
				list.Add(info[j]);
			}
			else
			{
				list2.Add(info[j]);
			}
		}
		SetInfo(list, MemberNames, MemberIcons);
		SetInfo(list2, EnemyNames, EnemyIcons);
		isSetPlayerInfo = true;
	}

	private void SetInfo(List<UEGSS2CArenaStart.battle_info> Info, UILabel[] labels, UISprite[] Icons)
	{
		UEServerMan serverListMan = UEGlobal.GetServerListMan();
		if (serverListMan == null || labels == null || Icons == null || Info == null)
		{
			return;
		}
		for (int i = 0; i < labels.Length; i++)
		{
			if (i < Info.Count)
			{
				string text = UEGlobal.GetServerNameByPlayerID(Info[i].roleId);
				if (string.IsNullOrEmpty(text))
				{
					text = Info[i].roleId.ToString();
				}
				if (labels[i] != null)
				{
					labels[i].gameObject.SetActive(true);
					labels[i].text = string.Format(UEGlobal.GetString("ARENA_MEMBER_NAME"), text, Info[i].name);
				}
				if (i < Icons.Length && Icons[i] != null)
				{
					Icons[i].gameObject.SetActive(true);
					UEUITools.SetSpriteName(Icons[i], UEPlayerUtil.GetHeadIcon(Info[i].prof, Info[i].gender));
				}
			}
			else
			{
				if (labels[i] != null)
				{
					labels[i].gameObject.SetActive(false);
				}
				if (i < Icons.Length && Icons[i] != null)
				{
					Icons[i].gameObject.SetActive(false);
				}
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon == null)
		{
			return;
		}
		if (mConfig == null)
		{
			mConfig = UEDataUtil.GetDungeonConfig(4301u);
		}
		if (mConfig == null)
		{
			return;
		}
		int num = (int)dungeon.CountDownTime - (int)dungeon.UsedTime;
		if (num <= mConfig.last_seconds)
		{
			Close();
		}
		else
		{
			if (!isSetPlayerInfo)
			{
				return;
			}
			if (num <= mConfig.last_seconds + mPlayTime)
			{
				if (Wating != null)
				{
					Wating.SetActive(false);
				}
				if (Start != null)
				{
					Start.SetActive(true);
				}
				if (TimeLabel != null)
				{
					TimeLabel.gameObject.SetActive(false);
				}
			}
			else if (num <= mConfig.last_seconds + mCountDownTime)
			{
				if (Wating != null)
				{
					Wating.SetActive(false);
				}
				if (Start != null)
				{
					Start.SetActive(false);
				}
				if (TimeLabel != null)
				{
					TimeLabel.gameObject.SetActive(true);
					TimeLabel.text = (num - mConfig.last_seconds - mPlayTime).ToString();
				}
			}
		}
	}
}
