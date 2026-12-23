using GNET.Common;

public class UEGSS2CRandomStoreData : UEGSCmd
{
	public class RandomStore
	{
		public uint store_id;

		public uint[] store_items;

		public void UnMarshal(OctetsStreamLE os)
		{
			store_id = os.unmarshal_uint();
			uint num = os.unmarshal_uint();
			if (num != 0)
			{
				store_items = new uint[num];
				for (int i = 0; i < store_items.Length; i++)
				{
					store_items[i] = os.unmarshal_uint();
				}
			}
		}
	}

	public byte isTimeUpRefresh;

	public RandomStore[] stores;

	public UEGSS2CRandomStoreData()
		: base(188)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		isTimeUpRefresh = os.unmarshal_byte();
		uint num = os.unmarshal_uint();
		if (num != 0)
		{
			stores = new RandomStore[num];
			for (int i = 0; i < stores.Length; i++)
			{
				stores[i] = new RandomStore();
				stores[i].UnMarshal(os);
			}
		}
	}
}
