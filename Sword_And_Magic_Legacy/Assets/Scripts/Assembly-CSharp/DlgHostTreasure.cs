using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgHostTreasure : DlgChild
{
	public int GoldFlashTweenID = -2;

	public const uint FRESH_DELTA_TIME = 1000u;

	public DlgButton ButtonCashAdd;

	public DlgButton ButtonBindCashAdd;

	public DlgButton ButtonMoneyAdd;

	public DlgButton ButtonVitalAdd;

	public UILabel LabelCash;

	public UILabel LabelBindCash;

	public UILabel LabelMoney;

	public UILabel LabelVital;

	public UILabel ReputaionLabel;

	public DlgButton ReputaionBtn;

	public GameObject FullStrength;

	private const int VitalGroupId = 4;

	private UECounter mCntFreshInfo;

	private bool isOncePlay = true;

	// Site coins (SiteBonus.Coins): a copy of the diamonds item made at runtime, "+" opens the site top-up page.
	private const string SITE_COINS_NAME = "SiteCoinsItem";

	private GameObject mSiteCoinsItem;

	private UILabel mSiteCoinsLabel;

	// currency items the copy is placed by (anchors can move them after OnInit)
	private Transform[] mCurrencyItems;

	private bool mSiteCoinsRight;

	private float mSiteCoinsStep;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 1000u;
		mCntFreshInfo.Reset();
		UEUITools.ResetTween(base.gameObject, 4, true, true);
		isOncePlay = true;
		if (ButtonCashAdd != null)
		{
			ButtonCashAdd.SetOnClickCallback(CashAddOnClick);
		}
		if (ButtonBindCashAdd != null)
		{
			ButtonBindCashAdd.SetOnClickCallback(BindCashAddOnClick);
		}
		if (ButtonMoneyAdd != null)
		{
			ButtonMoneyAdd.SetOnClickCallback(MoneyAddOnClick);
		}
		if (ButtonVitalAdd != null)
		{
			ButtonVitalAdd.SetOnClickCallback(VitalAddOnClick);
		}
		if (ReputaionBtn != null)
		{
			ReputaionBtn.SetOnClickCallback(ReputaionBtnOnClick);
		}
		CreateSiteCoinsItem();
		SiteBonus.EnsurePolling();
		Refresh();
	}

	private void CreateSiteCoinsItem()
	{
		mSiteCoinsItem = null;
		mSiteCoinsLabel = null;
		mCurrencyItems = null;
		try
		{
			if (LabelCash == null || ButtonCashAdd == null)
			{
				return;
			}
			Transform root = base.transform;
			Transform cash = CommonParent(LabelCash.transform, ButtonCashAdd.transform);
			Transform money = (LabelMoney != null && ButtonMoneyAdd != null) ? CommonParent(LabelMoney.transform, ButtonMoneyAdd.transform) : null;
			Transform bind = (LabelBindCash != null && ButtonBindCashAdd != null) ? CommonParent(LabelBindCash.transform, ButtonBindCashAdd.transform) : null;
			Transform vital = (LabelVital != null && ButtonVitalAdd != null) ? CommonParent(LabelVital.transform, ButtonVitalAdd.transform) : null;
			if (cash == null || GroupContains(cash, money) || GroupContains(cash, bind) || GroupContains(cash, vital))
			{
				UELogMan.LogError("SiteCoins: the diamonds item has no own node, site coins are not shown here");
				return;
			}
			// Only where the bar holds several currency buttons (main menu): the copy goes right of the last one.
			// In the top-up window (DlgChargeMain) the bar is one hidden diamonds button: no site coins there.
			bool single = cash == root;
			Transform parent = cash.parent;
			if (single || parent == null)
			{
				return;
			}
			// OnInit can run again for the same bar: remove the old copy first.
			foreach (Transform old in (single ? parent : root).GetComponentsInChildren<Transform>(true))
			{
				if (old != null && old.name == SITE_COINS_NAME)
				{
					old.gameObject.SetActive(false);
					old.SetParent(null, false); // Destroy is deferred: keep it out of the searches below
					UnityEngine.Object.Destroy(old.gameObject);
				}
			}
			string labelPath = RelativePath(cash, LabelCash.transform);
			// Sprites that the other currencies also have (frames, backgrounds, "+") stay as they are.
			HashSet<string> shared = new HashSet<string>();
			HashSet<string> used = new HashSet<string>();
			foreach (UISprite sprite in root.GetComponentsInChildren<UISprite>(true))
			{
				used.Add(sprite.spriteName ?? string.Empty);
				if (!sprite.transform.IsChildOf(cash))
				{
					shared.Add(sprite.spriteName ?? string.Empty);
				}
			}
			// Copy under an inactive holder: no Awake/OnEnable runs before the bar scripts are removed from it.
			GameObject holder = new GameObject("SiteCoinsHolder");
			holder.SetActive(false);
			holder.transform.SetParent(parent, false);
			GameObject go = UnityEngine.Object.Instantiate(cash.gameObject, holder.transform, false);
			go.name = SITE_COINS_NAME;
			foreach (DlgChild child in go.GetComponentsInChildren<DlgChild>(true))
			{
				UnityEngine.Object.DestroyImmediate(child);
			}
			foreach (UIAnchor anchor in go.GetComponentsInChildren<UIAnchor>(true))
			{
				UnityEngine.Object.DestroyImmediate(anchor);
			}
			foreach (UIStretch stretch in go.GetComponentsInChildren<UIStretch>(true))
			{
				UnityEngine.Object.DestroyImmediate(stretch);
			}
			foreach (UILocalize item in go.GetComponentsInChildren<UILocalize>(true))
			{
				UnityEngine.Object.DestroyImmediate(item);
			}
			// Anchors to things outside the copy would pull it back onto the diamonds.
			foreach (UIRect rect in go.GetComponentsInChildren<UIRect>(true))
			{
				ClearOuterAnchor(rect.leftAnchor, go.transform);
				ClearOuterAnchor(rect.rightAnchor, go.transform);
				ClearOuterAnchor(rect.bottomAnchor, go.transform);
				ClearOuterAnchor(rect.topAnchor, go.transform);
			}
			go.transform.SetParent(parent, false);
			go.transform.localPosition = cash.localPosition;
			go.transform.localRotation = cash.localRotation;
			go.transform.localScale = cash.localScale;
			UnityEngine.Object.Destroy(holder);
			Transform labelT = (labelPath == null) ? go.transform : go.transform.Find(labelPath);
			mSiteCoinsLabel = (labelT != null) ? labelT.GetComponent<UILabel>() : null;
			// "+" and the item itself (it is a button too) open the top-up page.
			foreach (DlgButton anyButton in go.GetComponentsInChildren<DlgButton>(true))
			{
				anyButton.SetOnClickCallback(SiteCoinsAddOnClick);
			}
			// Icon: the diamond picture(s) of the copy -> the site coin; the star flash of the diamonds is not needed.
			string coinSprite = used.Contains(SiteBonus.COIN_SPRITE) ? SiteBonus.COIN_SPRITE_ALT : SiteBonus.COIN_SPRITE;
			List<UISprite> icons = new List<UISprite>();
			UISprite smallest = null;
			foreach (UISprite sprite2 in go.GetComponentsInChildren<UISprite>(true))
			{
				string sname = sprite2.spriteName ?? string.Empty;
				bool isShared = shared.Contains(sname);
				if (sname.IndexOf("flash", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					sprite2.gameObject.SetActive(false);
					continue;
				}
				if (isShared)
				{
					continue;
				}
				if (sname.IndexOf("diamond", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					icons.Add(sprite2);
				}
				else if (smallest == null || sprite2.width * sprite2.height < smallest.width * smallest.height)
				{
					smallest = sprite2;
				}
			}
			if (icons.Count == 0 && smallest != null)
			{
				icons.Add(smallest);
			}
			UIAtlas atlas = FindAtlasWith(coinSprite);
			if (atlas == null)
			{
				UELogMan.LogError("SiteCoins: sprite " + coinSprite + " not found in the bar atlases");
			}
			else
			{
				foreach (UISprite icon in icons)
				{
					if (icon.atlas != atlas)
					{
						icon.atlas = atlas;
					}
					int h = icon.height;
					icon.spriteName = coinSprite;
					// same height as the diamond, width by the picture's proportions
					UISpriteData data = atlas.GetSprite(coinSprite);
					if (data != null && data.height > 0)
					{
						icon.width = Mathf.Max(1, Mathf.RoundToInt((float)h * (float)data.width / (float)data.height));
						icon.height = h;
					}
				}
			}
			mCurrencyItems = new Transform[4] { cash, money, bind, vital };
			mSiteCoinsRight = !single;
			go.SetActive(true);
			mSiteCoinsItem = go;
			PlaceSiteCoinsItem(true);
		}
		catch (System.Exception e)
		{
			UELogMan.LogError("SiteCoins: " + e);
		}
	}

	// Main menu: right of the rightmost currency, with the same step as between the currencies.
	// Top-up window: left of the diamonds button.
	private void PlaceSiteCoinsItem(bool first)
	{
		if (mSiteCoinsItem == null || mCurrencyItems == null || mCurrencyItems[0] == null)
		{
			return;
		}
		Transform item = mSiteCoinsItem.transform;
		Transform cash = mCurrencyItems[0];
		UIGrid grid = (item.parent != null) ? item.parent.GetComponent<UIGrid>() : null;
		UITable table = (item.parent != null) ? item.parent.GetComponent<UITable>() : null;
		if (grid != null || table != null)
		{
			if (first)
			{
				item.SetAsLastSibling();
				if (grid != null)
				{
					grid.Reposition();
				}
				if (table != null)
				{
					table.Reposition();
				}
			}
			return;
		}
		List<float> xs = new List<float>();
		foreach (Transform t in mCurrencyItems)
		{
			if (t != null && t.parent == item.parent)
			{
				xs.Add(t.localPosition.x);
			}
		}
		xs.Sort();
		float step = 0f;
		for (int i = 1; i < xs.Count; i++)
		{
			float gap = xs[i] - xs[i - 1];
			if (gap > 1f && (step == 0f || gap < step))
			{
				step = gap;
			}
		}
		if (step == 0f)
		{
			if (mSiteCoinsStep == 0f)
			{
				Bounds b = NGUIMath.CalculateRelativeWidgetBounds(cash);
				mSiteCoinsStep = Mathf.Max(100f, b.size.x * cash.localScale.x + 16f);
			}
			step = mSiteCoinsStep;
		}
		Vector3 p = cash.localPosition;
		if (xs.Count > 0)
		{
			p.x = mSiteCoinsRight ? (xs[xs.Count - 1] + step) : (xs[0] - step);
		}
		if (item.localPosition != p)
		{
			item.localPosition = p;
		}
	}

	private static void ClearOuterAnchor(UIRect.AnchorPoint anchor, Transform inside)
	{
		if (anchor != null && anchor.target != null && !anchor.target.IsChildOf(inside))
		{
			anchor.target = null;
		}
	}

	private UIAtlas FindAtlasWith(string spriteName)
	{
		foreach (UISprite sprite in GetComponentsInChildren<UISprite>(true))
		{
			if (sprite.atlas != null && sprite.atlas.GetSprite(spriteName) != null)
			{
				return sprite.atlas;
			}
		}
		return null;
	}

	// Lowest node under this bar that holds both the label and the "+" button of one currency.
	private Transform CommonParent(Transform a, Transform b)
	{
		for (Transform t = a; t != null; t = t.parent)
		{
			if (b.IsChildOf(t))
			{
				return t;
			}
			if (t == base.transform)
			{
				break;
			}
		}
		return null;
	}

	private static bool GroupContains(Transform group, Transform other)
	{
		return other != null && other != group && other.IsChildOf(group);
	}

	// Path of t under root for Transform.Find; null when t is root itself.
	private static string RelativePath(Transform root, Transform t)
	{
		if (t == root)
		{
			return null;
		}
		string path = t.name;
		for (Transform p = t.parent; p != null && p != root; p = p.parent)
		{
			path = p.name + "/" + path;
		}
		return path;
	}

	private void SiteCoinsAddOnClick()
	{
		SiteBonus.OpenTopUp();
	}

	private void DisplaySiteCoins()
	{
		if (mSiteCoinsItem == null)
		{
			return;
		}
		bool show = SiteBonus.HasCredentials();
		if (mSiteCoinsItem.activeSelf != show)
		{
			mSiteCoinsItem.SetActive(show);
		}
		if (show)
		{
			PlaceSiteCoinsItem(false);
		}
		if (show && mSiteCoinsLabel != null)
		{
			string text = SiteBonus.CoinsText();
			if (mSiteCoinsLabel.text != text)
			{
				mSiteCoinsLabel.text = text;
			}
		}
	}

	private void CashAddOnClick()
	{
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_OPEN_CHARGE))
		{
			DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
			if (dlgChargeMain != null)
			{
				dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.CHARGE);
			}
		}
	}

	private void BindCashAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgCashHelp>();
	}

	private void MoneyAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	private void VitalAddOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgStrengthPoint>();
	}

	public override void OnShow()
	{
		base.OnShow();
		UEUITools.PlayTween(this, GoldFlashTweenID);
	}

	private void ReputaionBtnOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgLeagueHelp>();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				Refresh();
				mCntFreshInfo.Reset();
			}
		}
	}

	private void Refresh()
	{
		DisplayCash();
		DisplayBindCash();
		DisplayMoney();
		DisplayVital();
		DisplayLeagueRepu();
		DisplaySiteCoins();
	}

	private void DisplayLeagueRepu()
	{
		if (ReputaionLabel != null && UEGlobal.GetHostPlayer() != null)
		{
			ReputaionLabel.text = UEGlobal.GetHostPlayer().GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_CONTRIBUTION).ToString();
		}
	}

	private void DisplayCash()
	{
		if (LabelCash != null && UEGlobal.GetHostTreasure() != null)
		{
			LabelCash.text = UEGlobal.GetHostTreasure().GetCashStr();
		}
	}

	private void DisplayBindCash()
	{
		if (LabelBindCash != null && UEGlobal.GetHostTreasure() != null)
		{
			LabelBindCash.text = UEGlobal.GetHostTreasure().GetBindCashStr();
		}
	}

	private void DisplayMoney()
	{
		if (LabelMoney != null && UEGlobal.GetHostTreasure() != null)
		{
			LabelMoney.text = UEGlobal.GetHostTreasure().GetMoneyStr();
		}
	}

	private void DisplayVital()
	{
		if (!(LabelVital != null) || UEGlobal.GetHostTreasure() == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		LEVEL_VITAL_MAX_CONFIG vitalMaxConfig = UEDataUtil.GetVitalMaxConfig();
		if (hostPlayer != null && vitalMaxConfig != null)
		{
			int num = ((hostPlayer.Level - 1 >= 0 && hostPlayer.Level - 1 < vitalMaxConfig.max_vital.Length) ? vitalMaxConfig.max_vital[hostPlayer.Level - 1] : 0);
			LabelVital.text = string.Format("{0}/{1}", UEGlobal.GetHostTreasure().CurVital, num.ToString());
			if (!(FullStrength != null))
			{
				return;
			}
			if (UEGlobal.GetHostTreasure().CurVital >= num)
			{
				if (isOncePlay)
				{
					isOncePlay = false;
					UEUITools.ResetTween(base.gameObject, 4, true, true);
					UEUITools.PlayTween(this, 4);
				}
				FullStrength.SetActive(true);
			}
			else
			{
				if (!isOncePlay)
				{
					UEUITools.ResetTween(base.gameObject, 4, true, true);
					isOncePlay = true;
				}
				FullStrength.SetActive(false);
			}
		}
		else
		{
			LabelVital.text = "-/-";
		}
	}
}
