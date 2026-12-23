using System;
using UnityEngine;

public class DlgServantCell : DlgGridCell
{
	[Serializable]
	public class CellStateSetting
	{
		public UIWidget[] widgets;

		public bool IgnoreColorIfGray = true;

		public Color SlotLocked;

		public Color SlotUnlocked;

		public Color ServantInactive;

		public Color ServantActive;

		public Color ServantSummon;

		public void SetSlotLocked(bool isLocked)
		{
			SetColor((!isLocked) ? SlotUnlocked : SlotLocked);
		}

		public void SetServantAactive(bool active)
		{
			SetColor((!active) ? ServantInactive : ServantActive);
		}

		public void SetServantSummon(bool summon)
		{
			if (summon)
			{
				SetColor(ServantSummon);
			}
			else
			{
				SetColor(ServantActive);
			}
		}

		private void SetColor(Color color)
		{
			if (widgets == null || widgets.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < widgets.Length; i++)
			{
				if (widgets[i] != null && (!widgets[i].IsGray() || !IgnoreColorIfGray))
				{
					widgets[i].color = color;
				}
			}
		}
	}

	[Serializable]
	public class StarSetting
	{
		[Serializable]
		public class Star
		{
			public GameObject[] activeObjs;
		}

		public GameObject[] allObjs;

		public Star[] stars;

		public void SetStatNum(int starNum)
		{
			int num = starNum - 1;
			if (stars != null && num >= 0 && num < stars.Length)
			{
				if (stars[num] == null || stars[num].activeObjs == null)
				{
					return;
				}
				GameObject[] activeObjs = stars[num].activeObjs;
				if (allObjs == null)
				{
					return;
				}
				for (int i = 0; i < allObjs.Length; i++)
				{
					bool flag = false;
					for (int j = 0; j < activeObjs.Length; j++)
					{
						if (activeObjs[j] == allObjs[i])
						{
							flag = true;
							break;
						}
					}
					if (allObjs[i] != null)
					{
						if (flag)
						{
							allObjs[i].SetActive(true);
						}
						else
						{
							allObjs[i].SetActive(false);
						}
					}
				}
			}
			else
			{
				if (allObjs == null)
				{
					return;
				}
				for (int k = 0; k < allObjs.Length; k++)
				{
					if (allObjs[k] != null)
					{
						allObjs[k].SetActive(false);
					}
				}
			}
		}
	}

	public UISprite Icon;

	public UILabel Name;

	public UILabel LvLabel;

	public GameObject Lock;

	public UILabel UnlockLv;

	public GameObject Unfight;

	public StarSetting Stars;

	public GameObject InBattleObj;

	public GameObject InactivedObj;

	public DlgContainer ItemRoot;

	public GameObject AddObj;

	public UISlider ExpProgress;

	public UILabel ExpProgressLabel;

	public UISprite StarLevelBg;

	public UILabel FightPowerLabel;

	public UEHostServant.ServantItem Item;

	public bool IsLocked;

	public CellStateSetting ColorSetting;

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 2000;

	private int mShowLevel = -1;

	private int mShowStar = -1;

	private bool mIsShowGray;

	private bool mIsSetGray;

