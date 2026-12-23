using UnityEngine;

internal class DlgPKWatchCell : DlgGridCell
{
	public GameObject _memberInfo;

	public UILabel _nameLabel;

	public UILabel _lvLabel;

	public UISprite _professionSp;

	public UISlider _hpBar;

	public DlgGridView _parent;

	public GameObject TargetRoot;

	public UILabel TargetNamelLabel;

	public long playerId;

	private long mTargetId;

	public override void OnInit()
	{
		base.OnInit();
	}

	public void SetData(UEPKMemberInfo meminfo)
	{
		if (meminfo == null)
		{
			playerId = 0L;
			mTargetId = -1L;
			return;
		}
		playerId = meminfo.PlayerID;
		_nameLabel.text = UEGlobal.GetPlayerName(playerId, true);
		_lvLabel.text = meminfo.Level.ToString();
		UEUITools.SetSpriteName(_professionSp, UEPlayerUtil.GetProfIcon(meminfo.Profession));
		mTargetId = meminfo.SelTarget;
	}

	public void InitUI()
	{
	}

	private void ShowLeader(bool isLeader)
	{
	}

	public void SetMemberInfoActive(bool active)
	{
		if (_memberInfo != null)
		{
			_memberInfo.SetActive(active);
		}
	}

	public void RefreshMemberInfo(UEPKMemberInfo memberInfo)
	{
		if (!(_hpBar == null))
		{
			_hpBar.value = (float)memberInfo.CurHp / (float)memberInfo.MaxHp;
			mTargetId = memberInfo.SelTarget;
		}
	}

	private void DisableGameObjects(GameObject[] gs, bool isShow)
	{
		if (gs == null)
		{
			return;
		}
		for (int i = 0; i < gs.Length; i++)
		{
			if (gs[i] != null)
			{
				gs[i].SetActive(isShow);
			}
		}
	}

	public void GrayGameObjects(GameObject[] gs, bool isGray)
	{
		if (gs == null)
		{
			return;
		}
		for (int i = 0; i < gs.Length; i++)
		{
			if (gs[i] != null)
			{
				UEUITools.SetGameObjectGray(gs[i], isGray);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (TargetRoot != null && TargetNamelLabel != null)
		{
			if (mTargetId > 0)
			{
				TargetNamelLabel.text = UEGlobal.GetPlayerName(mTargetId, true);
				TargetRoot.SetActive(true);
			}
			else
			{
				TargetRoot.SetActive(false);
			}
		}
		else if (TargetRoot != null)
		{
			TargetRoot.SetActive(false);
		}
		UEPlayer player = UEGlobal.GetPlayer(playerId);
		if (player != null && player.IsDead())
		{
			if (TargetRoot != null)
			{
				TargetRoot.SetActive(false);
			}
			if (_hpBar != null)
			{
				_hpBar.value = 0f;
			}
		}
	}
}
