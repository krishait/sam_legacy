using UnityEngine;

public class DlgChatRoleCellBase : DlgScrollCell
{
	public GameObject FriendObj;

	public GameObject BlackObj;

	public GameObject TempFriendObj;

	public GameObject FoeObj;

	public GameObject OfflineFriendObj;

	public GameObject KakaoFriendObj;

	public UISprite GenderStr;

	public UISprite ProfIcon;

	public UILabel ProfStr;

	public UILabel LvStr;

	public UILabel LineStr;

	public UILabel CellName;

	public UILabel SystemTitle;

	public UILabel BlackTitle;

	public UILabel TempFriendTitle;

	public UILabel FoeTitle;

	public UILabel NewMsg;

	public UILabel OfflineFriendTitle;

	public UILabel KakaoFriendTitle;

	public GameObject OnLineObj;

	public GameObject OffLineObj;

	public GameObject LvObj;

	public UEFriendMan.ROLE_BASE RoleBase;

	public virtual void Init(UEFriendMan.ROLE_BASE roleBase)
	{
		RoleBase = roleBase;
		if (CellName != null)
		{
			CellName.text = roleBase.GetName();
		}
		if (RoleBase.IsGameFriend())
		{
			UEUITools.SetSpriteName(GenderStr, UEPlayerUtil.GetGenderIconName(roleBase.gender));
			if (ProfStr != null)
			{
				ProfStr.text = UEPlayerUtil.GetProfessionName(roleBase.profession);
			}
			if (ProfIcon != null)
			{
				UEUITools.SetSpriteName(ProfIcon, UEPlayerUtil.GetHeadIcon(roleBase.profession, roleBase.gender));
			}
			if (LvObj != null)
			{
				LvObj.SetActive(true);
			}
			LvStr.text = roleBase.level.ToString();
			if (RoleBase.isOnLine)
			{
				if (roleBase.isRobot)
				{
					LineStr.text = UEGlobal.GetString("ROLE_ROBOT");
				}
				else if (roleBase.line == 0)
				{
					LineStr.text = UEGlobal.GetString("ROLE_ONLINE");
				}
				else
				{
					LineStr.text = UEPlayerUtil.GetLineDesc(roleBase.line);
				}
			}
			else
			{
				LineStr.text = UEGlobal.GetString("ROLE_NOT_IN_LINE");
			}
			if (NewMsg != null)
			{
				if (!string.IsNullOrEmpty(RoleBase.newMsg))
				{
					NewMsg.gameObject.SetActive(true);
					NewMsg.text = UEChatMan.ChangeMsgToText(RoleBase.newMsg);
					ShowRedPoint(true);
				}
				else
				{
					NewMsg.gameObject.SetActive(false);
					ShowRedPoint(false);
				}
			}
			SetGray(!RoleBase.isOnLine);
			if (OnLineObj != null)
			{
				OnLineObj.SetActive(RoleBase.isOnLine);
			}
			if (OffLineObj != null)
			{
				OffLineObj.SetActive(!RoleBase.isOnLine);
			}
		}
		else
		{
			if (GenderStr != null)
			{
				GenderStr.gameObject.SetActive(false);
			}
			if (ProfStr != null)
			{
				ProfStr.gameObject.SetActive(false);
			}
			if (ProfIcon != null)
			{
				ProfIcon.gameObject.SetActive(false);
			}
			if (LvStr != null)
			{
				LvStr.gameObject.SetActive(false);
			}
			if (LineStr != null)
			{
				LineStr.gameObject.SetActive(false);
			}
			if (NewMsg != null)
			{
				NewMsg.gameObject.SetActive(false);
			}
			ShowRedPoint(false);
			SetGray(false);
			if (OnLineObj != null)
			{
				OnLineObj.gameObject.SetActive(true);
			}
			if (OffLineObj != null)
			{
				OffLineObj.gameObject.SetActive(false);
			}
			if (LvObj != null)
			{
				LvObj.SetActive(false);
			}
		}
	}
}
