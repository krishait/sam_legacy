using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("震屏")]
	[UEActionDataTypeName(UEActionDataType.CameraShake)]
	public class UEActionCameraShakeData : UEActionData
	{
		private int mVersion;

		private int mPeriod = 100;

		private Vector3 mOneSide = new Vector3(0f, 0.6f, 0f);

		private Vector3 mWeakValue = Vector3.zero;

		[UEDisplayName("震屏最大循环时间")]
		public int Period
		{
			get
			{
				return mPeriod;
			}
			set
			{
				mPeriod = value;
			}
		}

		[UEDisplayName("震屏方向和大小")]
		public Vector3 OneSide
		{
			get
			{
				return mOneSide;
			}
			set
			{
				mOneSide = value;
			}
		}

		[UEDisplayName("震屏衰减幅度")]
		public Vector3 WeakValue
		{
			get
			{
				return mWeakValue;
			}
			set
			{
				mWeakValue = value;
			}
		}

		public UEActionCameraShakeData()
			: base(UEActionType.CameraShake)
		{
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			mVersion = fs.Reader.ReadInt32();
			Period = fs.Reader.ReadInt32();
			OneSide = EditSLBinary.LoadVector3(fs);
			WeakValue = EditSLBinary.LoadVector3(fs);
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(mVersion);
			fs.Writer.Write(Period);
			EditSLBinary.SaveVector3(fs, OneSide);
			EditSLBinary.SaveVector3(fs, WeakValue);
			return true;
		}

		internal override bool CloneData(UEActionData clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			mVersion = (clone as UEActionCameraShakeData).mVersion;
			Period = (clone as UEActionCameraShakeData).Period;
			OneSide = (clone as UEActionCameraShakeData).OneSide;
			WeakValue = (clone as UEActionCameraShakeData).WeakValue;
			return true;
		}
	}
}