	public virtual void Init(UEHostServant.ServantItem item, bool isLocked = false)
	{
		Item = item;
		IsLocked = isLocked;
		if (Unfight != null)
		{
			Unfight.SetActive(false);
		}
		if (UnlockLv != null && UEGlobal.GetHostServant() != null)
		{
			UnlockLv.gameObject.SetActive(isLocked);
			UnlockLv.text = UIUtility.GetLevelText(UEGlobal.GetHostServant().GetUnlockSummonLocationRequireLevel(base.Index));
			UnlockLv.color = UIUtility.GetLevelTextColor(UEGlobal.GetHostServant().GetUnlockSummonLocationRequireLevel(base.Index));
			if (isLocked && base.Index == UEGlobal.GetHostServant().SummonLocationNum)
			{
				ShowRedPoint(UEGlobal.GetHostServant().CanShowSlotRedPoint());
			}
			else
			{
				ShowRedPoint(false);
			}
		}
		if (Lock != null)
		{
			Lock.SetActive(isLocked);
			ColorSetting.SetSlotLocked(isLocked);
		}
		if (item == null)
		{
			if (ItemRoot != null)
			{
				ItemRoot.Hide();
			}
			ShowStarNum(0);
			if (!isLocked && Unfight != null)
			{
				Unfight.SetActive(true);
			}
			if (FightPowerLabel != null)
			{
				FightPowerLabel.text = string.Empty;
			}
		}
		else
		{
			if (ItemRoot != null)
			{
				ItemRoot.Show();
			}
			SetItemContent();
		}
		if (AddObj != null)
		{
			AddObj.gameObject.SetActive(IsEmptySlot());
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 2000u;
	}

	public bool IsEmptySlot()
	{
		return !IsLocked && Item == null;
	}

	public virtual void SetItemContent()
	{
		if (Item == null)
		{
			return;
		}
		if (mIsSetGray)
		{
			SetGray(mIsShowGray);
		}
		else
		{
			SetGray(!Item.Actived);
		}
		ShowLevel((mShowLevel <= 0) ? Item.Level : mShowLevel);
		if (Icon != null)
		{
			string icon = Item.GetIcon();
			if (!string.IsNullOrEmpty(icon))
			{
				Icon.gameObject.SetActive(true);
				UEUITools.SetSpriteName(Icon, icon);
			}
			else
			{
				Icon.gameObject.SetActive(false);
			}
			UEUITools.SnapSprite(Icon);
		}
		if (Name != null)
		{
			Name.text = Item.GetName();
			UIUtility.AppendDebugID(Name, Item.BaseConf.id);
		}
		ShowStarNum((mShowStar <= 0) ? Item.GetShowStarNum() : mShowStar);
		if (InactivedObj != null)
		{
			InactivedObj.SetActive(!Item.Actived);
		}
		if (InBattleObj != null)
		{
			InBattleObj.SetActive(Item.IsSummoned());
		}
		ColorSetting.SetServantAactive(Item.Actived);
		if (Item.Actived)
		{
			ColorSetting.SetServantSummon(Item.IsSummoned());
			if (ExpProgress != null)
			{
				ExpProgress.value = (float)Item.Exp / (float)Item.GetMaxLevelExp();
			}
			if (ExpProgressLabel != null)
			{
				ExpProgressLabel.text = UIUtility.GetProgressText(Item.Exp, Item.GetMaxLevelExp());
			}
		}
		if (FightPowerLabel != null)
		{
			FightPowerLabel.text = Item.FightPower.ToString();
		}
	}

	protected virtual void CheckRedPoint()
	{
		if (Item != null)
		{
			if (Item.Actived && base.ParentPanel is DlgServantMain)
			{
				ShowRedPoint(Item.CanShowUpgradeRedPoint());
			}
			else
			{
				ShowRedPoint(false);
			}
		}
	}

	public string GetStarLevelBgName(int starNum)
	{
		if (starNum >= 0 && starNum <= 2)
		{
			return "servant_headiIco_bg_1";
		}
		switch (starNum)
		{
		case 3:
			return "servant_headiIco_bg_2";
		case 4:
			return "servant_headiIco_bg_3";
		case 5:
			return "servant_headiIco_bg_4";
		default:
			return string.Empty;
		}
	}

	public bool IsSummoned()
	{
		return Item != null && Item.IsSummoned();
	}

	public void SetLevel(int Lv)
	{
		mShowLevel = ((Lv <= 0) ? 1 : Lv);
		ShowLevel(mShowLevel);
	}

	private void ShowLevel(int Lv)
	{
		if (LvLabel != null)
		{
			LvLabel.text = UIUtility.GetLevelText(Lv);
		}
	}

	public void SetShowGray(bool isGray)
	{
		mIsSetGray = true;
		mIsShowGray = isGray;
	}

	private void ShowStarNum(int starNum)
	{
		if (Stars != null)
		{
			Stars.SetStatNum(starNum);
		}
		if (StarLevelBg == null)
		{
			StarLevelBg = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "BgLight");
		}
		if (StarLevelBg != null && Item != null)
		{
			UEUITools.SetSpriteName(StarLevelBg, GetStarLevelBgName(Item.GetShowStarNum()));
		}
	}

	public void SetStarNum(int starNum)
	{
		mShowStar = starNum;
		ShowStarNum(mShowStar);
	}

	public new Vector3 GetCenterPos()
	{
		if (Icon != null)
		{
			return Icon.transform.position;
		}
		return Vector3.zero;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mSlowTickCounter != null)
		{
			mSlowTickCounter.IncCounter((uint)(Time.deltaTime * 1000f));
			if (mSlowTickCounter.IsFull())
			{
				mSlowTickCounter.Reset();
				SetItemContent();
			}
		}
		CheckRedPoint();
	}
}
