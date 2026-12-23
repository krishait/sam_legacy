using System.Collections.Generic;
using UENPCDef;
using UnityEngine;

public class DlgServantShape : DlgPanel
{
	public DlgScrollView ShapeScrollView;

	private List<UIDataServantShape> mDatas;

	public override void OnInit()
	{
		base.OnInit();
		if (UEGlobal.GetHostServant() != null)
		{
			mDatas = UEGlobal.GetHostServant().GetProfServantShapes();
			ShapeScrollView.NotSelectIfIndexSame = true;
			ShapeScrollView.Init(mDatas.Count, OnCreateScrollCell, OnSelectScrollCell);
			ShapeScrollView.UpdateView(0);
		}
	}

	public void UpdateView()
	{
		ShapeScrollView.NotSelectIfIndexSame = false;
		ShapeScrollView.UpdateView(ShapeScrollView.CurSelectlIndex);
		ShapeScrollView.NotSelectIfIndexSame = true;
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgServantShapeCell dlgServantShapeCell = cell as DlgServantShapeCell;
		DATA_TYPE dt;
		SERVANT_SHAPE_CONFIG baseData = UEGlobal.GetDataMan().GetData(mDatas[index].tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_SHAPE_CONFIG;
		DATA_TYPE dt2;
		AWAKE_LUCKY_CONFIG baseAwakeData = UEGlobal.GetDataMan().GetData(mDatas[index].awake_tid, ID_SPACE.ID_SPACE_CONFIG, out dt2) as AWAKE_LUCKY_CONFIG;
		if (dlgServantShapeCell != null)
		{
			dlgServantShapeCell.Init(mDatas[index], baseData, baseAwakeData);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		DlgServantShapeCell dlgServantShapeCell = cell as DlgServantShapeCell;
		DlgDemoNPC dialog = GetDialog<DlgDemoNPC>();
		if (dialog != null && UEGlobal.CanLoadUIModel(UEConfig.UIModelID.NPC_SERVANT_SHAPE))
		{
			dialog.LoadDemoNpc(dlgServantShapeCell.ShapeConf.model_path);
			dialog.SetDefaultAction(NPC_ACTION.ACT_STAND);
			dialog.SetScale(dlgServantShapeCell.ShapeConf.model_ui_scale);
			dialog.SetOffset(new Vector3(0f, dlgServantShapeCell.ShapeConf.model_ui_offset_y, 0f));
		}
		DATA_TYPE dt;
		SERVANT_SHAPE_CONFIG sERVANT_SHAPE_CONFIG = UEGlobal.GetDataMan().GetData(mDatas[index].tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as SERVANT_SHAPE_CONFIG;
		DlgServantShapeDetail dialog2 = UEGlobal.GetUIMan().GetDialog<DlgServantShapeDetail>();
		if (dialog2 != null)
		{
			dialog2.Init(dlgServantShapeCell);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mDatas = null;
	}
}
