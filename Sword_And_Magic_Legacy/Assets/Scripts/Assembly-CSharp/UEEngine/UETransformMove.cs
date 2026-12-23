using UnityEngine;

namespace UEEngine
{
	public class UETransformMove
	{
		private const float OFFSET_HEIGHT = 0.1f;

		private Vector3 CurPos = Vector3.zero;

		private Vector3 mTargetPos = Vector3.zero;

		private bool mInit;

		private Transform mMoveTrans;

		private Transform mSpinTrans;

		private Vector3 mNameVec;

		private UEModel Parent { get; set; }

		private bool InUse { get; set; }

		public UETransformMove(UEModel model)
		{
			Parent = model;
		}

		public bool Begin()
		{
			mMoveTrans = Parent.GetSkeletonTransform("NAME");
			mSpinTrans = Parent.GetSkeletonTransform("Bip001");
			if (null == mMoveTrans || null == mSpinTrans)
			{
				return false;
			}
			if (!mInit)
			{
				mNameVec = mMoveTrans.position - mSpinTrans.position;
				mInit = true;
			}
			InUse = true;
			CurPos = mMoveTrans.transform.localPosition;
			return true;
		}

		public void Reset()
		{
			InUse = false;
		}

		public void TickMove()
		{
			if (InUse && !(null == mMoveTrans) && !(mSpinTrans == null))
			{
				Vector3 vector = mMoveTrans.position - mSpinTrans.position;
				Vector3 vector2 = Parent.Entity.Rotation * mNameVec;
				if (!((vector - vector2).magnitude < 0.1f))
				{
					mTargetPos = mSpinTrans.position + vector2;
					CurPos = mMoveTrans.position;
					Vector3 vec = mTargetPos - CurPos;
					float num = UEMathUtil.Normalize(ref vec);
					CurPos += num * vec * 0.06f;
					mMoveTrans.position = CurPos;
				}
			}
		}
	}
}
