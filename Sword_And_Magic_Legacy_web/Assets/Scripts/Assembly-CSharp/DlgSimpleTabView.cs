public class DlgSimpleTabView : DlgSimpleGridView
{
	public override void OnInit()
	{
		base.OnInit();
		base.NotSelectIfIndexSame = true;
	}

	public void Init(DelegateCellEvent selectCellCallback = null)
	{
		Init(null, selectCellCallback);
	}
}
