using UnityEngine;

public class DlgTowerAwardCell : DlgGridCell
{
	public DlgInventoryItem awardItem;

	public UISprite IconSprite;

	public UILabel CountLabel;

	public UISprite FrameSprite;

	public UILabel NameLabel;

	public GameObject itemObject;

	public UISprite awardGet_Icon;

	private uint itemId;

	private int itemCount;

	private bool isItemGet;

	private UEIvtrItem itemData;

	private void InitData()
	{
		itemId = 0u;
		itemCount = 0;
		isItemGet = false;
		itemData = null;
	}

	public void SetData(uint itemid, int count, bool isgetaward)
	{
		InitData();
		if (awardItem != null)
		{
			itemId = itemid;
			itemCount = count;
			isItemGet = isgetaward;
			switch (itemid)
			{
			case uint.MaxValue:
				SetItemAsBindCash();
				break;
			case 4294967294u:
				SetItemAsMoney();
				break;
			case 4294967293u:
				SetItemAsExp();
				break;
			default:
				SetItem();
				break;
			}
			if (awardGet_Icon != null)
			{
				awardGet_Icon.gameObject.SetActive(isItemGet);
			}
		}
	}

	public void ShowItem()
	{
		if (itemData != null)
		{
			UIUtility.ShowIvtrItemHover(itemData);
		}
	}

	private void SetItemAsBindCash()
	{
		SetSprite(UIAtlasMan.AtlasType.Item, "Item_Diamond_Blue");
		if (CountLabel != null)
		{
			CountLabel.text = ((itemCount <= 1) ? string.Empty : itemCount.ToString());
			CountLabel.enabled = true;
		}
		if (FrameSprite != null)
		{
			FrameSprite.color = UEUtility.GetQualityColor32(4);
			FrameSprite.enabled = true;
		}
		if (itemObject != null)
		{
			itemObject.SetActive(false);
		}
	}

	private void SetItemAsMoney()
	{
		SetSprite(UIAtlasMan.AtlasType.Item, "Gold");
		if (CountLabel != null)
		{
			CountLabel.text = ((itemCount <= 1) ? string.Empty : itemCount.ToString());
			CountLabel.enabled = true;
		}
		if (FrameSprite != null)
		{
			FrameSprite.color = UEUtility.GetQualityColor32(4);
			FrameSprite.enabled = true;
		}
		if (itemObject != null)
		{
			itemObject.SetActive(false);
		}
	}

	public void SetItemAsExp()
	{
		if (IconSprite != null)
		{
			UEUITools.SetSpriteName(IconSprite, "EXP");
		}
		if (CountLabel != null)
		{
			CountLabel.text = ((itemCount <= 1) ? string.Empty : itemCount.ToString());
			CountLabel.enabled = true;
		}
		if (FrameSprite != null)
		{
			FrameSprite.color = UEUtility.GetQualityColor32(4);
			FrameSprite.enabled = true;
		}
		if (itemObject != null)
		{
			itemObject.SetActive(false);
		}
	}

	private void SetItem()
	{
		itemData = UEIvtrItem.CreateItem(itemId, 0u, 1);
		if (itemData == null)
		{
			return;
		}
		if (itemCount != 0 && awardItem != null)
		{
			if (itemObject != null)
			{
				itemObject.SetActive(true);
			}
			awardItem.SetItem(itemData, itemCount);
			return;
		}
		if (itemObject != null)
		{
			itemObject.SetActive(false);
		}
		SetSprite(UIAtlasMan.AtlasType.Item, itemData.GetIconName());
		if (FrameSprite != null)
		{
			FrameSprite.color = UEUtility.GetQualityColor32(itemData.Quality);
		}
		if (CountLabel != null)
		{
			CountLabel.text = ((itemCount <= 1) ? string.Empty : itemCount.ToString());
			CountLabel.enabled = true;
		}
	}

	private void SetSprite(UIAtlasMan.AtlasType atlasType, string spriteName)
	{
		if (IconSprite != null)
		{
			UEUITools.SetSpriteName(IconSprite, spriteName);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		itemData = null;
	}
}
