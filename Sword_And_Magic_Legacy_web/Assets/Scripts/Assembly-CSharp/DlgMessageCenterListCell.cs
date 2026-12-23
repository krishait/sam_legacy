public class DlgMessageCenterListCell : DlgChild
{
	public UISprite ProfessionSp;

	public UILabel NameLabel;

	public UILabel LevelLabel;

	public UILabel DescLabel;

	public DlgButton ConfirmBtn;

	public DlgButton CancelBtn;

	private UEMessageCenterMan.UEMessageProperty mProperty;

	public void InitInfo(UEMessageCenterMan.UEMessageProperty property)
	{
		mProperty = property;
		UEMessageCenterMan.InviteInfo inviteInfo = property.obj as UEMessageCenterMan.InviteInfo;
		if (inviteInfo != null)
		{
			if (ProfessionSp != null)
			{
				UEUITools.SetSpriteName(ProfessionSp, UEPlayerUtil.GetProfIcon(inviteInfo.Profession));
			}
			if (NameLabel != null)
			{
				NameLabel.text = inviteInfo.Name;
			}
			if (LevelLabel != null)
			{
				LevelLabel.text = "LV." + inviteInfo.Level;
			}
			if (DescLabel != null)
			{
				DescLabel.text = inviteInfo.Desc;
			}
		}
		if (ConfirmBtn != null)
		{
			ConfirmBtn.SetOnClickCallback(ConfirmHandler);
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelHandler);
		}
	}

	private void ConfirmHandler()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			messageCenter.ClickProperty(mProperty);
		}
		refreshUI();
	}

	private void CancelHandler()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			messageCenter.ClickProperty(mProperty, false);
		}
		refreshUI();
	}

	private void refreshUI()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (messageCenter.InvitePropertyList.Count == 0)
		{
			DlgMessageCenter dialog = UEGlobal.GetUIMan().GetDialog<DlgMessageCenter>();
			if (dialog != null && dialog.IsShow())
			{
				dialog.UpdataMessage();
			}
			UEGlobal.GetUIMan().CloseDialog<DlgMessageCenterList>();
		}
		else
		{
			DlgMessageCenterList dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMessageCenterList>();
			if (dialog2 != null && dialog2.IsShow())
			{
				dialog2.UpdataInfo();
			}
		}
	}
}
