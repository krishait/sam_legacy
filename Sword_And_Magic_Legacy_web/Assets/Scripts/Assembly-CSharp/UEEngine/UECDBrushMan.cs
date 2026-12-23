using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UECDBrushMan
	{
		protected int _CellSize;

		protected int _NumCellRow;

		protected int _NumCellCol;

		protected float _CenterX;

		protected float _CenterZ;

		protected List<UECollide> _LstUnProcessedCollide;

		protected Dictionary<uint, UECDBrushCell> _MapCDBrushCell;

		protected List<CDBrush> _LstOutSideCDBrush;

		protected BrushTraceInfo mLocalBruTrcInfo = new BrushTraceInfo();

		public UECDBrushMan()
		{
			_LstUnProcessedCollide = new List<UECollide>();
			_MapCDBrushCell = new Dictionary<uint, UECDBrushCell>();
			_LstOutSideCDBrush = new List<CDBrush>();
		}

		public void Release()
		{
			_LstUnProcessedCollide.Clear();
			_MapCDBrushCell.Clear();
			_LstOutSideCDBrush.Clear();
		}

		public bool Init(int cellsize, int numcellrow, int numcellcol)
		{
			Release();
			_CellSize = cellsize;
			_NumCellRow = numcellrow;
			_NumCellCol = numcellcol;
			_CenterX = -9999f;
			_CenterZ = -9999f;
			return true;
		}

		public bool RayTrace(Vector3 start, Vector3 delta, ref Vector3 hitpos, ref float pfraction, ref Vector3 normal)
		{
			mLocalBruTrcInfo.Init(start, delta, Vector3.zero, 8u, true);
			bool flag = TraceCDBrush(mLocalBruTrcInfo);
			if (flag)
			{
				hitpos = start + delta * mLocalBruTrcInfo.Fraction;
				pfraction = mLocalBruTrcInfo.Fraction;
				normal = mLocalBruTrcInfo.ClipPlane.Normal;
			}
			return flag;
		}

		public bool TraceCDBrush(BrushTraceInfo pInfo)
		{
			bool startSolid = false;
			bool allSolid = false;
			int clipPlaneIdx = 0;
			Vector3 normal = Vector3.zero;
			float dist = 0f;
			bool flag = false;
			float num = 100f;
			Dictionary<uint, UECDBrushCell>.Enumerator enumerator = _MapCDBrushCell.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UECDBrushCell value = enumerator.Current.Value;
				Vector3 point;
				float fraction;
				Vector3 normal2;
				if (value == null || !value.Used || value.LstCDBrush.Count == 0 || (pInfo.IsPoint && !UECollisionUtil.RayToAABB3(pInfo.Start, pInfo.Delta, value.AABB.Mins, value.AABB.Maxs, out point, out fraction, out normal2)) || (!pInfo.IsPoint && !UECollisionUtil.AABBAABBOverlap(value.AABB.Center, value.AABB.Extents, pInfo.Bound.Center, pInfo.Bound.Extents)))
				{
					continue;
				}
				bool flag2 = false;
				for (int i = 0; i < value.LstCDBrush.Count; i++)
				{
					CDBrush cDBrush = value.LstCDBrush[i];
					if (cDBrush != null && cDBrush.Trace(pInfo) && pInfo.Fraction < num)
					{
						startSolid = pInfo.StartSolid;
						allSolid = pInfo.AllSolid;
						clipPlaneIdx = pInfo.ClipPlaneIdx;
						num = pInfo.Fraction;
						normal = pInfo.ClipPlane.Normal;
						dist = pInfo.ClipPlane.Dist;
						flag = true;
						if (pInfo.Fraction == 0f)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					continue;
				}
				break;
			}
			if (flag)
			{
				pInfo.StartSolid = startSolid;
				pInfo.AllSolid = allSolid;
				pInfo.ClipPlaneIdx = clipPlaneIdx;
				pInfo.Fraction = num;
				pInfo.ClipPlane.Normal = normal;
				pInfo.ClipPlane.Dist = dist;
			}
			return flag;
		}

		public bool AddCollide(UECollide collide)
		{
			if (collide == null)
			{
				return false;
			}
			_LstUnProcessedCollide.Add(collide);
			return true;
		}

		public bool RemoveCollide(UECollide pCollide)
		{
			if (pCollide == null)
			{
				return false;
			}
			for (int i = 0; i < _LstUnProcessedCollide.Count; i++)
			{
				if (pCollide == _LstUnProcessedCollide[i])
				{
					_LstUnProcessedCollide.RemoveAt(i);
					return true;
				}
			}
			List<UECDBrushCell> list = new List<UECDBrushCell>();
			int cDBrushNum = pCollide.GetCDBrushNum();
			for (int j = 0; j < cDBrushNum; j++)
			{
				CDBrush cDBrush = pCollide.GetCDBrush(j);
				if (cDBrush == null)
				{
					continue;
				}
				uint key = GetKey(cDBrush.BoundAABB.Center);
				UECDBrushCell cell = GetCell(key);
				if (cell != null)
				{
					for (int k = 0; k < cell.LstCDBrush.Count; k++)
					{
						if (cDBrush == cell.LstCDBrush[k])
						{
							cell.LstCDBrush.RemoveAt(k);
							list.Add(cell);
							break;
						}
					}
					continue;
				}
				for (int l = 0; l < _LstOutSideCDBrush.Count; l++)
				{
					if (cDBrush == _LstOutSideCDBrush[l])
					{
						_LstOutSideCDBrush.RemoveAt(l);
						break;
					}
				}
			}
			for (int m = 0; m < list.Count; m++)
			{
				list[m].RebuildAABB();
			}
			return true;
		}

		public bool AddCDBrush(CDBrush brush)
		{
			if (brush == null)
			{
				return false;
			}
			UECDBrushCell cell = GetCell(GetKey(brush.BoundAABB.Center));
			if (cell == null)
			{
				return false;
			}
			if (!cell.Used)
			{
				return false;
			}
			cell.LstCDBrush.Add(brush);
			cell.AABB.Merge(brush.BoundAABB);
			return true;
		}

		public bool UpdateCenter(Vector3 center)
		{
			int count = _LstOutSideCDBrush.Count;
			bool bchanged = false;
			if (!UpdateCell(center, ref bchanged))
			{
				return false;
			}
			for (int i = 0; i < _LstUnProcessedCollide.Count; i++)
			{
				UECollide uECollide = _LstUnProcessedCollide[i];
				if (uECollide == null)
				{
					continue;
				}
				int cDBrushNum = uECollide.GetCDBrushNum();
				for (int j = 0; j < cDBrushNum; j++)
				{
					CDBrush cDBrush = uECollide.GetCDBrush(j);
					if (cDBrush != null && !AddCDBrush(cDBrush))
					{
						_LstOutSideCDBrush.Add(cDBrush);
					}
				}
			}
			_LstUnProcessedCollide.Clear();
			if (!bchanged)
			{
				return true;
			}
			List<CDBrush> list = new List<CDBrush>();
			list.AddRange(_LstOutSideCDBrush.ToArray());
			_LstOutSideCDBrush.Clear();
			for (int k = 0; k < count; k++)
			{
				CDBrush cDBrush2 = list[k];
				if (!AddCDBrush(cDBrush2))
				{
					_LstOutSideCDBrush.Add(cDBrush2);
				}
			}
			for (int l = count; l < list.Count; l++)
			{
				_LstOutSideCDBrush.Add(list[l]);
			}
			return true;
		}

		protected bool UpdateCell(Vector3 center, ref bool bchanged)
		{
			bchanged = false;
			short x;
			short z;
			GetCellPos(center, out x, out z);
			if (_CenterX == (float)x && _CenterZ == (float)z)
			{
				return true;
			}
			_CenterX = x;
			_CenterZ = z;
			short num = (short)(x - _NumCellCol / 2);
			short num2 = (short)(z - _NumCellRow / 2);
			Dictionary<uint, UECDBrushCell>.Enumerator enumerator = _MapCDBrushCell.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Used = false;
			}
			for (short num3 = num2; num3 < num2 + _NumCellRow; num3++)
			{
				for (short num4 = num; num4 < num + _NumCellCol; num4++)
				{
					uint key = GetKey(num4, num3);
					UECDBrushCell cell = GetCell(key);
					if (cell != null)
					{
						cell.Used = true;
					}
				}
			}
			for (short num5 = num2; num5 < num2 + _NumCellRow; num5++)
			{
				for (short num6 = num; num6 < num + _NumCellCol; num6++)
				{
					uint key2 = GetKey(num6, num5);
					UECDBrushCell cell2 = GetCell(key2);
					if (cell2 != null)
					{
						if (_MapCDBrushCell.Count == _NumCellCol * _NumCellRow)
						{
							enumerator = _MapCDBrushCell.GetEnumerator();
							while (enumerator.MoveNext())
							{
								if (!enumerator.Current.Value.Used)
								{
									continue;
								}
								UECDBrushCell value = enumerator.Current.Value;
								if (value != null)
								{
									_MapCDBrushCell.Remove(enumerator.Current.Key);
									value = new UECDBrushCell();
									_MapCDBrushCell[key2] = value;
									value.Used = true;
									bchanged = true;
									continue;
								}
								for (int i = 0; i < value.LstCDBrush.Count; i++)
								{
									_LstOutSideCDBrush.Add(value.LstCDBrush[i]);
								}
								value.LstCDBrush.Clear();
								value.AABB.Clear();
								_MapCDBrushCell.Remove(enumerator.Current.Key);
								value.Used = true;
								_MapCDBrushCell[key2] = value;
								bchanged = true;
								break;
							}
						}
						else
						{
							UECDBrushCell uECDBrushCell = new UECDBrushCell();
							_MapCDBrushCell[key2] = uECDBrushCell;
							uECDBrushCell.Used = true;
							bchanged = true;
						}
					}
				}
			}
			return true;
		}

		protected UECDBrushCell GetCell(uint key)
		{
			Dictionary<uint, UECDBrushCell>.Enumerator enumerator = _MapCDBrushCell.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Key == key)
				{
					return enumerator.Current.Value;
				}
			}
			return null;
		}

		protected uint GetKey(Vector3 center)
		{
			short x;
			short z;
			GetCellPos(center, out x, out z);
			return GetKey(x, z);
		}

		protected uint GetKey(short x, short z)
		{
			return (uint)((ushort)(x & 0xFFFF) | ((ushort)(z & 0xFFFF) << 16));
		}

		protected void GetCellPos(Vector3 center, out short x, out short z)
		{
			x = (short)(center.x / (float)_CellSize);
			z = (short)(center.z / (float)_CellSize);
		}
	}
}
