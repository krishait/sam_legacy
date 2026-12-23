public class DlgHomePointCell : DlgGridCell
{
	public UILabel name_Label;

	public UILabel type_Label;

	public UILabel value_Label;

	public void SetNameAndValue(string name, string type, int value)
	{
		if (name_Label != null)
		{
			name_Label.text = name;
		}
		if (type_Label != null)
		{
			type_Label.text = type;
		}
		if (value_Label != null)
		{
			value_Label.text = ((value >= 0) ? ("+" + value) : value.ToString());
		}
	}
}
