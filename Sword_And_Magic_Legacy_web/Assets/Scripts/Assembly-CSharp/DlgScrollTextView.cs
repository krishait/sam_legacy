public class DlgScrollTextView : DlgScrollView
{
	public string testLabel;

	protected string mText;

	protected UILabel mTextLabel;

	public void SetText(string text)
	{
		mText = text;
		Init(1, OnCreateTextCell);
		UpdateView();
	}

	private void OnCreateTextCell(DlgGridCell cell, int index)
	{
		if (cell != null)
		{
			mTextLabel = cell.GetCellComponent<UILabel>(0);
			if (mTextLabel != null)
			{
				mTextLabel.text = mText;
			}
		}
	}
}
