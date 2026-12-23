public class DlgItemHoverMsg : DlgChild
{
	public DlgInventoryItem InventoryItem;

	public UILabel Name;

	public UISprite LockIcon;

	public UILabel Num;

	public UILabel Lv;

	public DlgContainer LvRoot;

	public UILabel Desc;

	public UILabel ExtraDesc;

	public void Init(UEIvtrItem item, UIDataIvtrItem itemData)
	{
		if (item == null)
		{
			return;
		}
		if (itemData != null)
		{
			if (LvRoot != null)
			{
				LvRoot.Show(itemData.level > 0);
			}
			if (Lv != null)
			{
				Lv.gameObject.SetActive(true);
				Lv.text = itemData.level.ToString();
			}
			if (Desc != null)
			{
				Desc.gameObject.SetActive(true);
				string text = UIUtility.ParseText(itemData.desc);
				Desc.text = text;
			}
			if (ExtraDesc != null)
			{
				ExtraDesc.gameObject.SetActive(true);
				if (item.ClassID == IVTR_ITEMCLASS.ICID_GEM)
				{
					ExtraDesc.text = (item as UEIvtrGem).GetAddonPropDesc();
				}
				else
				{
					ExtraDesc.text = itemData.extraDesc;
				}
			}
		}
		else
		{
			if (LvRoot != null)
			{
				LvRoot.Show(false);
			}
			if (Lv != null)
			{
				Lv.gameObject.SetActive(false);
			}
			if (Desc != null)
			{
				Desc.gameObject.SetActive(false);
			}
			if (ExtraDesc != null)
			{
				ExtraDesc.gameObject.SetActive(false);
			}
		}
		if (Name != null)
		{
			Name.text = item.Name;
			UIUtility.AppendDebugID(Name, item.Tid);
		}
		if (InventoryItem != null)
		{
			InventoryItem.SetItem(item);
		}
		if (Num != null)
		{
			Num.text = item.Count.ToString();
		}
	}
}
