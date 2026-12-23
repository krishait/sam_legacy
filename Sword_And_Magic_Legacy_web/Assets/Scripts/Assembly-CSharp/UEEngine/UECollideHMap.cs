using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UECollideHMap
	{
		public const float CollideDeltaH = 0.05f;

		public const float HEIGHT_MIN = 0f;

		public const float HEIGHT_MAX = 9999f;

		protected int _NumTotalGridRow;

		protected int _NumTotalGridCol;

		protected float _BlockSize;

		protected float _GridSize;

		protected float _GridSizeInv;

		protected float _LeftTopX;

		protected float _LeftTopZ;

		protected List<float> _CollideHMap = new List<float>();

		protected UETerrain mParent;

		public int NumTotalGridRow
		{
			get
			{
				return _NumTotalGridRow;
			}
			set
			{
				_NumTotalGridRow = value;
			}
		}

		public int NumTotalGridCol
		{
			get
			{
				return _NumTotalGridCol;
			}
			set
			{
				_NumTotalGridCol = value;
			}
		}

		public float BlockSize
		{
			get
			{
				return _BlockSize;
			}
			set
			{
				_BlockSize = value;
			}
		}

		public float GridSize
		{
			get
			{
				return _GridSize;
			}
			set
			{
				_GridSize = value;
			}
		}

		public float GridSizeInv
		{
			get
			{
				return _GridSizeInv;
			}
			set
			{
				_GridSizeInv = value;
			}
		}

		public List<float> HeightMap
		{
			get
			{
				return _CollideHMap;
			}
		}

		public UECollideHMap(UETerrain parent)
		{
			mParent = parent;
		}

		public bool IsLoaded()
		{
			return _CollideHMap.Count > 0;
		}

		public int GetRowVertNum()
		{
			return _NumTotalGridRow + 1;
		}

		public int GetColVertNum()
		{
			return _NumTotalGridCol + 1;
		}

		public void InitByTerrain()
		{
			UETerrainConfig uETerrainConfig = mParent.CreateCurTerrainConfig();
			NumTotalGridRow = uETerrainConfig.TotalGridRow;
			NumTotalGridCol = uETerrainConfig.TotalGridCol;
			GridSize = uETerrainConfig.GridSize;
			GridSizeInv = 1f / GridSize;
			BlockSize = mParent.BlockSize;
			_LeftTopX = mParent.TerrainRect.xMin;
			_LeftTopZ = mParent.TerrainRect.yMax;
			_CollideHMap.Clear();
			for (int i = 0; i < GetRowVertNum(); i++)
			{
				for (int j = 0; j < GetColVertNum(); j++)
				{
					int num = i * GetColVertNum() + j;
					float x = GridSize * (float)j + _LeftTopX;
					float y = _LeftTopZ - (float)i * GridSize;
					Vector2 vector = new Vector2(x, y);
					int blockindex = 0;
					int vertindex = 0;
					Vector3 vpos = Vector3.zero;
					if (mParent.GetTerrainPos(vector, ref blockindex, ref vertindex, ref vpos))
					{
						_CollideHMap.Add(vpos.y);
					}
					else
					{
						UELogMan.LogMsg("pos: " + vector);
					}
				}
			}
		}

		public void SetPosHeight(Vector3 pos)
		{
			Rect terrainRect = mParent.TerrainRect;
			int num = Mathf.FloorToInt(pos.x - terrainRect.xMin);
			num = Mathf.FloorToInt((float)num / mParent.GridSize);
			int num2 = Mathf.FloorToInt(terrainRect.yMax - pos.z);
			num2 = Mathf.FloorToInt((float)num2 / mParent.GridSize);
			int num3 = Mathf.FloorToInt((float)num + (float)num2 * (terrainRect.width / mParent.GridSize + 1f));
			if (num3 >= 0 && num3 < HeightMap.Count)
			{
				HeightMap[num3] = pos.y;
			}
		}

		public float GetPosHeight(Vector3 pos, out Vector3 normal)
		{
			normal = Vector3.up;
			if (!IsLoaded())
			{
				normal = Vector3.up;
				return 0f;
			}
			int colVertNum = GetColVertNum();
			int rowVertNum = GetRowVertNum();
			float num = 1f / GridSize;
			float leftTopX = _LeftTopX;
			float leftTopZ = _LeftTopZ;
			float num2 = (pos.x - leftTopX) * num;
			float num3 = (leftTopZ - pos.z) * num;
			int num4 = (int)num2;
			int num5 = (int)num3;
			float num6 = num2 - (float)num4;
			float num7 = num3 - (float)num5;
			if (num4 < 0 || num5 < 0 || num4 >= colVertNum || num5 >= rowVertNum)
			{
				normal = Vector3.up;
				return 0f;
			}
			int num8 = num5 * colVertNum + num4;
			int num9 = num8 + colVertNum;
			int num10 = num8 + colVertNum + 1;
			if (num8 >= HeightMap.Count || num9 >= HeightMap.Count || num10 >= HeightMap.Count)
			{
				normal = Vector3.up;
				return 0f;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			if (num6 < num7)
			{
				zero.Set(leftTopX + GridSize * (float)num4, HeightMap[num9], leftTopZ - GridSize * (float)(num5 + 1));
				zero2.Set(leftTopX + GridSize * (float)(num4 + 1), HeightMap[num10], leftTopZ - GridSize * (float)(num5 + 1));
				zero3.Set(leftTopX + GridSize * (float)num4, HeightMap[num8], leftTopZ - GridSize * (float)num5);
				num7 = 1f - num7;
				normal = Vector3.Cross(zero2 - zero3, zero - zero3);
				normal.Normalize();
			}
			else
			{
				zero.Set(leftTopX + GridSize * (float)(num4 + 1), HeightMap[num8 + 1], leftTopZ - GridSize * (float)num5);
				zero2.Set(leftTopX + GridSize * (float)num4, HeightMap[num8], leftTopZ - GridSize * (float)num5);
				zero3.Set(leftTopX + GridSize * (float)(num4 + 1), HeightMap[num10], leftTopZ - GridSize * (float)(num5 + 1));
				num6 = 1f - num6;
				normal = Vector3.Cross(zero - zero2, zero3 - zero2);
				normal.Normalize();
			}
			return zero.y + (zero2.y - zero.y) * num6 + (zero3.y - zero.y) * num7;
		}

		public float GetMapHeight(float x, float z)
		{
			if (!IsLoaded())
			{
				return 0f;
			}
			Rect terrainRect = mParent.TerrainRect;
			int num = (int)(x - terrainRect.xMin) / (int)GridSize;
			int num2 = (int)(terrainRect.yMax - z) / (int)GridSize;
			int num3 = num2 * GetColVertNum() + num;
			if (num3 >= 0 && num3 < _CollideHMap.Count)
			{
				return _CollideHMap[num3];
			}
			return 0f;
		}

		public bool GetFacesOfArea(Vector3 center, int numgridH, int numgridV, ref Vector3[] vertbuf, ref int[] idxbuf)
		{
			if (!IsLoaded())
			{
				return false;
			}
			Rect rcGridArea = default(Rect);
			rcGridArea.xMin = (int)((center.x - _LeftTopX) * _GridSizeInv) - (numgridH >> 1);
			rcGridArea.yMin = (int)((_LeftTopZ - center.z) * _GridSizeInv) - (numgridV >> 1);
			rcGridArea.xMax = rcGridArea.xMin + (float)numgridH;
			rcGridArea.yMax = rcGridArea.yMin + (float)numgridV;
			return GetFacesOfArea(rcGridArea, vertbuf, idxbuf);
		}

		public bool GetFacesOfArea(Vector3 center, int numgridH, int numgridV, ref Vector3[] vertbuf, ref List<int> idxbuf)
		{
			if (!IsLoaded())
			{
				return false;
			}
			idxbuf.Clear();
			int num = numgridH * numgridV * 2 * 3;
			for (int i = 0; i < num; i++)
			{
				idxbuf.Add(0);
			}
			Rect rcGridArea = default(Rect);
			rcGridArea.xMin = (int)((center.x - _LeftTopX) * _GridSizeInv) - (numgridH >> 1);
			rcGridArea.yMin = (int)((_LeftTopZ - center.z) * _GridSizeInv) - (numgridV >> 1);
			rcGridArea.xMax = rcGridArea.xMin + (float)numgridH;
			rcGridArea.yMax = rcGridArea.yMin + (float)numgridV;
			return GetFacesOfArea(rcGridArea, vertbuf, ref idxbuf);
		}

		public bool GetFacesOfArea(Rect rcGridArea, Vector3[] vertbuf, int[] idxbuf)
		{
			if (!IsLoaded())
			{
				return false;
			}
			Rect rect = rcGridArea;
			rect.xMin = Mathf.Clamp(rect.xMin, 0f, NumTotalGridCol);
			rect.xMax = Mathf.Clamp(rect.xMax, 0f, NumTotalGridCol);
			rect.yMin = Mathf.Clamp(rect.yMin, 0f, NumTotalGridRow);
			rect.yMax = Mathf.Clamp(rect.yMax, 0f, NumTotalGridRow);
			if (rect.height == 0f && rect.width == 0f)
			{
				return false;
			}
			int num = 0;
			int num2 = 0;
			int num3 = (int)rect.width + 1;
			for (int i = (int)rect.yMin; (float)i <= rect.yMax; i++)
			{
				for (int j = (int)rect.xMin; (float)j <= rect.xMax; j++)
				{
					if (num < vertbuf.Length)
					{
						vertbuf[num].Set(_LeftTopX + _GridSize * (float)j, _CollideHMap[i * GetColVertNum() + j], _LeftTopZ - _GridSize * (float)i);
					}
					if ((float)i < rect.yMax && (float)j < rect.xMax)
					{
						int num4 = (idxbuf[num2] = num);
						idxbuf[num2 + 1] = num4 + 1;
						idxbuf[num2 + 2] = num4 + 1 + num3;
						idxbuf[num2 + 3] = idxbuf[num2];
						idxbuf[num2 + 4] = idxbuf[num2 + 2];
						idxbuf[num2 + 5] = num4 + num3;
						num2 += 6;
					}
					num++;
				}
			}
			return true;
		}

		public bool GetFacesOfArea(Rect rcGridArea, Vector3[] vertbuf, ref List<int> idxbuf)
		{
			if (!IsLoaded())
			{
				return false;
			}
			Rect rect = rcGridArea;
			rect.xMin = Mathf.Clamp(rect.xMin, 0f, NumTotalGridCol);
			rect.xMax = Mathf.Clamp(rect.xMax, 0f, NumTotalGridCol);
			rect.yMin = Mathf.Clamp(rect.yMin, 0f, NumTotalGridRow);
			rect.yMax = Mathf.Clamp(rect.yMax, 0f, NumTotalGridRow);
			if (rect.height == 0f && rect.width == 0f)
			{
				return false;
			}
			int num = 0;
			int num2 = 0;
			int num3 = (int)rect.width + 1;
			for (int i = (int)rect.yMin; (float)i <= rect.yMax; i++)
			{
				for (int j = (int)rect.xMin; (float)j <= rect.xMax; j++)
				{
					if (num < vertbuf.Length)
					{
						vertbuf[num].Set(_LeftTopX + _GridSize * (float)j, _CollideHMap[i * GetColVertNum() + j], _LeftTopZ - _GridSize * (float)i);
					}
					if ((float)i < rect.yMax && (float)j < rect.xMax)
					{
						int num4 = num;
						idxbuf[num2] = num4;
						idxbuf[num2 + 1] = num4 + 1;
						idxbuf[num2 + 2] = num4 + 1 + num3;
						idxbuf[num2 + 3] = idxbuf[num2];
						idxbuf[num2 + 4] = idxbuf[num2 + 2];
						idxbuf[num2 + 5] = num4 + num3;
						num2 += 6;
					}
					num++;
				}
			}
			return true;
		}

		public void UnLoad()
		{
			NumTotalGridRow = 0;
			NumTotalGridCol = 0;
			BlockSize = 0f;
			GridSize = 0f;
			GridSizeInv = 0f;
			_LeftTopX = 0f;
			_LeftTopZ = 0f;
			_CollideHMap.Clear();
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			uint num = fs.Reader.ReadUInt32();
			NumTotalGridRow = fs.Reader.ReadInt32();
			NumTotalGridCol = fs.Reader.ReadInt32();
			BlockSize = fs.Reader.ReadSingle();
			GridSize = fs.Reader.ReadSingle();
			GridSizeInv = 1f / GridSize;
			_LeftTopX = (float)(-NumTotalGridCol) * GridSize / 2f;
			_LeftTopZ = (float)NumTotalGridRow * GridSize / 2f;
			_CollideHMap.Clear();
			int num2 = fs.Reader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				_CollideHMap.Add(fs.Reader.ReadSingle());
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			InitByTerrain();
			fs.Writer.Write(1u);
			fs.Writer.Write(NumTotalGridRow);
			fs.Writer.Write(NumTotalGridCol);
			fs.Writer.Write(BlockSize);
			fs.Writer.Write(GridSize);
			fs.Writer.Write(_CollideHMap.Count);
			for (int i = 0; i < _CollideHMap.Count; i++)
			{
				fs.Writer.Write(_CollideHMap[i] - 0.05f);
			}
			return true;
		}

		public bool Save(UETextFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(1u);
			fs.Writer.Write("\n");
			fs.Writer.Write(NumTotalGridRow);
			fs.Writer.Write("\n");
			fs.Writer.Write(NumTotalGridCol);
			fs.Writer.Write("\n");
			fs.Writer.Write(_BlockSize);
			fs.Writer.Write("\n");
			fs.Writer.Write(GridSize);
			fs.Writer.Write("\n");
			fs.Writer.Write(_CollideHMap.Count);
			fs.Writer.Write("\n");
			for (int i = 0; i < _CollideHMap.Count; i++)
			{
				fs.Writer.Write(_CollideHMap[i]);
				fs.Writer.Write("\n");
			}
			return true;
		}
	}
}
