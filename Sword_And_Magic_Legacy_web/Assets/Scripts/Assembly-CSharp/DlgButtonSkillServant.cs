using UnityEngine;

public class DlgButtonSkillServant : DlgButtonSkill
{
	public GameObject NoticeLockedObj;

	public GameObject NoticeInactivedObj;

	public override void ShowNotice(bool isShow)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.ChangedShapeConf != null && hostPlayer.ChangedShapeConf.is_unsummon_pet != 0)
		{
			isShow = false;
		}
		base.ShowNotice(isShow);
		if (isShow && !(NoticeLockedObj == null) && !(NoticeInactivedObj == null))
		{
			if (UEGlobal.GetHostServant() != null && UEGlobal.GetHostServant().CanActiveServantShape())
			{
				NoticeLockedObj.SetActive(false);
				NoticeInactivedObj.SetActive(true);
			}
			else
			{
				NoticeLockedObj.SetActive(true);
				NoticeInactivedObj.SetActive(false);
			}
		}
	}
}
