using GNET.Rpcdata;
using UnityEngine;

public class DlgHomeBoardCell : DlgScrollCell
{
	public UISprite _profSp;

	public GameObject _gift;

	public UILabel _nameLabel;

	public UILabel _msg;

	public DlgButton addFriendBtn;

	public DlgButton visitBtn;

	private VisitorMessage m_message;

	public void Init(VisitorMessage message)
	{
		if (message != null)
		{
			m_message = message;
			if (addFriendBtn != null)
			{
				addFriendBtn.SetOnClickCallback(AddFriendBtnOnClick);
			}
			if (visitBtn != null)
			{
				visitBtn.SetOnClickCallback(VisitBtnOnClick);
			}
			if (_profSp != null)
			{
				UEUITools.SetSpriteName(_profSp, UEPlayerUtil.GetHeadIcon(m_message.prof, m_message.gender));
				_profSp.alpha = 1f;
			}
			if (_gift != null)
			{
				_gift.SetActive(m_message.is_have_gift > 0);
			}
			if (_nameLabel != null)
			{
				_nameLabel.text = UEDataUtil.UnmarshalString(m_message.name);
			}
			if (_msg != null)
			{
				_msg.text = UEDataUtil.UnmarshalString(m_message.content);
			}
			if (message.roleid == UEGlobal.GetHostPlayerID())
			{
				visitBtn.Show(false);
				addFriendBtn.Show(false);
			}
			else if (UEGlobal.isInHomeHouseInstance())
			{
				visitBtn.Show(false);
			}
		}
	}

	public void AddFriendBtnOnClick()
	{
		UEC2SDlv.AddFriend(m_message.roleid);
	}

	public void VisitBtnOnClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && m_message.house_id >= 0)
		{
			homelandMan.NavToHome((uint)m_message.house_id, m_message.world_id);
			DlgPanel.CloseAll();
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_VISIT_BACK_HOUSE_ERR"));
		}
	}
}
