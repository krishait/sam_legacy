namespace UEEngine
{
	public abstract class UEScnRegionEvent
	{
		public REGION_EVENT_TYPE EventType { get; private set; }

		public uint EventID { get; set; }

		public REGION_EVENT_TRIGGER_TYPE EventTriggerType { get; set; }

		public UEScnRegionEvent(REGION_EVENT_TYPE type)
		{
			EventType = type;
		}

		public virtual void CloneData(UEScnRegionEvent data)
		{
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version >= 4)
			{
				EventID = fs.Reader.ReadUInt32();
				EventTriggerType = (REGION_EVENT_TRIGGER_TYPE)fs.Reader.ReadInt32();
			}
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(EventID);
			fs.Writer.Write((int)EventTriggerType);
			return true;
		}

		public static UEScnRegionEvent CreateEvent(REGION_EVENT_TYPE type)
		{
			UEScnRegionEvent result = null;
			switch (type)
			{
			case REGION_EVENT_TYPE.EVENT_CHANGE_ENVIRONMENT:
				result = new UESREChangeEnvironment();
				break;
			case REGION_EVENT_TYPE.EVENT_CAMERA_LOOKAT:
				result = new UESRECameraLookAt();
				break;
			case REGION_EVENT_TYPE.EVENT_CAMERA_ANIMATION:
				result = new UESRECameraAnimation();
				break;
			case REGION_EVENT_TYPE.EVENT_DYNBUILDING_ELEMENT:
				result = new UESREDynamicBuildingEvent();
				break;
			case REGION_EVENT_TYPE.EVENT_TRIGGER_BUFF:
				result = new UESREPlayerTriggerBuff();
				break;
			case REGION_EVENT_TYPE.EVENT_ACTIVE_CONTROLLER:
				result = new UESREActiveController();
				break;
			case REGION_EVENT_TYPE.EVENT_PLAY_BACKMUSIC:
				result = new UESREPlayBackMusic();
				break;
			case REGION_EVENT_TYPE.EVENT_TASK:
				result = new UESRETask();
				break;
			case REGION_EVENT_TYPE.EVENT_EXCLUSIVE_NPC:
				result = new UESREExclusiveNpc();
				break;
			case REGION_EVENT_TYPE.EVENT_TELEPORT:
				result = new UESRETeleport();
				break;
			}
			return result;
		}
	}
}
