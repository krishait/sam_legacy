public class DlgGemChangeCell : DlgGridCell
{
	public DlgInventoryItem inventoryItem;

	public void SetItem(UEIvtrItem item)
	{
		if (inventoryItem != null)
		{
			inventoryItem.SetItem(item);
		}
	}
}
