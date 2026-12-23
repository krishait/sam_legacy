using System.Collections.Generic;
using UEEngine;
using UEWelfare;
using UnityEngine;

public class DlgWelfareBtn : DlgChild
{
	private enum SpecialPushPriority
	{
		WHATS_NEW = -30,
		WELFARE_PACKAGE = -20,
		WELFARE_SEVEN_DAY = -10,
		NONE = 0
	}

	private class ButtonIndex
	{
		public DlgButton button;

		public int index;
	}

	public int ShowBtnNumWithBuff = 2;

	public DlgButton WelfarePushBtn;

	public DlgButton WelfareExtraBtn;

	public DlgButton WelfareSevenDaysBtn;

	public DlgButton WelfareWonderfulBtn;

	public DlgButton LotteryBtn;

	public DlgButton LuckyWheelBtn;

	public float[] XPosition;

	public UILabel WelfareName;

	public UILabel WelfareExtraName;

	private UEWelfareBase mPushWelfare;

	private UEWelfareBase mExtraPushWelfare;

	private List<ButtonIndex> welfareButtonPostions = new List<ButtonIndex>();

	private List<float> buttonXpostion = new List<float>();

	private UECounter mSlowTickCounter;

	private const int SLOW_TICK_FRAME_INTERNAL = 2000;

	// "Site bonuses" (SiteBonus.cs): a copy of the Lucky wheel button made at runtime, with another picture in the frame.
	private DlgButton mSiteBonusBtn;

