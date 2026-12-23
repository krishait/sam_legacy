public class DlgItemCountSet : DlgItemCountSetBase
{
	protected override void ClickSureBtn()
	{
		base.ClickSureBtn();
		Close();
		DlgMailEdit dialog = UEGlobal.GetUIMan().GetDialog<DlgMailEdit>();
		if (dialog != null)
		{
			dialog.SetItemCount(base.ItemCount);
		}
	}

	protected override int GetDefaultItemCount()
	{
		return _maxValue;
	}
}
