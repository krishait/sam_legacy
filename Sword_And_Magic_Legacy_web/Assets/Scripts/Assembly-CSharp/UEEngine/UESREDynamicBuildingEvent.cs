using UnityEngine;

namespace UEEngine
{
	public class UESREDynamicBuildingEvent : UEScnRegionEvent
	{
		public DYNAMIC_BUILDING_EVENT_TYPE DynEventType { get; set; }

		public string DynBuildingName { get; set; }

		public string AnimationName { get; set; }

		public DissolveType DissolveType { get; set; }

		public Color DissolveColor { get; set; }

		public float DissolveTime { get; set; }

		public string DissolveTexPathName { get; set; }

		public float FadeTime { get; set; }

		public bool IsFadeIn { get; set; }

		public UESREDynamicBuildingEvent()
			: base(REGION_EVENT_TYPE.EVENT_DYNBUILDING_ELEMENT)
		{
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			UESREDynamicBuildingEvent uESREDynamicBuildingEvent = data as UESREDynamicBuildingEvent;
			if (uESREDynamicBuildingEvent != null)
			{
				DynEventType = uESREDynamicBuildingEvent.DynEventType;
				DynBuildingName = uESREDynamicBuildingEvent.DynBuildingName;
				AnimationName = uESREDynamicBuildingEvent.AnimationName;
				DissolveType = uESREDynamicBuildingEvent.DissolveType;
				DissolveColor = uESREDynamicBuildingEvent.DissolveColor;
				DissolveTexPathName = uESREDynamicBuildingEvent.DissolveTexPathName;
				DissolveTime = uESREDynamicBuildingEvent.DissolveTime;
				FadeTime = uESREDynamicBuildingEvent.FadeTime;
				IsFadeIn = uESREDynamicBuildingEvent.IsFadeIn;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			DynEventType = (DYNAMIC_BUILDING_EVENT_TYPE)fs.Reader.ReadUInt32();
			DynBuildingName = EditSLBinary.LoadString(fs);
			AnimationName = EditSLBinary.LoadString(fs);
			DissolveType = (DissolveType)fs.Reader.ReadUInt32();
			DissolveColor = EditSLBinary.LoadColor(fs);
			DissolveTexPathName = EditSLBinary.LoadString(fs);
			DissolveTime = fs.Reader.ReadSingle();
			if (version >= 3)
			{
				FadeTime = fs.Reader.ReadSingle();
				IsFadeIn = EditSLBinary.LoadBool(fs);
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write((uint)DynEventType);
			EditSLBinary.SaveString(fs, DynBuildingName);
			EditSLBinary.SaveString(fs, AnimationName);
			fs.Writer.Write((uint)DissolveType);
			EditSLBinary.SaveColor(fs, DissolveColor);
			EditSLBinary.SaveString(fs, DissolveTexPathName);
			fs.Writer.Write(DissolveTime);
			fs.Writer.Write(FadeTime);
			EditSLBinary.SaveBool(fs, IsFadeIn);
			return true;
		}
	}
}
