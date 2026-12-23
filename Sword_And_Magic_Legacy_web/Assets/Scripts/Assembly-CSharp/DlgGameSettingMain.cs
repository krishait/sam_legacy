using UEPlatform;
using UnityEngine;

public class DlgGameSettingMain : DlgPanel
{
	public enum TabType
	{
		SYSTEM = 0,
		GAME = 1,
		OTHER = 2,
		EXTRA = 3,
		PC_CONTROLS = 4,
		COUNT = 5
	}

	public DlgTabView _tabView;

	private DlgPanel[] childs;

	public override void OnPostInit()
	{
		base.OnPostInit();
		bool isPC = Platform.CurPlatform == PLATFORM_TYPE.PLATFORM_PC || Application.platform == RuntimePlatform.WindowsPlayer || Application.isEditor;
		int tabCount = isPC ? 5 : 4;
		childs = new DlgPanel[tabCount];
		_tabView.Init(tabCount, OnTabCellCreate, OnTabCellSelect);
		_tabView.UpdateView(0);
	}

	private void OnTabCellCreate(DlgGridCell item, int index)
	{
		DlgTabCell dlgTabCell = item as DlgTabCell;
		if (dlgTabCell != null)
		{
			switch (index)
			{
			case 0:
				dlgTabCell.Init(UEGlobal.GetString("SETTING_SYSTEM"));
				break;
			case 1:
				dlgTabCell.Init(UEGlobal.GetString("SETTING_GAME"));
				break;
			case 2:
				dlgTabCell.Init(UEGlobal.GetString("SETTING_OTHER"));
				break;
			case 3:
				dlgTabCell.Init(PCLocalization.GetString("SETTING_EXTRA"));
				break;
			case 4:
				dlgTabCell.Init(PCLocalization.GetString("SETTING_PC_CONTROLS"));
				break;
			}
		}
	}

	public void TabSelect(int index)
	{
		if (_tabView != null)
		{
			_tabView.SelectCell(index);
		}
	}

	private void OnTabCellSelect(DlgGridCell item, int index)
	{
		for (int i = 0; i < childs.Length; i++)
		{
			if (index != i && childs[i] != null)
			{
				childs[i].Close();
			}
		}
		switch (index)
		{
		case 0:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgGameSetting>();
			break;
		case 1:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgGameSettingDetail>();
			break;
		case 2:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgPushSetting>();
			break;
		case 3:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgExtraSetting>();
			break;
		case 4:
			childs[index] = UEGlobal.GetUIMan().OpenDialog<DlgPCKeySetting>();
			break;
		}
	}

	public override void Close()
	{
		base.Close();
		if (childs != null)
		{
			for (int i = 0; i < childs.Length; i++)
			{
				if (childs[i] != null)
				{
					childs[i].Close();
				}
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (!UEGlobal.IsServerCentral())
		{
			UEGlobal.GetConfig().SaveGameConfigs(true);
		}
		PCInputConfig.Instance.Save();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		childs = null;
	}
}
