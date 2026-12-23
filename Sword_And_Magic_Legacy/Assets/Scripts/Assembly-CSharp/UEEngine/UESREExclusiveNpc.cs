namespace UEEngine
{
	public class UESREExclusiveNpc : UEScnRegionEvent
	{
		public string NpcKeys { get; set; }

		public UESREExclusiveNpc()
			: base(REGION_EVENT_TYPE.EVENT_EXCLUSIVE_NPC)
		{
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			UESREExclusiveNpc uESREExclusiveNpc = data as UESREExclusiveNpc;
			if (uESREExclusiveNpc != null)
			{
				NpcKeys = uESREExclusiveNpc.NpcKeys;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			NpcKeys = UEScnNpcArea.LoadStringIDs(fs, version);
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			UEScnNpcArea.SaveStringIDs(fs, NpcKeys);
			return true;
		}
	}
}
