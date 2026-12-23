using System.Collections.Generic;
using UnityEngine;

public class DlgVision3V3Buff : DlgPanel
{
	public struct BuffCostInfo
	{
		public int buffid;

		public int buffcost;

		public bool isCumulative;
	}

	private List<BuffCostInfo> buffs;

	public DlgGridView GridView;

	public UISprite[] NpcIcons;

	public UILabel[] NpcNames;

	public UISprite[] NpcTitles;

	public UILabel[] NpcFightValues;

	public GameObject[] ButtleSections;

	public DlgButton ReadyButton;

	public UILabel CoinLabel;

	private uint buffcoin;

	public UILabel TimeLeftLabel;

	private float countdowntime;

	private uint starttime;

	private bool isCountingDown;

	public UILabel TitleLabel;

	private List<int> selectedBuffIds;

	private bool isSelected;

	private DlgVisionBuffCell selectedCell;

	public override void OnInit()
	{
		base.OnInit();
		ReadyButton.SetOnClickCallback(ReadyButtonCallBack);
		if (ReadyButton != null)
		{
			ReadyButton.SetGray(false);
		}
		selectedBuffIds = new List<int>();
		buffs = new List<BuffCostInfo>();
		UpdateMonsterInfo(null, false);
		UpdateBattleNumber(0L);
		UpdateTimeLeft(0u);
		SetCountDownStart(false);
		if (NpcTitles != null)
		{
			for (int i = 0; i < NpcTitles.Length; i++)
			{
				if (NpcTitles[i] != null)
				{
					NpcTitles[i].gameObject.SetActive(true);
				}
			}
		}
		isSelected = false;
		SetEnable(true, false);
		SetBuffGridViewGrayAndEnable(true);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public void UpdateBuff(UEGSS2CBloodArenaBuffChoose info)
	{
		if (info == null)
		{
			return;
		}
		selectedCell = null;
		isSelected = false;
		SetEnable(true, false);
		SetBuffGridViewGrayAndEnable(true);
		if (ReadyButton != null)
		{
			ReadyButton.SetGray(false);
		}
		UpdateTitle(info.next_section);
		UpdateBattleNumber(info.pass);
		UpdateMonsterInfo(info.npc, true);
		UpdateBuffList(info);
		UpdateCoinLeft(info.token);
		UpdateTimeLeft(info.time_out);
		UpdateTimeDisplay((int)info.time_out);
		SetCountDownStart(true);
		if (buffs != null)
		{
			GridView.Init(buffs.Count, CreateCell, SelectCell);
			GridView.UpdateView();
		}
		if (info.ready)
		{
			isSelected = true;
			SetEnable(false, false);
			if (ReadyButton != null)
			{
				ReadyButton.SetGray(true);
			}
			SetBuffGridViewGrayAndEnable(false);
		}
	}

	private void CreateCell(DlgGridCell gridcell, int index)
	{
		DlgVisionBuffCell dlgVisionBuffCell = gridcell as DlgVisionBuffCell;
		if (!(dlgVisionBuffCell == null) && buffs != null && index < buffs.Count)
		{
			dlgVisionBuffCell.SetData(buffs[index], index, SelectCell);
		}
	}

	private void SelectCell(DlgGridCell gridcell, int index)
	{
		if (buffs == null || selectedBuffIds == null || isSelected)
		{
			return;
		}
		if (isSelected)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_BUY_FINISH"));
		}
		else
		{
			if (index < 0 || index > buffs.Count || selectedBuffIds.Contains(buffs[index].buffid))
			{
				return;
			}
			if (buffcoin >= buffs[index].buffcost)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("BLOOD_BUY_ASK"), buffs[index].buffcost), UEGlobal.GetString("BLOOD_BUY_TITLE"), RegisterConfirm, index, false, gridcell);
				return;
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_BUY_NOT"));
				return;
			}
			long num = buffs[index].buffcost * UEBloodArenaMan.Cash_Per_Token;
			int num2 = (int)(buffs[index].buffcost - buffcoin) * UEBloodArenaMan.Cash_Per_Token;
			if (hostTreasure.CheckBindCash(num2))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("BLOOD_BUY_ASK2"), num2), UEGlobal.GetString("BLOOD_BUY_TITLE2"), RegisterConfirm, index, true, gridcell);
			}
			else if (hostTreasure.BindCash > 0 && hostTreasure.Cash + hostTreasure.BindCash >= num2 && hostTreasure.BindCash < num2)
			{
				long bindCash = hostTreasure.BindCash;
				long num3 = num2 - bindCash;
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("BLOOD_BUY_ASK3"), bindCash, num3), UEGlobal.GetString("BLOOD_BUY_TITLE2"), RegisterConfirm, index, true, gridcell);
			}
			else if (hostTreasure.BindCash == 0 && hostTreasure.Cash >= num2)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("BLOOD_BUY_ASK4"), num2), UEGlobal.GetString("BLOOD_BUY_TITLE2"), RegisterConfirm, index, true, gridcell);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_BUY_NOT"));
			}
		}
	}

	private void RegisterConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			selectedCell = info3 as DlgVisionBuffCell;
			if (buffs != null && num >= 0 && num < buffs.Count)
			{
				UEC2SCmd.BloodArenaBuffBuy(buffs[num].buffid, (uint)buffs[num].buffcost);
			}
		}
	}

	public void BuffBuyRe(UEGSS2CBloodBuffBuy cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.isSucceed)
		{
			if (selectedCell != null && selectedCell.isCumulative)
			{
				if (selectedCell.BuffLevel_Node != null)
				{
					selectedCell.BuffLevel_Node.gameObject.SetActive(true);
				}
				if (selectedCell.BuffLevelLabel != null)
				{
					int num = selectedCell.bufflevel + 1;
					selectedCell.BuffLevelLabel.text = num.ToString();
				}
			}
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_BUY_SUCCESS"));
			selectedBuffIds.Add(cmd.buffId);
			UpdateCoinLeft(cmd.coinleft);
			isSelected = true;
			SetEnable(false, false);
			if (ReadyButton != null)
			{
				ReadyButton.SetGray(true);
			}
			SetBuffGridViewGrayAndEnable(false);
			UEC2SCmd.BloodArenaPlayerReady();
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_BUY_FAIL"));
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (!isCountingDown)
		{
			return;
		}
		float num = (UETimeUtil.GetMilliSecond() - starttime) / 1000;
		if (num >= countdowntime)
		{
			SetCountDownStart(false);
			UpdateTimeDisplay(0);
			ReadyButtonCallBack();
			DlgMsgBox dialog = UIManager.Instance.GetDialog<DlgMsgBox>();
			if (dialog != null)
			{
				dialog.Close();
			}
		}
		else
		{
			int time = (int)countdowntime - (int)num;
			UpdateTimeDisplay(time);
		}
	}

	private void UpdateTitle(long nextsectoin)
	{
		if (nextsectoin >= 0 && TitleLabel != null)
		{
			TitleLabel.text = string.Format(UEGlobal.GetString("BLOOD_NEXTSECTION"), nextsectoin);
		}
	}

	private void UpdateBattleNumber(long mask)
	{
		if (ButtleSections == null)
		{
			return;
		}
		for (int i = 0; i < ButtleSections.Length; i++)
		{
			if (ButtleSections[i] == null)
			{
				continue;
			}
			long num = 1 << i;
			if ((num & mask) != 0)
			{
				if (!ButtleSections[i].gameObject.activeSelf)
				{
					ButtleSections[i].gameObject.SetActive(true);
				}
			}
			else if (ButtleSections[i].gameObject.activeSelf)
			{
				ButtleSections[i].gameObject.SetActive(false);
			}
		}
	}

	private void UpdateMonsterInfo(UEGSS2CBloodArenaBuffChoose.NPC_Blood_Info[] npc, bool isshow)
	{
		UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
		if (npc == null || NpcNames == null || NpcIcons == null || bloodArenaMan == null || NpcFightValues == null || npc.Length == 0)
		{
			return;
		}
		BLOOD_ARENA_CONFIG bloodArenaConfig = UEBloodArenaMan.GetBloodArenaConfig();
		PVPLADDER_CONFIG pVPLadderConfig = UEDataUtil.GetPVPLadderConfig();
		if (bloodArenaConfig == null || pVPLadderConfig == null || bloodArenaConfig.NPC_tid == null || pVPLadderConfig.dataArray == null)
		{
			return;
		}
		int[] pl_NPC_tid = bloodArenaConfig.pl_NPC_tid;
		int[] blood_NPC_tid = bloodArenaConfig.blood_NPC_tid;
		if (pl_NPC_tid == null || blood_NPC_tid == null)
		{
			return;
		}
		for (int i = 0; i < npc.Length; i++)
		{
			for (int num = npc.Length - 1; num >= i + 1; num--)
			{
				if (npc[num - 1].fight_value < npc[num].fight_value)
				{
					UEGSS2CBloodArenaBuffChoose.NPC_Blood_Info nPC_Blood_Info = npc[num];
					npc[num] = npc[num - 1];
					npc[num - 1] = nPC_Blood_Info;
				}
			}
		}
		int[] array = new int[npc.Length];
		int[] array2 = new int[npc.Length];
		string[] array3 = new string[npc.Length];
		for (int j = 0; j < npc.Length; j++)
		{
			if (npc[j].isplayer)
			{
				array[j] = npc[j].prof;
				array2[j] = npc[j].gender;
				DATA_TYPE dt;
				MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)npc[j].roleid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
				if (mONSTER_CONFIG != null)
				{
					array3[j] = mONSTER_CONFIG.name;
				}
				continue;
			}
			int tid = 0;
			for (int k = 0; k < pl_NPC_tid.Length; k++)
			{
				if (pl_NPC_tid[k] == (int)npc[j].roleid && k >= 0 && k < blood_NPC_tid.Length)
				{
					tid = blood_NPC_tid[k];
				}
			}
			DATA_TYPE dt2;
			MONSTER_CONFIG mONSTER_CONFIG2 = UEGlobal.GetDataMan().GetData((uint)tid, ID_SPACE.ID_SPACE_CONFIG, out dt2) as MONSTER_CONFIG;
			if (mONSTER_CONFIG2 != null)
			{
				array3[j] = mONSTER_CONFIG2.name;
			}
			for (int l = 0; l < pVPLadderConfig.dataArray.Length; l++)
			{
				if (pVPLadderConfig.dataArray[l].shadow_id == (int)npc[j].roleid)
				{
					array2[j] = pVPLadderConfig.dataArray[l].gender;
					array[j] = pVPLadderConfig.dataArray[l].prof;
					break;
				}
			}
		}
		if (NpcNames == null)
		{
			return;
		}
		for (int m = 0; m < NpcNames.Length; m++)
		{
			if (NpcNames[m] != null)
			{
				if (isshow)
				{
					NpcNames[m].gameObject.SetActive(true);
					if (m < npc.Length)
					{
						NpcNames[m].text = array3[m];
					}
					else
					{
						NpcNames[m].text = null;
					}
				}
				else
				{
					NpcNames[m].gameObject.SetActive(false);
				}
			}
			if (m < NpcIcons.Length && NpcIcons[m] != null)
			{
				if (isshow)
				{
					NpcIcons[m].gameObject.SetActive(true);
					if (m < npc.Length)
					{
						UEUITools.SetSpriteName(NpcIcons[m], UEPlayerUtil.GetHeadIcon(array[m], array2[m]));
					}
					else
					{
						NpcIcons[m].gameObject.SetActive(false);
					}
				}
				else
				{
					NpcIcons[m].gameObject.SetActive(false);
				}
			}
			if (m >= NpcFightValues.Length || !(NpcFightValues[m] != null))
			{
				continue;
			}
			if (isshow)
			{
				NpcFightValues[m].gameObject.SetActive(true);
				if (m < npc.Length)
				{
					NpcFightValues[m].text = npc[m].fight_value.ToString();
				}
				else
				{
					NpcFightValues[m].text = null;
				}
			}
			else
			{
				NpcFightValues[m].gameObject.SetActive(false);
			}
		}
	}

	private void UpdateBuffList(UEGSS2CBloodArenaBuffChoose info)
	{
		buffs.Clear();
		if (info != null && info.buff_cumulative != null && info.buff_non_cumulative != null && info.buff_cumulative.Length != 0 && info.buff_non_cumulative.Length != 0)
		{
			List<int> list = new List<int>();
			list.Clear();
			for (int i = 0; i < info.buff_cumulative.Length; i++)
			{
				BuffCostInfo item = new BuffCostInfo
				{
					buffid = info.buff_cumulative[i].id,
					buffcost = info.buff_cumulative[i].price,
					isCumulative = true
				};
				buffs.Add(item);
			}
			for (int j = 0; j < info.buff_non_cumulative.Length; j++)
			{
				BuffCostInfo item2 = new BuffCostInfo
				{
					buffid = info.buff_non_cumulative[j].id,
					buffcost = info.buff_non_cumulative[j].price,
					isCumulative = false
				};
				buffs.Add(item2);
			}
			if (selectedBuffIds == null)
			{
				selectedBuffIds = new List<int>();
			}
			else
			{
				selectedBuffIds.Clear();
			}
		}
	}

	private void UpdateCoinLeft(uint coin)
	{
		buffcoin = coin;
		if (CoinLabel != null)
		{
			CoinLabel.text = buffcoin.ToString();
		}
	}

	private void UpdateTimeLeft(uint time)
	{
		starttime = UETimeUtil.GetMilliSecond();
		countdowntime = time;
	}

	private void UpdateTimeDisplay(int time)
	{
		if (TimeLeftLabel != null)
		{
			TimeLeftLabel.text = time.ToString();
		}
	}

	private void SetCountDownStart(bool isstart)
	{
		isCountingDown = isstart;
	}

	private void ReadyButtonCallBack()
	{
		if (!isSelected)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("BLOOD_BUY_FINISH_ENSURE"), null, FinishBuyConfirm);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_BUY_FINISH"));
		}
	}

	private void FinishBuyConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.BloodArenaPlayerReady();
			SetEnable(false, false);
			SetBuffGridViewGrayAndEnable(false);
			if (ReadyButton != null)
			{
				ReadyButton.SetGray(true);
			}
			isSelected = true;
		}
	}

	private void SetBuffGridViewGrayAndEnable(bool isEnable)
	{
		if (GridView == null)
		{
			return;
		}
		List<DlgGridCell> cellList = GridView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			if (cellList[i] != null)
			{
				DlgVisionBuffCell dlgVisionBuffCell = cellList[i] as DlgVisionBuffCell;
				if (dlgVisionBuffCell != null)
				{
					dlgVisionBuffCell.SetBuyButtonActive(isEnable);
				}
			}
		}
	}
}
