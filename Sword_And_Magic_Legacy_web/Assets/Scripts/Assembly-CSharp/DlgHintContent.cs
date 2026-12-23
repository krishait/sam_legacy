public class DlgHintContent : DlgChild
{
	public UILabel _label;

	public void SetHintContext(string context)
	{
		_label.text = context;
	}
}
