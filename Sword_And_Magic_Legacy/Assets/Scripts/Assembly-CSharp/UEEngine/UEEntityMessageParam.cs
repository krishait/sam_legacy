namespace UEEngine
{
	public struct UEEntityMessageParam
	{
		public UEMODEL_TYPE LoadType;

		public string Path;

		public bool IsAllLoaded;

		public string HangerName;

		public bool LoadSuccess;

		public UEEntityMessageParam(UEMODEL_TYPE type = UEMODEL_TYPE.NONE)
		{
			LoadType = type;
			Path = null;
			IsAllLoaded = false;
			HangerName = string.Empty;
			LoadSuccess = false;
		}
	}
}
