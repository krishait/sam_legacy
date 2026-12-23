using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEActionTypeName(UEActionType.CameraShake)]
	[UEDisplayName("震屏")]
	public class UEActionCameraShake : UEActionComponent
	{
		public static Dictionary<string, string> ActionCameraShakeType = new Dictionary<string, string>
		{
			{ "UpAndDown", "上下震动" },
			{ "LeftAndRight", "左右震动" }
		};

		public const string Format_Period = "Period: ";

		public const string Format_OneSide = "OneSide: ";

		public const string Format_WeakValue = "WeakValue: ";

		public const string Format_Version = "Version: ";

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

		public UEActionCameraShake()
			: base(UEActionType.CameraShake)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			if (base.EntityAct.Param.shakecamera)
			{
				UEEngineRoot.UECamera.CameraShake((uint)Period, OneSide, WeakValue);
				base.Enable = false;
			}
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (UEEngineRoot.UECamera != null)
			{
				UEEngineRoot.UECamera.CameraShake(0u, Vector3.zero, Vector3.zero);
			}
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			if (!base.CloneData(clone))
			{
				return false;
			}
			mVersion = (clone as UEActionCameraShake).mVersion;
			Period = (clone as UEActionCameraShake).Period;
			OneSide = (clone as UEActionCameraShake).OneSide;
			WeakValue = (clone as UEActionCameraShake).WeakValue;
			return true;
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
	}
}
