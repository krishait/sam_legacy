using UnityEngine;

namespace UEEngine
{
	public class MaterialParam
	{
		public UEMaterialType MatType;

		public bool ReStart;

		public bool Continued;

		public float TotalTime;

		public GameObject MatObj;

		public bool CanPlay = true;

		public UEEntity Entity;

		public bool IsSilver;

		public MaterialParam(UEEntity entity)
		{
			Entity = entity;
			if (Entity != null)
			{
				MatObj = Entity.GameObject;
			}
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			MatType = (UEMaterialType)fs.Reader.ReadInt32();
			ReStart = fs.Reader.ReadBoolean();
			Continued = fs.Reader.ReadBoolean();
			TotalTime = fs.Reader.ReadSingle();
			IsSilver = fs.Reader.ReadBoolean();
			CanPlay = fs.Reader.ReadBoolean();
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write((int)MatType);
			fs.Writer.Write(ReStart);
			fs.Writer.Write(Continued);
			fs.Writer.Write(TotalTime);
			fs.Writer.Write(IsSilver);
			fs.Writer.Write(CanPlay);
			return true;
		}

		public virtual bool CanHideEntity()
		{
			return false;
		}

		public virtual void HideEntity()
		{
		}
	}
}
