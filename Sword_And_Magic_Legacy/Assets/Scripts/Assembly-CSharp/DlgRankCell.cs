using GNET.Rpcdata;
using UnityEngine;

public class DlgRankCell : DlgFoldingScrollCell
{
	public UILabel _rank;

	public UILabel _name;

	public UISprite _profSp;

	public UILabel _lv;

	public UILabel _vipLv;

	public GameObject Back1;

	public GameObject Back2;

	public UISprite RankBack1;

	public UISprite RankBack2;

	public long roleId;

	public string roleName;

	public DlgButton observeButton;

	public DlgButton addFriendButton;

	public DlgButton chatButton;

	public virtual void Init(TopItem data, int rank)
	{
		ResetUI();
		if (data == null)
		{
			return;
		}
		_enableFolding = true;
		if (_rank != null)
		{
			_rank.text = rank.ToString();
		}
		roleId = data.roleid;
		if (UENetDef.IsNPCID(data.roleid))
		{
			DATA_TYPE dt;
			MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)data.roleid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
			if (mONSTER_CONFIG != null)
			{
				roleName = mONSTER_CONFIG.name;
			}
			_enableFolding = false;
		}
		else
		{
			roleName = UEDataUtil.UnmarshalString(data.name);
		}
		if (_name != null)
		{
			_name.text = roleName;
		}
		if (_profSp != null)
		{
			UEUITools.SetSpriteName(_profSp, UEPlayerUtil.GetHeadIcon(data.prof, data.gender));
			_profSp.alpha = 1f;
		}
		if (_lv != null)
		{
			_lv.text = data.value.ToString();
		}
		if (_vipLv != null)
		{
			_vipLv.text = string.Format(UEGlobal.GetString("ARENA_OFFLINE_RANK_LIST_VIP"), data.vip_level.ToString());
		}
		if (RankBack1 != null)
		{
			UEUITools.SetSpriteName(RankBack1, UEPlayerUtil.GetRankSprite(rank));
		}
		if (RankBack2 != null)
		{
			UEUITools.SetSpriteName(RankBack2, UEPlayerUtil.GetRankSprite(rank));
		}
		if (observeButton != null)
		{
			observeButton.SetOnClickCallback(ObserveButtonOnclick);
		}
		if (addFriendButton != null)
		{
			addFriendButton.SetOnClickCallback(AddFriendButtonOnclick);
		}
		if (chatButton != null)
		{
			chatButton.SetOnClickCallback(PrivateChatBtnOnClick);
		}
		if (_name != null)
		{
			if (roleId == UEGlobal.GetHostPlayerID())
			{
				_enableFolding = false;
				_name.color = Color.green;
			}
			else
			{
				_name.color = Color.white;
			}
		}
		bool flag = false;
		if (roleId > 0 && UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByID(roleId) != null)
		{
			flag = true;
		}
		if (addFriendButton != null)
		{
			addFriendButton.Show(!flag);
		}
		if (chatButton != null)
		{
			chatButton.Show(flag);
		}
	}

	protected virtual void ResetUI()
	{
		roleName = string.Empty;
		if (_rank != null)
		{
			_rank.text = string.Empty;
		}
		if (_profSp != null)
		{
			_profSp.alpha = 0f;
		}
		if (_name != null)
		{
			_name.text = string.Empty;
		}
		if (_lv != null)
		{
			_lv.text = string.Empty;
		}
		if (_vipLv != null)
		{
			_vipLv.text = string.Empty;
		}
	}

	protected void ObserveButtonOnclick()
	{
		UEObserveMan.Get().Name = roleName;
		UEObserveMan.Get().ObservePlayerId = roleId;
		UEC2SCmd.CmdPlayerEquipDetail(roleId);
	}

	protected void AddFriendButtonOnclick()
	{
		UEC2SDlv.AddFriend(roleId);
	}

	private void PrivateChatBtnOnClick()
	{
		if (roleId <= 0)
		{
			return;
		}
		if (UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByID(roleId) != null)
		{
			DlgChatMain.ChatWithFriend(roleId);
			return;
		}
		UEC2SDlv.AddFriend(roleId);
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().WaitToPrivateChatRoleID = roleId;
		}
	}
}
