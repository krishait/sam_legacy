public class DlgServantEquipItem : DlgInventoryItem
{
	public override void ShowFakeQuality(int quality)
	{
		AddQualityEffect(quality);
		if (_nameLabel != null)
		{
			_nameLabel.color = UEUtility.GetQualityColor32(quality);
		}
		if (_frame != null)
		{
			UEUITools.SetSpriteName(_frame, GetQualitySprite(quality));
		}
		if (ReinforceBg != null)
		{
			ReinforceBg.color = UEUtility.GetQualityColor32(quality);
		}
	}

	protected override void ShowItem(bool isShow)
	{
		base.ShowItem(isShow);
		_frame.gameObject.SetActive(true);
		if (!isShow)
		{
			ShowFakeQuality(0);
		}
	}

	private string GetQualitySprite(int quality)
	{
		switch (quality)
		{
		case 4:
			return "Main_MLZB00_01Zi";
		case 5:
			return "Main_MLZB00_02Cheng";
		case 6:
			return "Main_MLZB00_03Hong";
		case 7:
			return "Main_MLZB00_04Feng";
		default:
			return "Main_MLZB00_ActiveButton";
		}
	}
}