	public override void OnInit()
	{
		base.OnInit();
		mSlowTickCounter = new UECounter();
		mSlowTickCounter.period = 2000u;
		List<DlgButton> list = new List<DlgButton>();
		if (WelfarePushBtn != null)
		{
			WelfarePushBtn.SetOnClickCallback(WelfareFirstChargeBtnOnClick);
			WelfarePushBtn.Show(true);
			list.Add(WelfarePushBtn);
		}
		if (WelfareExtraBtn != null)
		{
			WelfareExtraBtn.SetOnClickCallback(WelfareExtraBtnOnClick);
			WelfareExtraBtn.Show(true);
			list.Add(WelfareExtraBtn);
		}
		if (WelfareSevenDaysBtn != null)
		{
			WelfareSevenDaysBtn.SetOnClickCallback(WelfareSevenDaysBtnOnClick);
			WelfareSevenDaysBtn.Show(true);
			list.Add(WelfareSevenDaysBtn);
		}
		if (WelfareWonderfulBtn != null)
		{
			if (UEGlobal.GetWelfareMan().IsHaveNormalActivitysInDate(WelfareShowType.WELFARE_WONDERFUL))
			{
				WelfareWonderfulBtn.SetOnClickCallback(WelfareWonderfulBtnOnClick);
				WelfareWonderfulBtn.Show(true);
				list.Add(WelfareWonderfulBtn);
			}
			else
			{
				WelfareWonderfulBtn.Show(false);
			}
		}
		if (LotteryBtn != null)
		{
			LotteryBtn.SetOnClickCallback(LotteryBtnOnClick);
			LotteryBtn.Show(true);
			list.Add(LotteryBtn);
		}
		if (LuckyWheelBtn != null)
		{
			LuckyWheelBtn.SetOnClickCallback(LuckyWheelBtnOnClick);
			LuckyWheelBtn.Show(true);
			list.Add(LuckyWheelBtn);
		}
		mSiteBonusBtn = CreateSiteBonusButton((LuckyWheelBtn != null) ? LuckyWheelBtn : LotteryBtn, (LuckyWheelBtn != null) ? LotteryBtn : null, list);
		list.Sort(SortByPosition);
		buttonXpostion.Clear();
		welfareButtonPostions.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			ButtonIndex buttonIndex = new ButtonIndex();
			buttonIndex.button = list[i];
			buttonIndex.index = i;
			welfareButtonPostions.Add(buttonIndex);
			buttonXpostion.Add(list[i].transform.localPosition.x);
		}
		ExtendXPositions(list.Count);
		SiteBonus.EnsurePolling();
		CheckPushWelfare();
	}

	// The prefab has slots only for its own buttons: add more with the same step.
	private void ExtendXPositions(int count)
	{
		if (XPosition == null || XPosition.Length < 2 || XPosition.Length >= count)
		{
			return;
		}
		float step = XPosition[XPosition.Length - 1] - XPosition[XPosition.Length - 2];
		float[] array = new float[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = (i < XPosition.Length) ? XPosition[i] : (XPosition[XPosition.Length - 1] + step * (i - XPosition.Length + 1));
		}
		XPosition = array;
	}

	private DlgButton CreateSiteBonusButton(DlgButton template, DlgButton other, List<DlgButton> list)
	{
		if (template == null)
		{
			return null;
		}
		try
		{
			// OnInit can run again for the same panel: remove the copy made last time.
			Transform parent = template.transform.parent;
			if (parent != null)
			{
				for (int i = parent.childCount - 1; i >= 0; i--)
				{
					Transform child = parent.GetChild(i);
					if (child.name == "SiteBonusBtn")
					{
						child.gameObject.SetActive(false);
						UnityEngine.Object.Destroy(child.gameObject);
					}
				}
			}
			GameObject go = UnityEngine.Object.Instantiate(template.gameObject, parent, false);
			go.name = "SiteBonusBtn";
			go.SetActive(true);
			// Red point copied from the template (if it was on) and per-language text components.
			foreach (Transform child in go.GetComponentsInChildren<Transform>(true))
			{
				if (child != go.transform && child.name == "RedPointNode")
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
			}
			foreach (UILocalize item in go.GetComponentsInChildren<UILocalize>(true))
			{
				UnityEngine.Object.Destroy(item);
			}
			UILabel label = go.GetComponentInChildren<UILabel>(true);
			if (label != null)
			{
				label.text = LoginScreenText.Get(LoginScreenText.SITE_BONUS);
			}
			// Icon = two atlas sprites: the frame (same on every button) and the picture in the centre.
			// The picture is the sprite that the other welfare button does not have; it gets SiteBonus.ICON_SPRITE.
			HashSet<string> shared = new HashSet<string>();
			if (other != null)
			{
				foreach (UISprite sprite in other.GetComponentsInChildren<UISprite>(true))
				{
					shared.Add(sprite.spriteName);
				}
			}
			foreach (UISprite sprite2 in go.GetComponentsInChildren<UISprite>(true))
			{
				if (other == null || shared.Contains(sprite2.spriteName))
				{
					continue;
				}
				UIAtlas atlas = FindAtlasWith(go, SiteBonus.ICON_SPRITE);
				if (atlas != null)
				{
					if (sprite2.atlas != atlas)
					{
						sprite2.atlas = atlas;
					}
					sprite2.spriteName = SiteBonus.ICON_SPRITE;
					sprite2.MakePixelPerfect();
				}
				else
				{
					UELogMan.LogError("SiteBonusBtn: sprite " + SiteBonus.ICON_SPRITE + " not found in the button atlases");
				}
			}
			// Effects that belong to the template (spinning wheel and so on).
			foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>(true))
			{
				ps.gameObject.SetActive(false);
			}
			DlgButton button = go.GetComponent<DlgButton>();
			if (button == null)
			{
				UnityEngine.Object.Destroy(go);
				return null;
			}
			button.SetOnClickCallback(SiteBonusBtnOnClick);
			button.Show(true);
			list.Add(button);
			return button;
		}
		catch (System.Exception e)
		{
			UELogMan.LogError("SiteBonusBtn: " + e);
			return null;
		}
	}

	private static UIAtlas FindAtlasWith(GameObject root, string spriteName)
	{
		foreach (UISprite sprite in root.GetComponentsInChildren<UISprite>(true))
		{
			if (sprite.atlas != null && sprite.atlas.GetSprite(spriteName) != null)
			{
				return sprite.atlas;
			}
		}
		return null;
	}

	private void SiteBonusBtnOnClick()
	{
		SiteBonus.Open();
	}

	private int SortByPosition(DlgButton a, DlgButton b)
	{
		if (a == null || b == null)
		{
			return 0;
		}
		if (a.IsShow() && !b.IsShow())
		{
			return -1;
		}
		if (b.IsShow() && !a.IsShow())
		{
			return 1;
		}
		return (!(a.transform.localPosition.x < b.transform.localPosition.x)) ? 1 : (-1);
	}

	private int SortByShow(ButtonIndex a, ButtonIndex b)
	{
		if (a.button.IsShow() && !b.button.IsShow())
		{
			return -1;
		}
		if (b.button.IsShow() && !a.button.IsShow())
		{
			return 1;
		}
		return (a.index >= b.index) ? 1 : (-1);
	}

	private void SetButtonPosition()
	{
		if (welfareButtonPostions == null || buttonXpostion == null)
		{
			return;
		}
		welfareButtonPostions.Sort(SortByShow);
		for (int i = 0; i < welfareButtonPostions.Count; i++)
		{
			if (buttonXpostion.Count > i)
			{
				welfareButtonPostions[i].button.transform.localPosition = new Vector3(XPosition[i], welfareButtonPostions[i].button.transform.localPosition.y, welfareButtonPostions[i].button.transform.localPosition.z);
			}
		}
	}

	public void SetButtonShow()
	{
		DlgHostPlayerBuff dialog = UEGlobal.GetUIMan().GetDialog<DlgHostPlayerBuff>();
		if (welfareButtonPostions == null)
		{
			return;
		}
		for (int i = 0; i < welfareButtonPostions.Count; i++)
		{
			if (i >= ShowBtnNumWithBuff && dialog != null && !dialog.isEmpty())
			{
				welfareButtonPostions[i].button.Show(false);
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UEUITools.ResetTween(this, 0, true);
		UEUITools.PlayTween(this, 0);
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
				CheckPushWelfare();
			}
		}
	}

	public void CheckPushWelfare()
	{
		if (UEGlobal.GetWelfareMan() == null)
		{
			return;
		}
		if (WelfarePushBtn != null && UEGlobal.GetWelfareMan() != null)
		{
			mPushWelfare = UEGlobal.GetWelfareMan().GetCurPushActivity();
			if (mPushWelfare != null)
			{
				WelfarePushBtn.Show(true);
				if (WelfareName != null)
				{
					WelfareName.text = mPushWelfare.GetPushName();
				}
			}
			else
			{
				WelfarePushBtn.Show(false);
			}
			DlgWelfareCell.HandleWelfareRedPoint(mPushWelfare, WelfarePushBtn);
		}
		if (WelfareExtraBtn != null && UEGlobal.GetWelfareMan() != null)
		{
			mExtraPushWelfare = UEGlobal.GetWelfareMan().GetCurPushActivity_negtive_priority();
			if (mExtraPushWelfare == null)
			{
				SpecialPushPriority specialPushPriority = MaxAvailablePriority();
				if (specialPushPriority == SpecialPushPriority.NONE)
				{
					WelfareExtraBtn.Show(false);
				}
				else
				{
					WelfareExtraBtn.Show(true);
					switch (specialPushPriority)
					{
					case SpecialPushPriority.WELFARE_SEVEN_DAY:
						WelfareExtraBtn.SetOnClickCallback(WelfareSevenDaysBtnOnClick);
						if (WelfareExtraName != null)
						{
							WelfareExtraName.text = UEGlobal.GetString("WELFARE_SEVEN_DAY");
						}
						DlgWelfareCell.HandleWelfareRedPoint(mExtraPushWelfare, WelfareExtraBtn);
						break;
					case SpecialPushPriority.WELFARE_PACKAGE:
						WelfareExtraBtn.SetOnClickCallback(WelfarePackageBtnOnClick);
						if (WelfareExtraName != null)
						{
							WelfareExtraName.text = UEGlobal.GetString("WELFARE_PACKAGE");
						}
						break;
					case SpecialPushPriority.WHATS_NEW:
						if (UEDistrictConf.Is3rdPartyWhatsNew())
						{
							WelfareExtraBtn.SetOnClickCallback(LineInGameNoticeBtnOnClick);
						}
						else
						{
							WelfareExtraBtn.SetOnClickCallback(LatestGameOnClick);
						}
						if (WelfareExtraName != null)
						{
							WelfareExtraName.text = UEGlobal.GetString("WHATS_NEW");
						}
						break;
					}
				}
			}
			else if (mExtraPushWelfare != null)
			{
				WelfareExtraBtn.Show(true);
				SpecialPushPriority specialPushPriority2 = MaxAvailablePriority();
				if (specialPushPriority2 == SpecialPushPriority.NONE)
				{
					WelfareExtraBtn.SetOnClickCallback(WelfareExtraBtnOnClick);
					if (WelfareExtraName != null)
					{
						WelfareExtraName.text = mExtraPushWelfare.GetPushName();
					}
					DlgWelfareCell.HandleWelfareRedPoint(mExtraPushWelfare, WelfareExtraBtn);
				}
				else if ((int)specialPushPriority2 <= mExtraPushWelfare.GetPushPriority())
				{
					WelfareExtraBtn.SetOnClickCallback(WelfareExtraBtnOnClick);
					if (WelfareExtraName != null)
					{
						WelfareExtraName.text = mExtraPushWelfare.GetPushName();
					}
					DlgWelfareCell.HandleWelfareRedPoint(mExtraPushWelfare, WelfareExtraBtn);
				}
				else if ((int)specialPushPriority2 > mExtraPushWelfare.GetPushPriority())
				{
					switch (specialPushPriority2)
					{
					case SpecialPushPriority.WELFARE_PACKAGE:
						WelfareExtraBtn.SetOnClickCallback(WelfarePackageBtnOnClick);
						if (WelfareExtraName != null)
						{
							WelfareExtraName.text = UEGlobal.GetString("WELFARE_PACKAGE");
						}
						break;
					case SpecialPushPriority.WHATS_NEW:
						if (UEDistrictConf.Is3rdPartyWhatsNew())
						{
							WelfareExtraBtn.SetOnClickCallback(LineInGameNoticeBtnOnClick);
						}
						else
						{
							WelfareExtraBtn.SetOnClickCallback(LatestGameOnClick);
						}
						if (WelfareExtraName != null)
						{
							WelfareExtraName.text = UEGlobal.GetString("WHATS_NEW");
						}
						break;
					}
				}
			}
		}
		if (WelfareSevenDaysBtn != null && UEGlobal.GetWelfareMan() != null)
		{
			UEWelfareActivity sevenDayActivity = UEGlobal.GetWelfareMan().GetSevenDayActivity();
			if (sevenDayActivity != null && sevenDayActivity.MeetPushCondition())
			{
				WelfareSevenDaysBtn.Show(true);
			}
			else
			{
				WelfareSevenDaysBtn.Show(false);
			}
		}
		if (LuckyWheelBtn != null && UEGlobal.GetWelfareMan() != null)
		{
			UEWelfareLuckyWheel uEWelfareLuckyWheel = UEGlobal.GetWelfareMan().GetWelfareByType(WelfareType.WELFARE_LUCKYWHEEL) as UEWelfareLuckyWheel;
			if (uEWelfareLuckyWheel != null && uEWelfareLuckyWheel.GetState() != UEWelfareBase.ActivityState.OutofDate)
			{
				LuckyWheelBtn.Show(true);
				LuckyWheelBtn.ShowRedPoint(uEWelfareLuckyWheel.CanDivination(false));
			}
			else
			{
				LuckyWheelBtn.Show(false);
			}
		}
		if (LotteryBtn != null && UEGlobal.GetLottery() != null)
		{
			LotteryBtn.ShowRedPoint(UEGlobal.GetLottery().CanFreeLottery());
		}
		if (mSiteBonusBtn != null)
		{
			bool hasSite = SiteBonus.HasCredentials();
			mSiteBonusBtn.Show(hasSite);
			if (hasSite)
			{
				mSiteBonusBtn.ShowRedPoint(SiteBonus.Count > 0);
			}
		}
		SetButtonPosition();
	}

	private void LatestGameOnClick()
	{
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			DlgWhatsNewMain dlgWhatsNewMain = UEGlobal.GetUIMan().OpenDialog<DlgWhatsNewMain>();
		}
	}

	private void WelfareWonderfulBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgWelfareWonderfulMain>();
		}
	}

	private void WelfareSevenDaysBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgWelfareSevenDays>();
		}
	}

	private void WelfareFirstChargeBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID"));
		}
		else
		{
			if (mPushWelfare == null)
			{
				return;
			}
			WelfareShowType welfareShowType = mPushWelfare.GetWelfareShowType();
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				if (welfareShowType == WelfareShowType.WELFARE_RECHARGE)
				{
					dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE_RECHARE, mPushWelfare as UEWelfareActivity);
				}
				else
				{
					dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE, mPushWelfare as UEWelfareActivity);
				}
				DlgWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
				if (dialog != null)
				{
					dialog.SelectActivity(mPushWelfare.GetID());
				}
			}
		}
	}

	private void LotteryBtnOnClick()
	{
		DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
		if (dlgLottery != null)
		{
			dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.LUCK);
		}
	}

	private void LuckyWheelBtnOnClick()
	{
		DlgWelfareLuckyWheel dlgWelfareLuckyWheel = UEGlobal.GetUIMan().OpenDialog<DlgWelfareLuckyWheel>();
	}

	private void LineInGameNoticeBtnOnClick()
	{
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		welfareButtonPostions = null;
		buttonXpostion = null;
	}

	private void WelfarePackageBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgWelfarePackage dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfarePackage>();
		if (dialog == null || !dialog.IsShow())
		{
			UEGlobal.GetUIMan().OpenDialog<DlgWelfarePackage>();
		}
		else
		{
			UEGlobal.GetUIMan().CloseDialog<DlgWelfarePackage>();
		}
	}

	private void WelfareExtraBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (UEGlobal.GetBloodArenaMan().IsInBloodArenaInstance())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("BLOOD_FORBID"));
		}
		else
		{
			if (mExtraPushWelfare == null)
			{
				return;
			}
			WelfareShowType welfareShowType = mExtraPushWelfare.GetWelfareShowType();
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				if (welfareShowType == WelfareShowType.WELFARE_RECHARGE)
				{
					dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE_RECHARE, mExtraPushWelfare as UEWelfareActivity);
				}
				else
				{
					dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.WELFARE, mExtraPushWelfare as UEWelfareActivity);
				}
				DlgWelfare dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfare>();
				if (dialog != null)
				{
					dialog.SelectActivity(mExtraPushWelfare.GetID());
				}
			}
		}
	}

	private SpecialPushPriority MaxAvailablePriority()
	{
		if (UEGlobal.GetWelfareMan() != null)
		{
			UEWelfareBase[] welfarePackage = UEGlobal.GetWelfareMan().GetWelfarePackage();
			if (welfarePackage != null && welfarePackage.Length > 0 && !UEGlobal.IsServerCentral())
			{
				return SpecialPushPriority.WELFARE_PACKAGE;
			}
		}
		if (UEGlobal.GetLatestGame() != null && (UEDistrictConf.Is3rdPartyWhatsNew() || UEGlobal.GetLatestGame().DoesAllNewsDisplay()))
		{
			return SpecialPushPriority.WHATS_NEW;
		}
		return SpecialPushPriority.NONE;
	}
}
