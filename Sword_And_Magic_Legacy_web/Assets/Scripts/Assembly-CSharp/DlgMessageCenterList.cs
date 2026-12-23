using System.Collections.Generic;

public class DlgMessageCenterList : DlgPanel
{
	public DlgGridView GridView;

	public List<UEMessageCenterMan.UEMessageProperty> InviteList;

	public override void OnShow()
	{
		base.OnShow();
		UpdataInfo();
	}

	public void UpdataInfo()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			InviteList = messageCenter.InvitePropertyList;
			if (GridView != null)
			{
				GridView.Init(InviteList.Count, InviteCreate);
				GridView.UpdateView();
			}
		}
	}

	private void InviteCreate(DlgGridCell cell, int index)
	{
		DlgMessageCenterListCell component = cell.GetComponent<DlgMessageCenterListCell>();
		if (component != null)
		{
			component.InitInfo(InviteList[index]);
		}
	}
}
