using UnityEngine;

public class DlgExchangeType : DlgChild
{
	public UILabel NameLabel;

	public UILabel MoneyLabel;

	public GameObject MoneyNode;

	public GameObject ItemNode;

	public UISprite Icon;

	public UISprite Icon1;

	private UIDataExchange mConfig;

	public void SetConfig(UIDataExchange config)
	{
		mConfig = config;
		if (NameLabel != null)
		{
			NameLabel.text = mConfig.name;
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, mConfig.icon);
		}
		if (Icon1 != null)
		{
			UEUITools.SetSpriteName(Icon1, mConfig.icon);
		}
		if (MoneyNode != null)
		{
			MoneyNode.SetActive(false);
		}
		if (ItemNode != null)
		{
			ItemNode.SetActive(true);
		}
	}

	public void Refresh()
	{
		if (mConfig.token_type == -1)
		{
			if (MoneyLabel != null)
			{
				UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
				if (hostTreasure != null)
				{
					MoneyLabel.text = hostTreasure.GetTotalCashStr();
				}
			}
		}
		else if (mConfig.token_type == -2)
		{
			if (MoneyLabel != null)
			{
				UEHostTreasure hostTreasure2 = UEGlobal.GetHostTreasure();
				if (hostTreasure2 != null)
				{
					MoneyLabel.text = hostTreasure2.GetMoneyStr();
				}
			}
		}
		else
		{
			if (mConfig.token_type == 0)
			{
				return;
			}
			if (mConfig.token_type == 1)
			{
				if (MoneyLabel != null)
				{
					UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
					if (hostPackSet != null)
					{
						MoneyLabel.text = hostPackSet.GetItemNum((uint)mConfig.token_id).ToString();
					}
				}
			}
			else if (mConfig.token_type != 2 && mConfig.token_type == 3 && MoneyLabel != null)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				if (hostPlayer != null)
				{
					MoneyLabel.text = hostPlayer.StoreExp.ToString();
				}
			}
		}
	}
}
