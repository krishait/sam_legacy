using UnityEngine;

public class DlgWelfareSevenDays : DlgWelfareSingleOper
{
	public const int BTN_NOT_ALLOWED_STATE_INDEX = 3;

	private static string LOADING_TEXTURE_PATH = "Interface&Atlas&Textures&Texture_Loading&Theme";

	public UILabel DayLabel;

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public GameObject[] Titles;

	public int TitleTweenID;

	public UITexture BgTexture;

	public string[] BgTextPaths;

	private string mCurTexPath;

	private int mBatchAwardCount = 7;

	public override void OnInit()
	{
		base.OnInit();
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(PreBtnOnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(NextBtnOnClick);
		}
		if (UEGlobal.GetWelfareMan() != null)
		{
			InitActivity(UEGlobal.GetWelfareMan().GetActivityByID(6));
		}
		mBatchAwardCount = mActivity.GetAwardCount();
	}

	private void PreBtnOnClick()
	{
		mCurSelectIndex = (mCurSelectIndex - 1 + mBatchAwardCount) % mBatchAwardCount;
		UpdateCurAward();
	}

	private void NextBtnOnClick()
	{
		mCurSelectIndex = (mCurSelectIndex + 1) % mBatchAwardCount;
		UpdateCurAward();
	}

	protected override void UpdateCurAward()
	{
		base.UpdateCurAward();
		if (mActivity == null)
		{
			return;
		}
		if (mActivity.GetState() == UEWelfareBase.ActivityState.OutofDate)
		{
			Hide();
		}
		if (PreBtn != null)
		{
			PreBtn.Show(mCurSelectIndex > 0);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(mCurSelectIndex < mActivity.GetAwardCount() - 1);
		}
		if (Titles != null)
		{
			for (int i = 0; i < Titles.Length; i++)
			{
				if (Titles[i] != null && i != mCurSelectIndex)
				{
					Titles[i].SetActive(false);
				}
			}
			if (mCurSelectIndex >= 0 && mCurSelectIndex < Titles.Length && Titles[mCurSelectIndex] != null)
			{
				Titles[mCurSelectIndex].SetActive(true);
				UEUITools.PlayTween(Titles[mCurSelectIndex], TitleTweenID);
			}
		}
		if (DayLabel != null)
		{
			DayLabel.text = (mCurSelectIndex + 1).ToString();
		}
		int leftSecond = GetLeftSecond(mCurSelectIndex);
		if (leftSecond > UETimeUtil.GetOneDayTotalSeconds())
		{
			BatchAwardCell.ShowAwardStates(3);
		}
		else if (mCurSelectIndex == 1 && mActivity.GetDelayLeftSeconds() > UETimeUtil.GetOneDayTotalSeconds() - UETimeUtil.GetTodayPassSeconds(true))
		{
			BatchAwardCell.ShowAwardStates(3);
		}
		if (BgTextPaths != null && mCurSelectIndex >= 0 && mCurSelectIndex < BgTextPaths.Length)
		{
			LoadTexture(BgTextPaths[mCurSelectIndex]);
		}
	}

	private int GetLeftSecond(int index)
	{
		if (mActivity != null)
		{
			return (index - mActivity.GetAwardIndex()) * UETimeUtil.GetOneDayTotalSeconds() - UETimeUtil.GetTodayPassSeconds(true);
		}
		return int.MaxValue;
	}

	private new void LoadTexture(string path)
	{
		if (string.IsNullOrEmpty(mCurTexPath) || mCurTexPath != path)
		{
			if (DlgLoading.GetCurTexturePath() != mCurTexPath)
			{
				BgTexture.mainTexture = null;
				UEUITools.ReleaseAsset(mCurTexPath, OnTextureLoaded);
			}
			mCurTexPath = path;
			UEGlobal.GetUIAsset(mCurTexPath, OnTextureLoaded);
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && BgTexture != null)
		{
			BgTexture.mainTexture = obj as Texture;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (!string.IsNullOrEmpty(mCurTexPath) && DlgLoading.GetCurTexturePath() != mCurTexPath)
		{
			BgTexture.mainTexture = null;
			UEUITools.ReleaseAsset(mCurTexPath, OnTextureLoaded);
		}
		if (BgTexture != null)
		{
			BgTexture.mainTexture = null;
			mCurTexPath = null;
		}
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (mActivity == null || mActivity.GetState() == UEWelfareBase.ActivityState.OutofDate)
		{
			Close();
		}
	}
}
