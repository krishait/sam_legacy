using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgRevive : DlgPanel
{
	public DlgButton FreeBtn;

	public DlgButton PayBtn;

	public UILabel TimeLabel;

	public UILabel HpLabel1;

	public UILabel DiamondLabel;

	public UILabel HpLabel2;

	public UILabel TitleLabel;

	public UISprite GoldSprite;

	public UISprite ItemSprite;

	public GameObject NormalNode;

	public GameObject SpecialNode;

	public UILabel LeftTimes_Label;

	public GameObject FreeNode;

	public GameObject PayNode;

	public GameObject NormalFreeParentNode;

	public GameObject OnlyFreeParentNode;

	private string mTitleName;

	private int mValue;

	private int mTimes;

	private int mDelay;

	private const uint ConfID = 2583u;

	private UECounter mCounter;

	private const string IconBlueDiamond = "common_ico_diamond_blue";

	private const string IconGoldDiamond = "common_ico_diamond_gold";

	private bool CanPayUse = true;

	private UECounter mStateCounter;

	public override void OnInit()
	{
		base.OnInit();
		FreeBtn.SetOnClickCallback(OnFreeBtnClick);
		PayBtn.SetOnClickCallback(OnPayBtnClick);
		FreeBtn.SetEnable(false);
		mStateCounter = new UECounter();
		mStateCounter.period = 500u;
		mStateCounter.pause = false;
	}

	public void OnFreeBtnClick()
	{
		if (!CheckCanAutoReborn())
		{
			UERobot robot = UEGlobal.GetRobot();
			if (robot != null && robot.IsRunning())
			{
				robot.SetRun(false);
			}
		}
		UEC2SCmd.UEGSC2SRessurect(1);
	}

	public void OnPayBtnClick()
	{
		if (!CheckCanAutoReborn())
		{
			UERobot robot = UEGlobal.GetRobot();
			if (robot != null && robot.IsRunning())
			{
				robot.SetRun(true);
			}
		}
		UEC2SCmd.UEGSC2SRessurect(0);
	}

	public void SetName(string title)
	{
		mTitleName = title;
		TitleLabel.text = string.Format(UEGlobal.GetString("REVIVE_KILLER"), mTitleName);
	}

	public override void OnHide()
	{
		base.OnHide();
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEGlobal.GetHostPlayer().Revive_Times = mTimes;
			int revive_Delay = 0;
			if ((int)(mCounter.period - mCounter.counter) > 0)
			{
				revive_Delay = (int)((mCounter.period - mCounter.counter) / 1000);
			}
			UEGlobal.GetHostPlayer().Revive_Delay = revive_Delay;
		}
	}

	public void SetTimes(int count, int delay, int instance_reborn_times = 0)
	{
		if (NormalNode != null && SpecialNode != null)
		{
			bool flag = CheckCanAutoReborn();
			NormalNode.SetActive(flag);
			SpecialNode.SetActive(!flag);
		}
		if (count < 1)
		{
			return;
		}
		if (mTitleName == null)
		{
			TitleLabel.text = string.Format(UEGlobal.GetString("REVIVE_DEAD"));
		}
		mTimes = count;
		mDelay = delay;
		DataMan dataMan = ((UEGlobal.GetGame() == null) ? null : UEGlobal.GetDataMan());
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		RESURRECT_TIME_CONFIG rESURRECT_TIME_CONFIG = (RESURRECT_TIME_CONFIG)dataMan.GetData(2583u, ID_SPACE.ID_SPACE_CONFIG, out dt);
		if (dt != DATA_TYPE.DT_RESURRECT_TIME_CONFIG || rESURRECT_TIME_CONFIG == null)
		{
			return;
		}
		if (count > rESURRECT_TIME_CONFIG.ResurrectList.Length)
		{
			count = rESURRECT_TIME_CONFIG.ResurrectList.Length;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		TimeLabel.text = string.Format("({0})", mDelay);
		if (mDelay == 0)
		{
			FreeBtn.SetEnable(true);
		}
		HpLabel1.text = string.Format("{0}({1}%)", (int)((float)hostPlayer.MaxHP * rESURRECT_TIME_CONFIG.resurrect_free_hp_recover), (int)(rESURRECT_TIME_CONFIG.resurrect_free_hp_recover * 100f));
		int itemTotalNum = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum(rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_item_tid);
		if (itemTotalNum >= rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_item_num)
		{
			string text = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetAllItemsByTid(rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_item_tid)[0].Name;
			DiamondLabel.text = string.Format("{0}", rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_item_num);
			DATA_TYPE dt2;
			DATA_ESSENCE dATA_ESSENCE = UEGlobal.GetDataMan().GetData(rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_item_tid, ID_SPACE.ID_SPACE_ESSENCE, out dt2) as DATA_ESSENCE;
			UEUITools.SetSpriteName(ItemSprite, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
			CanPayUse = true;
			ItemSprite.gameObject.SetActive(true);
			GoldSprite.gameObject.SetActive(false);
		}
		else
		{
			ItemSprite.gameObject.SetActive(false);
			GoldSprite.gameObject.SetActive(true);
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				return;
			}
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_cash_price, ref unbindcost))
			{
				CanPayUse = true;
				if (hostTreasure.BindCash >= rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_cash_price)
				{
					GoldSprite.spriteName = "common_ico_diamond_blue";
				}
				else
				{
					GoldSprite.spriteName = "common_ico_diamond_gold";
				}
				DiamondLabel.color = Color.white;
			}
			else
			{
				GoldSprite.spriteName = "common_ico_diamond_gold";
				DiamondLabel.color = Color.red;
				CanPayUse = false;
			}
			DiamondLabel.text = string.Format("{0}", rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_cash_price);
		}
		bool flag2 = false;
		if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null)
		{
			DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig(UEGlobal.GetDungeon().CurTemplID);
			if (dungeonConfig != null && dungeonConfig.reborn_times_max <= 0)
			{
				flag2 = true;
				CanPayUse = false;
			}
		}
		if (UEGlobal.GetCampBattleMan() != null && UEGlobal.GetCampBattleMan().IsInCampBattleMap())
		{
			flag2 = true;
			CanPayUse = false;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			flag2 = true;
			CanPayUse = false;
		}
		if (FreeNode != null && PayNode != null && NormalFreeParentNode != null && OnlyFreeParentNode != null)
		{
			PayNode.SetActive(!flag2);
			if (flag2)
			{
				FreeNode.transform.position = OnlyFreeParentNode.transform.position;
			}
			else
			{
				FreeNode.transform.position = NormalFreeParentNode.transform.position;
			}
		}
		if (!flag2)
		{
			if (UEPlayerUtil.IsHostInInstance() && UEGlobal.GetDungeon() != null)
			{
				UEDungeon dungeon = UEGlobal.GetDungeon();
				DYNAMIC_INSTANCE_CONFIG dungeonConfig2 = UEDataUtil.GetDungeonConfig(dungeon.CurTemplID);
				if (dungeonConfig2 != null)
				{
					int num = dungeonConfig2.reborn_times_max - instance_reborn_times;
					if (num <= 0)
					{
						num = 0;
						CanPayUse = false;
					}
					if (LeftTimes_Label != null)
					{
						LeftTimes_Label.text = string.Format(UEGlobal.GetString("REVIVE_TIMES"), num.ToString());
					}
				}
				else if (LeftTimes_Label != null)
				{
					LeftTimes_Label.text = null;
				}
			}
			else if (LeftTimes_Label != null)
			{
				LeftTimes_Label.text = null;
			}
			if (CanPayUse)
			{
				PayBtn.SetEnable(true, false);
			}
			else
			{
				PayBtn.SetEnable(false);
			}
		}
		float resurrect_hp_recover = rESURRECT_TIME_CONFIG.ResurrectList[count - 1].resurrect_hp_recover;
		int num2 = UEMathUtil.FloatToInt((float)hostPlayer.MaxHP * resurrect_hp_recover);
		float num3 = (float)Math.Round((resurrect_hp_recover + 2E-05f) * 100f, 1);
		HpLabel2.text = string.Format("{0}({1}%)", num2, num3);
		mCounter = new UECounter();
		mCounter.period = (uint)(mDelay * 1000);
		mCounter.Reset();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mStateCounter != null && mStateCounter.IncCounter(UEGlobal.GetTickTime()))
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && !hostPlayer.IsDead())
			{
				Close();
			}
			else
			{
				mStateCounter.Reset();
			}
		}
		if (mCounter == null)
		{
			return;
		}
		if (!mCounter.IsFull())
		{
			mCounter.IncCounter(UEGlobal.GetTickTime());
			int num = (int)((mCounter.period - mCounter.counter) / 1000);
			TimeLabel.text = string.Format("({0})", num);
			if (num <= -1)
			{
				FreeBtn.SetEnable(true);
			}
		}
		else
		{
			FreeBtn.SetEnable(true);
			TimeLabel.text = string.Format("(0)");
			if (UEGlobal.GetConfig().GameSet.autoReborn && CheckCanAutoReborn())
			{
				FreeBtn.SimulateClick();
			}
		}
	}

	private bool CheckCanAutoReborn()
	{
		UERobot robot = UEGlobal.GetRobot();
		if (robot == null || !robot.IsRunning())
		{
			return false;
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return false;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return false;
		}
		if (specialIDConfig.use_LeagueWar_ForbidAutoreborn > 0 && hostPlayer.IsInLeagueWarState())
		{
			return false;
		}
		if (specialIDConfig.use_CampBattle_ForbidAutoreborn > 0)
		{
			UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
			if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
			{
				return false;
			}
		}
		if (specialIDConfig.use_SpecialArean_ForbidAutoreborn > 0)
		{
			List<UIDataAutoReBornForbid> lstAutoReborn = UIDataUtil.GetLstAutoReborn();
			if (lstAutoReborn != null)
			{
				for (int i = 0; i < lstAutoReborn.Count; i++)
				{
					if (lstAutoReborn[i].InstanceId == UEGlobal.GetCurWorld().InstanceID)
					{
						Vector3 vector = new Vector3(lstAutoReborn[i].x, lstAutoReborn[i].y, lstAutoReborn[i].z);
						if (UEMathUtil.MagnitudeH(vector - hostPlayer.GetPos()) < lstAutoReborn[i].Distance)
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}
}
