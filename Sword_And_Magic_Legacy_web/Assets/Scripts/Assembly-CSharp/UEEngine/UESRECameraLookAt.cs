using UnityEngine;

namespace UEEngine
{
	public class UESRECameraLookAt : UEScnRegionEvent
	{
		public string DynBuildToLook { get; set; }

		public uint ObjTidToLook { get; set; }

		public float LookAtSecond { get; set; }

		public Vector3 PosToLook { get; set; }

		public UESRECameraLookAt()
			: base(REGION_EVENT_TYPE.EVENT_CAMERA_LOOKAT)
		{
			LookAtSecond = 1f;
			PosToLook = new Vector3(9000000f, 9000000f, 9000000f);
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			base.CloneData(data);
			UESRECameraLookAt uESRECameraLookAt = data as UESRECameraLookAt;
			if (uESRECameraLookAt != null)
			{
				DynBuildToLook = uESRECameraLookAt.DynBuildToLook;
				PosToLook = uESRECameraLookAt.PosToLook;
				LookAtSecond = uESRECameraLookAt.LookAtSecond;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			DynBuildToLook = EditSLBinary.LoadString(fs);
			ObjTidToLook = fs.Reader.ReadUInt32();
			LookAtSecond = fs.Reader.ReadSingle();
			if (version >= 7)
			{
				PosToLook = EditSLBinary.LoadVector3(fs);
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, DynBuildToLook);
			fs.Writer.Write(ObjTidToLook);
			fs.Writer.Write(LookAtSecond);
			EditSLBinary.SaveVector3(fs, PosToLook);
			return true;
		}
	}
}
