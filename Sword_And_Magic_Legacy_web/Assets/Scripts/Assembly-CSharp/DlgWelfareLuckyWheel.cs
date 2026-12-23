using System.Collections;
using System.Collections.Generic;
using UEWelfare;
using UnityEngine;

public class DlgWelfareLuckyWheel : DlgWelfareBase
{
	public enum WheelState
	{
		INVALID = -1,
		IDLE = 0,
		PLAYING = 1,
		WATING = 2,
		END = 3
	}

	public UILabel LeftTimes;

	public UILabel LeftTime;

	public UILabel CashLabel;

	public UILabel BindCashLabel;

	public UILabel CostLabel;

	public UISprite CostSprite;

	public DlgSimpleGridView WheelAwardView;

	public DlgScrollTextView GotenAwardView;

	public DlgButton DivinationBtn;

	public DlgButton PreviewBtn;

	public DlgButton HelpBtn;

	public GameObject Wheel;

	public UISprite TweenSprite;

	public TweenTransform AwardTween;

	public DlgAwardCell LastAward;

	public Transform EffectNode;

	public string EffectPath;

	public UITexture Texture1;

	public UITexture Texture2;

	public UITexture Texture3;

	public UITexture Texture4;

	public string TexturePath1;

	public string TexturePath2;

	public string TexturePath3;

	public string TexturePath4;

	private float mV = 720f;

	private float mA = 500f;

	private float mRollNumOnStage1 = 2f;

	private float mRollNumOnStage2 = 4f;

	private float mTweenTime = 3.5f;

	private UEWelfareLuckyWheel mWelfareLuckyWheel;

	private UECounter mCounter;

	private uint mRefreshTime = 200u;

	private List<UEWelfareLuckyWheel.WheelAward> mWheelAwardLst;

	private UEWelfareLuckyWheel.WheelAward mCurAward;

	private WheelState mWheelState;

	private UEHostTreasure mTreasure;

	private string mEffectName = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public override void OnInit()
	{
		base.OnInit();
		mTreasure = UEGlobal.GetHostTreasure();
		InitActivity(UEGlobal.GetWelfareMan().GetWelfareByType(WelfareType.WELFARE_LUCKYWHEEL));
		if (mWelfareLuckyWheel != null)
		{
			mWheelAwardLst = mWelfareLuckyWheel.GetWheelAwards();
			mWelfareLuckyWheel.SetOnInfoChangeCallback(OnActivityInfoChanged, false);
			if (PreviewBtn != null)
			{
				PreviewBtn.SetOnClickCallback(OnClickPreview);
			}
			if (HelpBtn != null)
			{
				HelpBtn.SetOnClickCallback(OnClickHelp);
			}
			mCounter = new UECounter();
			mCounter.period = mRefreshTime;
			mCounter.Reset();
			if (DivinationBtn != null)
			{
				DivinationBtn.SetOnClickCallback(OnClickDivination);
			}
			if (EffectNode != null)
			{
				UEGlobal.AddUIEffect(EffectPath, EffectNode);
			}
			if (Texture1 != null && TexturePath1 != null)
			{
				UEGlobal.GetUIAsset(TexturePath1, OnTextureLoaded1);
			}
			if (Texture2 != null && TexturePath2 != null)
			{
				UEGlobal.GetUIAsset(TexturePath2, OnTextureLoaded2);
			}
			if (Texture3 != null && TexturePath3 != null)
			{
				UEGlobal.GetUIAsset(TexturePath3, OnTextureLoaded3);
			}
			if (Texture4 != null && TexturePath4 != null)
			{
				UEGlobal.GetUIAsset(TexturePath4, OnTextureLoaded4);
			}
		}
	}

	private void OnTextureLoaded1(string str, object obj)
	{
		if (obj != null && Texture1 != null)
		{
			SetTexture(obj as Texture, Texture1);
		}
	}

	private void OnTextureLoaded2(string str, object obj)
	{
		if (obj != null && Texture2 != null)
		{
			SetTexture(obj as Texture, Texture2);
		}
	}

