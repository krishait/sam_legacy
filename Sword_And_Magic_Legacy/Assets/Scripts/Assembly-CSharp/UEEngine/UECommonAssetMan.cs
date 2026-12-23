namespace UEEngine
{
	public class UECommonAssetMan : UEAssetMan
	{
		public UECommonAssetMan(UEDLCMan parent)
			: base(parent)
		{
		}

		internal bool PreloadBundle(string bundleName)
		{
			UEBundle bundle = GetBundle(bundleName);
			if (bundle == null)
			{
				return false;
			}
			bundle.PreLoadBundle();
			return true;
		}
	}
}
