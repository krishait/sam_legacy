using System.Collections.Generic;
using UEWelfare;

public class DlgWelfareLuckyWheelRewardPreview : DlgWelfareBase
{
	public DlgScrollView AwardView;

	private UEWelfareLuckyWheel mWelfareLuckyWheel;

	private List<UEWelfareLuckyWheel.WheelAward> mWheelAwardLst;

	private const string TITLE_KEY = "DLG_WELFARELUCKYWHEEL_PREVIEWTITLE";

	public override void OnCreate()
	{
		base.OnCreate();
		// The prefab title (Title/Ranks_Label) had hard-coded Chinese text and no DlgLocalize entry.
		UILabel title = FindLabel(transform, "Ranks_Label");
		DlgLocalizeMan localizeMan = UIManager.Instance.GetLocalizeMan();
		if (title != null && localizeMan != null)
		{
			string text = localizeMan.GetString(TITLE_KEY);
			if (!string.IsNullOrEmpty(text))
			{
				title.text = "[b]" + text;
			}
		}
	}

	private static UILabel FindLabel(UnityEngine.Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		if (root.name == name)
		{
			UILabel label = root.GetComponent<UILabel>();
			if (label != null)
			{
				return label;
			}
		}
		for (int i = 0; i < root.childCount; i++)
		{
			UILabel found = FindLabel(root.GetChild(i), name);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	public override void OnInit()
	{
		base.OnInit();
		InitActivity(UEGlobal.GetWelfareMan().GetWelfareByType(WelfareType.WELFARE_LUCKYWHEEL));
		if (mWelfareLuckyWheel != null)
		{
			mWheelAwardLst = mWelfareLuckyWheel.GetWheelAwards();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (AwardView != null && mWheelAwardLst != null)
		{
			AwardView.Init(mWheelAwardLst.Count, OnCreateAwardCell);
			AwardView.UpdateView();
		}
	}

	private void OnCreateAwardCell(DlgGridCell cell, int index)
	{
		DlgWelfareLuckyWheelRewardPreviewCell dlgWelfareLuckyWheelRewardPreviewCell = cell as DlgWelfareLuckyWheelRewardPreviewCell;
		if (dlgWelfareLuckyWheelRewardPreviewCell != null)
		{
			dlgWelfareLuckyWheelRewardPreviewCell.SetInfo(mWheelAwardLst[index]);
		}
	}

	protected override void ChangeWelfareType()
	{
		if (mWelfare != null && mWelfare.GetWelfareType() == WelfareType.WELFARE_LUCKYWHEEL)
		{
			mWelfareLuckyWheel = mWelfare as UEWelfareLuckyWheel;
		}
	}
}
