using UEEngine;

public class FlowerInfo
{
	public int flowerNum;

	public int GetPrice()
	{
		if (UEDataUtil.GetSpecialIDConfig() == null)
		{
			return 0;
		}
		return flowerNum * UEDataUtil.GetSpecialIDConfig().flower_item_price;
	}

	public static int GetCostAfterDiscount(int index, int costCash)
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return costCash;
		}
		return UEMathUtil.Ceil((float)costCash * specialIDConfig.senf_flower_discount[index]);
	}
}
