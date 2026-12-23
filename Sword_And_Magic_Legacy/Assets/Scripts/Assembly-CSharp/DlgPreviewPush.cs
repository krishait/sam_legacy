using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgPreviewPush : DlgPanel
{
	public DlgButton NextLayerBtn;

	public DlgButton LinkBtn;

	public DlgCheckBox CheckBox;

	public DlgButton PreBtn;

	public DlgButton NextBtn;

	public UILabel TitleLabel;

	public UITexture BgTex;

	public UILabel TimeLabel;

	public UILabel CountdonwLabel;

	public UILabel DescLabel;

	private List<List<UIDataPreviewPush>> mDataLayerLst = new List<List<UIDataPreviewPush>>();

	private List<bool> mIsNotShowToday = new List<bool>();

	private List<UIDataPreviewPush> mDataLst;

	private int mCurIndex;

	private int mCurLayer;

	private UEPreviewPush mPreviewPushMan;

	private const bool mDefaultNotShowToday = false;

	public override void OnInit()
	{
		base.OnInit();
		mPreviewPushMan = UEGlobal.GetPreviewPush();
		if (LinkBtn != null)
		{
			LinkBtn.SetOnClickCallback(OnLinkBtnClick);
		}
		if (PreBtn != null)
		{
			PreBtn.SetOnClickCallback(OnPreBtnClick);
		}
		if (NextBtn != null)
		{
			NextBtn.SetOnClickCallback(OnNextBtnClick);
		}
		if (NextLayerBtn != null)
		{
			NextLayerBtn.SetOnClickCallback(OnNextLayerBtnClick);
		}
	}

	private void OnLinkBtnClick()
	{
		if (mDataLst != null && mCurIndex >= 0 && mCurIndex < mDataLst.Count)
		{
			UELinkOperateMan linkOperateMan = UEGlobal.GetLinkOperateMan();
			int linkOperateId = mDataLst[mCurIndex].linkOperateId;
			if (linkOperateId > 0 && linkOperateMan != null)
			{
				linkOperateMan.LinkOperate(linkOperateId, string.Empty);
			}
		}
	}

	public void InitData(List<List<UIDataPreviewPush>> lst)
	{
		if (lst == null || lst.Count == 0)
		{
			return;
		}
		mDataLayerLst = lst;
		if (mIsNotShowToday != null)
		{
			mIsNotShowToday.Clear();
			if (mDataLayerLst != null)
			{
				for (int i = 0; i < mDataLayerLst.Count; i++)
				{
					mIsNotShowToday.Add(false);
				}
			}
		}
		if (CheckBox != null)
		{
			CheckBox.SetChecked(false, false);
		}
		mCurLayer = 0;
		mCurIndex = 0;
		mDataLst = mDataLayerLst[mCurLayer];
		RefreshUI();
	}

	private void OnPreBtnClick()
	{
		if (mCurIndex > 0)
		{
			mCurIndex--;
			RefreshUI();
		}
	}

	private void OnNextBtnClick()
	{
		if (mDataLst != null && mCurIndex < mDataLst.Count - 1)
		{
			mCurIndex++;
			RefreshUI();
		}
	}

	private void OnNextLayerBtnClick()
	{
		if (mIsNotShowToday != null && mCurLayer < mIsNotShowToday.Count && CheckBox != null)
		{
			mIsNotShowToday[mCurLayer] = CheckBox.IsChecked();
		}
		mCurLayer++;
		if (mDataLayerLst == null || mCurLayer >= mDataLayerLst.Count || mCurLayer < 0)
		{
			Close();
			return;
		}
		mCurIndex = 0;
		mDataLst = mDataLayerLst[mCurLayer];
		if (CheckBox != null)
		{
			CheckBox.SetChecked(false, false);
		}
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (mDataLst == null || mCurIndex >= mDataLst.Count || mCurIndex < 0)
		{
			return;
		}
		if (PreBtn != null)
		{
			PreBtn.Show(mCurIndex > 0);
		}
		if (NextBtn != null)
		{
			NextBtn.Show(mCurIndex < mDataLst.Count - 1);
		}
		UIDataPreviewPush uIDataPreviewPush = mDataLst[mCurIndex];
		if (TitleLabel != null)
		{
			TitleLabel.text = uIDataPreviewPush.title;
		}
		if (TimeLabel != null)
		{
			if (uIDataPreviewPush.isShowTime)
			{
				TimeLabel.text = uIDataPreviewPush.timeDesc;
			}
			else
			{
				TimeLabel.text = string.Empty;
			}
		}
		if (CountdonwLabel != null)
		{
			if (uIDataPreviewPush.isShowCountdown)
			{
				if (mPreviewPushMan != null)
				{
					DateTime startTime;
					DateTime endTime;
					mPreviewPushMan.GetTime(uIDataPreviewPush, out startTime, out endTime);
					DateTime servLocalTime = UETimeUtil.GetServLocalTime();
					TimeSpan timeSpan = endTime - servLocalTime;
					CountdonwLabel.text = string.Format(uIDataPreviewPush.countdownDesc, (int)timeSpan.TotalDays);
				}
			}
			else
			{
				CountdonwLabel.text = string.Empty;
			}
		}
		if (DescLabel != null)
		{
			DescLabel.text = uIDataPreviewPush.desc;
		}
		UEGlobal.GetUIAsset(uIDataPreviewPush.bgPath, TextureLoaded, true);
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null && BgTex != null)
		{
			BgTex.mainTexture = obj as Texture;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (mDataLst == null || mDataLst == null || mDataLst.Count == 0 || (mIsNotShowToday == null && mDataLayerLst != null))
		{
			return;
		}
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return;
		}
		for (int i = 0; i < mDataLayerLst.Count; i++)
		{
			if (i < mIsNotShowToday.Count && mIsNotShowToday[i])
			{
				for (int j = 0; j < mDataLayerLst[i].Count; j++)
				{
					config.ApplyPreviewPushInfo(mDataLayerLst[i][j].id);
				}
			}
		}
		config.SaveGameConfigs(true);
	}
}
