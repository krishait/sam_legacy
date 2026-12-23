using UnityEngine;

public class DlgFatigueClear : DlgPanel
{
	public UILabel LabFatigueValue;

	public GameObject[] FatigueLevel;

	public UILabel LabVitalCost;

	public UILabel ClearLeftCount;

	public DlgButton BtnClear;

	public DlgCheckBox AutoFatigueClearBox;

	private UECounter mUpdateCnt = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		mUpdateCnt.period = 1000u;
		mUpdateCnt.Reset();
		if (BtnClear != null)
		{
			BtnClear.SetOnClickCallback(OnBtnClearFatigue);
		}
		if (AutoFatigueClearBox != null)
		{
			AutoFatigueClearBox.SetOnClickCallback(OnBtnAutoClearFatigue);
		}
		if (AutoFatigueClearBox != null)
		{
			AutoFatigueClearBox.SetChecked(UEGlobal.GetConfig().GameSet.autoFatigueClear);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		mUpdateCnt.Reset(true);
		UpdateData();
	}

	public void OnBtnAutoClearFatigue()
	{
		if (AutoFatigueClearBox != null)
		{
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			if (num < 6)
			{
				AutoFatigueClearBox.isClickSetCheck = false;
				AutoFatigueClearBox.SetChecked(UEGlobal.GetConfig().GameSet.autoFatigueClear);
				UEGlobal.ShowNotify(UEGlobal.GetString("VIP_LEVEL_SIX_LIMIT"));
			}
			else
			{
				AutoFatigueClearBox.isClickSetCheck = true;
				UEGlobal.GetConfig().GameSet.autoFatigueClear = !UEGlobal.GetConfig().GameSet.autoFatigueClear;
				UEGlobal.GetConfig().SaveGameConfigs(true);
				AutoFatigueClearBox.SetChecked(!UEGlobal.GetConfig().GameSet.autoFatigueClear);
			}
		}
	}

	public void OnBtnClearFatigue()
	{
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		FATIGUE_CONFIG fatigueConfig = UEDataUtil.GetFatigueConfig();
		if (vipConfig == null || fatigueConfig == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			int num = ((UEGlobal.GetVipInfo() != null) ? UEGlobal.GetVipInfo().VipLevel : 0);
			if (hostPlayer.FatigueClearTimes >= vipConfig.level_conf[num].max_fatigue_clear_times)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CLEAR_FATIGUE_NO_TIMES"));
			}
			else if (hostPlayer.Fatigue <= 0)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CLEAR_FATIGUE_NO_NEED"));
			}
			else if (UEPlayerUtil.GetFatigueLevel(hostPlayer.Fatigue) < 2)
			{
				int fatigue_value = fatigueConfig.level_data[1].fatigue_value;
				string text = string.Format(UEGlobal.GetString("CLEAR_FATIGUE_CHECK"), fatigue_value);
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, ClearFatigueCallback);
			}
			else
			{
				DoClearFatigue();
			}
		}
	}

	private void ClearFatigueCallback(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			DoClearFatigue();
		}
	}

	private void DoClearFatigue()
	{
		FATIGUE_CONFIG fatigueConfig = UEDataUtil.GetFatigueConfig();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || fatigueConfig == null)
		{
			return;
		}
		int num = fatigueConfig.clear_times_cost_vital[hostPlayer.FatigueClearTimes];
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			if (hostTreasure.CurVital < num)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CLEAR_FATIGUE_LOW_VITAL"));
			}
			else
			{
				UEC2SCmd.CmdClearFatigue();
			}
			Close();
		}
	}

	public void UpdateData()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostPlayer == null || hostTreasure == null)
		{
			return;
		}
		if (LabFatigueValue != null)
		{
			LabFatigueValue.text = hostPlayer.Fatigue.ToString();
		}
		int fatigueLevel = UEPlayerUtil.GetFatigueLevel(hostPlayer.Fatigue);
		for (int i = 0; i < FatigueLevel.Length; i++)
		{
			if (FatigueLevel[i] != null)
			{
				FatigueLevel[i].gameObject.SetActive(i == fatigueLevel);
			}
		}
		if (LabVitalCost != null)
		{
			FATIGUE_CONFIG fatigueConfig = UEDataUtil.GetFatigueConfig();
			if (fatigueConfig != null)
			{
				int num = fatigueConfig.clear_times_cost_vital[hostPlayer.FatigueClearTimes];
				LabVitalCost.text = string.Format("{0}/{1}", hostTreasure.CurVital.ToString(), num);
				LabVitalCost.color = ((hostTreasure.CurVital < num) ? Color.red : Color.green);
			}
		}
		if (!(ClearLeftCount != null))
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig != null && vipConfig.level_conf.Length > UEGlobal.GetHostVipLevel() && vipConfig.level_conf[UEGlobal.GetHostVipLevel()] != null)
		{
			int max_fatigue_clear_times = vipConfig.level_conf[UEGlobal.GetHostVipLevel()].max_fatigue_clear_times;
			int num2 = max_fatigue_clear_times - hostPlayer.FatigueClearTimes;
			if (num2 <= 0)
			{
				num2 = 0;
			}
			ClearLeftCount.text = string.Format("{0}/{1}", num2.ToString(), max_fatigue_clear_times);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		mUpdateCnt.IncCounter(UEGlobal.GetGame().RealTickTime);
		if (mUpdateCnt.IsFull())
		{
			mUpdateCnt.Reset();
			UpdateData();
		}
	}
}
