using UnityEngine;

public class DlgMedalUpgradeCell : DlgGridCell
{
	public Transform EffectNode;

	public string ChongNengEffectPath = "Effect&UI&Prefabs&UI_ChongNeng";

	private MedalSelectInfo MedalInfo;

	private UECounter mCounterForRedPoint;

	public override void OnInit()
	{
		base.OnInit();
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
	}

	public void SetMedalInfo(MedalSelectInfo medalInfo)
	{
		MedalInfo = medalInfo;
		CheckRedPoint();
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
		if (MedalInfo != null && MedalInfo.medal != null)
		{
			bool isShow = false;
			if (MedalInfo.bigLevel != -1 && MedalInfo.medal.CanUpgrade() && UEGlobal.GetHostMeritorious() >= MedalInfo.medal.GetCurrentUpgradeMeritorious())
			{
				isShow = true;
			}
			ShowRedPoint(isShow);
		}
	}

	public void PlayEffect()
	{
		if (EffectNode != null)
		{
			EffectNode.DestroyChildren();
			UEGlobal.AddUIEffect(ChongNengEffectPath, EffectNode);
		}
	}
}
