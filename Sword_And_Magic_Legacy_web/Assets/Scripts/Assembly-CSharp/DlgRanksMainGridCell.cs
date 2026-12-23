public class DlgRanksMainGridCell : DlgGridCell
{
	public UILabel NameLabel;

	public void Init(int index, UIDataRank data)
	{
		if (NameLabel != null)
		{
			NameLabel.text = data.name;
		}
	}
}
