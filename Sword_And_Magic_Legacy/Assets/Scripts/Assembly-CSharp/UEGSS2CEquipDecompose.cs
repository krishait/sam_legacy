using GNET.Common;

public class UEGSS2CEquipDecompose : UEGSCmd
{
	public struct PRODUCT
	{
		public uint tid;

		public uint count;
	}

	public short result;

	public short product_count;

	public PRODUCT[] products;

	public UEGSS2CEquipDecompose()
		: base(148)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		result = os.unmarshal_short();
		if (result == 0)
		{
			product_count = os.unmarshal_short();
			products = new PRODUCT[product_count];
			for (int i = 0; i < product_count; i++)
			{
				products[i] = default(PRODUCT);
				products[i].tid = os.unmarshal_uint();
				products[i].count = os.unmarshal_uint();
			}
		}
	}
}
