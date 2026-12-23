using UEWelfare;
using UnityEngine;

public class DlgWelfareEraser : DlgWelfareCashBuy
{
	public UILabel LeftTimes;

	public DlgWelfareBatchAwardCell CurVipBatchAwardCell;

	public DlgTextureEraser dlgEraser;

	public GameObject[] FinishObjs;

	public GameObject[] UnfinishObjs;

	public GameObject ShowAwardObj;

	public GameObject AfterBuyObj;

	public GameObject BuyTipObj;

	public UILabel BuyLabel;

	public float GetPrizeDelayTimeOnFinish;

	public int PlayTweenIDOnFinish = 1;

	public int PlayTweenIDOnBuy = 2;

	public int PlayTweenIDOnNoTimeLeft = 3;

	public Transform EffectNodeOnFinish;

	public string EffectPathOnFinish;

	private BatchAward mCurAward;

	public override void OnInit()
	{
		base.OnInit();
		if (CurVipBatchAwardCell != null)
		{
			CurVipBatchAwardCell.Show(false);
		}
		if (dlgEraser != null)
		{
			dlgEraser.Init(EraserEventCallback);
		}
		ShowBuyAgain(false);
	}

	private void EraserEventCallback(DlgTextureEraser.EraserEvent eraserEvent)
	{
		switch (eraserEvent)
		{
		case DlgTextureEraser.EraserEvent.TextureLoaded:
			if (CurVipBatchAwardCell != null)
			{
				CurVipBatchAwardCell.Show(true);
			}
			break;
		case DlgTextureEraser.EraserEvent.ClearFinish:
			HandleClearFinish();
			break;
		case DlgTextureEraser.EraserEvent.ClearBegin:
			ShowAfterBuy(false);
			break;
		}
	}

	private void HandleClearFinish()
	{
		if (GetPrizeDelayTimeOnFinish <= 0f)
		{
			GetPrize();
		}
		else
		{
			Invoke("GetPrize", GetPrizeDelayTimeOnFinish);
		}
		ShowAward(true);
		UEUITools.PlayTween(this, PlayTweenIDOnFinish);
		if (EffectNodeOnFinish != null && !string.IsNullOrEmpty(EffectPathOnFinish))
		{
			UEMonoTools.DestroyAllChildren(EffectNodeOnFinish.gameObject, false);
			UEGlobal.GetUIMan().AddEffect(EffectPathOnFinish, EffectNodeOnFinish);
		}
		if (mActivity.GetRandomBuyLeftTimes() <= 0)
		{
			ShowFinishObjs(true, false);
			UEUITools.PlayTween(this, PlayTweenIDOnNoTimeLeft);
		}
	}

	private void GetPrize()
	{
		if (CurVipBatchAwardCell != null && mCurAward != null)
		{
			CurVipBatchAwardCell.RequestGetPrize();
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (mActivity == null)
		{
			return;
		}
		if (LeftTimes != null)
		{
			LeftTimes.text = string.Format(UEGlobal.GetString("WELFARE_RANDOM_LEFT_NUMBER"), mActivity.GetRandomBuyLeftTimes());
		}
		if (CostLabel != null)
		{
			CostLabel.text = mActivity.GetPrice().ToString();
		}
		mCurAward = mActivity.GetFirstUngetedAward();
		if (CurVipBatchAwardCell != null && mCurAward != null)
		{
			CurVipBatchAwardCell.Init();
			CurVipBatchAwardCell.Index = mActivity.GetFirstUngetedAwardIndex();
			CurVipBatchAwardCell.Init(mCurAward);
		}
		bool flag = dlgEraser.HasInvokeFinishCallback();
		if (mCurAward != null)
		{
			dlgEraser.SetEnable(true);
			dlgEraser.Reset();
			ShowBuyTip(false);
			ShowAward(false);
		}
		else if (!flag)
		{
			dlgEraser.SetEnable(false);
			ShowBuyTip(true);
			ShowAward(false);
		}
		else
		{
			ShowBuyTip(false);
			ShowAward(true);
			ShowBuyAgain(true);
		}
		if (mActivity.GetRandomBuyLeftTimes() <= 0)
		{
			ShowAfterBuy(false);
			if (!flag)
			{
				if (mCurAward != null)
				{
					ShowFinishObjs(false, false);
				}
				else
				{
					ShowFinishObjs(true, false);
				}
			}
		}
		else if (mCurAward != null)
		{
			ShowFinishObjs(false, false);
			ShowAfterBuy(true);
		}
		else
		{
			ShowFinishObjs(false, true);
			ShowAfterBuy(false);
		}
	}

	private void ShowBuyTip(bool isShow)
	{
		if (BuyTipObj != null)
		{
			BuyTipObj.SetActive(isShow);
		}
	}

	private void ShowFinishObjs(bool isShowFinish, bool isShowUnfinish)
	{
		if (FinishObjs == null)
		{
			return;
		}
		for (int i = 0; i < FinishObjs.Length; i++)
		{
			if (FinishObjs[i] != null)
			{
				FinishObjs[i].SetActive(isShowFinish);
			}
		}
		for (int j = 0; j < UnfinishObjs.Length; j++)
		{
			if (UnfinishObjs[j] != null)
			{
				UnfinishObjs[j].SetActive(isShowUnfinish);
			}
		}
	}

	protected override void PreviewBtnOnClick()
	{
		if (mActivity != null)
		{
			Close();
			DlgWelfareBase dlgWelfareBase = UEGlobal.GetUIMan().OpenDialog<DlgWelfareEraserPreview>();
			if (dlgWelfareBase != null)
			{
				dlgWelfareBase.InitActivity(mActivity);
			}
		}
	}

	protected override void OnPayActivityAward()
	{
		base.OnPayActivityAward();
		ShowAfterBuy(true);
	}

	private void ShowAward(bool isShow)
	{
		if (ShowAwardObj != null)
		{
			ShowAwardObj.SetActive(isShow);
		}
	}

	private void ShowAfterBuy(bool isShow)
	{
		if (AfterBuyObj != null)
		{
			AfterBuyObj.SetActive(isShow);
		}
		if (isShow)
		{
			UEUITools.PlayTween(this, PlayTweenIDOnBuy);
		}
	}

	private void ShowBuyAgain(bool isBuyAgain)
	{
		if (BuyLabel != null)
		{
			if (isBuyAgain)
			{
				BuyLabel.text = UEGlobal.GetString("WELFARE_RANDOM_BUY_AGAIN");
			}
			else
			{
				BuyLabel.text = UEGlobal.GetString("WELFARE_RANDOM_BUY");
			}
		}
	}

	protected override void BuyBtnOnClick()
	{
		base.BuyBtnOnClick();
		if (CurVipBatchAwardCell != null)
		{
			CurVipBatchAwardCell.ClearName();
		}
	}
}
