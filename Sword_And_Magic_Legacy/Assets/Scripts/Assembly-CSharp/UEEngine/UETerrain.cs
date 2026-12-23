using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UETerrain
	{
		protected float mTerrainWidth;

		protected float mTerrainLength;

		protected float mBlockSize;

		protected float mGridSize;

		protected uint mBlockZNum;

		protected uint mBlockXNum;

		protected uint mBlockGrid;

		protected Rect mRcTerrain;

		protected Rect mRcArea;

		protected Dictionary<int, UEBlockCacheData> mBlockDic;

		protected UECollideHMap _CollideMap;

		protected bool _IsLoaded;

		protected UETwoDDDA _Block2DDA = new UETwoDDDA();

		protected UETerrainRaytrace _RayTraceInfo = new UETerrainRaytrace();

		protected Rect _BlockRect;

		protected Vector3 _TerrainMins;

		protected Vector3 _TerrainMaxs;

		protected List<UEDebugMeshRender> _LineData = new List<UEDebugMeshRender>();

		private GameObject _DebugMesh;

		public UETerrainDebugParam _DebugParam;

		public UETerrainDebugParam DebugParam
		{
			get
			{
				if (_DebugParam == null)
				{
					_DebugParam = new UETerrainDebugParam();
				}
				return _DebugParam;
			}
			set
			{
				_DebugParam = value;
			}
		}

		public float BlockSize
		{
			get
			{
				return mBlockSize;
			}
		}

		public uint BlockGrid
		{
			get
			{
				return mBlockGrid;
			}
		}

		public float GridSize
		{
			get
			{
				return mGridSize;
			}
		}

		public Rect TerrainRect
		{
			get
			{
				return mRcTerrain;
			}
		}

		public uint BlockXNum
		{
			get
			{
				return mBlockXNum;
			}
		}

		public uint BlockZNum
		{
			get
			{
				return mBlockZNum;
			}
		}

		public UECollideHMap CollideHMap
		{
			get
			{
				return _CollideMap;
			}
		}

		internal UETerrainRaytrace TerrainRayTrace
		{
			get
			{
				return _RayTraceInfo;
			}
		}

		public UETerrain()
		{
			_CollideMap = new UECollideHMap(this);
		}

		public bool Load(UEBinaryFile file)
		{
			if (file == null)
			{
				return false;
			}
			if (!_CollideMap.Load(file, 1u))
			{
				return false;
			}
			float terrainlength = (float)_CollideMap.NumTotalGridRow * _CollideMap.GridSize;
			float terrainwidth = (float)_CollideMap.NumTotalGridCol * _CollideMap.GridSize;
			Load(terrainwidth, terrainlength, _CollideMap.BlockSize, _CollideMap.GridSize);
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < mBlockZNum; i++)
			{
				for (int j = 0; j < mBlockXNum; j++)
				{
					int index = j + i * (int)mBlockXNum;
					UEBlockCacheData uEBlockCacheData = CreateBlockData(index);
					for (int k = 0; k < uEBlockCacheData.BlockGrid + 1; k++)
					{
						for (int l = 0; l < uEBlockCacheData.BlockGrid + 1; l++)
						{
							int vertindex = l + k * (uEBlockCacheData.BlockGrid + 1);
							float z = uEBlockCacheData.BlockRect.yMax - (float)k * mGridSize;
							float x = uEBlockCacheData.BlockRect.xMin + (float)l * mGridSize;
							float mapHeight = _CollideMap.GetMapHeight(x, z);
							uEBlockCacheData.SetHeight(vertindex, new Vector3(x, mapHeight, z));
						}
					}
				}
			}
			_IsLoaded = true;
			return true;
		}

		public void Load(float terrainwidth, float terrainlength, float blocksize, float gridsize)
		{
			mTerrainWidth = terrainwidth;
			mTerrainLength = terrainlength;
			mBlockSize = blocksize;
			mGridSize = gridsize;
			mBlockXNum = (uint)Mathf.FloorToInt(mTerrainWidth / mBlockSize);
			mBlockZNum = (uint)Mathf.FloorToInt(mTerrainLength / mBlockSize);
			mBlockGrid = (uint)Mathf.FloorToInt(mBlockSize / mGridSize);
			mRcTerrain = default(Rect);
			mRcTerrain.min = new Vector2((0f - mTerrainWidth) / 2f, (0f - mTerrainLength) / 2f);
			mRcTerrain.max = new Vector2(mTerrainWidth / 2f, mTerrainLength / 2f);
			mRcArea = new Rect(0f, 0f, mBlockXNum, mBlockZNum);
			mBlockDic = new Dictionary<int, UEBlockCacheData>();
			_BlockRect = default(Rect);
			_BlockRect.xMin = 0f;
			_BlockRect.xMax = mBlockGrid;
			_BlockRect.yMin = 0f;
			_BlockRect.yMax = mBlockGrid;
			_TerrainMins = new Vector3(mRcTerrain.xMin, -9999f, mRcTerrain.yMin);
			_TerrainMaxs = new Vector3(mRcTerrain.xMax, 9999f, mRcTerrain.yMax);
		}

		public void UnLoad()
		{
			_IsLoaded = false;
			_CollideMap.UnLoad();
			if (mBlockDic != null)
			{
				mBlockDic.Clear();
			}
			DebugDestroyColliderLine();
			if (null != _DebugMesh)
			{
				UEGameObjectUtil.Destroy(_DebugMesh);
			}
		}

		public UETerrainConfig CreateCurTerrainConfig()
		{
			UETerrainConfig uETerrainConfig = new UETerrainConfig();
			uETerrainConfig.TotalGridRow = Mathf.FloorToInt(mRcTerrain.size.y / mGridSize);
			uETerrainConfig.TotalGridCol = Mathf.FloorToInt(mRcTerrain.size.x / mGridSize);
			uETerrainConfig.GridSize = mGridSize;
			uETerrainConfig.BlockSize = mBlockSize;
			return uETerrainConfig;
		}

		public uint GetBlockCount()
		{
			return mBlockXNum * mBlockZNum;
		}

		public Vector2 GetBlockOffset(int index)
		{
			int num = index % (int)mBlockXNum;
			int num2 = index / (int)mBlockXNum;
			float x = (float)num * mBlockSize - mTerrainWidth / 2f;
			float y = mTerrainLength / 2f - (float)(num2 + 1) * mBlockSize;
			return new Vector2(x, y);
		}

		public UEBlockCacheData CreateBlockData(int index)
		{
			UEBlockCacheData value = null;
			if (!mBlockDic.TryGetValue(index, out value))
			{
				value = new UEBlockCacheData(index, this);
				mBlockDic[index] = value;
			}
			Vector2 blockOffset = GetBlockOffset(index);
			Rect blockrect = new Rect
			{
				min = new Vector2(blockOffset.x, blockOffset.y),
				max = new Vector2(blockOffset.x + mBlockSize, blockOffset.y + mBlockSize)
			};
			value.Init(mGridSize, (int)mBlockGrid, blockrect);
			return value;
		}

		public UEBlockCacheData GetBlockData(int index)
		{
			UEBlockCacheData value = null;
			mBlockDic.TryGetValue(index, out value);
			return value;
		}

		public Dictionary<int, List<Vector2>> GetSelectVertexDic(Vector3 pos, float radius)
		{
			Rect rect = new Rect
			{
				xMin = pos.x - radius,
				xMax = pos.x + radius,
				yMin = pos.z - radius,
				yMax = pos.z + radius
			};
			int num = Mathf.FloorToInt((rect.xMax - rect.xMin) / mGridSize);
			int num2 = Mathf.FloorToInt((rect.yMax - rect.yMin) / mGridSize);
			int num3 = Mathf.FloorToInt(mBlockSize);
			int num4 = Mathf.FloorToInt(mBlockSize);
			Dictionary<int, List<Vector2>> dictionary = new Dictionary<int, List<Vector2>>();
			List<int> list = new List<int>();
			int num5 = -1;
			float num6 = (float)Mathf.FloorToInt(rect.yMin / mGridSize) * mGridSize;
			float num7 = (float)Mathf.FloorToInt(rect.xMin / mGridSize) * mGridSize;
			for (int i = 0; i <= num2; i++)
			{
				for (int j = 0; j <= num; j++)
				{
					int num8 = Mathf.FloorToInt(num7 + (float)j * mGridSize);
					int num9 = Mathf.FloorToInt(num6 + (float)i * mGridSize);
					float magnitude = (new Vector3(num8, 0f, num9) - new Vector3(pos.x, 0f, pos.z)).magnitude;
					if (magnitude > radius || (float)num8 > mRcTerrain.xMax || (float)num8 < mRcTerrain.xMin || (float)num9 > mRcTerrain.yMax || (float)num9 < mRcTerrain.yMin)
					{
						continue;
					}
					int num10 = Mathf.FloorToInt((float)num8 - mRcTerrain.xMin);
					int num11 = Mathf.FloorToInt(mRcTerrain.yMax - (float)num9);
					int num12 = -1;
					int num13 = -1;
					int num14 = -1;
					int num15 = -1;
					list.Clear();
					num12 = num10 / (int)mBlockSize;
					if ((float)num10 % mBlockSize == 0f)
					{
						if ((float)num8 != mRcTerrain.xMin && (float)num8 != mRcTerrain.xMax)
						{
							num13 = num12 - 1;
						}
						else
						{
							num12 = ((num12 != 0) ? (num12 - 1) : 0);
						}
					}
					num14 = num11 / (int)mBlockSize;
					if ((float)num11 % mBlockSize == 0f)
					{
						if ((float)num9 != mRcTerrain.yMin && (float)num9 != mRcTerrain.yMax)
						{
							num15 = num14 - 1;
						}
						else
						{
							num14 = ((num14 != 0) ? (num14 - 1) : 0);
						}
					}
					num5 = num12 + (int)mBlockXNum * num14;
					list.Add(num5);
					if (num13 != -1)
					{
						num5 = num13 + (int)mBlockXNum * num14;
						list.Add(num5);
					}
					if (num15 != -1)
					{
						num5 = num12 + (int)mBlockXNum * num15;
						list.Add(num5);
					}
					if (num15 != -1 && num13 != -1)
					{
						num5 = num13 + (int)mBlockXNum * num15;
						list.Add(num5);
					}
					foreach (int item in list)
					{
						if (!dictionary.ContainsKey(item))
						{
							List<Vector2> list2 = new List<Vector2>();
							list2.Add(new Vector2(num8, num9));
							dictionary[item] = list2;
						}
						else
						{
							dictionary[item].Add(new Vector2(num8, num9));
						}
					}
				}
			}
			return dictionary;
		}

		public bool GetTerrainPos(Vector2 pos, ref int blockindex, ref int vertindex, ref Vector3 vpos)
		{
			int num = Mathf.FloorToInt(pos.x - mRcTerrain.xMin);
			int num2 = Mathf.FloorToInt(mRcTerrain.yMax - pos.y);
			int num3 = num / (int)mBlockSize;
			int num4 = num2 / (int)mBlockSize;
			if (pos.x == mRcTerrain.xMax)
			{
				num3--;
			}
			if (pos.y == mRcTerrain.yMin)
			{
				num4--;
			}
			blockindex = num3 + (int)mBlockXNum * num4;
			if (blockindex < 0 || blockindex >= mBlockXNum * mBlockZNum)
			{
				return false;
			}
			UEBlockCacheData blockData = GetBlockData(blockindex);
			if (blockData == null)
			{
				return false;
			}
			return blockData.GetVertPos(pos, ref vertindex, ref vpos);
		}

		public bool IsBlockValid(int index)
		{
			if (index < 0 || index >= mBlockXNum * mBlockZNum)
			{
				return false;
			}
			return true;
		}

		public bool IsXPosValid(float x)
		{
			if (x < mRcTerrain.xMin || x > mRcTerrain.xMax)
			{
				return false;
			}
			return true;
		}

		public bool IsZPosValid(float z)
		{
			if (z < mRcTerrain.yMin || z > mRcTerrain.yMax)
			{
				return false;
			}
			return true;
		}

		public bool IsTerrainPosValid(float x, float z)
		{
			if (x < mRcTerrain.xMin || x > mRcTerrain.xMax)
			{
				return false;
			}
			if (z < mRcTerrain.yMin || z > mRcTerrain.yMax)
			{
				return false;
			}
			return true;
		}

		public void Update()
		{
			for (int i = 0; i < _LineData.Count; i++)
			{
				_LineData[i].Update();
			}
		}

		public void DebugColliderLine(bool debug, Vector3 pos)
		{
			if (debug)
			{
				DebugDrawColliderLine(pos, DebugParam.Size);
				return;
			}
			DebugDestroyColliderLine();
			DebugParam._DebugOldPos = Vector3.zero;
		}

		private void DebugDestroyColliderLine(bool bdestroy = true)
		{
			if (!bdestroy)
			{
				return;
			}
			foreach (UEDebugMeshRender lineDatum in _LineData)
			{
				lineDatum.Destroy();
			}
			_LineData.Clear();
		}

		private void DebugDrawColliderLine(Vector3 pos, float size)
		{
			if (pos.Equals(_DebugParam._DebugOldPos))
			{
				return;
			}
			_DebugParam._DebugOldPos = pos;
			DebugDestroyColliderLine();
			Rect rect = new Rect
			{
				xMin = pos.x - size,
				xMax = pos.x + size,
				yMin = pos.z - size,
				yMax = pos.z + size
			};
			int num = Mathf.FloorToInt((rect.xMax - rect.xMin) / mGridSize);
			int num2 = Mathf.FloorToInt((rect.yMax - rect.yMin) / mGridSize);
			int num3 = -1;
			float num4 = (float)Mathf.FloorToInt(rect.yMin / mGridSize) * mGridSize;
			float num5 = (float)Mathf.FloorToInt(rect.xMin / mGridSize) * mGridSize;
			int index = 0;
			for (int i = 0; i <= num2; i++)
			{
				UEDebugMeshRender colTempData = GetColTempData(index);
				for (int j = 0; j <= num; j++)
				{
					int num6 = Mathf.FloorToInt(num5 + (float)j * mGridSize);
					int num7 = Mathf.FloorToInt(num4 + (float)i * mGridSize);
					if (!((float)num6 > mRcTerrain.xMax) && !((float)num6 < mRcTerrain.xMin) && !((float)num7 > mRcTerrain.yMax) && !((float)num7 < mRcTerrain.yMin))
					{
						int num8 = Mathf.FloorToInt((float)num6 - mRcTerrain.xMin);
						num8 = Mathf.FloorToInt((float)num8 / mGridSize);
						int num9 = Mathf.FloorToInt(mRcTerrain.yMax - (float)num7);
						num9 = Mathf.FloorToInt((float)num9 / mGridSize);
						num3 = Mathf.FloorToInt((float)num8 + (float)num9 * (mRcTerrain.width / mGridSize + 1f));
						if (num3 >= 0 && num3 < _CollideMap.HeightMap.Count)
						{
							colTempData.SetPoint(index++, new Vector3(num6, _CollideMap.HeightMap[num3], num7));
						}
					}
				}
			}
			for (int k = 0; k <= num; k++)
			{
				UEDebugMeshRender colTempData2 = GetColTempData(index);
				for (int l = 0; l <= num2; l++)
				{
					int num10 = Mathf.FloorToInt(num4 + (float)l * mGridSize);
					int num11 = Mathf.FloorToInt(num5 + (float)k * mGridSize);
					if (!((float)num11 > mRcTerrain.xMax) && !((float)num11 < mRcTerrain.xMin) && !((float)num10 > mRcTerrain.yMax) && !((float)num10 < mRcTerrain.yMin))
					{
						int num12 = Mathf.FloorToInt((float)num11 - mRcTerrain.xMin);
						num12 = Mathf.FloorToInt((float)num12 / mGridSize);
						int num13 = Mathf.FloorToInt(mRcTerrain.yMax - (float)num10);
						num13 = Mathf.FloorToInt((float)num13 / mGridSize);
						num3 = Mathf.FloorToInt((float)num12 + (float)num13 * (mRcTerrain.width / mGridSize + 1f));
						if (num3 >= 0 && num3 < _CollideMap.HeightMap.Count)
						{
							colTempData2.SetPoint(index++, new Vector3(num11, _CollideMap.HeightMap[num3], num10));
						}
					}
				}
			}
		}

		private UEDebugMeshRender GetColTempData(int index)
		{
			if (index >= 0 && index < _LineData.Count)
			{
				return _LineData[index];
			}
			if (index >= _LineData.Count)
			{
				UEDebugMeshRender uEDebugMeshRender = new UEDebugMeshRender();
				uEDebugMeshRender.Color = DebugParam.Color;
				uEDebugMeshRender.Width = DebugParam.Width;
				uEDebugMeshRender.Param = DebugParam;
				uEDebugMeshRender.CreateLineRender();
				_LineData.Add(uEDebugMeshRender);
				return uEDebugMeshRender;
			}
			return null;
		}

		public void CreateFilterMesh(Vector3 pos, float size)
		{
			List<Vector3> vlist = new List<Vector3>();
			List<int> trilist = new List<int>();
			List<Vector2> uvlist = new List<Vector2>();
			GetTerrainMesh(pos, size, ref vlist, ref trilist, ref uvlist);
			if (_DebugMesh == null)
			{
				_DebugMesh = UEGameObjectUtil.NewGameObject();
				_DebugMesh.AddComponent<MeshFilter>();
				_DebugMesh.AddComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Diffuse"));
			}
			else
			{
				UEGameObjectUtil.Destroy(_DebugMesh.GetComponent<MeshFilter>().sharedMesh);
			}
			MeshFilter component = _DebugMesh.GetComponent<MeshFilter>();
			component.sharedMesh = new Mesh();
			component.sharedMesh.vertices = vlist.ToArray();
			component.sharedMesh.triangles = trilist.ToArray();
			component.sharedMesh.RecalculateNormals();
			component.sharedMesh.RecalculateBounds();
		}

		public bool GetTerrainMesh(Vector3 pos, float size, ref List<Vector3> vlist, ref List<int> trilist, ref List<Vector2> uvlist)
		{
			Rect rect = new Rect
			{
				xMin = pos.x - size,
				xMax = pos.x + size,
				yMin = pos.z - size,
				yMax = pos.z + size
			};
			int num = Mathf.FloorToInt((rect.xMax - rect.xMin) / mGridSize);
			int num2 = Mathf.FloorToInt((rect.yMax - rect.yMin) / mGridSize);
			float num3 = (float)Mathf.CeilToInt(rect.yMin / mGridSize) * mGridSize;
			float num4 = (float)Mathf.CeilToInt(rect.xMin / mGridSize) * mGridSize;
			List<Vector3> list = new List<Vector3>();
			Vector3 item = new Vector3(rect.xMin, 0f, rect.yMax);
			if (item.x <= mRcTerrain.xMax && item.x >= mRcTerrain.xMin && item.y <= mRcTerrain.yMax && item.y >= mRcTerrain.yMin)
			{
				list.Add(item);
			}
			Vector3 item2 = new Vector3(rect.xMin, 0f, rect.yMin);
			if (item2.x <= mRcTerrain.xMax && item2.x >= mRcTerrain.xMin && item2.y <= mRcTerrain.yMax && item2.y >= mRcTerrain.yMin)
			{
				list.Add(item2);
			}
			Vector3 item3 = new Vector3(rect.xMax, 0f, rect.yMax);
			if (item3.x <= mRcTerrain.xMax && item3.x >= mRcTerrain.xMin && item3.y <= mRcTerrain.yMax && item3.y >= mRcTerrain.yMin)
			{
				list.Add(item3);
			}
			Vector3 item4 = new Vector3(rect.xMax, 0f, rect.yMin);
			if (item4.x <= mRcTerrain.xMax && item4.x >= mRcTerrain.xMin && item4.y <= mRcTerrain.yMax && item4.y >= mRcTerrain.yMin)
			{
				list.Add(item4);
			}
			int num5 = list.Count / 2;
			int num6 = list.Count / 2;
			for (int i = 0; i <= num; i++)
			{
				int num7 = Mathf.FloorToInt(num4 + (float)i * mGridSize);
				if (!((float)num7 <= rect.xMin) && !((float)num7 >= rect.xMax) && !((float)num7 > mRcTerrain.xMax) && !((float)num7 < mRcTerrain.xMin))
				{
					Vector3 vector = new Vector3(num7, 0f, rect.yMax);
					if (!IsPosInList(list, vector))
					{
						list.Add(vector);
					}
					vector = new Vector3(num7, 0f, rect.yMin);
					if (!IsPosInList(list, vector))
					{
						list.Add(vector);
					}
					num5++;
				}
			}
			for (int j = 0; j <= num2; j++)
			{
				int num8 = Mathf.FloorToInt(num3 + (float)j * mGridSize);
				if (!((float)num8 <= rect.yMin) && !((float)num8 >= rect.yMax) && !((float)num8 > mRcTerrain.yMax) && !((float)num8 < mRcTerrain.yMin))
				{
					Vector3 vector2 = new Vector3(rect.xMin, 0f, num8);
					if (!IsPosInList(list, vector2))
					{
						list.Add(vector2);
					}
					vector2 = new Vector3(rect.xMax, 0f, num8);
					if (!IsPosInList(list, vector2))
					{
						list.Add(vector2);
					}
					num6++;
				}
			}
			float num9 = mRcTerrain.width / mGridSize + 1f;
			for (int k = 0; k <= num2; k++)
			{
				for (int l = 0; l <= num; l++)
				{
					int num10 = Mathf.FloorToInt(num4 + (float)l * mGridSize);
					int num11 = Mathf.FloorToInt(num3 + (float)k * mGridSize);
					if ((float)num10 > rect.xMin && (float)num10 < rect.xMax && (float)num11 > rect.yMin && (float)num11 < rect.yMax)
					{
						Vector3 vector3 = new Vector3(num10, 0f, num11);
						int num12 = Mathf.FloorToInt(((float)num10 - mRcTerrain.xMin) / mGridSize);
						int num13 = Mathf.FloorToInt((mRcTerrain.yMax - (float)num11) / mGridSize);
						int num14 = Mathf.FloorToInt((float)num12 + (float)num13 * num9);
						if (num14 >= 0 && num14 < _CollideMap.HeightMap.Count)
						{
							vector3.y = _CollideMap.HeightMap[num14];
						}
						if (!IsPosInList(list, vector3))
						{
							list.Add(vector3);
						}
					}
				}
			}
			list.Sort(SortPosRect);
			vlist.Clear();
			trilist.Clear();
			uvlist.Clear();
			float width = rect.width;
			float height = rect.height;
			Vector3 nor = Vector3.zero;
			for (int m = 0; m < list.Count; m++)
			{
				Vector3 vector4 = list[m];
				if (!(vector4.x > mRcTerrain.xMax) && !(vector4.x < mRcTerrain.xMin) && !(vector4.y > mRcTerrain.yMax) && !(vector4.y < mRcTerrain.yMin))
				{
					if (vector4.y == 0f)
					{
						vector4.y = GetPosHeight(vector4, out nor);
					}
					vlist.Add(vector4);
					float x = (vector4.x - rect.xMin) / width;
					float y = (vector4.z - rect.yMin) / height;
					uvlist.Add(new Vector2(x, y));
				}
			}
			int[] array = new int[(num5 - 1) * (num6 - 1) * 6];
			uint num15 = 0u;
			for (int n = 0; n < num6 - 1; n++)
			{
				for (int num16 = 0; num16 < num5 - 1; num16++)
				{
					int num17 = Mathf.FloorToInt(num5 - 1) + 1;
					int num18 = num16 + n * num17;
					int num19 = num16 + (n + 1) * num17;
					array[num15] = num18;
					array[num15 + 1] = num18 + 1;
					array[num15 + 2] = num19 + 1;
					array[num15 + 3] = num18;
					array[num15 + 4] = num19 + 1;
					array[num15 + 5] = num19;
					num15 += 6;
					if (num17 >= vlist.Count || num18 >= vlist.Count || num19 >= vlist.Count)
					{
						UELogMan.LogError("role: " + num17 + " self " + num18 + " next: " + num19 + " index: " + num15);
						UELogMan.LogError("get triangle error: " + num5 + " * " + num6 + "verts: " + vlist.Count);
					}
				}
			}
			trilist.AddRange(array);
			if (trilist.Count == 0)
			{
				return false;
			}
			return true;
		}

		public List<Vector3> GetRectPointLstOnTerrain(Vector3 pos, float length, float width)
		{
			List<Vector3> list = new List<Vector3>();
			Rect rect = new Rect
			{
				xMin = pos.x - length,
				xMax = pos.x + length,
				yMin = pos.z - width,
				yMax = pos.z + width
			};
			if (rect.height == 0f || rect.width == 0f)
			{
				return list;
			}
			int num = Mathf.FloorToInt((rect.xMax - rect.xMin) / mGridSize);
			int num2 = Mathf.FloorToInt((rect.yMax - rect.yMin) / mGridSize);
			float num3 = (float)Mathf.CeilToInt(rect.yMin / mGridSize) * mGridSize;
			float num4 = (float)Mathf.CeilToInt(rect.xMin / mGridSize) * mGridSize;
			Vector3 nor = Vector3.zero;
			Vector3 vector = new Vector3(rect.xMin, 0f, rect.yMax);
			if (vector.x <= mRcTerrain.xMax && vector.x >= mRcTerrain.xMin && vector.y <= mRcTerrain.yMax && vector.y >= mRcTerrain.yMin)
			{
				vector.y = GetPosHeight(vector, out nor);
				list.Add(vector);
			}
			for (int i = 0; i <= num; i++)
			{
				int num5 = Mathf.FloorToInt(num4 + (float)i * mGridSize);
				if (!((float)num5 <= rect.xMin) && !((float)num5 >= rect.xMax) && !((float)num5 > mRcTerrain.xMax) && !((float)num5 < mRcTerrain.xMin))
				{
					Vector3 vector2 = new Vector3(num5, 0f, rect.yMax);
					vector2.y = GetPosHeight(vector2, out nor);
					if (!IsPosInList(list, vector2))
					{
						list.Add(vector2);
					}
				}
			}
			Vector3 vector3 = new Vector3(rect.xMax, 0f, rect.yMax);
			if (vector3.x <= mRcTerrain.xMax && vector3.x >= mRcTerrain.xMin && vector3.y <= mRcTerrain.yMax && vector3.y >= mRcTerrain.yMin)
			{
				vector3.y = GetPosHeight(vector3, out nor);
				list.Add(vector3);
			}
			for (int num6 = num2; num6 >= 0; num6--)
			{
				int num7 = Mathf.FloorToInt(num3 + (float)num6 * mGridSize);
				if (!((float)num7 <= rect.yMin) && !((float)num7 >= rect.yMax) && !((float)num7 > mRcTerrain.yMax) && !((float)num7 < mRcTerrain.yMin))
				{
					Vector3 vector4 = new Vector3(rect.xMax, 0f, num7);
					vector4.y = GetPosHeight(vector4, out nor);
					if (!IsPosInList(list, vector4))
					{
						list.Add(vector4);
					}
				}
			}
			Vector3 vector5 = new Vector3(rect.xMax, 0f, rect.yMin);
			if (vector5.x <= mRcTerrain.xMax && vector5.x >= mRcTerrain.xMin && vector5.y <= mRcTerrain.yMax && vector5.y >= mRcTerrain.yMin)
			{
				vector5.y = GetPosHeight(vector5, out nor);
				list.Add(vector5);
			}
			for (int num8 = num; num8 >= 0; num8--)
			{
				int num9 = Mathf.FloorToInt(num4 + (float)num8 * mGridSize);
				if (!((float)num9 <= rect.xMin) && !((float)num9 >= rect.xMax) && !((float)num9 > mRcTerrain.xMax) && !((float)num9 < mRcTerrain.xMin))
				{
					Vector3 vector6 = new Vector3(num9, 0f, rect.yMin);
					vector6.y = GetPosHeight(vector6, out nor);
					if (!IsPosInList(list, vector6))
					{
						list.Add(vector6);
					}
				}
			}
			Vector3 vector7 = new Vector3(rect.xMin, 0f, rect.yMin);
			if (vector7.x <= mRcTerrain.xMax && vector7.x >= mRcTerrain.xMin && vector7.y <= mRcTerrain.yMax && vector7.y >= mRcTerrain.yMin)
			{
				vector7.y = GetPosHeight(vector7, out nor);
				list.Add(vector7);
			}
			for (int j = 0; j <= num2; j++)
			{
				int num10 = Mathf.FloorToInt(num3 + (float)j * mGridSize);
				if (!((float)num10 <= rect.yMin) && !((float)num10 >= rect.yMax) && !((float)num10 > mRcTerrain.yMax) && !((float)num10 < mRcTerrain.yMin))
				{
					Vector3 vector8 = new Vector3(rect.xMin, 0f, num10);
					vector8.y = GetPosHeight(vector8, out nor);
					if (!IsPosInList(list, vector8))
					{
						list.Add(vector8);
					}
				}
			}
			list.Add(vector);
			return list;
		}

		public float GetPosHeight(Vector3 pos, out Vector3 nor)
		{
			return _CollideMap.GetPosHeight(pos, out nor);
		}

		public bool RayTraceTerrain(Vector3 vStart, Vector3 vVel, float fTime, ref UERayTrace pTraceRt)
		{
			_RayTraceInfo.vStart = vStart;
			_RayTraceInfo.vDelta = vVel * fTime;
			_RayTraceInfo.vEnd = vStart + _RayTraceInfo.vDelta;
			_RayTraceInfo.fFraction = 1f;
			if (RayTraceInBlocks())
			{
				Vector3 vector = _RayTraceInfo.vDelta * _RayTraceInfo.fFraction;
				Vector3 hitPos = vStart + vector;
				if (vector.magnitude < pTraceRt.traceRt.hitDist)
				{
					pTraceRt.traceRt.hitPos = hitPos;
					pTraceRt.traceRt.hitDist = vector.magnitude;
					pTraceRt.traceRt.hitNormal = _RayTraceInfo.vNormal;
				}
				return true;
			}
			return false;
		}

		private bool RayTraceInBlocks()
		{
			if (!InitBlock2DDA())
			{
				return false;
			}
			int num = _Block2DDA.vStart[0];
			int num2 = _Block2DDA.vStart[1];
			int num3 = _Block2DDA.s[0];
			int num4 = (int)mRcArea.width;
			int num5 = num2 * num4 + num;
			if (_Block2DDA.s[1] < 0)
			{
				num4 = -num4;
			}
			int num6 = _Block2DDA.s[0];
			int num7 = _Block2DDA.s[1];
			if (RayTraceInBlock(num2, num, num5))
			{
				return true;
			}
			if (_Block2DDA.aSteps[0] == 1 && _Block2DDA.aSteps[1] == 1)
			{
				return false;
			}
			if (_Block2DDA.iMajor == 0)
			{
				float num8 = _Block2DDA.e;
				int num9 = 1;
				int i = 1;
				while (num9 < _Block2DDA.aSteps[0] || i < _Block2DDA.aSteps[1])
				{
					if (num9 == _Block2DDA.aSteps[0])
					{
						for (; i < _Block2DDA.aSteps[1]; i++)
						{
							num2 += num7;
							num5 += num4;
							if (RayTraceInBlock(num2, num, num5))
							{
								return true;
							}
						}
						return false;
					}
					bool flag = false;
					num8 += _Block2DDA.i;
					if (num8 > mBlockSize)
					{
						num2 += num7;
						num8 -= mBlockSize;
						num5 += num4;
						flag = true;
						i++;
					}
					if (num9 < _Block2DDA.aSteps[0])
					{
						num += num6;
						num5 += num3;
						num9++;
						if (flag)
						{
							if (_Block2DDA.c > _Block2DDA.d)
							{
								if (RayTraceInBlock(num2, num - num6, num5 - num3))
								{
									return true;
								}
							}
							else if (RayTraceInBlock(num2 - num7, num, num5 - num4))
							{
								return true;
							}
						}
					}
					if (RayTraceInBlock(num2, num, num5))
					{
						return true;
					}
					_Block2DDA.d = mBlockSize - num8;
				}
			}
			else
			{
				float num10 = _Block2DDA.e;
				int j = 1;
				int num11 = 1;
				while (j < _Block2DDA.aSteps[0] || num11 < _Block2DDA.aSteps[1])
				{
					if (num11 == _Block2DDA.aSteps[1])
					{
						for (; j < _Block2DDA.aSteps[0]; j++)
						{
							num += num6;
							num5 += num3;
							if (RayTraceInBlock(num2, num, num5))
							{
								return true;
							}
						}
						return false;
					}
					bool flag2 = false;
					num10 += _Block2DDA.i;
					if (num10 > mBlockSize)
					{
						num += num6;
						num10 -= mBlockSize;
						num5 += num3;
						flag2 = true;
						j++;
					}
					if (num11 < _Block2DDA.aSteps[1])
					{
						num2 += num7;
						num5 += num4;
						num11++;
						if (flag2)
						{
							if (_Block2DDA.c > _Block2DDA.d)
							{
								if (RayTraceInBlock(num2 - num7, num, num5 - num4))
								{
									return true;
								}
							}
							else if (RayTraceInBlock(num2, num - num6, num5 - num3))
							{
								return true;
							}
						}
					}
					if (RayTraceInBlock(num2, num, num5))
					{
						return true;
					}
					_Block2DDA.d = mBlockSize - num10;
				}
			}
			return false;
		}

		private bool InitBlock2DDA()
		{
			Vector3 terrainMins = _TerrainMins;
			Vector3 terrainMaxs = _TerrainMaxs;
			Vector3 point = Vector3.zero;
			Vector3 point2 = Vector3.zero;
			Vector3 normal = Vector3.zero;
			float fraction = 0f;
			if (!UECollisionUtil.RayToAABB3(_RayTraceInfo.vStart, _RayTraceInfo.vDelta, terrainMins, terrainMaxs, out point, out fraction, out normal))
			{
				return false;
			}
			if (!UECollisionUtil.RayToAABB3(_RayTraceInfo.vEnd, -_RayTraceInfo.vDelta, terrainMins, terrainMaxs, out point2, out fraction, out normal))
			{
				return false;
			}
			float num = 1f / mBlockSize;
			Vector3 vDelta = _RayTraceInfo.vDelta;
			float num2 = (point.x - terrainMins.x) * num;
			float f = (point2.x - terrainMins.x) * num;
			float num3 = (0f - (point.z - terrainMaxs.z)) * num;
			float f2 = (0f - (point2.z - terrainMaxs.z)) * num;
			_Block2DDA.vStart[0] = Mathf.FloorToInt(num2);
			_Block2DDA.vEnd[0] = Mathf.FloorToInt(f);
			_Block2DDA.vStart[1] = Mathf.FloorToInt(num3);
			_Block2DDA.vEnd[1] = Mathf.FloorToInt(f2);
			_Block2DDA.s[0] = ((!(vDelta.x < 0f)) ? 1 : (-1));
			_Block2DDA.s[1] = ((vDelta.z < 0f) ? 1 : (-1));
			if (_Block2DDA.s[0] < 0 && num2 - (float)(int)num2 == 0f)
			{
				_Block2DDA.vStart[0]--;
			}
			if (_Block2DDA.s[1] < 0 && num3 - (float)(int)num3 == 0f)
			{
				_Block2DDA.vStart[1]--;
			}
			_Block2DDA.vStart[0] = Mathf.Clamp(_Block2DDA.vStart[0], 0, (int)mRcArea.width - 1);
			_Block2DDA.vEnd[0] = Mathf.Clamp(_Block2DDA.vEnd[0], 0, (int)mRcArea.width - 1);
			_Block2DDA.vStart[1] = Mathf.Clamp(_Block2DDA.vStart[1], 0, (int)mRcArea.height - 1);
			_Block2DDA.vEnd[1] = Mathf.Clamp(_Block2DDA.vEnd[1], 0, (int)mRcArea.height - 1);
			_Block2DDA.aSteps[0] = Mathf.Abs(_Block2DDA.vEnd[0] - _Block2DDA.vStart[0]) + 1;
			_Block2DDA.aSteps[1] = Mathf.Abs(_Block2DDA.vEnd[1] - _Block2DDA.vStart[1]) + 1;
			vDelta.x = Mathf.Abs(vDelta.x);
			vDelta.z = Mathf.Abs(vDelta.z);
			float num4 = ((_Block2DDA.s[0] <= 0) ? (point.x - (terrainMins.x + (float)_Block2DDA.vStart[0] * mBlockSize)) : (terrainMins.x + (float)(_Block2DDA.vStart[0] + 1) * mBlockSize - point.x));
			if (num4 == 0f)
			{
				num4 = mBlockSize;
			}
			float num5 = ((_Block2DDA.s[1] <= 0) ? (terrainMaxs.z - (float)_Block2DDA.vStart[1] * mBlockSize - point.z) : (0f - (terrainMaxs.z - (float)(_Block2DDA.vStart[1] + 1) * mBlockSize - point.z)));
			if (num5 == 0f)
			{
				num5 = mBlockSize;
			}
			if (vDelta.y == 0f)
			{
				_Block2DDA.iMajor = 0;
				_Block2DDA.d = 0f;
				_Block2DDA.e = 0f;
				_Block2DDA.i = 0f;
				_Block2DDA.c = 0f;
			}
			else if (vDelta.x > vDelta.z)
			{
				_Block2DDA.iMajor = 0;
				float num6 = vDelta.z / vDelta.x;
				_Block2DDA.d = num5;
				_Block2DDA.e = mBlockSize - num5;
				_Block2DDA.i = num6 * mBlockSize;
				_Block2DDA.c = num6 * num4;
			}
			else
			{
				_Block2DDA.iMajor = 1;
				float num7 = vDelta.x / vDelta.z;
				_Block2DDA.d = num4;
				_Block2DDA.e = mBlockSize - num4;
				_Block2DDA.i = num7 * mBlockSize;
				_Block2DDA.c = num7 * num5;
			}
			return true;
		}

		private bool RayTraceInBlock(int blockrow, int blockcol, int iblock)
		{
			if (blockcol < 0 || (float)blockcol >= mRcArea.width || blockrow < 0 || (float)blockrow >= mRcArea.height)
			{
				return false;
			}
			if (iblock < 0 || (float)iblock >= mRcArea.height * mRcArea.width)
			{
				return false;
			}
			UEBlockCacheData blockData = GetBlockData(iblock);
			if (blockData == null)
			{
				return false;
			}
			return blockData.RayTraceInGridArea(_BlockRect);
		}

		private bool IsPosInList(List<Vector3> list, Vector3 pos)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].x == pos.x && list[i].z == pos.z)
				{
					return true;
				}
			}
			return false;
		}

		private static int SortPosRect(Vector3 left, Vector3 right)
		{
			if (left.z > right.z)
			{
				return -1;
			}
			if (left.z == right.z)
			{
				if (left.x < right.x)
				{
					return -1;
				}
				return 1;
			}
			return 1;
		}
	}
}
