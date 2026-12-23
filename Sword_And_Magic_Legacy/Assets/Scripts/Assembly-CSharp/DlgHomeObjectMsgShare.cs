using UnityEngine;

public class DlgHomeObjectMsgShare : DlgPanel
{
	public DlgButton GoToMyHome;

	public DlgButton GotoOtherHome;

	private UECounter mCounter;

	private uint mTriggerReginId;

	public override void OnInit()
	{
		base.OnInit();
		if (GoToMyHome != null)
		{
			GoToMyHome.SetOnClickCallback(GoToMyHomeOnClick);
		}
		if (GotoOtherHome != null)
		{
			GotoOtherHome.SetOnClickCallback(GotoOtherHomeOnClick);
		}
		UEGlobal.GetUIMan().CloseDialog<DlgHomeObjectMsg>();
		mCounter = new UECounter();
		mCounter.period = 1000u;
	}

	public override void OnShow()
	{
		base.OnShow();
		DlgHomeObjectMsg dialog = UIManager.Instance.GetDialog<DlgHomeObjectMsg>();
		if (dialog != null)
		{
			dialog.Close();
		}
	}

	public void GoToMyHomeOnClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		if (!homelandMan.IsHostHaveHome())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_HOUSE"));
			return;
		}
		UEHomeLandMan.HostHouseInfo hostHomeInfo = homelandMan.GetHostHomeInfo();
		if (hostHomeInfo == null)
		{
			return;
		}
		if (hostHomeInfo.maintainstate != 0)
		{
			if (hostHomeInfo.maintainstate == 2)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_HOUSE_NOT_ACTIVE"));
				return;
			}
			if (hostHomeInfo.maintainstate == 1)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_HOUSE_FREEZE"));
				return;
			}
		}
		if (hostHomeInfo.world_id != UEGlobal.GetCurWorld().InstanceID)
		{
			InstanceInfo instanceInfo = UEGlobal.GetInstanceInfo(hostHomeInfo.world_id);
			if (instanceInfo != null)
			{
				string arg = instanceInfo.Name;
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_HOUSE_NOT_HERE"), arg));
			}
		}
		else if (homelandMan.IsHostHaveLandMark() && homelandMan.GetHostHomeInfo().tid == 9701)
		{
			if (homelandMan.GetHostHomeInfo().maintainstate == 0)
			{
				UEC2SCmd.EnterHome(UEGlobal.GetHostPlayerID());
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_LANDMARK"));
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_HOUSE2"));
		}
	}

	public void GotoOtherHomeOnClick()
	{
		UIManager.Instance.OpenDialog<DlgHomeVisitmain>();
	}

	public void SetTriggerReginId(uint reginId)
	{
		mTriggerReginId = reginId;
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter == null || !mCounter.IncCounter(cnt) || mTriggerReginId == 0)
		{
			return;
		}
		mCounter.Reset();
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			uint regionId = mTriggerReginId;
			if (!curWorld.CheckInRegionById(regionId))
			{
				Close();
			}
		}
	}
}
