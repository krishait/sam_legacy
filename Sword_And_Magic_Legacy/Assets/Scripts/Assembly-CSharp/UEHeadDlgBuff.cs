public class UEHeadDlgBuff : UEHeadDlgBase
{
	public DlgBuffCell CuffCell;

	public UEHeadDlgBuff(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		CuffCell = lableMan.CreateBuffCell();
		mDlgObj = CuffCell.gameObject;
		CuffCell.Init();
	}

	public override float GetHeight()
	{
		return 46f;
	}

	public override void clear()
	{
		base.clear();
		CuffCell.SetInfo(null);
	}
}
