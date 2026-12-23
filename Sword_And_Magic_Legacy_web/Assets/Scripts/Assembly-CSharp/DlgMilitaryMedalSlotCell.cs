using System;
using System.Text;
using UnityEngine;

public class DlgMilitaryMedalSlotCell : DlgGridCell
{
	public DlgButton RemoveBtn;

	public UILabel InlayFlag;

	public GameObject Lock;

	private MedalSlotState mSlotState = MedalSlotState.INVALID;

	private UECounter mCounterForRedPoint;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	private UEHostPlayer mHostPlayer;

	private int mUnlockNeedLevel;

	private Action<int> UnlayHandler;

	private int mSlot;

	private int mBigLevel;

	public MedalSlotState SlotState
	{
		get
		{
			return mSlotState;
		}
	}

	public void Init(MedalSlotState slotState, int bigLevel, int slot, int needLevel)
	{
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		mHostPlayer = UEGlobal.GetHostPlayer();
		if (mMilitaryTitleMan == null || mHostPlayer == null)
		{
			return;
		}
		mUnlockNeedLevel = needLevel;
		mSlotState = slotState;
		mSlot = slot;
		mBigLevel = bigLevel;
		if (Lock != null)
		{
			if (mSlotState == MedalSlotState.LOCK)
			{
				Lock.SetActive(true);
			}
			else
			{
				Lock.SetActive(false);
			}
		}
		if (InlayFlag != null)
		{
			InlayFlag.gameObject.SetActive(mSlotState == MedalSlotState.UNLOCK || mSlotState == MedalSlotState.LOCK);
			if (mSlotState == MedalSlotState.UNLOCK)
			{
				InlayFlag.text = UEGlobal.GetString("MEDAL_INLAY");
			}
			else if (mSlotState == MedalSlotState.LOCK)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(mMilitaryTitleMan.GetStageText(mBigLevel, mUnlockNeedLevel));
				stringBuilder.AppendLine();
				stringBuilder.Append(mMilitaryTitleMan.GetLevelText(mBigLevel, mUnlockNeedLevel));
				InlayFlag.text = stringBuilder.ToString();
			}
		}
		if (RemoveBtn != null)
		{
			RemoveBtn.Show(mSlotState == MedalSlotState.USING);
			RemoveBtn.SetOnClickCallback(UnlayClickHandler);
		}
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
		CheckRedPoint();
	}

	public void SetUnlayHandler(Action<int> handler)
	{
		UnlayHandler = handler;
	}

	private void UnlayClickHandler()
	{
		if (UnlayHandler != null)
		{
			UnlayHandler(mSlot);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}

	private void CheckRedPoint()
	{
		if (mMilitaryTitleMan != null)
		{
			bool isShow = false;
			if (mMilitaryTitleMan.CheckCanInlayMedal(mBigLevel, mSlot))
			{
				isShow = true;
			}
			if (mMilitaryTitleMan.CheckCanUnlockMedal(mBigLevel, mSlot))
			{
				isShow = true;
			}
			ShowRedPoint(isShow);
		}
	}
}