	private void OnTextureLoaded3(string str, object obj)
	{
		if (obj != null && Texture3 != null)
		{
			SetTexture(obj as Texture, Texture3);
		}
	}

	private void OnTextureLoaded4(string str, object obj)
	{
		if (obj != null && Texture4 != null)
		{
			SetTexture(obj as Texture, Texture4);
		}
	}

	private void SetTexture(Texture tex, UITexture texture)
	{
		if (!(tex == null) && !(texture == null))
		{
			texture.mainTexture = tex;
		}
	}

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
	}

	protected override void ChangeWelfareType()
	{
		if (mWelfare != null && mWelfare.GetWelfareType() == WelfareType.WELFARE_LUCKYWHEEL)
		{
			mWelfareLuckyWheel = mWelfare as UEWelfareLuckyWheel;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshTimeAndCash();
		if (WheelAwardView != null)
		{
			WheelAwardView.Init(OnCreateItemCell);
			WheelAwardView.UpdateView(0);
		}
		if (Wheel != null)
		{
			Wheel.transform.rotation = Quaternion.LookRotation(Vector3.zero);
		}
		mWheelState = WheelState.IDLE;
		TryRequestPrize();
		SetBtnsState();
		RefreshLeftTimes();
		RefreshView();
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (dlgAwardCell != null && index < mWheelAwardLst.Count)
		{
			Award award = mWheelAwardLst[index].batchAward.ProfAwards[0];
			dlgAwardCell.InitAward(award.GetAwardType(), award.awardAmount, (uint)award.awardID);
			dlgAwardCell.SetFrameSprite(mWheelAwardLst[index].quality);
			dlgAwardCell.AddQualityEffect(mWheelAwardLst[index].quality);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCounter.IncCounter((uint)cnt);
			if (mCounter.IsFull())
			{
				RefreshTimeAndCash();
				mCounter.Reset();
			}
		}
	}

	private void RefreshView()
	{
		if (mWelfareLuckyWheel == null)
		{
			return;
		}
		if (LastAward != null)
		{
			UEWelfareLuckyWheel.WheelAward lastAward = mWelfareLuckyWheel.GetLastAward();
			if (lastAward != null)
			{
				Award award = lastAward.batchAward.ProfAwards[0];
				LastAward.InitAward(award.GetAwardType(), award.awardAmount, (uint)award.awardID);
				LastAward.SetFrameSprite(lastAward.quality);
				LastAward.AddQualityEffect(lastAward.quality);
			}
			else
			{
				LastAward.InitAward(AwardType.None, 0L);
			}
		}
		if (GotenAwardView != null)
		{
			string gotenAwardListDesc = mWelfareLuckyWheel.GetGotenAwardListDesc();
			GotenAwardView.SetText(gotenAwardListDesc);
		}
		uint costItemId = 0u;
		string spriteName = string.Empty;
		UEWelfareActivity.CostType costType = mWelfareLuckyWheel.GetCostType(ref costItemId);
		if (CostLabel != null)
		{
			CostLabel.text = mWelfareLuckyWheel.GetPrice().ToString();
		}
		if (!(CostSprite != null))
		{
			return;
		}
		switch (costType)
		{
		case UEWelfareActivity.CostType.BindCash:
		case UEWelfareActivity.CostType.OnlyBindCash:
			spriteName = "common_ico_diamond_blue";
			break;
		case UEWelfareActivity.CostType.Cash:
			spriteName = "common_ico_diamond_gold";
			break;
		case UEWelfareActivity.CostType.Item:
		{
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(costItemId);
			if (ivrtInfo != null)
			{
				spriteName = ivrtInfo.GetIconName();
			}
			break;
		}
		}
		UEUITools.SetSpriteName(CostSprite, spriteName);
	}

	private void RefreshTimeAndCash()
	{
		if (LeftTime != null && mWelfareLuckyWheel != null)
		{
			LeftTime.text = string.Format(UEGlobal.GetString("LUCKYWHEEL_LEFT_TIME"), mWelfareLuckyWheel.GetLeftTimeDesc(UEWelfareBase.LeftTimeFormart.Second));
		}
		if (mTreasure != null)
		{
			if (CashLabel != null)
			{
				CashLabel.text = mTreasure.GetCashStr();
			}
			if (BindCashLabel != null)
			{
				BindCashLabel.text = mTreasure.GetBindCashStr();
			}
		}
	}

	private void RefreshLeftTimes()
	{
		if (LeftTimes != null && mWelfareLuckyWheel != null)
		{
			LeftTimes.text = string.Format(UEGlobal.GetString("LUCKYWHEEL_LEFT_TIMES"), mWelfareLuckyWheel.GetLeftTimes() + "/" + mWelfareLuckyWheel.GetMaxTimes());
		}
	}

	private void OnClickDivination()
	{
		if (DivinationBtn.IsGray() || mWelfareLuckyWheel == null)
		{
			return;
		}
		int price = mWelfareLuckyWheel.GetPrice();
		uint costItemId = 0u;
		UEWelfareActivity.CostType costType = mWelfareLuckyWheel.GetCostType(ref costItemId);
		if (!mWelfareLuckyWheel.CheckMaterial(costType, price, costItemId))
		{
			return;
		}
		if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string empty = string.Empty;
			if (costType == UEWelfareActivity.CostType.Item)
			{
				string itemName = UEDataUtil.GetItemName(costItemId);
				empty = string.Format(UEGlobal.GetString("WELFARE_BUY_ITEM_CONFIRM"), itemName, price);
			}
			else
			{
				empty = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_WELFARE"), price);
			}
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, empty, string.Empty, (DlgMsgBox.MB_BUTTON whickBtn, object info1, object info2, object info3) =>
			{
				if (whickBtn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.PayActivityAward((uint)info1, (WelfareCondition)info2);
				}
			}, (uint)mWelfareLuckyWheel.GetID(), mWelfareLuckyWheel.GetCondition());
		}
		else
		{
			UEC2SCmd.PayActivityAward((uint)mWelfareLuckyWheel.GetID(), mWelfareLuckyWheel.GetCondition());
		}
	}

	protected override void OnActivityInfoChanged()
	{
		base.OnActivityInfoChanged();
		if (mWelfareLuckyWheel != null)
		{
			mCurAward = mWelfareLuckyWheel.GetFirstUngetedAward();
			if (mCurAward != null)
			{
				mWheelState = WheelState.PLAYING;
				StartCoroutine("StartToRoll");
			}
			else
			{
				mWheelState = WheelState.IDLE;
			}
		}
		SetBtnsState();
		RefreshLeftTimes();
		RefreshView();
	}

	private void SetBtnsState()
	{
		if (mWelfareLuckyWheel != null && DivinationBtn != null)
		{
			DivinationBtn.SetGray(mWheelState != WheelState.IDLE || mWelfareLuckyWheel.GetLeftTimes() == 0);
		}
	}

	private void TryRequestPrize()
	{
		if (mWelfareLuckyWheel != null)
		{
			mWelfareLuckyWheel.TryRequestPrize();
		}
	}

	public IEnumerator StartToRoll()
	{
		if (mWelfareLuckyWheel == null || WheelAwardView == null || Wheel == null)
		{
			yield break;
		}
		int currIndex = 0;
		float maxIndex = ((mWheelAwardLst.Count >= WheelAwardView.GetCellCount()) ? WheelAwardView.GetCellCount() : mWheelAwardLst.Count);
		int targetIndex = mWelfareLuckyWheel.GetFirstUngetedAwardIndex();
		float currV = 0f;
		float angle = mRollNumOnStage1 * 360f + (float)(targetIndex - currIndex) * (360f / maxIndex);
		while (true)
		{
			Wheel.transform.Rotate(0f, 0f, (0f - currV) * Time.deltaTime);
			currV += mA * Time.deltaTime;
			if (currV >= mV)
			{
				break;
			}
			yield return null;
		}
		currV = mV;
		float currAngle = 0f;
		while (true)
		{
			currAngle += currV * Time.deltaTime;
			Wheel.transform.Rotate(0f, 0f, (0f - currV) * Time.deltaTime);
			if (currAngle >= 360f * mRollNumOnStage1)
			{
				break;
			}
			yield return null;
		}
		angle = Quaternion.FromToRotation(Vector3.up, Wheel.transform.up).eulerAngles.z;
		float target = Quaternion.Euler(0f, 0f, (float)targetIndex * (360f / maxIndex)).eulerAngles.z;
		Hashtable hash = new Hashtable();
		hash["rotation"] = new Vector3(0f, 0f, target - 360f * mRollNumOnStage2);
		hash["time"] = mTweenTime;
		hash["easetype"] = iTween.EaseType.easeOutCubic;
		hash["oncomplete"] = "OnStopWheel";
		hash["oncompletetarget"] = base.gameObject;
		iTween.RotateTo(Wheel, hash);
	}

	public void OnStopWheel()
	{
		mWheelState = WheelState.WATING;
		OnPlayTween();
		SetBtnsState();
	}

	private void OnPlayTween()
	{
		if (TweenSprite != null && mCurAward != null)
		{
			Award award = mCurAward.batchAward.ProfAwards[0];
			UEUITools.SetSpriteName(TweenSprite, UECommonAward.GetCommonItemIcon(award.GetAwardType(), award.awardID));
		}
		DlgGridCell dlgGridCell = null;
		if (WheelAwardView != null)
		{
			dlgGridCell = WheelAwardView.GetCell(mWelfareLuckyWheel.GetFirstUngetedAwardIndex());
			UEGlobal.AddUIEffect(mEffectName, dlgGridCell.transform);
		}
		if (AwardTween != null && dlgGridCell != null && TweenSprite != null)
		{
			AwardTween.from = dlgGridCell.transform;
			AwardTween.ResetToBeginning();
			AwardTween.onFinished.Clear();
			EventDelegate item = new EventDelegate(SuccessTween);
			AwardTween.onFinished.Add(item);
			TweenSprite.gameObject.SetActive(true);
			AwardTween.Play(true);
		}
		else
		{
			SuccessTween();
		}
	}

	private void SuccessTween()
	{
		mWheelState = WheelState.IDLE;
		if (TweenSprite != null)
		{
			TweenSprite.gameObject.SetActive(false);
		}
		TryRequestPrize();
		RefreshView();
	}

	private void OnClickPreview()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWelfareLuckyWheelRewardPreview>();
	}

	private void OnClickHelp()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWelfareLuckyWheelHelp>();
	}

	public override void OnHide()
	{
		// Must never throw: DlgChild.Hide() restores the dialogs this window hid
		// (DlgMain etc.) only after OnHide returns. The old global iTween.Stop()
		// threw on tweens whose object was already destroyed, so the main UI stayed hidden.
		try
		{
			StopAllCoroutines();
			if (Wheel != null)
			{
				iTween.Stop(Wheel);
			}
			if (AwardTween != null)
			{
				AwardTween.onFinished.Clear();
				AwardTween.enabled = false;
			}
			if (TweenSprite != null)
			{
				TweenSprite.gameObject.SetActive(false);
			}
		}
		catch (System.Exception ex)
		{
			UnityEngine.Debug.LogException(ex);
		}
		base.OnHide();
	}

	public override void Close()
	{
		StopAllCoroutines();
		base.Close();
	}

	protected override void CloseButtonOnClick()
	{
		StopAllCoroutines();
		base.CloseButtonOnClick();
	}

	public override void OnClose()
	{
		base.OnClose();
		TryRequestPrize();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (mWelfareLuckyWheel == null || mWelfareLuckyWheel.GetState() == UEWelfareBase.ActivityState.OutofDate)
		{
			Close();
		}
	}
}
