namespace UEEngine
{
	public class UESREActiveController : UEScnRegionEvent
	{
		public uint ControllerID { get; set; }

		public UESREActiveController()
			: base(REGION_EVENT_TYPE.EVENT_ACTIVE_CONTROLLER)
		{
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			UESREActiveController uESREActiveController = data as UESREActiveController;
			if (uESREActiveController != null)
			{
				ControllerID = uESREActiveController.ControllerID;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			ControllerID = fs.Reader.ReadUInt32();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(ControllerID);
			return true;
		}
	}
}
