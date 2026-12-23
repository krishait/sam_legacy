using UnityEngine;

public class DlgAwardCell : DlgScrollCell
{
	public UISprite IconSprite;

	public UILabel CountLabel;

	public UISprite FrameSprite;

	public UILabel NameLabel;

	public UISprite AwardAcceptedLable;

	public UITexture VIP_FrameTexture;

	private AwardType mType;

	private uint mItemTid;

	private long mCount;

	public DlgInventoryItem itemCell;

	public GameObject LifetimeCardRoot;

	public GameObject itemObject;

	public string TexturePath = "Interface&Atlas&Textures&Texture_Welfare&NorthAmerica_VIP_Frame";

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null && VIP_FrameTexture != null)
		{
			VIP_FrameTexture.mainTexture = obj as Texture;
		}
	}

	public void InitAward(AwardType type, long count, uint itemTid = 0u)
	{
		mType = type;
		mCount = count;
		mItemTid = itemTid;
		UEGlobal.GetUIAsset(TexturePath, MapTextureLoaded);
		ShowAwardAcceptedLable(false);
		ShowLifetimeCardNotice(false);
		if (type == AwardType.None)
		{
			Show(false);
		}
		else
		{
			Show(true);
		}
		if (IconSprite != null)
		{
			UEUITools.SetSpriteName(IconSprite, UECommonAward.GetCommonItemIcon(type, (int)itemTid));
		}
		switch (type)
		{
		case AwardType.BindCash:
			SetName(UEGlobal.GetString("CASH"));
			break;
		case AwardType.Cash:
			SetName(UEGlobal.GetString("CASH"));
			break;
		case AwardType.Money:
			SetName(UEGlobal.GetString("MONEY"));
			break;
		case AwardType.Item:
		{
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo(itemTid);
			if (ivrtInfo == null)
			{
				return;
			}
			if (itemCell == null)
			{
				if (itemObject != null)
				{
					itemObject.SetActive(false);
				}
				SetFrameSprite(ivrtInfo.Quality);
				SetName(ivrtInfo.GetNameWithColor());
			}
			else
			{
				if (itemObject != null)
				{
					itemObject.SetActive(true);
				}
				itemCell.SetItem(ivrtInfo);
			}
			if (CountLabel != null)
			{
				CountLabel.text = ((count <= 1) ? string.Empty : count.ToString());
				CountLabel.active = true;
			}
			return;
		}
		}
		if (itemObject != null)
		{
			itemObject.SetActive(false);
		}
		if (CountLabel != null)
		{
			CountLabel.text = ((count <= 1) ? string.Empty : count.ToString());
			CountLabel.active = true;
		}
		SetFrameSprite(4);
	}

	public void SetFrameSprite(int quality)
	{
		if (FrameSprite != null)
		{
			FrameSprite.color = UEUtility.GetQualityColor32(quality);
			FrameSprite.active = true;
		}
	}

	public void AddQualityEffect(int quality)
	{
		if (itemCell != null)
		{
			itemCell.AddQualityEffect(quality);
		}
	}

	private void SetName(string name)
	{
		if (NameLabel != null)
		{
			NameLabel.text = name;
		}
	}

	protected override void OnClick()
	{
		base.OnClick();
		ShowAwardHover();
	}

	public void ShowAwardHover()
	{
		if (mType == AwardType.Item)
		{
			UIUtility.ShowIvtrItemHover(mItemTid);
		}
	}

	public void ShowAwardAcceptedLable(bool ToShow)
	{
		if (!(AwardAcceptedLable == null))
		{
			AwardAcceptedLable.enabled = ToShow;
		}
	}

	public void ShowLifetimeCardNotice(bool ToShow)
	{
		if (!(LifetimeCardRoot == null))
		{
			LifetimeCardRoot.SetActive(ToShow);
		}
	}
}
