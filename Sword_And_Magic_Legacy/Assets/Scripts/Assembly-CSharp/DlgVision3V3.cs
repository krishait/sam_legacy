using System.Collections.Generic;
using UnityEngine;

public class DlgVision3V3 : DlgPanel
{
	public UILabel swapCashLabel;

	public DlgButton cancelButton;

	public DlgButton registerButton;

	public DlgButton swapButton;

	public UILabel swapButton_Label;

	public DlgButton bloodTipButton;

	public UILabel sectionLabel;

	public GameObject[] sections;

	public DlgScrollView rewardScroll;

	private BLOOD_ARENA_CONFIG _config;

	private bool isCanSwap;

	private long prePassDataToday;

	private bool isDoingAni;

	private bool isWaitingSwapResult;

	private int maxBitPosition;

	private const float period = 0.5f;

	private float timeconut;

	private long cashNeed;

	private BLOOD_ARENA_CONFIG config
	{
		get
		{
			if (_config == null)
			{
				_config = UEBloodArenaMan.GetBloodArenaConfig();
			}
			return _config;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		if (bloodTipButton != null)
		{
			bloodTipButton.SetOnClickCallback(OnBloodTipButtonClickCallBack);
			bloodTipButton.gameObject.SetActive(true);
		}
		if (swapButton != null)
		{
			swapButton.SetOnClickCallback(OnSwapButtonClickCallBack);
			swapButton.gameObject.SetActive(true);
		}
		if (swapButton_Label != null)
		{
			swapButton_Label.text = UEGlobal.GetString("BLOOD_CAN_SWAP");
		}
		ReFreshRegisterState();
		InitReward();
	}

	public void ReFreshRegisterState()
	{
		UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
		bool flag = false;
		if (bloodArenaMan != null)
		{
			flag = bloodArenaMan.GetArenaState() == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister;
		}
		if (registerButton != null)
		{
			registerButton.SetOnClickCallback(OnRegisterButtonClickCallback);
			registerButton.gameObject.SetActive(flag);
		}
		if (cancelButton != null)
		{
			cancelButton.SetOnClickCallback(OnCancelButtonClickCallback);
			cancelButton.gameObject.SetActive(!flag);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		isDoingAni = false;
		isWaitingSwapResult = false;
		ReFreshRegisterState();
		UpdateSectoinInformation();
	}

	public void InitReward()
	{
		if (rewardScroll != null && config != null && config.section_infos != null)
		{
			int cellCount = 1;
			if (config.section_num >= 0)
			{
				cellCount = config.section_num;
			}
			rewardScroll.Init(cellCount, OnCreateCell);
			rewardScroll.UpdateView();
		}
	}

	private void UpdateSwapButton()
	{
		long passData = UEBloodArenaMan.GetPassData();
		long passDataToday = UEBloodArenaMan.GetPassDataToday();
		BLOOD_ARENA_CONFIG bloodArenaConfig = UEBloodArenaMan.GetBloodArenaConfig();
		if (bloodArenaConfig == null || !CheckVIPLevelForSwap())
		{
			return;
		}
		UpdateBindCashForSwap();
		if (passData == 0)
		{
			if (swapButton != null)
			{
				swapButton.SetGray(true);
			}
			return;
		}
		isCanSwap = false;
		for (int i = 0; i < bloodArenaConfig.section_num; i++)
		{
			int num = 1 << i;
			if ((num & passData) != 0)
			{
				maxBitPosition = i + 1;
			}
		}
		for (int j = 0; j < maxBitPosition; j++)
		{
			int num = 1 << j;
			if ((num & passDataToday) == 0)
			{
				isCanSwap = true;
				break;
			}
		}
		if (!isCanSwap && swapButton != null)
		{
			swapButton.SetGray(true);
		}
	}

	private void UpdateReward()
	{
		long passDataToday = UEBloodArenaMan.GetPassDataToday();
		List<DlgGridCell> list = null;
		if (rewardScroll != null)
		{
			list = rewardScroll.GetCellList();
		}
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < config.section_num; i++)
		{
			if (i >= list.Count || !(list[i] != null))
			{
				continue;
			}
			int num = 1 << i;
			if ((num & passDataToday) == 0)
			{
				DlgVisionRewardCell dlgVisionRewardCell = list[i] as DlgVisionRewardCell;
				if (dlgVisionRewardCell != null)
				{
					dlgVisionRewardCell.SetIsHostGetAward(false);
				}
			}
			else
			{
				DlgVisionRewardCell dlgVisionRewardCell2 = list[i] as DlgVisionRewardCell;
				if (dlgVisionRewardCell2 != null)
				{
					dlgVisionRewardCell2.SetIsHostGetAward(true);
				}
			}
		}
	}

	public void UpdateSectoinInformation()
	{
		UpdateSwapButton();
		UpdateReward();
		long passDataToday = UEBloodArenaMan.GetPassDataToday();
		long num = 0L;
		BLOOD_ARENA_CONFIG bloodArenaConfig = UEBloodArenaMan.GetBloodArenaConfig();
		if (bloodArenaConfig == null)
		{
			return;
		}
		int section_num = bloodArenaConfig.section_num;
		if (!isWaitingSwapResult && !isDoingAni)
		{
			if (sections != null)
			{
				for (int i = 0; i < sections.Length; i++)
				{
					if (sections[i] != null)
					{
						num = 1 << i;
						if ((num & passDataToday) != 0)
						{
							sections[i].SetActive(true);
						}
						else
						{
							sections[i].SetActive(false);
						}
					}
				}
			}
			long passData = UEBloodArenaMan.GetPassData();
			int num2 = 0;
			for (int j = 0; j < section_num; j++)
			{
				num = 1 << j;
				if ((num & passData) != 0)
				{
					num2 = j + 1;
					if (num2 >= section_num)
					{
						num2 = section_num;
					}
				}
			}
			if (num2 == 0)
			{
				if (sectionLabel != null)
				{
					sectionLabel.text = string.Format(UEGlobal.GetString("BLOOD_SECTIONINFO"), num2);
				}
			}
			else if (sectionLabel != null)
			{
				sectionLabel.text = string.Format(UEGlobal.GetString("BLOOD_SECTIONINFO"), num2);
			}
		}
		else if (!isDoingAni)
		{
			isDoingAni = true;
			isWaitingSwapResult = false;
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		if (cell == null)
		{
			return;
		}
		DlgVisionRewardCell component = cell.gameObject.GetComponent<DlgVisionRewardCell>();
		if (component == null)
		{
			return;
		}
		component.OnInit();
		if (config == null || config.section_infos == null)
		{
			return;
		}
		List<BLOOD_ARENA_SECTION_CONFIG.award_infos> list = new List<BLOOD_ARENA_SECTION_CONFIG.award_infos>();
		if (index < 0 || index >= config.section_infos.Length)
		{
			return;
		}
		UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
		if (bloodArenaMan == null)
		{
			return;
		}
		BLOOD_ARENA_SECTION_CONFIG bloodArenaSectionConfig = bloodArenaMan.GetBloodArenaSectionConfig(index);
		if (bloodArenaSectionConfig != null && bloodArenaSectionConfig.awards != null)
		{
			for (int i = 0; i < bloodArenaSectionConfig.award_num; i++)
			{
				list.Add(bloodArenaSectionConfig.awards[i]);
			}
			component.SetReward(list, index);
		}
	}

	private void OnRegisterButtonClickCallback()
	{
		UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
		if (bloodArenaMan.GetArenaState() == UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister && bloodArenaMan != null && bloodArenaMan.CheckCanRegister(9681u))
		{
			bloodArenaMan.BloodArenaRegister();
		}
	}

	private void OnCancelButtonClickCallback()
	{
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("BLOOD_CANCEL"), UEGlobal.GetString("BLOOD_WAR"), CancelBloodArena);
	}

	private void CancelBloodArena(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
			if (bloodArenaMan != null)
			{
				bloodArenaMan.BloodArenaCancel();
			}
		}
	}

