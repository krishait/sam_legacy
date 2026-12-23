using System;

public class DlgChatFoeCell : DlgChatRoleCellBase
{
	public override void Init(UEFriendMan.ROLE_BASE roleBase)
	{
		base.Init(roleBase);
		UEFriendMan.ENEMY eNEMY = roleBase as UEFriendMan.ENEMY;
		if (NewMsg != null)
		{
			UEGame game = UEGlobal.GetGame();
			if (game != null)
			{
				DateTime servDateTime = game.GetServDateTime(eNEMY.pktime);
				NewMsg.gameObject.SetActive(true);
				NewMsg.text = UEGlobal.GetString("CHAT_FOE_RECENT_KILL_TIME") + servDateTime.ToString("yyyy-MM-dd HH:mm");
			}
		}
	}
}
