using UEPlayerDef;
using UnityEngine;

public class DlgMarriageInfoEngagedWeddingOpen : DlgPanel
{
	public DlgButton BeginBtn;

	public DlgButton PreBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (BeginBtn != null)
		{
			BeginBtn.SetOnClickCallback(OnBeginClick);
		}
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(OnPreClick);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshUI();
	}

	public void RefreshUI()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostMerry != null && hostPlayer != null && hostPlayer.MarriageState == MARRIAGE_STATE.REMOVE_ENGAGED)
		{
			bool flag = false;
			if (hostMerry.CoupleInfo != null && hostMerry.CoupleInfo.remove_eng_sponser == hostPlayer.CID)
			{
				flag = true;
			}
			else
			{
				flag = false;
			}
		}
	}

	private void OnBeginClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostMarry hostMerry = UEGlobal.GetHostMerry();
		if (hostPlayer != null && hostMerry != null)
		{
			int mapId = 0;
			Vector3 pos = default(Vector3);
			hostMerry.GetMarryStarPos(ref mapId, ref pos);
			hostPlayer.NavToPos(pos, mapId);
		}
	}

	private void OnPreClick()
	{
		DlgMarriageInfoEngagedMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMarriageInfoEngagedMain>();
		if (dialog != null)
		{
			dialog.TabSelect(DlgMarriageInfoEngagedMain.ENGAGED_MAIN_CHILD.EngagedSendInvite);
		}
	}
}
