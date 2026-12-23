using UnityEngine;

public class DlgAuctionType : MonoBehaviour
{
	public UILabel TypeNameLabel;

	private int AuctionType0;

	private int AuctionType1;

	private int AuctionType2;

	public void InitInfo(UIDataAuctionType typeInfo)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (typeInfo.type1 == -1)
			{
				AuctionType0 = hostPlayer.Profession;
			}
			else
			{
				AuctionType0 = typeInfo.type1;
			}
			if (typeInfo.type2 == -1)
			{
				AuctionType1 = hostPlayer.Profession;
			}
			else
			{
				AuctionType1 = typeInfo.type2;
			}
			if (typeInfo.type3 == -1)
			{
				AuctionType2 = hostPlayer.Profession;
			}
			else
			{
				AuctionType2 = typeInfo.type3;
			}
			if (TypeNameLabel != null)
			{
				TypeNameLabel.text = typeInfo.name;
			}
		}
	}

	public void Select()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.CurMainType = AuctionType0;
			auctionMan.CurSubType = AuctionType1;
			auctionMan.CurLeafType = AuctionType2;
			auctionMan.CurPage = 0u;
			auctionMan.CurSearchType = UEAuctionMan.SearchType.Condition;
			auctionMan.AuctionSearch();
		}
	}
}
