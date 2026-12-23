using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEBlockCacheData
	{
		protected MeshFilter mMeshFilter;

		protected Vector3[] mPos;

		protected float[] mHeightData;

		protected AABB mAABB;

		protected UETwoDDDA _Grid2DDA = new UETwoDDDA();

		protected UETerrainRaytrace _RayTraceInfo = new UETerrainRaytrace();

		protected float mGridSize;

		protected int mBlockGrid;

		protected Rect mBlockRect;

		protected int mIndex;

		protected UETerrain mParent;

		protected float _InvBlockSize;

		private int[] mGridRayIndices = new int[6];

		private float fFraction;

		private Vector3 vHit;

		private float fEpsilon;

		private Vector3[] vCorner = new Vector3[6];

		public int Index
		{
			get
			{
				return mIndex;
			}
		}

		public float GridSize
		{
			get
			{
				return mGridSize;
			}
		}

		public int BlockGrid
		{
			get
			{
				return mBlockGrid;
			}
		}

		public Rect BlockRect
		{
			get
			{
				return mBlockRect;
			}
		}

		public float[] HeightData
		{
			get
			{
				return mHeightData;
			}
		}

		public UEBlockCacheData(int index, UETerrain parent)
		{
			mIndex = index;
			mParent = parent;
			_RayTraceInfo = parent.TerrainRayTrace;
		}

		public void Init(float gridsize, int blockgrid, Rect blockrect)
		{
			mGridSize = gridsize;
			mBlockGrid = blockgrid;
			mBlockRect = blockrect;
			mHeightData = new float[(mBlockGrid + 1) * (mBlockGrid + 1)];
			mAABB = new AABB(new Vector3(mBlockRect.xMin, 0f, mBlockRect.yMin), new Vector3(mBlockRect.xMax, 0f, mBlockRect.yMax));
			_InvBlockSize = 1f / mGridSize;
		}

		public void SetHeight(int vertindex, Vector3 pos)
		{
			mHeightData[vertindex] = pos.y;
			mAABB.AddVertex(pos);
		}

		public bool IsVertIndexValid(int vertindex)
		{
			if (mHeightData == null)
			{
				return false;
			}
			if (vertindex < 0 || vertindex >= mHeightData.Length)
			{
				return false;
			}
			return true;
		}

		public bool IsInBlock(float x, float z)
		{
			if (mBlockRect.xMin <= x && mBlockRect.xMax >= x && mBlockRect.yMin <= z && mBlockRect.yMax >= z)
			{
				return true;
			}
			return false;
		}

		public bool GetVertPos(Vector2 pos, ref int vertindex, ref Vector3 vpos)
		{
			vertindex = GetVertIndexInBlock(pos.x, pos.y);
			if (!IsVertIndexValid(vertindex))
			{
				return false;
			}
			vpos = new Vector3(pos.x, mHeightData[vertindex], pos.y);
			return true;
		}

		public bool GetVertPosByIndex(int vertindex, ref Vector3 vpos)
		{
			if (!IsVertIndexValid(vertindex))
			{
				return false;
			}
			if (!GetPosByIndex(vertindex, ref vpos))
			{
				return false;
			}
			return true;
		}

		public int GetVertIndexInBlock(float vx, float vz)
		{
			int num = Mathf.FloorToInt(vx);
			if (num % (int)mGridSize != 0)
			{
				return -1;
			}
			int num2 = Mathf.FloorToInt(vz);
			if (num2 % (int)mGridSize != 0)
			{
				return -1;
			}
			int num3 = Mathf.FloorToInt(Mathf.Abs(vx - mBlockRect.xMin) / mGridSize);
			int num4 = Mathf.FloorToInt(Mathf.Abs(mBlockRect.yMax - vz) / mGridSize);
			return Mathf.FloorToInt(num4 * (mBlockGrid + 1) + num3);
		}

		public bool GetPosByIndex(int index, ref Vector3 pos)
		{
			if (index < 0 || index >= mHeightData.Length)
			{
				return false;
			}
			int num = index % (mBlockGrid + 1);
			int num2 = index / (mBlockGrid + 1);
			pos = new Vector3(mBlockRect.xMin + (float)num * mGridSize, mHeightData[index], mBlockRect.yMax - (float)num2 * mGridSize);
			return true;
		}

		public MeshFilter GetMeshFilter()
		{
			return mMeshFilter;
		}

		public void SetMeshFilter(MeshFilter mf, float offset = 0f)
		{
			if (!(null == mf))
			{
				mMeshFilter = mf;
				mPos = mf.sharedMesh.vertices;
				mHeightData = new float[mPos.Length];
				for (int i = 0; i < mPos.Length; i++)
				{
					mHeightData[i] = mPos[i].y + offset;
				}
				mAABB = new AABB(mf.sharedMesh.bounds.min, mf.sharedMesh.bounds.max);
			}
		}

		public void Clone(UEBlockCacheData data, float offset)
		{
			mAABB.Clear();
			mPos = new Vector3[data.mPos.Length];
			int num = 0;
			Vector3[] array = data.mPos;
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i];
				mPos[num] = new Vector3(vector.x, vector.y + offset, vector.z);
				mAABB.AddVertex(mPos[num]);
				num++;
			}
			mHeightData = new float[data.mHeightData.Length];
			num = 0;
			float[] array2 = data.mHeightData;
			foreach (float num2 in array2)
			{
				mHeightData[num] = data.mHeightData[num] + offset;
				num++;
			}
			mGridSize = data.mGridSize;
			mBlockGrid = data.mBlockGrid;
			mBlockRect = data.mBlockRect;
		}

		public void ReCalocLightMapUV(int lmpindex, Vector4 lmpoffset)
		{
			Vector2[] uv = mMeshFilter.sharedMesh.uv2;
			Vector2[] uv2 = mMeshFilter.sharedMesh.uv;
			uv = uv2;
			mMeshFilter.sharedMesh.uv2 = uv;
			mMeshFilter.gameObject.GetComponent<MeshRenderer>().lightmapIndex = lmpindex;
			mMeshFilter.gameObject.GetComponent<MeshRenderer>().lightmapScaleOffset = lmpoffset;
		}

		public bool GetVertNorByPos(float x, float z, ref int vertindex, ref Vector3 nor)
		{
			vertindex = GetVertIndexInBlock(x, z);
			if (!IsVertIndexValid(vertindex))
			{
				return false;
			}
			if (null != mMeshFilter)
			{
				nor = mMeshFilter.sharedMesh.normals[vertindex];
				return true;
			}
			return false;
		}

		public void SetVertPos(int vertindex, Vector3 pos)
		{
			if (IsVertIndexValid(vertindex))
			{
				mHeightData[vertindex] = pos.y;
				if (mPos != null)
				{
					mPos[vertindex] = pos;
				}
				mAABB.AddVertex(pos);
				mParent.CollideHMap.SetPosHeight(pos);
			}
		}

		public void SetMeshFilterNoNavMesh(bool nonavmesh, string nonavstr)
		{
			if (null != mMeshFilter)
			{
				mMeshFilter.gameObject.tag = nonavstr;
				mMeshFilter.gameObject.SetActive(!nonavmesh);
			}
		}

		public void UpdateMesh()
		{
			if (null != mMeshFilter)
			{
				mMeshFilter.sharedMesh.vertices = mPos;
				mMeshFilter.sharedMesh.RecalculateBounds();
			}
		}

		public void RecalocUV()
		{
			if (null == mMeshFilter)
			{
				return;
			}
			Vector2 blockOffset = mParent.GetBlockOffset(mIndex);
			Vector2[] uv = mMeshFilter.sharedMesh.uv;
			for (int i = 0; i < mBlockGrid + 1; i++)
			{
				for (int j = 0; j < mBlockGrid + 1; j++)
				{
					int num = j + i * (mBlockGrid + 1);
					if (num >= 0 && num < uv.Length)
					{
						Vector3 vpos = Vector3.zero;
						if (GetVertPosByIndex(num, ref vpos))
						{
							float num2 = Mathf.Abs(vpos.z - mParent.TerrainRect.yMin);
							float num3 = Mathf.Abs(vpos.x - mParent.TerrainRect.xMin);
							uv[num].x = num3 / mParent.TerrainRect.width;
							uv[num].y = num2 / mParent.TerrainRect.height;
						}
					}
				}
			}
			mMeshFilter.sharedMesh.uv = uv;
		}

		public List<int> GetBorderVertIndexList()
		{
			List<int> list = new List<int>();
			float num = mBlockGrid;
			float num2 = mBlockGrid;
			for (int i = 0; (float)i < num + 1f; i++)
			{
				list.Add(Mathf.FloorToInt(i));
				int item = Mathf.FloorToInt(num2 * (num + 1f) + (float)i);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			for (int j = 0; (float)j < num2 + 1f; j++)
			{
				int item2 = Mathf.FloorToInt((float)j * (num + 1f));
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
				item2 = Mathf.FloorToInt((float)j * (num + 1f) + num);
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
			return list;
		}

		private bool InitGrid2DDA(ref Rect rcGrid)
		{
			rcGrid.xMin = Mathf.Clamp(rcGrid.xMin, 0f, mBlockGrid);
			rcGrid.xMax = Mathf.Clamp(rcGrid.xMax, 0f, mBlockGrid);
			rcGrid.yMin = Mathf.Clamp(rcGrid.yMin, 0f, mBlockGrid);
			rcGrid.yMax = Mathf.Clamp(rcGrid.yMax, 0f, mBlockGrid);
			Vector3 point = Vector3.zero;
			Vector3 point2 = Vector3.zero;
			Vector3 normal = Vector3.zero;
			float fraction = 0f;
			if (!UECollisionUtil.RayToAABB3(_RayTraceInfo.vStart, _RayTraceInfo.vDelta, mAABB.Mins, mAABB.Maxs, out point, out fraction, out normal))
			{
				return false;
			}
			if (!UECollisionUtil.RayToAABB3(_RayTraceInfo.vEnd, -_RayTraceInfo.vDelta, mAABB.Mins, mAABB.Maxs, out point2, out fraction, out normal))
			{
				return false;
			}
			float invBlockSize = _InvBlockSize;
			Vector3 vDelta = _RayTraceInfo.vDelta;
			float num = (point.x - mAABB.Mins.x) * invBlockSize;
			float f = (point2.x - mAABB.Mins.x) * invBlockSize;
			float num2 = (0f - (point.z - mAABB.Maxs.z)) * invBlockSize;
			float f2 = (0f - (point2.z - mAABB.Maxs.z)) * invBlockSize;
			_Grid2DDA.vStart[0] = Mathf.FloorToInt(num);
			_Grid2DDA.vEnd[0] = Mathf.FloorToInt(f);
			_Grid2DDA.vStart[1] = Mathf.FloorToInt(num2);
			_Grid2DDA.vEnd[1] = Mathf.FloorToInt(f2);
			_Grid2DDA.s[0] = ((!(vDelta.x < 0f)) ? 1 : (-1));
			_Grid2DDA.s[1] = ((vDelta.z < 0f) ? 1 : (-1));
			if (_Grid2DDA.s[0] < 0 && num - (float)(int)num == 0f)
			{
				_Grid2DDA.vStart[0]--;
			}
			if (_Grid2DDA.s[1] < 0 && num2 - (float)(int)num2 == 0f)
			{
				_Grid2DDA.vStart[1]--;
			}
			_Grid2DDA.vStart[0] = Mathf.Clamp(_Grid2DDA.vStart[0], 0, mBlockGrid - 1);
			_Grid2DDA.vEnd[0] = Mathf.Clamp(_Grid2DDA.vEnd[0], 0, mBlockGrid - 1);
			_Grid2DDA.vStart[1] = Mathf.Clamp(_Grid2DDA.vStart[1], 0, mBlockGrid - 1);
			_Grid2DDA.vEnd[1] = Mathf.Clamp(_Grid2DDA.vEnd[1], 0, mBlockGrid - 1);
			_Grid2DDA.aSteps[0] = Mathf.Abs(_Grid2DDA.vEnd[0] - _Grid2DDA.vStart[0]) + 1;
			_Grid2DDA.aSteps[1] = Mathf.Abs(_Grid2DDA.vEnd[1] - _Grid2DDA.vStart[1]) + 1;
			vDelta.x = Mathf.Abs(vDelta.x);
			vDelta.z = Mathf.Abs(vDelta.z);
			float num3 = ((_Grid2DDA.s[0] <= 0) ? (point.x - (mAABB.Mins.x + (float)_Grid2DDA.vStart[0] * mGridSize)) : (mAABB.Mins.x + (float)(_Grid2DDA.vStart[0] + 1) * mGridSize - point.x));
			if (num3 == 0f)
			{
				num3 = mGridSize;
			}
			float num4 = ((_Grid2DDA.s[1] <= 0) ? (mAABB.Maxs.z - (float)_Grid2DDA.vStart[1] * mGridSize - point.z) : (0f - (mAABB.Maxs.z - (float)(_Grid2DDA.vStart[1] + 1) * mGridSize - point.z)));
			if (num4 == 0f)
			{
				num4 = mGridSize;
			}
			if (vDelta.y == 0f)
			{
				_Grid2DDA.iMajor = 0;
				_Grid2DDA.d = 0f;
				_Grid2DDA.e = 0f;
				_Grid2DDA.i = 0f;
				_Grid2DDA.c = 0f;
			}
			else if (vDelta.x > vDelta.z)
			{
				_Grid2DDA.iMajor = 0;
				float num5 = vDelta.z / vDelta.x;
				_Grid2DDA.d = num4;
				_Grid2DDA.e = mGridSize - num4;
				_Grid2DDA.i = num5 * mGridSize;
				_Grid2DDA.c = num5 * num3;
			}
			else
			{
				_Grid2DDA.iMajor = 1;
				float num6 = vDelta.x / vDelta.z;
				_Grid2DDA.d = num3;
				_Grid2DDA.e = mGridSize - num3;
				_Grid2DDA.i = num6 * mGridSize;
				_Grid2DDA.c = num6 * num4;
			}
			return true;
		}

		internal bool RayTraceInGridArea(Rect rcGridArea)
		{
			Rect rcGrid = rcGridArea;
			if (!InitGrid2DDA(ref rcGrid))
			{
				return false;
			}
			int num = _Grid2DDA.vStart[0];
			int num2 = _Grid2DDA.vStart[1];
			int num3 = _Grid2DDA.s[0];
			int num4 = _Grid2DDA.s[1];
			if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2))
			{
				return true;
			}
			if (_Grid2DDA.aSteps[0] == 1 && _Grid2DDA.aSteps[1] == 1)
			{
				return false;
			}
			if (_Grid2DDA.iMajor == 0)
			{
				float num5 = _Grid2DDA.e;
				int num6 = 1;
				int i = 1;
				while (num6 < _Grid2DDA.aSteps[0] || i < _Grid2DDA.aSteps[1])
				{
					if (num6 == _Grid2DDA.aSteps[0])
					{
						for (; i < _Grid2DDA.aSteps[1]; i++)
						{
							num2 += num4;
							if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2))
							{
								return true;
							}
						}
						return false;
					}
					bool flag = false;
					num5 += _Grid2DDA.i;
					if (num5 > mGridSize)
					{
						num2 += num4;
						num5 -= mGridSize;
						flag = true;
						i++;
					}
					if (num6 < _Grid2DDA.aSteps[0])
					{
						num += num3;
						num6++;
						if (flag)
						{
							if (_Grid2DDA.c > _Grid2DDA.d)
							{
								if (RayTraceInGrid((int)rcGrid.xMin + num - num3, (int)rcGrid.yMin + num2))
								{
									return true;
								}
							}
							else if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2 - num4))
							{
								return true;
							}
						}
					}
					if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2))
					{
						return true;
					}
					_Grid2DDA.d = mGridSize - num5;
				}
			}
			else
			{
				float num7 = _Grid2DDA.e;
				int j = 1;
				int num8 = 1;
				while (j < _Grid2DDA.aSteps[0] || num8 < _Grid2DDA.aSteps[1])
				{
					if (num8 == _Grid2DDA.aSteps[1])
					{
						for (; j < _Grid2DDA.aSteps[0]; j++)
						{
							num += num3;
							if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2))
							{
								return true;
							}
						}
						return false;
					}
					bool flag2 = false;
					num7 += _Grid2DDA.i;
					if (num7 > mGridSize)
					{
						num += num3;
						num7 -= mGridSize;
						flag2 = true;
						j++;
					}
					if (num8 < _Grid2DDA.aSteps[1])
					{
						num2 += num4;
						num8++;
						if (flag2)
						{
							if (_Grid2DDA.c > _Grid2DDA.d)
							{
								if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2 - num4))
								{
									return true;
								}
							}
							else if (RayTraceInGrid((int)rcGrid.xMin + num - num3, (int)rcGrid.yMin + num2))
							{
								return true;
							}
						}
					}
					if (RayTraceInGrid((int)rcGrid.xMin + num, (int)rcGrid.yMin + num2))
					{
						return true;
					}
					_Grid2DDA.d = mGridSize - num7;
				}
			}
			return false;
		}

		private bool RayTraceInGrid(int nx, int nz)
		{
			if (nx < 0 || nx >= mBlockGrid || nz < 0 || nz >= mBlockGrid)
			{
				return false;
			}
			vHit = Vector3.zero;
			fEpsilon = 0.001f * _InvBlockSize;
			fFraction = 0f;
			int num = mBlockGrid + 1;
			mGridRayIndices[0] = nz * num + nx;
			mGridRayIndices[1] = nz * num + nx + 1;
			mGridRayIndices[2] = (nz + 1) * num + nx + 1;
			mGridRayIndices[3] = nz * num + nx;
			mGridRayIndices[4] = (nz + 1) * num + nx + 1;
			mGridRayIndices[5] = (nz + 1) * num + nx;
			for (int i = 0; i < 6; i++)
			{
				vCorner[i].Set(0f, 0f, 0f);
				if (!GetPosByIndex(mGridRayIndices[i], ref vCorner[i]))
				{
				}
			}
			Vector3 vector = vCorner[1] - vCorner[0];
			Vector3 vector2 = vCorner[2] - vCorner[0];
			vCorner[0] -= (vector + vector2) * fEpsilon;
			vCorner[1] += vector * fEpsilon;
			vCorner[2] += vector2 * fEpsilon;
			if (UECollisionUtil.RayToTriangle(_RayTraceInfo.vStart, _RayTraceInfo.vDelta, vCorner[0], vCorner[1], vCorner[2], out vHit, false, out fFraction))
			{
				_RayTraceInfo.fFraction = fFraction;
				_RayTraceInfo.vNormal = Vector3.Cross(vector, vector2);
				_RayTraceInfo.vNormal.Normalize();
				return true;
			}
			vector = vCorner[4] - vCorner[3];
			vector2 = vCorner[5] - vCorner[3];
			vCorner[3] -= (vector + vector2) * fEpsilon;
			vCorner[4] += vector * fEpsilon;
			vCorner[5] += vector2 * fEpsilon;
			if (UECollisionUtil.RayToTriangle(_RayTraceInfo.vStart, _RayTraceInfo.vDelta, vCorner[3], vCorner[4], vCorner[5], out vHit, false, out fFraction))
			{
				_RayTraceInfo.fFraction = fFraction;
				_RayTraceInfo.vNormal = Vector3.Cross(vector, vector2);
				_RayTraceInfo.vNormal.Normalize();
				return true;
			}
			return false;
		}
	}
}
