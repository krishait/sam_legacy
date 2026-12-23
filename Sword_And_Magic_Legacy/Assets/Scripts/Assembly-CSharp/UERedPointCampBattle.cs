using System.Collections.Generic;

public class UERedPointCampBattle : UERedPointBase
{
	private UECampBattleMan mCampBattleMan;

	public override bool CanShow()
	{
		List<UIDataRedPointLevel> lstRedPointLevel = UIDataUtil.GetLstRedPointLevel();
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (lstRedPointLevel != null && lstRedPointLevel.Count > 0 && UEGlobal.IsLimited(lstRedPointLevel[0].camp_limit))
		{
			return false;
		}
		if (mCampBattleMan == null)
		{
			mCampBattleMan = UEGlobal.GetCampBattleMan();
		}
		if (mCampBattleMan != null && mCampBattleMan.Pve_Award_State != null)
		{
			Dictionary<int, UECampBattleMan.CAMP_PVE_AWARD_STATE>.Enumerator enumerator = mCampBattleMan.Pve_Award_State.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value == UECampBattleMan.CAMP_PVE_AWARD_STATE.CAN_GET)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void SetRedPointBtns()
	{
		UEActivityMan activityMan = UEGlobal.GetActivityMan();
		if (activityMan != null)
		{
			List<DlgButton> activeRedPoint = activityMan.GetActiveRedPoint(ACTIVITY_TYPE.CAMP_BATTLE);
			for (int i = 0; i < activeRedPoint.Count; i++)
			{
				AddBtn(activeRedPoint[i]);
			}
		}
	}

	public override DlgButton.RedPointType GetRedPointType()
	{
		return DlgButton.RedPointType.Yellow;
	}
}
