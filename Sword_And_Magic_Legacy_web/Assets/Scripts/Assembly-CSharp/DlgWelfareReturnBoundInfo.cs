using GNET.Rpcdata;
using UnityEngine;

public class DlgWelfareReturnBoundInfo : DlgPanel
{
	public GameObject UnBoundNode;

	public GameObject BoundNode;

	public DlgGridView BoundView;

	private UEWelfareMan mWelfareMan;

	public override void OnInit()
	{
		base.OnInit();
		mWelfareMan = UEGlobal.GetWelfareMan();
		if (mWelfareMan == null)
		{
			return;
		}
		if (mWelfareMan.RoleBoundInfo == null || mWelfareMan.RoleBoundInfo.Count == 0)
		{
			if (UnBoundNode != null)
			{
				UnBoundNode.SetActive(true);
			}
			if (BoundNode != null)
			{
				BoundNode.SetActive(false);
			}
			return;
		}
		if (UnBoundNode != null)
		{
			UnBoundNode.SetActive(false);
		}
		if (BoundNode != null)
		{
			BoundNode.SetActive(true);
		}
		if (BoundView != null)
		{
			BoundView.Init(mWelfareMan.RoleBoundInfo.Count, BoundCellCreate);
			BoundView.UpdateView();
		}
	}

	private void BoundCellCreate(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = string.Format(UEGlobal.GetString("BOUND_INFO_INDEX"), index + 1);
		}
		RoleBindDetail roleBindDetail = mWelfareMan.RoleBoundInfo[index];
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
		if (cellComponent2 != null)
		{
			UEUITools.SetSpriteName(cellComponent2, UEPlayerUtil.GetHeadIcon(roleBindDetail.prof, roleBindDetail.gender));
		}
		UILabel cellComponent3 = cell.GetCellComponent<UILabel>(2);
		if (cellComponent3 != null)
		{
			string serverNameByPlayerID = UEGlobal.GetServerNameByPlayerID(roleBindDetail.roleid);
			cellComponent3.text = serverNameByPlayerID;
		}
		UILabel cellComponent4 = cell.GetCellComponent<UILabel>(3);
		if (cellComponent4 != null)
		{
			cellComponent4.text = roleBindDetail.name.getString("UNICODE");
		}
	}
}
