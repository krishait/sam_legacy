using System;

namespace UEEngine
{
	public struct UEAssetLoadParam
	{
		public string Name;

		public LOADPRIORITY Priority;

		public UEBundle Bundle;

		public UEAssetMan AssetMan;

		public Action<string, object> CallAction;

		public ASSET_STAY_TYPE StayType;

		public LOAD_ASYNC AsyncType;

		public float LoadTime;

		public void Release()
		{
		}
	}
}
