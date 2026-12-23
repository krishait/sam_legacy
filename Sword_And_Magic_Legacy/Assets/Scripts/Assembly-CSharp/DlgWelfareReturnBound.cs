using System.Collections.Generic;
using UnityEngine;

public class DlgWelfareReturnBound : DlgWelfareBase
{
	public UILabel KeyLabel;

	public UILabel CallBackLabel;

	public DlgGridView AwardView;

	public DlgButton CopyBtn;

	public DlgButton BoundInfoBtn;

	public UITexture Texture;

	public string TexturePath;

	private List<UECommonAward> mAwardLst;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		if (CopyBtn != null)
		{
			CopyBtn.SetOnClickCallback(CopyOnClick);
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && KeyLabel != null)
		{
			KeyLabel.text = string.Format(UEGlobal.GetString("BOUND_CODE"), hostPlayer.CID);
		}
		if (CopyBtn != null)
		{
			CopyBtn.SetOnClickCallback(CopyOnClick);
		}
		if (BoundInfoBtn != null)
		{
			BoundInfoBtn.SetOnClickCallback(BoundInfoOnClick);
		}
		if (mActivity != null)
		{
			uint param = (uint)mActivity.GetParam1();
			mAwardLst = UEMailMan.GetSystemMailAward(param);
			if (mAwardLst != null && AwardView != null)
			{
				AwardView.Init(mAwardLst.Count, PrizeViewCellCreate);
				AwardView.UpdateView();
			}
			RefreshCallBackNum();
		}
		if (Texture != null)
		{
			UEGlobal.GetUIAsset(TexturePath, TextureLoaded);
		}
	}

	private void TextureLoaded(string str, object obj)
	{
		if (obj != null && Texture != null)
		{
			Texture.mainTexture = obj as Texture;
		}
	}

	protected override void OnActivityInfoChanged()
	{
		base.OnActivityInfoChanged();
		RefreshCallBackNum();
	}

	private void RefreshCallBackNum()
	{
		int num = 0;
		UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
		if (welfareMan != null && welfareMan.RoleBoundInfo != null)
		{
			num = welfareMan.RoleBoundInfo.Count;
		}
		if (CallBackLabel != null)
		{
			CallBackLabel.text = string.Format(UEGlobal.GetString("BOUND_CALLBACK_NUM"), num);
		}
	}

	private void PrizeViewCellCreate(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (dlgAwardCell != null)
		{
			dlgAwardCell.InitAward(mAwardLst[index].AwardType, mAwardLst[index].AwardNum, (uint)mAwardLst[index].AwardId);
		}
	}

	private void CopyOnClick()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			UEUITools.CopyText(hostPlayer.CID.ToString());
		}
	}

	private void BoundInfoOnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWelfareReturnBoundInfo>();
	}

	public void RefreshBoundInfo()
	{
	}
}
