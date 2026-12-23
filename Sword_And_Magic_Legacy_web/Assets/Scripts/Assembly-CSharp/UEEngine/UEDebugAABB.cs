using UnityEngine;

namespace UEEngine
{
	public class UEDebugAABB : UEDebugRender
	{
		private AABB mDebugAABB;

		public void BeginDebug(AABB aabb)
		{
			mDebugAABB = aabb;
			SetPointinfo();
			CreateLineRender();
		}

		public void SetAABB(AABB aabb)
		{
			if (!mDebugAABB.Equals(aabb) && !aabb.Extents.Equals(Vector3.zero))
			{
				mDebugAABB = aabb;
				SetPointinfo();
			}
		}

		public override void Update()
		{
			SetPointinfo();
			base.Update();
		}

		private void SetPointinfo()
		{
			PosList.Clear();
			Vector3 extents = mDebugAABB.Extents;
			if (!extents.Equals(Vector3.zero))
			{
				float num = mDebugAABB.Extents.x * 2f;
				float num2 = mDebugAABB.Extents.y * 2f;
				float num3 = mDebugAABB.Extents.z * 2f;
				Vector3 center = mDebugAABB.Center;
				Vector3 item = center - extents;
				Vector3 item2 = center - extents + num * Vector3.right;
				Vector3 item3 = center - extents + num2 * Vector3.up;
				Vector3 item4 = center - extents + num3 * Vector3.forward;
				Vector3 item5 = center + extents;
				Vector3 item6 = center + extents - num * Vector3.right;
				Vector3 item7 = center + extents - num2 * Vector3.up;
				Vector3 item8 = center + extents - num3 * Vector3.forward;
				PosList.Add(item);
				PosList.Add(item2);
				PosList.Add(item7);
				PosList.Add(item4);
				PosList.Add(item);
				PosList.Add(item);
				PosList.Add(item3);
				PosList.Add(item2);
				PosList.Add(item8);
				PosList.Add(item7);
				PosList.Add(item5);
				PosList.Add(item4);
				PosList.Add(item6);
				PosList.Add(item5);
				PosList.Add(item6);
				PosList.Add(item3);
				PosList.Add(item8);
				PosList.Add(item5);
			}
		}
	}
}
