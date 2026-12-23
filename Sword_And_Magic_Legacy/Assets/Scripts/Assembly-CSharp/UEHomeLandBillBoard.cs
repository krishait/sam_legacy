public class UEHomeLandBillBoard : UEHomeLandObj
{
	public const string PathName = "";

	public int NearDistance = 5;

	private const uint AUTO_OPEN_TIME = 10000u;

	private UECounter nearEventCount = new UECounter();

	private HOME_CONFIG mHomeConfig;

	private UEHomeLandObjMan objMan;

	public UEHomeLandBillBoard(UEHomeLandObjMan man)
		: base(man)
	{
		nearEventCount.period = 10000u;
		nearEventCount.Reset(true);
		objMan = man;
	}

	public override bool InitDataConfig()
	{
		DATA_TYPE dt;
		mHomeConfig = UEGlobal.GetDataMan().GetData(homeDateID, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (mHomeConfig != null)
		{
			return base.InitDataConfig();
		}
		return false;
	}

	protected override void UpdatePateName()
	{
		base.UpdatePateName();
		if (!(HeadDlgMan != null))
		{
			return;
		}
		HeadDlgMan.ShowAll(base.Visible);
		if (mHomeConfig != null)
		{
			if (HeadDlgMan.SetHomeLandBoard(mHomeConfig.house_id, mHomeConfig))
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.HomeLandBillboard, true);
			}
			else
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.HomeLandBillboard, false);
			}
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		if (UEGlobal.GetCurWorld() == null || !UEGlobal.GetCurWorld().WorldLoaded || nearEventCount == null)
		{
			return;
		}
		if (base.DistToHostH < (float)NearDistance && base.DistToHostH > 0f)
		{
			if (nearEventCount.IncCounter(deltime))
			{
				GotoHomeAction();
				nearEventCount.Reset();
			}
			return;
		}
		DlgHomeObjectMsg dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeObjectMsg>();
		if (dialog != null && dialog.mtag != null && dialog.IsBillboardTrigger())
		{
			int num = (int)dialog.mtag;
			if (num == mHomeConfig.house_id)
			{
				dialog.Close();
			}
		}
		nearEventCount.Reset(true);
	}

	public void GotoHomeAction()
	{
		if (mHomeConfig == null)
		{
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return;
		}
		UEGSS2CSyncHouseInfo.house_info houseInfo = homelandMan.GetHouseInfo(mHomeConfig.house_id);
		if (houseInfo == null)
		{
			return;
		}
		if (houseInfo.statu == 1 || houseInfo.statu == 0)
		{
			HOME_CONFIG hostLandMarkTemplate = homelandMan.GetHostLandMarkTemplate();
			if (hostLandMarkTemplate == null || hostLandMarkTemplate.id == 9701)
			{
				DlgHomeObjectMsg dlgHomeObjectMsg = UEGlobal.GetUIMan().OpenDialog<DlgHomeObjectMsg>();
				if (dlgHomeObjectMsg != null)
				{
					string msg = UEGlobal.GetString("HOMELAND_OUTSIDE_AUCTION");
					dlgHomeObjectMsg.Init(msg, GotoHomeAuctionCallback, true, mHomeConfig.house_id);
				}
			}
		}
		else if (houseInfo.statu == 2)
		{
			DlgHomeObjectMsg dlgHomeObjectMsg2 = UEGlobal.GetUIMan().OpenDialog<DlgHomeObjectMsg>();
			if (dlgHomeObjectMsg2 != null)
			{
				string msg2 = UEGlobal.GetString("HOMELAND_OUTSIDE_CHECK_INFO");
				dlgHomeObjectMsg2.Init(msg2, GotoHomeSettingCallback, true, mHomeConfig.house_id);
			}
		}
	}

	public void GotoHomeSettingCallback(bool b, object obj = null)
	{
		if (b)
		{
			DlgHomeNew dlgHomeNew = UEGlobal.GetUIMan().OpenDialog<DlgHomeNew>();
			if (mHomeConfig == null || !(dlgHomeNew != null))
			{
				return;
			}
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null)
			{
				UEGSS2CSyncHouseInfo.house_info houseInfo = homelandMan.GetHouseInfo(mHomeConfig.house_id);
				if (houseInfo != null)
				{
					dlgHomeNew.InitHomeBoard(houseInfo);
				}
			}
		}
		else if (nearEventCount != null)
		{
			nearEventCount.Reset();
		}
	}

	public void GotoHomeAuctionCallback(bool b, object obj = null)
	{
		if (b)
		{
			if (UEGlobal.IsServerCentral())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CENTRAL_NO"));
				return;
			}
			if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
				return;
			}
			DlgHomeAuctionFilter dlgHomeAuctionFilter = UIManager.Instance.OpenDialog<DlgHomeAuctionFilter>();
			if (dlgHomeAuctionFilter != null)
			{
				dlgHomeAuctionFilter.SelectHomeWorld(UEGlobal.GetCurWorld().InstanceID);
			}
		}
		else if (nearEventCount != null)
		{
			nearEventCount.Reset();
		}
	}

	public override void Release()
	{
		base.Release();
	}
}
