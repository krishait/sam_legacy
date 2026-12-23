using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("模型包围盒")]
	public class UEModelAABBInfo
	{
		private float mCurRadio;

		private float mCurHeight;

		protected UEModel Parent { get; set; }

		[UEDisplayName("包围盒宽度半径")]
		public float Radio
		{
			get
			{
				return mCurRadio;
			}
			set
			{
				UpdateRadio(value);
			}
		}

		[UEDisplayName("包围盒高度半径")]
		public float Height
		{
			get
			{
				return mCurHeight;
			}
			set
			{
				UpdateHeight(value);
			}
		}

		public UEModelAABBInfo(UEModel model)
		{
			Parent = model;
		}

		public void Destroy()
		{
			Radio = 0f;
			Height = 0f;
		}

		public bool GetAABB(ref AABB aabb)
		{
			if (Radio <= 0f || Height <= 0f)
			{
				return false;
			}
			aabb.Clear();
			aabb.Extents = new Vector3(Radio, Height, Radio);
			aabb.CompleteMinsMaxs();
			return true;
		}

		internal bool CloneData(UEModelAABBInfo info)
		{
			mCurRadio = info.mCurRadio;
			mCurHeight = info.mCurHeight;
			return true;
		}

		public bool Load(UEBinaryFile fs)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			mCurRadio = fs.Reader.ReadSingle();
			mCurHeight = fs.Reader.ReadSingle();
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(Radio);
			fs.Writer.Write(Height);
			return true;
		}

		private void UpdateRadio(float radio)
		{
			if (UEEngineRoot.IsEditor && mCurRadio != radio)
			{
				mCurRadio = radio;
				if (Parent.Entity != null && UEEntityDebugParam.msDebugAABBBox)
				{
					Parent.Entity.SetGameObjectState();
				}
			}
		}

		private void UpdateHeight(float height)
		{
			if (UEEngineRoot.IsEditor && mCurHeight != height)
			{
				mCurHeight = height;
				if (Parent.Entity != null && UEEntityDebugParam.msDebugAABBBox)
				{
					Parent.Entity.SetGameObjectState();
				}
			}
		}
	}
}
