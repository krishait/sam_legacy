public class DlgCover : DlgChild
{
	public UIWidget[] _covers;

	public override void OnInit()
	{
		base.OnInit();
		if (_covers != null && _covers.Length > 0)
		{
			for (int i = 0; i < _covers.Length; i++)
			{
				_covers[i].depth = -1;
			}
		}
	}
}
