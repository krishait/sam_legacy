using System.Collections.Generic;

public class DlgLevelUnlock : DlgPanel
{
	private struct operate_info
	{
		public string imgName;

		public int operateId;
	}

	public DlgButton _mainCon;

	public DlgGridView _currentGridView;

	public DlgGridView _nextGridView;

	public UILabel _attributeLabel;

	private const int MAX_NUM = 6;

	private List<operate_info> currentInfo;

	private List<operate_info> nextInfo;

	public override void OnInit()
	{
		base.OnInit();
		_mainCon.SetOnClickCallback(OnClickClose);
	}

	private void OnClickClose()
	{
		Close();
	}

	public override void OnShow()
	{
		base.OnShow();
		UpDataCon();
	}

	private void UpDataCon()
	{
		int profession = UEGlobal.GetHostPlayer().Profession;
		int level = UEGlobal.GetHostPlayer().Level;
		CHARACTER_CLASS_CONFIG characterClassConfig = UEDataUtil.GetCharacterClassConfig(profession);
		CHARACTER_CLASS_CONFIG.PROF_LVL_PROP pROF_LVL_PROP = null;
		for (int i = 1; i < characterClassConfig.lvl_prop_data.Length; i++)
		{
			if (level <= characterClassConfig.lvl_prop_data[i].level_required)
			{
				pROF_LVL_PROP = characterClassConfig.lvl_prop_data[i - 1];
				break;
			}
		}
		if (pROF_LVL_PROP == null)
		{
			return;
		}
		_attributeLabel.text = string.Format(UEGlobal.GetString("LEVEL_UP_ATTRIBUTE"), pROF_LVL_PROP.lvlup_hp, pROF_LVL_PROP.lvlup_defence, pROF_LVL_PROP.lvlup_max_att);
		List<UIDataGradeUp> lstGradeUp = UIDataUtil.GetLstGradeUp();
		UIDataGradeUp uIDataGradeUp = null;
		UIDataGradeUp uIDataGradeUp2 = null;
		for (int j = 0; j < lstGradeUp.Count; j++)
		{
			if (lstGradeUp[j].level == level)
			{
				uIDataGradeUp = lstGradeUp[j];
			}
			if (lstGradeUp[j].level == level + 1)
			{
				uIDataGradeUp2 = lstGradeUp[j];
			}
		}
		if (uIDataGradeUp == null)
		{
			uIDataGradeUp = new UIDataGradeUp();
		}
		if (uIDataGradeUp2 == null)
		{
			uIDataGradeUp2 = new UIDataGradeUp();
		}
		currentInfo = new List<operate_info>();
		nextInfo = new List<operate_info>();
		AddData(currentInfo, uIDataGradeUp.imgName0, uIDataGradeUp.operationID0);
		AddData(currentInfo, uIDataGradeUp.imgName1, uIDataGradeUp.operationID1);
		AddData(currentInfo, uIDataGradeUp.imgName2, uIDataGradeUp.operationID2);
		AddData(currentInfo, uIDataGradeUp.imgName3, uIDataGradeUp.operationID3);
		AddData(currentInfo, uIDataGradeUp.imgName4, uIDataGradeUp.operationID4);
		AddData(currentInfo, uIDataGradeUp.imgName5, uIDataGradeUp.operationID5);
		AddData(nextInfo, uIDataGradeUp2.imgName0, uIDataGradeUp2.operationID0);
		AddData(nextInfo, uIDataGradeUp2.imgName1, uIDataGradeUp2.operationID1);
		AddData(nextInfo, uIDataGradeUp2.imgName2, uIDataGradeUp2.operationID2);
		AddData(nextInfo, uIDataGradeUp2.imgName3, uIDataGradeUp2.operationID3);
		AddData(nextInfo, uIDataGradeUp2.imgName4, uIDataGradeUp2.operationID4);
		AddData(nextInfo, uIDataGradeUp2.imgName5, uIDataGradeUp2.operationID5);
		_currentGridView.Init(currentInfo.Count, CCreateBack, CSelectBack);
		_currentGridView.UpdateView();
		_nextGridView.Init(currentInfo.Count, NCreateBack);
		_nextGridView.UpdateView();
	}

	private void AddData(List<operate_info> list, string img, int operateId)
	{
		if (img != string.Empty && img != null)
		{
			list.Add(new operate_info
			{
				imgName = img,
				operateId = operateId
			});
		}
	}

	private void CCreateBack(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		UEUITools.SetSpriteName(cellComponent, currentInfo[index].imgName);
	}

	private void CSelectBack(DlgGridCell cell, int index)
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(currentInfo[index].operateId, string.Empty);
		}
	}

	private void NCreateBack(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		UEUITools.SetSpriteName(cellComponent, nextInfo[index].imgName);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		currentInfo = null;
		nextInfo = null;
	}
}
