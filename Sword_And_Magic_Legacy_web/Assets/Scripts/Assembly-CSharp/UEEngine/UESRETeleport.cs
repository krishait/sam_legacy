namespace UEEngine
{
	public class UESRETeleport : UEScnRegionEvent
	{
		public int DungeonId { get; set; }

		public TELEPORTTYPE TeleportType { get; set; }

		public int HomeIndex { get; set; }

		public UESRETeleport()
			: base(REGION_EVENT_TYPE.EVENT_TELEPORT)
		{
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			UESRETeleport uESRETeleport = data as UESRETeleport;
			if (uESRETeleport != null)
			{
				DungeonId = uESRETeleport.DungeonId;
				TeleportType = uESRETeleport.TeleportType;
				HomeIndex = uESRETeleport.HomeIndex;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			DungeonId = fs.Reader.ReadInt32();
			TeleportType = (TELEPORTTYPE)fs.Reader.ReadUInt32();
			HomeIndex = fs.Reader.ReadInt32();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(DungeonId);
			fs.Writer.Write((uint)TeleportType);
			fs.Writer.Write(HomeIndex);
			return true;
		}
	}
}
