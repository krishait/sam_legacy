using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UECollisionTree
	{
		private UECollisioinTreeNode _Root;

		private int _MinBrushInNode;

		private float _MinNodeSize;

		public AABB AABB
		{
			get
			{
				return _Root.AABB;
			}
		}

		public UECollisionTree()
		{
			_Root = new UECollisioinTreeNode();
		}

		public UECollisionTree(List<CDBrush> list)
		{
			Build(list);
		}

		public void AddCDBrush(List<CDBrush> brushs)
		{
			int count = brushs.Count;
			AABB aABB = _Root.AABB;
			for (int i = 0; i < count; i++)
			{
				aABB.Merge(brushs[i].BoundAABB);
				_Root.LstCDBrush.Add(brushs[i]);
			}
			_Root.AABB = aABB;
			Split(_Root);
		}

		public void RemoveCDBrush(List<CDBrush> brushs)
		{
			if (brushs != null && brushs.Count != 0)
			{
				int count = brushs.Count;
				for (int i = 0; i < count; i++)
				{
					Remove(_Root, brushs[i]);
				}
				Split(_Root);
			}
		}

		public void Build(List<CDBrush> brushs, int minbrushinnode = 16, float minnodesize = 16f)
		{
			Release();
			_MinBrushInNode = minbrushinnode;
			_MinNodeSize = minnodesize;
			_Root = new UECollisioinTreeNode();
			AABB aABB = new AABB();
			aABB.Clear();
			int count = brushs.Count;
			for (int i = 0; i < count; i++)
			{
				aABB.Merge(brushs[i].BoundAABB);
				_Root.LstCDBrush.Add(brushs[i]);
			}
			_Root.AABB = aABB;
			Split(_Root);
		}

		public bool BrushTrace(BrushTraceInfo pInfo)
		{
			return _BrushTrace(_Root, pInfo);
		}

		public void Release()
		{
			_Root = null;
		}

		private void Remove(UECollisioinTreeNode pNode, CDBrush brush)
		{
			for (int i = 0; i < 8; i++)
			{
				if (pNode.Children.Length > i)
				{
					Split(pNode.Children[i]);
				}
			}
			for (int j = 0; j < pNode.LstCDBrush.Count; j++)
			{
				if (pNode.LstCDBrush[j] == brush)
				{
					pNode.LstCDBrush.RemoveAt(j);
					break;
				}
			}
		}

		private void Split(UECollisioinTreeNode pNode)
		{
			int count = pNode.LstCDBrush.Count;
			if (count < _MinBrushInNode || pNode.AABB.Extents.x * 2f < _MinNodeSize + 0.1f)
			{
				return;
			}
			Vector3 extents = pNode.AABB.Extents * 0.5f;
			float[] array = new float[2]
			{
				pNode.AABB.Center.x - extents.x,
				pNode.AABB.Center.x + extents.x
			};
			float[] array2 = new float[2]
			{
				pNode.AABB.Center.y - extents.y,
				pNode.AABB.Center.y + extents.y
			};
			float[] array3 = new float[2]
			{
				pNode.AABB.Center.z - extents.z,
				pNode.AABB.Center.z + extents.z
			};
			for (int i = 0; i < 8; i++)
			{
				pNode.Children[i] = new UECollisioinTreeNode();
				pNode.Children[i].AABB.Center = new Vector3(array[i & 1], array2[(i & 2) >> 1], array3[(i & 4) >> 2]);
				pNode.Children[i].AABB.Extents = extents;
				pNode.Children[i].AABB.CompleteMinsMaxs();
				for (int j = 0; j < count; j++)
				{
					if (UECollisionUtil.AABBAABBOverlap(pNode.LstCDBrush[j].BoundAABB, pNode.Children[i].AABB))
					{
						pNode.Children[i].LstCDBrush.Add(pNode.LstCDBrush[j]);
					}
				}
				Split(pNode.Children[i]);
			}
			pNode.LstCDBrush.Clear();
		}

		private bool _BrushTrace(UECollisioinTreeNode pNode, BrushTraceInfo pInfo)
		{
			if (pNode == null || pInfo == null)
			{
				return false;
			}
			if (pInfo.IsPoint)
			{
				if (!BrushTraceInfo.RayAABBCollision(pInfo, pNode.AABB))
				{
					return false;
				}
			}
			else if (!UECollisionUtil.AABBAABBOverlap(pNode.AABB.Center, pNode.AABB.Extents, pInfo.Bound.Center, pInfo.Bound.Extents))
			{
				return false;
			}
			bool flag = false;
			bool startSolid = false;
			bool allSolid = false;
			float num = 100f;
			HalfSpace clipPlane = null;
			if (pNode.IsLeaf())
			{
				for (int i = 0; i < pNode.LstCDBrush.Count; i++)
				{
					CDBrush cDBrush = pNode.LstCDBrush[i];
					if (cDBrush.Trace(pInfo) && pInfo.Fraction < num)
					{
						startSolid = pInfo.StartSolid;
						allSolid = pInfo.AllSolid;
						num = pInfo.Fraction;
						clipPlane = pInfo.ClipPlane;
						flag = true;
						if (pInfo.Fraction == 0f)
						{
							break;
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < 8; j++)
				{
					if (_BrushTrace(pNode.Children[j], pInfo) && pInfo.Fraction < num)
					{
						startSolid = pInfo.StartSolid;
						allSolid = pInfo.AllSolid;
						num = pInfo.Fraction;
						clipPlane = pInfo.ClipPlane;
						flag = true;
						if (pInfo.Fraction == 0f)
						{
							break;
						}
					}
				}
			}
			if (flag)
			{
				pInfo.StartSolid = startSolid;
				pInfo.AllSolid = allSolid;
				pInfo.Fraction = num;
				pInfo.ClipPlane = clipPlane;
			}
			return flag;
		}
	}
}
