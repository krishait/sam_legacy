public class DlgTabCell : DlgGridCell
{
	public UILabel _name;

	public void Init(string name)
	{
		if (_name != null)
		{
			_name.text = name;
		}
	}
}
