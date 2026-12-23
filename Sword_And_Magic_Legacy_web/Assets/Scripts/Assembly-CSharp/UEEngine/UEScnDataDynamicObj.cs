using UnityEngine;

namespace UEEngine
{
	public class UEScnDataDynamicObj : UEScnData
	{
		private float _Scale = 1f;

		public string DynPathName { get; set; }

		public string DynConvexPathName { get; set; }

		public bool GlobalDisplay { get; set; }

		public int ControlKey { get; set; }

		public int PositionType { get; set; }

		public float Scale
		{
			get
			{
				return _Scale;
			}
			set
			{
				_Scale = value;
			}
		}

		public Vector3 Position { get; set; }

		public Vector3 Dir { get; set; }

		public uint ConvexKey { get; set; }

		public UEScnDataDynamicObj()
			: base(ScnDataType.SDT_DYNOBJ)
		{
		}

		public override void UnLoad()
		{
			base.UnLoad();
			UEEngineRoot.Scene.RemoveScnObject(ScnObjType.SOT_COLLIDE, base.ID);
		}

		public override void CloneData(UEScnData data)
		{
			base.CloneData(data);
			UEScnDataDynamicObj uEScnDataDynamicObj = data as UEScnDataDynamicObj;
			if (uEScnDataDynamicObj != null)
			{
				DynPathName = uEScnDataDynamicObj.DynPathName;
				DynConvexPathName = uEScnDataDynamicObj.DynConvexPathName;
				ControlKey = uEScnDataDynamicObj.ControlKey;
				Position = uEScnDataDynamicObj.Position;
				Dir = uEScnDataDynamicObj.Dir;
				PositionType = uEScnDataDynamicObj.PositionType;
				Scale = uEScnDataDynamicObj.Scale;
				ConvexKey = uEScnDataDynamicObj.ConvexKey;
				GlobalDisplay = uEScnDataDynamicObj.GlobalDisplay;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			if (version > 2)
			{
				return false;
			}
			DynPathName = EditSLBinary.LoadString(fs);
			DynConvexPathName = EditSLBinary.LoadString(fs);
			ConvexKey = fs.Reader.ReadUInt32();
			ControlKey = fs.Reader.ReadInt32();
			Position = EditSLBinary.LoadVector3(fs);
			Dir = EditSLBinary.LoadVector3(fs);
			PositionType = fs.Reader.ReadInt32();
			Scale = fs.Reader.ReadSingle();
			if (version >= 2)
			{
				GlobalDisplay = fs.Reader.ReadBoolean();
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveString(fs, DynPathName);
			EditSLBinary.SaveString(fs, DynConvexPathName);
			fs.Writer.Write(ConvexKey);
			fs.Writer.Write(ControlKey);
			EditSLBinary.SaveVector3(fs, Position);
			EditSLBinary.SaveVector3(fs, Dir);
			fs.Writer.Write(PositionType);
			fs.Writer.Write(Scale);
			fs.Writer.Write(GlobalDisplay);
			return true;
		}
	}
}
