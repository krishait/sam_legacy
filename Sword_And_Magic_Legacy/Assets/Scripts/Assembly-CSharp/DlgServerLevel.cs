using System;
using UnityEngine;

public class DlgServerLevel : DlgPanel
{
	[Serializable]
	public class ServerStageNode
	{
		public GameObject Root;

		public GameObject CurStageRoot;

		public GameObject NoCurStageRoot;

		public void Show(bool isCurStage)
		{
			if (Root != null)
			{
				Root.SetActive(true);
			}
			if (NoCurStageRoot != null)
			{
				NoCurStageRoot.SetActive(!isCurStage);
			}
			if (CurStageRoot != null)
			{
				CurStageRoot.SetActive(isCurStage);
				if (isCurStage)
				{
					UEUITools.PlayTween(CurStageRoot, 10);
				}
			}
		}

		public void Hide()
		{
			if (Root != null)
			{
				Root.SetActive(false);
			}
		}
	}

	public ServerStageNode[] ServerStages;

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	private int mCurStage;

	private int mMaxStage;

	private int mCurSelectStage;

	public override void OnInit()
	{
		base.OnInit();
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(OnPreBtnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(OnNextBtnClick);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && ServerStages != null)
		{
			mCurStage = hostPlayer.ServerStage;
		}
		ServerProgressConfig serverProgressConfig = UEDataUtil.GetServerProgressConfig();
		if (serverProgressConfig != null)
		{
			for (int i = 0; i < serverProgressConfig.progress.Length; i++)
			{
				if (serverProgressConfig.progress[i].top_n == 0)
				{
					mMaxStage = i - 1;
					break;
				}
			}
		}
		mCurSelectStage = mCurStage;
		UpdateStageInfo();
	}

	private void UpdateStageInfo()
	{
		if (PreBtn != null)
		{
			PreBtn.SetEnable(mCurSelectStage != 0);
			PreBtn.SetGray(mCurSelectStage == 0);
		}
		if (NextBtn != null)
		{
			NextBtn.SetEnable(mCurSelectStage < mMaxStage);
			NextBtn.SetGray(mCurSelectStage >= mMaxStage);
		}
		if (ServerStages == null)
		{
			return;
		}
		for (int i = 0; i < ServerStages.Length; i++)
		{
			if (ServerStages[i] != null)
			{
				if (i != mCurSelectStage)
				{
					ServerStages[i].Hide();
				}
				else
				{
					ServerStages[i].Show(mCurSelectStage == mCurStage);
				}
			}
		}
	}

	private void OnPreBtnClick()
	{
		if (mCurSelectStage > 0)
		{
			mCurSelectStage--;
			UpdateStageInfo();
		}
	}

	private void OnNextBtnClick()
	{
		if (mCurSelectStage < mMaxStage)
		{
			mCurSelectStage++;
			UpdateStageInfo();
		}
	}
}
