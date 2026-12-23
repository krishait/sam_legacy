using System.Collections.Generic;
using GNET.Rpcdata;
using UnityEngine;

public class DlgWelfareReturnBind : DlgWelfareBase
{
	public GameObject UnBindNode;

	public UIInput CodeInput;

	public DlgButton GetPrizeBtn;

	public DlgGridView PrizeView;

	public GameObject BindNode;

	public UISprite Icon;

	public UILabel ServerLabel;

	public UILabel RoleNameLabel;

	private List<UECommonAward> mAwardLst;

	protected override void OnInitActivity()
	{
		base.OnInitActivity();
		RefreshBindInfo();
	}

	public void RefreshBindInfo()
	{
		if (UnBindNode != null)
		{
			UnBindNode.SetActive(true);
		}
		if (BindNode != null)
		{
			BindNode.SetActive(false);
		}
		if (GetPrizeBtn != null)
		{
			GetPrizeBtn.SetOnClickCallback(PrizeBtnOnClick);
		}
		if (mActivity != null)
		{
			uint param = (uint)mActivity.GetParam1();
			mAwardLst = UEMailMan.GetSystemMailAward(param);
			if (mAwardLst != null && PrizeView != null)
			{
				PrizeView.Init(mAwardLst.Count, PrizeViewCellCreate);
				PrizeView.UpdateView();
			}
		}
		UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
		RoleBindDetail roleBindDetail = null;
		if (welfareMan != null && welfareMan.RoleBindInfo != null && welfareMan.RoleBindInfo.Count > 0)
		{
			roleBindDetail = welfareMan.RoleBindInfo[0];
		}
		if (roleBindDetail == null)
		{
			if (UnBindNode != null)
			{
				UnBindNode.SetActive(true);
			}
			if (BindNode != null)
			{
				BindNode.SetActive(false);
			}
			return;
		}
		if (BindNode != null)
		{
			BindNode.SetActive(true);
		}
		if (UnBindNode != null)
		{
			UnBindNode.SetActive(false);
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(roleBindDetail.prof, roleBindDetail.gender));
		}
		if (ServerLabel != null)
		{
			string serverNameByPlayerID = UEGlobal.GetServerNameByPlayerID(roleBindDetail.roleid);
			ServerLabel.text = serverNameByPlayerID;
		}
		if (RoleNameLabel != null)
		{
			RoleNameLabel.text = roleBindDetail.name.getString("UNICODE");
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

	private void PrizeBtnOnClick()
	{
		if (CodeInput != null && !string.IsNullOrEmpty(CodeInput.value))
		{
			long result = 0L;
			if (long.TryParse(CodeInput.value, out result))
			{
				UEC2SCmd.BindPartner(result, mActivity.GetID());
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("BIND_CODE_ERR"));
			}
		}
	}
}
