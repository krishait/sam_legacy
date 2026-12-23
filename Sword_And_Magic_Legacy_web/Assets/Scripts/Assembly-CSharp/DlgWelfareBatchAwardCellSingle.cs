using UnityEngine;

public class DlgWelfareBatchAwardCellSingle : DlgWelfareBatchAwardCellBase
{
	public DlgAwardCell AwardCell;

	public string EffectPath = "UI_ChongZhiJiangLi";

	public Transform EffectNode;

	private UIEffect mEffect;

	protected override void OnInitAward()
	{
		if (AwardCell != null && mBatchAward != null && mBatchAward.ProfAwards != null && mBatchAward.ProfAwards.Count > 0)
		{
			AwardCell.OnInit();
			InitAwardCell(AwardCell, mBatchAward.ProfAwards[0]);
		}
	}

	public void ShowEffect(bool isShow)
	{
		if (EffectNode != null)
		{
			if (isShow && mEffect == null)
			{
				UEGlobal.AddUIEffect(EffectPath, EffectNode, EffectObjLoadedCallBack);
			}
			if (mEffect != null)
			{
				mEffect.SetVisible(isShow);
			}
		}
	}

	private void EffectObjLoadedCallBack(UIEffect effect)
	{
		mEffect = effect;
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (AwardCell != null)
		{
			AwardCell.ShowAwardHover();
		}
	}
}
