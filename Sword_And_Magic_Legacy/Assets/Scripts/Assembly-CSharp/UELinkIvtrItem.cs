using System.Collections.Generic;

public class UELinkIvtrItem : UEEditItemBase
{
	public int slot;

	public IVTR_TYPE type;

	private UEIvtrItem mIvtrItem;

	public UELinkIvtrItem()
		: base(UEEditItemType.IvtrItem)
	{
	}

	public void SetItemInfo(IVTR_TYPE ivrtType, int slot)
	{
		type = ivrtType;
		this.slot = slot;
		UEIvtrItem packItem = UEGlobal.GetPackItem(type, slot);
		if (packItem != null)
		{
			mIvtrItem = packItem.Clone();
		}
	}

	public void SetItemInfo(UEIvtrItem ivtrItem)
	{
		mIvtrItem = ivtrItem;
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}>", (int)type, slot);
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count < 4)
		{
			return;
		}
		string[] array = list[3].Split('|');
		if (array != null && array.Length == 2)
		{
			type = IVTR_TYPE.IVTR_INVALID;
			int result;
			if (int.TryParse(array[0], out result))
			{
				type = (IVTR_TYPE)result;
			}
			int.TryParse(array[1], out slot);
		}
	}

	public override void DoLink()
	{
		if (mIvtrItem != null)
		{
			UIUtility.ShowIvtrItemHover(mIvtrItem);
		}
	}

	public static UELinkIvtrItem CreateLinkItem(UEIvtrItem ivtrItem)
	{
		UELinkIvtrItem uELinkIvtrItem = UEEditItemBase.CreateItem(UEEditItemType.IvtrItem) as UELinkIvtrItem;
		if (uELinkIvtrItem != null)
		{
			string strName;
			string text;
			UEChatMan.TransformItemColorName(ivtrItem, out strName, out text);
			uELinkIvtrItem.Name = strName;
			uELinkIvtrItem.Color = text;
			uELinkIvtrItem.SetItemInfo(ivtrItem);
			uELinkIvtrItem.CreateContent();
		}
		return uELinkIvtrItem;
	}

	public static UELinkIvtrItem CreateLinkItem(IVTR_TYPE ivrtType, int slot)
	{
		UEIvtrItem packItem = UEGlobal.GetPackItem(ivrtType, slot);
		if (packItem != null)
		{
			return CreateLinkItem(packItem.Clone());
		}
		return null;
	}
}
