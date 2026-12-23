using UnityEngine;

public class DlgHomeShoppingCartCell : DlgScrollCell
{
	public UILabel itemNameLabel;

	public UISprite itemSprite;

	public UISprite itemTweenSprite;

	public UILabel priceLabel;

	public UISprite CashSprite;

	public UISprite HomeCoinSprite;

	public GameObject CashComplementTip;

	public DlgButton deleteBtn;

	public int Mid;

	private FURNITURE_CONFIG mConfig;

	public GameObject ComposeNode;

	public DlgGridView mGridView;

	public DlgButton UpgradeBtn;

	public DlgButton ComposeBtn;

	public UILabel haveComposedLabel;

	private bool isComposeAnimation;

	private bool playEffectOnce;

	public int TweenID = 2;

	private UECounter mEffectCounter = new UECounter();

	public Transform EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public int effectTime = 800;

	private UECounter mComposeCounter = new UECounter();

	public int ComposeTime = 3000;

	private UECounter mTickCounter = new UECounter();

	public void Init(int mid)
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			Mid = mid;
			Refresh();
			if (deleteBtn != null)
			{
				deleteBtn.SetOnClickCallback(deleteBtnOnClick);
			}
			if (ComposeBtn != null)
			{
				ComposeBtn.SetOnClickCallback(ComposeBtnOnclick);
			}
			if (UpgradeBtn != null)
			{
				UpgradeBtn.SetOnClickCallback(UpgradeBtnOnclick);
			}
			mEffectCounter = new UECounter();
			mEffectCounter.period = (uint)effectTime;
			mEffectCounter.Reset();
			mComposeCounter = new UECounter();
			mComposeCounter.period = (uint)ComposeTime;
			mComposeCounter.Reset();
			mTickCounter = new UECounter();
			mTickCounter.period = 500u;
			mTickCounter.Reset();
			isComposeAnimation = false;
			playEffectOnce = false;
			bool flag = false;
			UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
			if (furnitureMan != null)
			{
				flag = furnitureMan.GetFurnitureObj(Mid) == null;
			}
			UEUITools.ResetTween(this, TweenID, !flag);
		}
	}

	public void Refresh()
	{
		if (UEGlobal.GetFurnitureMan() == null)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(Mid);
		if (furnitureObj == null)
		{
			return;
		}
		mConfig = furnitureObj.mFurnitureConfig;
		if (mConfig == null)
		{
			return;
		}
		if (itemNameLabel != null)
		{
			itemNameLabel.text = mConfig.name;
		}
		if (itemSprite != null)
		{
			UEUITools.SetSpriteName(itemSprite, UIUtility.GetIconName(mConfig.icon_id));
		}
		if (itemTweenSprite != null)
		{
			UEUITools.SetSpriteName(itemTweenSprite, UIUtility.GetIconName(mConfig.icon_id));
		}
		if (CashSprite != null && HomeCoinSprite != null && priceLabel != null)
		{
			priceLabel.text = mConfig.price.ToString();
			if (mConfig.buy_type == 0)
			{
				priceLabel.gameObject.SetActive(true);
				HomeCoinSprite.gameObject.SetActive(true);
				CashSprite.gameObject.SetActive(false);
				ComposeNode.gameObject.SetActive(false);
			}
			else if (mConfig.buy_type == 1)
			{
				priceLabel.gameObject.SetActive(true);
				HomeCoinSprite.gameObject.SetActive(false);
				CashSprite.gameObject.SetActive(true);
				ComposeNode.gameObject.SetActive(false);
			}
			else if (mConfig.buy_type == 2)
			{
				priceLabel.gameObject.SetActive(true);
				HomeCoinSprite.gameObject.SetActive(true);
				CashSprite.gameObject.SetActive(false);
				ComposeNode.gameObject.SetActive(false);
			}
			else if (mConfig.buy_type == 3)
			{
				priceLabel.gameObject.SetActive(false);
				HomeCoinSprite.gameObject.SetActive(false);
				CashSprite.gameObject.SetActive(false);
				ComposeNode.gameObject.SetActive(true);
			}
		}
		int cellCount = 0;
		bool flag = false;
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homeFunitureUpgradeMan != null)
		{
			if (homeFunitureUpgradeMan.CanUpgradeBase(mConfig.id))
			{
				flag = true;
				if (homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id) != null && homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id).cost != null)
				{
					cellCount = homeFunitureUpgradeMan.GetUpgradeCost(mConfig.id).cost.Length;
				}
			}
			else
			{
				cellCount = GetMixtureNum();
			}
		}
		if (UpgradeBtn != null && ComposeBtn != null)
		{
			UpgradeBtn.Show(flag);
			ComposeBtn.Show(!flag);
		}
		if (mGridView != null)
		{
			mGridView.Init(cellCount, OnInitGridCell, OnSelectGridCell);
			mGridView.UpdateView();
		}
	}

	public bool IsFurnitureExist()
	{
		bool result = false;
		if (UEGlobal.GetFurnitureMan() != null)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(Mid);
			if (furnitureObj != null)
			{
				result = true;
			}
		}
		return result;
	}

	public void PlayTween()
	{
		if (mEffectCounter != null && mComposeCounter != null)
		{
			mEffectCounter.Reset();
			mComposeCounter.Reset();
		}
		playEffectOnce = false;
		UEUITools.ResetTween(this, TweenID, true);
		isComposeAnimation = true;
		UEUITools.PlayTween(base.gameObject, TweenID);
	}

	public void PlayEffect()
	{
		UEGlobal.AddUIEffect(EffectPath, EffectNode);
	}

	protected override void Tick()
	{
		base.Tick();
		if (isComposeAnimation)
		{
			if (!playEffectOnce && mEffectCounter != null)
			{
				mEffectCounter.IncCounter(UEGlobal.GetRealTickTime());
				if (mEffectCounter.IsFull())
				{
					playEffectOnce = true;
					PlayEffect();
					mEffectCounter.Reset();
				}
			}
			if (mComposeCounter != null)
			{
				mComposeCounter.IncCounter(UEGlobal.GetRealTickTime());
				if (mComposeCounter.IsFull())
				{
					isComposeAnimation = false;
					mComposeCounter.Reset();
				}
			}
		}
		else if (mTickCounter != null)
		{
			mTickCounter.IncCounter(UEGlobal.GetRealTickTime());
			if (mTickCounter.IsFull())
			{
				Refresh();
				mTickCounter.Reset();
			}
		}
	}

	private void OnInitGridCell(DlgGridCell cell, int cellIndex)
	{
		DlgHomeComposeCell dlgHomeComposeCell = cell as DlgHomeComposeCell;
		if (dlgHomeComposeCell != null)
		{
			dlgHomeComposeCell.Init(mConfig, cellIndex);
		}
	}

	private void OnSelectGridCell(DlgGridCell cell, int cellIndex)
	{
		if (mConfig != null && mConfig.mixture != null && mConfig.mixture.Length > cellIndex && mConfig.mixture[cellIndex] >= 0)
		{
			uint tid = (uint)mConfig.mixture[cellIndex];
			UIUtility.ShowIvtrItemHover(tid);
		}
	}

	private int GetMixtureNum()
	{
		int num = 0;
		if (mConfig == null || mConfig.mixture == null)
		{
			return num;
		}
		for (int i = 0; i < mConfig.mixture.Length; i++)
		{
			if (mConfig.mixture[i] > 0)
			{
				num++;
			}
		}
		return num;
	}

	public void UpgradeBtnOnclick()
	{
		UEHomeCellMan homeCellMan = UEGlobal.GetHomeCellMan();
		if (homeCellMan != null)
		{
			homeCellMan.OnUpgradeCurrentFuriniture();
		}
	}

	public void ComposeBtnOnclick()
	{
		if (UEGlobal.GetFurnitureMan() != null && UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomeCellMan() != null)
		{
			UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(Mid);
			if (furnitureObj != null && UEGlobal.GetHomelandMan().isFurnitureCanCompose(furnitureObj.TID, true))
			{
				UEGlobal.GetHomeCellMan().ComposeFuriniture(Mid);
			}
		}
	}

	public void deleteBtnOnClick()
	{
		if (UEGlobal.GetFurnitureMan() == null || UEGlobal.GetHomelandMan() == null || UEGlobal.GetHomeCellMan() == null)
		{
			return;
		}
		UEHomeFurnitureObjBase furnitureObj = UEGlobal.GetFurnitureMan().GetFurnitureObj(Mid);
		if (furnitureObj != null)
		{
			UEHomeFurnitureNormal uEHomeFurnitureNormal = furnitureObj as UEHomeFurnitureNormal;
			if (uEHomeFurnitureNormal != null && !uEHomeFurnitureNormal.CanSelectFurnitureInDecoration())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_DECORATION_DELETE_FORBID_FALL_TYPE"));
				return;
			}
		}
		UEGlobal.GetHomeCellMan().DeleteFuriniture(Mid);
		DlgHomeShoppingCart dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeShoppingCart>();
		if (dialog != null)
		{
			dialog.Refresh();
		}
	}
}
