using UnityEngine;

public class DlgCommonCultivateCell : DlgGridCell
{
	public GameObject ActiveNode;

	public GameObject UnlockNode;

	public UILabel UnlockNameLabel;

	public UILabel UnlockLVLabel;

	public GameObject LockNode;

	public UILabel LockNameLabel;

	private UECultivateInfo mCultivateInfo;

	private UECounter mCounter;

	public void Init(UECultivateInfo cultivateInfo)
	{
		mCultivateInfo = cultivateInfo;
		if (mCultivateInfo != null)
		{
			if (UnlockNameLabel != null)
			{
				UnlockNameLabel.text = cultivateInfo.GetName();
			}
			if (LockNameLabel != null)
			{
				LockNameLabel.text = cultivateInfo.GetName();
			}
			RefreshHorState();
			mCounter = new UECounter();
			mCounter.period = 500u;
		}
	}

	public void RefreshHorState()
	{
		if (mCultivateInfo == null)
		{
			return;
		}
		if (mCultivateInfo.StateType == UECultivateInfo.CultivateState.Lock)
		{
			if (ActiveNode != null)
			{
				ActiveNode.SetActive(false);
			}
			if (UnlockNode != null)
			{
				UnlockNode.SetActive(false);
			}
			if (LockNode != null)
			{
				LockNode.SetActive(true);
			}
			return;
		}
		if (LockNode != null)
		{
			LockNode.SetActive(false);
		}
		if (UnlockNode != null)
		{
			UnlockNode.SetActive(true);
		}
		if (UnlockLVLabel != null)
		{
			if (mCultivateInfo.StateType == UECultivateInfo.CultivateState.Max)
			{
				UnlockLVLabel.text = UEGlobal.GetString("COMMON_CULTIVATE_LEVELFULL");
			}
			else
			{
				UnlockLVLabel.text = string.Format(UEGlobal.GetString("COMMON_CULTIVATE_LEVEL"), mCultivateInfo.CultivateStage);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mCounter == null || !mCounter.IncCounter(cnt))
		{
			return;
		}
		mCounter.Reset();
		if (mCultivateInfo != null)
		{
			if (mCultivateInfo.CheckUnlock() || mCultivateInfo.CheckBreak() || mCultivateInfo.CheckUpgrade())
			{
				ShowRedPoint(true);
			}
			else
			{
				ShowRedPoint(false);
			}
		}
	}
}
