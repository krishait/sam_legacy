public class DlgApocalypseSpecialEvent : DlgPanel
{
	public UILabel eventDescription_Label;

	public DlgGridView eventSelections_View;

	private UEHostApocalypseMaze.MazeGridInfo mGridInfo;

	private APOCALYPSE_MYSTIC_CONFIG mConfig;

	public override void OnInit()
	{
		base.OnInit();
		mGridInfo = null;
		mConfig = null;
		SetPanelEmpty();
	}

	private void SetPanelEmpty()
	{
		if (eventDescription_Label != null)
		{
			eventDescription_Label.text = string.Empty;
		}
		if (eventSelections_View != null)
		{
			eventSelections_View.Init(0, null);
			eventSelections_View.UpdateView();
		}
	}

	public void InitSpeicalEvent(UEHostApocalypseMaze.MazeGridInfo info)
	{
		if (info != null)
		{
			mGridInfo = info;
			int specialEventTid = mGridInfo.specialEventTid;
			APOCALYPSE_MYSTIC_CONFIG apocalypseMysticConfig = UEDataUtil.GetApocalypseMysticConfig((uint)specialEventTid);
			if (apocalypseMysticConfig != null)
			{
				SetEvent(apocalypseMysticConfig);
			}
			else
			{
				SetPanelEmpty();
			}
		}
		else
		{
			SetPanelEmpty();
		}
	}

	private void SetEvent(APOCALYPSE_MYSTIC_CONFIG config)
	{
		mConfig = config;
		if (mConfig == null)
		{
			return;
		}
		if (eventDescription_Label != null)
		{
			eventDescription_Label.text = UEGlobal.GetDataMan().GetTextByID(mConfig.event_description_id);
		}
		if (eventSelections_View != null)
		{
			if (mConfig.used_condition_num > 0)
			{
				eventSelections_View.Init(mConfig.used_condition_num, OnCreateEventCell, OnSelectEventCell);
				eventSelections_View.UpdateView();
			}
			else
			{
				eventSelections_View.Init(0, null);
				eventSelections_View.UpdateView();
			}
		}
	}

	private void OnCreateEventCell(DlgGridCell cell, int index)
	{
		DlgApocalypseMazeSpecialEventCell dlgApocalypseMazeSpecialEventCell = cell as DlgApocalypseMazeSpecialEventCell;
		if (dlgApocalypseMazeSpecialEventCell != null && mConfig != null && mConfig.conditions != null && mConfig.conditions.Length > index && index >= 0)
		{
			dlgApocalypseMazeSpecialEventCell.SetEventCondition(mConfig.conditions[index]);
		}
	}

	private void OnSelectEventCell(DlgGridCell cell, int index)
	{
		DlgApocalypseMazeSpecialEventCell dlgApocalypseMazeSpecialEventCell = cell as DlgApocalypseMazeSpecialEventCell;
		if (dlgApocalypseMazeSpecialEventCell != null && mConfig != null && mConfig.conditions != null && mConfig.conditions.Length > index && index >= 0 && mGridInfo != null)
		{
			string text = string.Format(UEGlobal.GetString("APOCALYPSE_SELECTION"));
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, string.Empty, PopUpEnterInstCall, index);
		}
	}

	private void PopUpEnterInstCall(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		int num = (int)info1;
		if (num >= 0)
		{
			UEHostApocalypseMaze apocalypseMazeMan = UEGlobal.GetApocalypseMazeMan();
			if (apocalypseMazeMan != null)
			{
				apocalypseMazeMan.SpecialGridChoose(mGridInfo.gridIndex, num, true);
			}
		}
	}
}
