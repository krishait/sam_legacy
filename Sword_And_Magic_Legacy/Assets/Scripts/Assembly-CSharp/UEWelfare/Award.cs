namespace UEWelfare
{
	public class Award
	{
		public int awardID;

		public int awardAmount;

		public int awardProf;

		public AwardType GetAwardType()
		{
			if (awardID == -3)
			{
				return AwardType.Exp;
			}
			if (awardID == -2)
			{
				return AwardType.Money;
			}
			if (awardID == -1)
			{
				return AwardType.BindCash;
			}
			if (awardID > 0)
			{
				return AwardType.Item;
			}
			return AwardType.None;
		}
	}
}
