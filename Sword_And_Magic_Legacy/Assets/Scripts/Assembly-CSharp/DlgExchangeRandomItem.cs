public class DlgExchangeRandomItem : DlgExchangeItem
{
	protected override int GetStoreID()
	{
		if (UEGlobal.GetExchangeRandomMan() != null)
		{
			return UEGlobal.GetExchangeRandomMan().GetRandomStroeID();
		}
		return 0;
	}
}