	private void OnBloodTipButtonClickCallBack()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan == null)
		{
			return;
		}
		DlgVision3V3Explain dialog = uIMan.GetDialog<DlgVision3V3Explain>();
		if (dialog != null)
		{
			if (!dialog.IsShow())
			{
				dialog.Show();
			}
			else
			{
				dialog.Close();
			}
		}
		else
		{
			uIMan.OpenDialog<DlgVision3V3Explain>();
		}
	}

	private void OnSwapButtonClickCallBack()
	{
		if (!isCanSwap)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOW_CANNOT_SWAP"));
		}
		else if (!isWaitingSwapResult && !isDoingAni && CheckSwapOpenTime())
		{
			CheckBindCashForSwap();
		}
	}

	private bool CheckVIPLevelForSwap()
	{
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return false;
		}
		if (vipConfig.level_conf == null)
		{
			return false;
		}
		int hostVipLevel = UEGlobal.GetHostVipLevel();
		if (hostVipLevel < vipConfig.level_conf.Length)
		{
			if (vipConfig.level_conf[hostVipLevel].wipeout_blood == 0)
			{
				if (swapButton != null)
				{
					swapButton.gameObject.SetActive(false);
				}
				return false;
			}
			if (swapButton != null)
			{
				swapButton.gameObject.SetActive(true);
			}
			return true;
		}
		if (swapButton != null)
		{
			swapButton.gameObject.SetActive(false);
		}
		return false;
	}

	private bool CheckSwapOpenTime()
	{
		UEDungeon dungeon = UEGlobal.GetDungeon();
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(9681u);
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (dungeon != null && dungeonConfig != null && hostPlayer != null)
		{
			if (!dungeon.CheckDungeonOpen(dungeonConfig, true))
			{
				return false;
			}
			if (!dungeon.CheckDungeonInOpenTime(dungeonConfig, true))
			{
				return false;
			}
			if (!dungeon.CheckDungeonLv(dungeonConfig, true))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool CheckBindCashForSwap(bool isShowNotify = true)
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return false;
		}
		long unbindcost = 0L;
		if (!hostTreasure.CheckCash(cashNeed, ref unbindcost))
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_SWAP_CASH_NOT_ENOUGH"));
			}
			return false;
		}
		if (!hostTreasure.CheckBindCash(cashNeed))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("BLOOD_SWAP_BINDCASH_AND_CASH"), hostTreasure.BindCash, cashNeed - hostTreasure.BindCash), string.Empty, SwapSureCallBack);
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("BLOOD_SWAP_BINDCASH"), cashNeed), string.Empty, SwapSureCallBack);
		}
		return true;
	}

	private void SwapSureCallBack(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			prePassDataToday = UEBloodArenaMan.GetPassDataToday();
			isWaitingSwapResult = true;
			UEC2SCmd.BloodArenaWipe();
		}
	}

	private void UpdateBindCashForSwap()
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null || config == null || config.section_num < 0)
		{
			return;
		}
		cashNeed = 0L;
		long passDataToday = UEBloodArenaMan.GetPassDataToday();
		long passData = UEBloodArenaMan.GetPassData();
		int num = 0;
		for (int i = 0; i < config.section_num; i++)
		{
			int num2 = 1 << i;
			if ((num2 & passData) != 0)
			{
				num = i + 1;
			}
		}
		bool[] array = new bool[config.section_num];
		for (int j = 0; j < num; j++)
		{
			int num3 = 1 << j;
			if ((num3 & passDataToday) == 0)
			{
				BLOOD_ARENA_SECTION_CONFIG bloodArenaSectionConfig = UEGlobal.GetBloodArenaMan().GetBloodArenaSectionConfig(j);
				if (bloodArenaSectionConfig == null)
				{
					return;
				}
				cashNeed += bloodArenaSectionConfig.wipeout_cost_bindcash;
			}
		}
		if (cashNeed <= 0)
		{
			if (swapCashLabel != null)
			{
				swapCashLabel.text = 0.ToString();
			}
		}
		else if (swapCashLabel != null)
		{
			swapCashLabel.text = cashNeed.ToString();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!isDoingAni)
		{
			return;
		}
		timeconut += Time.deltaTime;
		if (!(timeconut >= 0.5f))
		{
			return;
		}
		timeconut = 0f;
		long num = prePassDataToday & UEBloodArenaMan.GetPassDataToday();
		for (int i = 0; i < maxBitPosition; i++)
		{
			long num2 = 1L << i;
			if ((num & num2) == 0)
			{
				if (sections != null && sections.Length > i && sections[i] != null)
				{
					sections[i].gameObject.SetActive(true);
					prePassDataToday = num2 | prePassDataToday;
					if (i == maxBitPosition - 1)
					{
						isDoingAni = false;
					}
					break;
				}
			}
			else if (i == maxBitPosition - 1)
			{
				isDoingAni = false;
			}
		}
	}
}
