using System;
using System.IO;
using UEEngine;

namespace detour
{
	public class dtNavMesh
	{
		public dtNavMeshParams m_params = new dtNavMeshParams();

		public float[] m_orig = new float[3];

		public float m_tileWidth;

		public float m_tileHeight;

		public int m_maxTiles;

		public int m_tileLutSize;

		public int m_tileLutMask;

		public dtMeshTile[] m_posLookup;

		public dtMeshTile m_nextFree;

		public dtMeshTile[] m_tiles;

		public uint m_saltBits;

		public uint m_tileBits;

		public uint m_polyBits;

		public bool load(byte[] mapdata)
		{
			try
			{
				Stream stream = new MemoryStream();
				stream.Write(mapdata, 0, mapdata.Length);
				stream.Seek(0L, SeekOrigin.Begin);
				NavMeshSetHeader navMeshSetHeader = new NavMeshSetHeader();
				navMeshSetHeader.load(stream);
				if (navMeshSetHeader.magic != Globals.NAVMESHSET_MAGIC)
				{
					throw new Exception("bad magic code");
				}
				if (navMeshSetHeader.version != Globals.NAVMESHSET_VERSION)
				{
					throw new Exception("bad mesh version");
				}
				uint status = init(navMeshSetHeader._params);
				if (Globals.dtStatusFailed(status))
				{
					throw new Exception("mesh.init failed");
				}
				for (int i = 0; i < navMeshSetHeader.numTiles; i++)
				{
					NavMeshTileHeader navMeshTileHeader = new NavMeshTileHeader();
					navMeshTileHeader.load(stream);
					dtMeshTileData dtMeshTileData2 = new dtMeshTileData();
					dtMeshTileData2.load(stream);
					uint result = 0u;
					addTile(dtMeshTileData2, 1, navMeshTileHeader.tileRef, ref result);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.StackTrace);
				Console.WriteLine(ex.ToString());
				return false;
			}
			return true;
		}

		public uint encodePolyId(uint salt, uint it, uint ip)
		{
			return (salt << (int)(m_polyBits + m_tileBits)) | (it << (int)m_polyBits) | ip;
		}

		public void decodePolyId(uint _ref, out uint salt, out uint it, out uint ip)
		{
			uint num = (uint)((1 << (int)m_saltBits) - 1);
			uint num2 = (uint)((1 << (int)m_tileBits) - 1);
			uint num3 = (uint)((1 << (int)m_polyBits) - 1);
			salt = (uint)((int)_ref >> (int)(m_polyBits + m_tileBits)) & num;
			it = (uint)((int)_ref >> (int)m_polyBits) & num2;
			ip = _ref & num3;
		}

		public uint decodePolyIdSalt(uint _ref)
		{
			uint num = (uint)((1 << (int)m_saltBits) - 1);
			return (uint)((int)_ref >> (int)(m_polyBits + m_tileBits)) & num;
		}

		public uint decodePolyIdTile(uint _ref)
		{
			uint num = (uint)((1 << (int)m_tileBits) - 1);
			return (uint)((int)_ref >> (int)m_polyBits) & num;
		}

		public uint decodePolyIdPoly(uint _ref)
		{
			uint num = (uint)((1 << (int)m_polyBits) - 1);
			return _ref & num;
		}

		public uint init(dtNavMeshParams _params)
		{
			m_params = _params;
			Globals.dtVcopy(m_orig, _params.orig);
			m_tileWidth = _params.tileWidth;
			m_tileHeight = _params.tileHeight;
			m_maxTiles = _params.maxTiles;
			m_tileLutSize = (int)Globals.dtNextPow2((uint)(_params.maxTiles / 4));
			if (m_tileLutSize == 0)
			{
				m_tileLutSize = 1;
			}
			m_tileLutMask = m_tileLutSize - 1;
			m_posLookup = new dtMeshTile[m_tileLutSize];
			m_tiles = new dtMeshTile[m_maxTiles];
			for (int i = 0; i < m_tiles.Length; i++)
			{
				m_tiles[i] = new dtMeshTile();
			}
			if (m_tiles == null)
			{
				return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
			}
			m_nextFree = null;
			for (int num = m_maxTiles - 1; num >= 0; num--)
			{
				m_tiles[num].salt = 1u;
				m_tiles[num].next = m_nextFree;
				m_nextFree = m_tiles[num];
			}
			m_tileBits = Globals.dtIlog2(Globals.dtNextPow2((uint)_params.maxTiles));
			m_polyBits = Globals.dtIlog2(Globals.dtNextPow2((uint)_params.maxPolys));
			m_saltBits = Globals.dtMin(31u, 32 - m_tileBits - m_polyBits);
			if (m_saltBits < 10)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			return Globals.DT_SUCCESS;
		}

		public uint init(dtMeshTileData mesh, int flags)
		{
			if (mesh.header.magic != Globals.DT_NAVMESH_MAGIC)
			{
				return Globals.DT_FAILURE | Globals.DT_WRONG_MAGIC;
			}
			if (mesh.header.version != Globals.DT_NAVMESH_VERSION)
			{
				return Globals.DT_FAILURE | Globals.DT_WRONG_VERSION;
			}
			dtNavMeshParams dtNavMeshParams2 = new dtNavMeshParams();
			Globals.dtVcopy(dtNavMeshParams2.orig, mesh.header.bmin);
			dtNavMeshParams2.tileWidth = mesh.header.bmax[0] - mesh.header.bmin[0];
			dtNavMeshParams2.tileHeight = mesh.header.bmax[2] - mesh.header.bmin[2];
			dtNavMeshParams2.maxTiles = 1;
			dtNavMeshParams2.maxPolys = mesh.header.polyCount;
			uint num = init(dtNavMeshParams2);
			if (Globals.dtStatusFailed(num))
			{
				return num;
			}
			uint result = 0u;
			return addTile(mesh, flags, 0u, ref result);
		}

		public dtNavMeshParams getParams()
		{
			return m_params;
		}

		private int findConnectingPolys(float[] va, float[] vb, dtMeshTile tile, int side, ref uint[] con, ref float[] conarea, int maxcon)
		{
			if (tile == null)
			{
				return 0;
			}
			float[] bmin = new float[2];
			float[] bmax = new float[2];
			Globals.calcSlabEndPoints(va, vb, ref bmin, ref bmax, side);
			float slabCoord = Globals.getSlabCoord(va, side);
			float[] bmin2 = new float[2];
			float[] bmax2 = new float[2];
			ushort num = (ushort)(Globals.DT_EXT_LINK | side);
			int num2 = 0;
			uint polyRefBase = getPolyRefBase(tile);
			for (int i = 0; i < tile.header.polyCount; i++)
			{
				int vertCount = tile.polys[i].vertCount;
				for (int j = 0; j < vertCount; j++)
				{
					if (tile.polys[i].neis[j] != num)
					{
						continue;
					}
					float[] va2 = tile.verts.Slice(tile.polys[i].verts[j] * 3, 3);
					float[] vb2 = tile.verts.Slice(tile.polys[i].verts[(j + 1) % vertCount] * 3, 3);
					float slabCoord2 = Globals.getSlabCoord(va2, side);
					if (Globals.dtAbs(slabCoord - slabCoord2) > 0.01f)
					{
						continue;
					}
					Globals.calcSlabEndPoints(va2, vb2, ref bmin2, ref bmax2, side);
					if (Globals.overlapSlabs(bmin, bmax, bmin2, bmax2, 0.01f, tile.header.walkableClimb))
					{
						if (num2 < maxcon)
						{
							conarea[num2 * 2] = Globals.dtMax(bmin[0], bmin2[0]);
							conarea[num2 * 2 + 1] = Globals.dtMin(bmax[0], bmax2[0]);
							con[num2] = polyRefBase | (uint)i;
							num2++;
						}
						break;
					}
				}
			}
			return num2;
		}

		private void unconnectExtLinks(ref dtMeshTile tile, ref dtMeshTile target)
		{
			if (tile == null || target == null)
			{
				return;
			}
			uint num = decodePolyIdTile(getTileRef(target));
			for (int i = 0; i < tile.header.polyCount; i++)
			{
				uint num2 = tile.polys[i].firstLink;
				uint num3 = Globals.DT_NULL_LINK;
				while (num2 != Globals.DT_NULL_LINK)
				{
					if (tile.links[num2].side != byte.MaxValue && decodePolyIdTile(tile.links[num2]._ref) == num)
					{
						uint next = tile.links[num2].next;
						if (num3 == Globals.DT_NULL_LINK)
						{
							tile.polys[i].firstLink = next;
						}
						else
						{
							tile.links[num3].next = next;
						}
						Globals.freeLink(tile, num2);
						num2 = next;
					}
					else
					{
						num3 = num2;
						num2 = tile.links[num2].next;
					}
				}
			}
		}

		public void connectExtLinks(dtMeshTile tile, dtMeshTile target, int side)
		{
			if (tile == null)
			{
				return;
			}
			for (int i = 0; i < tile.header.polyCount; i++)
			{
				int vertCount = tile.polys[i].vertCount;
				for (int j = 0; j < vertCount; j++)
				{
					if ((tile.polys[i].neis[j] & Globals.DT_EXT_LINK) == 0)
					{
						continue;
					}
					int num = tile.polys[i].neis[j] & 0xFF;
					if (side != -1 && num != side)
					{
						continue;
					}
					float[] array = tile.verts.Slice(tile.polys[i].verts[j] * 3, 3);
					float[] array2 = tile.verts.Slice(tile.polys[i].verts[(j + 1) % vertCount] * 3, 3);
					uint[] con = new uint[4];
					float[] conarea = new float[8];
					int num2 = findConnectingPolys(array, array2, target, Globals.dtOppositeTile(num), ref con, ref conarea, 4);
					for (int k = 0; k < num2; k++)
					{
						uint num3 = Globals.allocLink(tile);
						if (num3 == Globals.DT_NULL_LINK)
						{
							continue;
						}
						tile.links[num3]._ref = con[k];
						tile.links[num3].edge = (byte)j;
						tile.links[num3].side = (byte)num;
						tile.links[num3].next = tile.polys[i].firstLink;
						tile.polys[i].firstLink = num3;
						switch (num)
						{
						case 0:
						case 4:
						{
							float a2 = (conarea[k * 2] - array[2]) / (array2[2] - array[2]);
							float b2 = (conarea[k * 2 + 1] - array[2]) / (array2[2] - array[2]);
							if (a2 > b2)
							{
								Globals.dtSwap(ref a2, ref b2);
							}
							tile.links[num3].bmin = (byte)(Globals.dtClamp(a2, 0f, 1f) * 255f);
							tile.links[num3].bmax = (byte)(Globals.dtClamp(b2, 0f, 1f) * 255f);
							break;
						}
						case 2:
						case 6:
						{
							float a = (conarea[k * 2] - array[0]) / (array2[0] - array[0]);
							float b = (conarea[k * 2 + 1] - array[0]) / (array2[0] - array[0]);
							if (a > b)
							{
								Globals.dtSwap(ref a, ref b);
							}
							tile.links[num3].bmin = (byte)(Globals.dtClamp(a, 0f, 1f) * 255f);
							tile.links[num3].bmax = (byte)(Globals.dtClamp(b, 0f, 1f) * 255f);
							break;
						}
						}
					}
				}
			}
		}

		public void connectExtOffMeshLinks(dtMeshTile tile, dtMeshTile target, int side)
		{
			if (tile == null)
			{
				return;
			}
			byte b = (byte)Globals.dtOppositeTile(side);
			for (int i = 0; i < target.header.offMeshConCount; i++)
			{
				if (target.offMeshCons[i].side != b || target.polys[target.offMeshCons[i].poly].firstLink == Globals.DT_NULL_LINK)
				{
					continue;
				}
				float[] extents = new float[3]
				{
					target.offMeshCons[i].rad,
					target.header.walkableClimb,
					target.offMeshCons[i].rad
				};
				float[] array = target.offMeshCons[i].pos.Slice(3, 3);
				float[] nearestPt = new float[3];
				uint num = findNearestPolyInTile(tile, array, extents, ref nearestPt);
				if (num == 0 || Globals.dtSqr(nearestPt[0] - array[0]) + Globals.dtSqr(nearestPt[2] - array[2]) > Globals.dtSqr(target.offMeshCons[i].rad))
				{
					continue;
				}
				Array.Copy(nearestPt, 0, target.verts, target.polys[target.offMeshCons[i].poly].verts[1] * 3, 3);
				uint num2 = Globals.allocLink(target);
				if (num2 != Globals.DT_NULL_LINK)
				{
					target.links[num2]._ref = num;
					target.links[num2].edge = 1;
					target.links[num2].side = b;
					target.links[num2].bmin = (target.links[num2].bmax = 0);
					target.links[num2].next = target.polys[target.offMeshCons[i].poly].firstLink;
					target.polys[target.offMeshCons[i].poly].firstLink = num2;
				}
				if ((target.offMeshCons[i].flags & Globals.DT_OFFMESH_CON_BIDIR) == Globals.DT_OFFMESH_CON_BIDIR)
				{
					uint num3 = Globals.allocLink(tile);
					if (num3 != Globals.DT_NULL_LINK)
					{
						ushort num4 = (ushort)decodePolyIdPoly(num);
						tile.links[num3]._ref = getPolyRefBase(target) | target.offMeshCons[i].poly;
						tile.links[num3].edge = byte.MaxValue;
						tile.links[num3].side = (byte)((side != -1) ? ((uint)side) : 255u);
						tile.links[num3].bmin = (tile.links[num3].bmax = 0);
						tile.links[num3].next = tile.polys[num4].firstLink;
						tile.polys[num4].firstLink = num3;
					}
				}
			}
		}

		public void connectIntLinks(dtMeshTile tile)
		{
			if (tile == null)
			{
				return;
			}
			uint polyRefBase = getPolyRefBase(tile);
			for (int i = 0; i < tile.header.polyCount; i++)
			{
				tile.polys[i].firstLink = Globals.DT_NULL_LINK;
				if (tile.polys[i].getType() == 1)
				{
					continue;
				}
				for (int num = tile.polys[i].vertCount - 1; num >= 0; num--)
				{
					if (tile.polys[i].neis[num] != 0 && (tile.polys[i].neis[num] & Globals.DT_EXT_LINK) != Globals.DT_EXT_LINK)
					{
						uint num2 = Globals.allocLink(tile);
						if (num2 != Globals.DT_NULL_LINK)
						{
							tile.links[num2]._ref = polyRefBase | (uint)(tile.polys[i].neis[num] - 1);
							tile.links[num2].edge = (byte)num;
							tile.links[num2].side = byte.MaxValue;
							tile.links[num2].bmin = (tile.links[num2].bmax = 0);
							tile.links[num2].next = tile.polys[i].firstLink;
							tile.polys[i].firstLink = num2;
						}
					}
				}
			}
		}

		public void baseOffMeshLinks(dtMeshTile tile)
		{
			if (tile == null)
			{
				return;
			}
			uint polyRefBase = getPolyRefBase(tile);
			for (int i = 0; i < tile.header.offMeshConCount; i++)
			{
				float[] extents = new float[3]
				{
					tile.offMeshCons[i].rad,
					tile.header.walkableClimb,
					tile.offMeshCons[i].rad
				};
				float[] array = tile.offMeshCons[i].pos.Slice(0, 3);
				float[] nearestPt = new float[3];
				uint num = findNearestPolyInTile(tile, array, extents, ref nearestPt);
				if (num != 0 && !(Globals.dtSqr(nearestPt[0] - array[0]) + Globals.dtSqr(nearestPt[2] - array[2]) > Globals.dtSqr(tile.offMeshCons[i].rad)))
				{
					Array.Copy(nearestPt, 0, tile.verts, tile.polys[tile.offMeshCons[i].poly].verts[0] * 3, 3);
					uint num2 = Globals.allocLink(tile);
					if (num2 != Globals.DT_NULL_LINK)
					{
						tile.links[num2]._ref = num;
						tile.links[num2].edge = 0;
						tile.links[num2].side = byte.MaxValue;
						tile.links[num2].bmin = (tile.links[num2].bmax = 0);
						tile.links[num2].next = tile.polys[tile.offMeshCons[i].poly].firstLink;
						tile.polys[tile.offMeshCons[i].poly].firstLink = num2;
					}
					uint num3 = Globals.allocLink(tile);
					if (num3 != Globals.DT_NULL_LINK)
					{
						ushort num4 = (ushort)decodePolyIdPoly(num);
						tile.links[num3]._ref = polyRefBase | tile.offMeshCons[i].poly;
						tile.links[num3].edge = byte.MaxValue;
						tile.links[num3].side = byte.MaxValue;
						tile.links[num3].bmin = (tile.links[num3].bmax = 0);
						tile.links[num3].next = tile.polys[num4].firstLink;
						tile.polys[num4].firstLink = num3;
					}
				}
			}
		}

		private void closestPointOnPolyInTile(dtMeshTile tile, uint ip, float[] pos, ref float[] closest)
		{
			float num = Globals.FLT_MAX;
			for (int i = 0; i < tile.detailMeshes[ip].triCount; i++)
			{
				byte[] array = tile.detailTris.Slice((int)((tile.detailMeshes[ip].triBase + i) * 4), 3);
				ArraySegment<float>[] array2 = new ArraySegment<float>[3];
				for (int j = 0; j < 3; j++)
				{
					if (array[j] < tile.polys[ip].vertCount)
					{
						array2[j] = new ArraySegment<float>(tile.verts, tile.polys[ip].verts[array[j]] * 3, 3);
					}
					else
					{
						array2[j] = new ArraySegment<float>(tile.detailVerts, (int)((tile.detailMeshes[ip].vertBase + (array[j] - tile.polys[ip].vertCount)) * 3), 3);
					}
				}
				float[] closest2 = new float[3];
				float[] a = array2[0].Array.Slice(array2[0].Offset, array2[0].Count);
				float[] b = array2[1].Array.Slice(array2[1].Offset, array2[1].Count);
				float[] c = array2[2].Array.Slice(array2[2].Offset, array2[2].Count);
				Globals.dtClosestPtPointTriangle(ref closest2, pos, a, b, c);
				float num2 = Globals.dtVdistSqr(pos, closest2);
				if (num2 < num)
				{
					Globals.dtVcopy(closest, closest2);
					num = num2;
				}
			}
		}

		private uint findNearestPolyInTile(dtMeshTile tile, float[] center, float[] extents, ref float[] nearestPt)
		{
			float[] dest = new float[3];
			float[] dest2 = new float[3];
			Globals.dtVsub(ref dest, center, extents);
			Globals.dtVadd(ref dest2, center, extents);
			uint[] polys = new uint[128];
			int num = queryPolygonsInTile(tile, dest, dest2, ref polys, 128);
			uint result = 0u;
			float num2 = Globals.FLT_MAX;
			for (int i = 0; i < num; i++)
			{
				uint num3 = polys[i];
				float[] closest = new float[3];
				closestPointOnPolyInTile(tile, decodePolyIdPoly(num3), center, ref closest);
				float num4 = Globals.dtVdistSqr(center, closest);
				if (num4 < num2)
				{
					if (nearestPt != null)
					{
						Globals.dtVcopy(nearestPt, closest);
					}
					num2 = num4;
					result = num3;
				}
			}
			return result;
		}

		private int queryPolygonsInTile(dtMeshTile tile, float[] qmin, float[] qmax, ref uint[] polys, int maxPolys)
		{
			if (tile.bvTree != null)
			{
				float[] bmin = tile.header.bmin;
				float[] bmax = tile.header.bmax;
				float bvQuantFactor = tile.header.bvQuantFactor;
				ushort[] array = new ushort[3];
				ushort[] array2 = new ushort[3];
				float num = Globals.dtClamp(qmin[0], bmin[0], bmax[0]) - bmin[0];
				float num2 = Globals.dtClamp(qmin[1], bmin[1], bmax[1]) - bmin[1];
				float num3 = Globals.dtClamp(qmin[2], bmin[2], bmax[2]) - bmin[2];
				float num4 = Globals.dtClamp(qmax[0], bmin[0], bmax[0]) - bmin[0];
				float num5 = Globals.dtClamp(qmax[1], bmin[1], bmax[1]) - bmin[1];
				float num6 = Globals.dtClamp(qmax[2], bmin[2], bmax[2]) - bmin[2];
				array[0] = (ushort)((ushort)(bvQuantFactor * num) & 0xFFFE);
				array[1] = (ushort)((ushort)(bvQuantFactor * num2) & 0xFFFE);
				array[2] = (ushort)((ushort)(bvQuantFactor * num3) & 0xFFFE);
				array2[0] = (ushort)((ushort)(bvQuantFactor * num4 + 1f) | 1);
				array2[1] = (ushort)((ushort)(bvQuantFactor * num5 + 1f) | 1);
				array2[2] = (ushort)((ushort)(bvQuantFactor * num6 + 1f) | 1);
				uint polyRefBase = getPolyRefBase(tile);
				int num7 = 0;
				int num8 = 0;
				while (num8 < tile.header.bvNodeCount)
				{
					bool flag = Globals.dtOverlapQuantBounds(array, array2, tile.bvTree[num8].bmin, tile.bvTree[num8].bmax);
					bool flag2 = tile.bvTree[num8].i >= 0;
					if (flag2 && flag && num7 < maxPolys)
					{
						polys[num7++] = polyRefBase | (uint)tile.bvTree[num8].i;
					}
					if (flag || flag2)
					{
						num8++;
						continue;
					}
					int num9 = -tile.bvTree[num8].i;
					num8 += num9;
				}
				return num7;
			}
			float[] mn = new float[3];
			float[] mx = new float[3];
			int num10 = 0;
			uint polyRefBase2 = getPolyRefBase(tile);
			for (int i = 0; i < tile.header.polyCount; i++)
			{
				if (tile.polys[i].getType() != 1)
				{
					float[] a = tile.verts.Slice(tile.polys[i].verts[0] * 3, 3);
					Globals.dtVcopy(mn, a);
					Globals.dtVcopy(mx, a);
					for (int j = 1; j < tile.polys[i].vertCount; j++)
					{
						a = tile.verts.Slice(tile.polys[i].verts[j] * 3, 3);
						Globals.dtVmin(ref mn, a);
						Globals.dtVmax(ref mx, a);
					}
					if (Globals.dtOverlapBounds(qmin, qmax, mn, mx) && num10 < maxPolys)
					{
						polys[num10++] = polyRefBase2 | (uint)i;
					}
				}
			}
			return num10;
		}

		public uint addTile(dtMeshTileData mesh, int flags, uint lastRef, ref uint result)
		{
			if (mesh.header.magic != Globals.DT_NAVMESH_MAGIC)
			{
				return Globals.DT_FAILURE | Globals.DT_WRONG_MAGIC;
			}
			if (mesh.header.version != Globals.DT_NAVMESH_VERSION)
			{
				return Globals.DT_FAILURE | Globals.DT_WRONG_VERSION;
			}
			if (getTileAt(mesh.header.x, mesh.header.y, mesh.header.layer) != null)
			{
				return Globals.DT_FAILURE;
			}
			dtMeshTile dtMeshTile2 = null;
			if (lastRef == 0)
			{
				if (m_nextFree != null)
				{
					dtMeshTile2 = m_nextFree;
					m_nextFree = dtMeshTile2.next;
					dtMeshTile2.next = null;
				}
			}
			else
			{
				int num = (int)decodePolyIdTile(lastRef);
				if (num >= m_maxTiles)
				{
					return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
				}
				dtMeshTile dtMeshTile3 = m_tiles[num];
				dtMeshTile dtMeshTile4 = null;
				dtMeshTile2 = m_nextFree;
				while (dtMeshTile2 != null && dtMeshTile2 != dtMeshTile3)
				{
					dtMeshTile4 = dtMeshTile2;
					dtMeshTile2 = dtMeshTile2.next;
				}
				if (dtMeshTile2 != dtMeshTile3)
				{
					return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
				}
				if (dtMeshTile4 == null)
				{
					m_nextFree = dtMeshTile2.next;
				}
				else
				{
					dtMeshTile4.next = dtMeshTile2.next;
				}
				dtMeshTile2.salt = decodePolyIdSalt(lastRef);
			}
			if (dtMeshTile2 == null)
			{
				return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
			}
			int num2 = Globals.computeTileHash(mesh.header.x, mesh.header.y, m_tileLutMask);
			dtMeshTile2.next = m_posLookup[num2];
			m_posLookup[num2] = dtMeshTile2;
			dtMeshTile2.verts = mesh.verts;
			dtMeshTile2.polys = mesh.polys;
			dtMeshTile2.links = mesh.links;
			dtMeshTile2.detailMeshes = mesh.detailMeshes;
			dtMeshTile2.detailVerts = mesh.detailVerts;
			dtMeshTile2.detailTris = mesh.detailTris;
			dtMeshTile2.bvTree = mesh.bvTree;
			dtMeshTile2.offMeshCons = mesh.offMeshCons;
			dtMeshTile2.linksFreeList = 0u;
			dtMeshTile2.links[mesh.header.maxLinkCount - 1].next = Globals.DT_NULL_LINK;
			for (int i = 0; i < mesh.header.maxLinkCount - 1; i++)
			{
				dtMeshTile2.links[i].next = (uint)(i + 1);
			}
			dtMeshTile2.header = mesh.header;
			dtMeshTile2.flags = flags;
			connectIntLinks(dtMeshTile2);
			baseOffMeshLinks(dtMeshTile2);
			dtMeshTile[] tiles = new dtMeshTile[32];
			for (int j = 0; j < tiles.Length; j++)
			{
				tiles[j] = new dtMeshTile();
			}
			int tilesAt = getTilesAt(mesh.header.x, mesh.header.y, tiles, 32);
			for (int k = 0; k < tilesAt; k++)
			{
				if (tiles[k] != dtMeshTile2)
				{
					connectExtLinks(dtMeshTile2, tiles[k], -1);
					connectExtLinks(tiles[k], dtMeshTile2, -1);
				}
				connectExtLinks(dtMeshTile2, tiles[k], -1);
				connectExtLinks(tiles[k], dtMeshTile2, -1);
				connectExtOffMeshLinks(dtMeshTile2, tiles[k], -1);
				connectExtOffMeshLinks(tiles[k], dtMeshTile2, -1);
			}
			for (int l = 0; l < 8; l++)
			{
				tilesAt = getNeighbourTilesAt(mesh.header.x, mesh.header.y, l, ref tiles, 32);
				for (int m = 0; m < tilesAt; m++)
				{
					connectExtLinks(dtMeshTile2, tiles[m], l);
					connectExtLinks(tiles[m], dtMeshTile2, Globals.dtOppositeTile(l));
					connectExtOffMeshLinks(dtMeshTile2, tiles[m], l);
					connectExtOffMeshLinks(tiles[m], dtMeshTile2, Globals.dtOppositeTile(l));
				}
			}
			result = getTileRef(dtMeshTile2);
			return Globals.DT_SUCCESS;
		}

		public dtMeshTile getTileAt(int x, int y, int layer)
		{
			int num = Globals.computeTileHash(x, y, m_tileLutMask);
			for (dtMeshTile dtMeshTile2 = m_posLookup[num]; dtMeshTile2 != null; dtMeshTile2 = dtMeshTile2.next)
			{
				if (dtMeshTile2.header.bmax != null && dtMeshTile2.header.x == x && dtMeshTile2.header.y == y && dtMeshTile2.header.layer == layer)
				{
					return dtMeshTile2;
				}
			}
			return null;
		}

		public int getNeighbourTilesAt(int x, int y, int side, ref dtMeshTile[] tiles, int maxTiles)
		{
			int num = x;
			int num2 = y;
			switch (side)
			{
			case 0:
				num++;
				break;
			case 1:
				num++;
				num2++;
				break;
			case 2:
				num2++;
				break;
			case 3:
				num--;
				num2++;
				break;
			case 4:
				num--;
				break;
			case 5:
				num--;
				num2--;
				break;
			case 6:
				num2--;
				break;
			case 7:
				num++;
				num2--;
				break;
			}
			return getTilesAt(num, num2, tiles, maxTiles);
		}

		public int getTilesAt(int x, int y, ref dtMeshTile[] tiles, int maxTiles)
		{
			int num = 0;
			int num2 = Globals.computeTileHash(x, y, m_tileLutMask);
			for (dtMeshTile dtMeshTile2 = m_posLookup[num2]; dtMeshTile2 != null; dtMeshTile2 = dtMeshTile2.next)
			{
				if (dtMeshTile2.header.bmax != null && dtMeshTile2.header.x == x && dtMeshTile2.header.y == y && num < maxTiles)
				{
					tiles[num++] = dtMeshTile2;
				}
			}
			return num;
		}

		public int getTilesAt(int x, int y, dtMeshTile[] tiles, int maxTiles)
		{
			int num = 0;
			int num2 = Globals.computeTileHash(x, y, m_tileLutMask);
			for (dtMeshTile dtMeshTile2 = m_posLookup[num2]; dtMeshTile2 != null; dtMeshTile2 = dtMeshTile2.next)
			{
				if (dtMeshTile2.header.bmax != null && dtMeshTile2.header.x == x && dtMeshTile2.header.y == y && num < maxTiles)
				{
					tiles[num++] = dtMeshTile2;
				}
			}
			return num;
		}

		public uint getTileRefAt(int x, int y, int layer)
		{
			int num = Globals.computeTileHash(x, y, m_tileLutMask);
			for (dtMeshTile dtMeshTile2 = m_posLookup[num]; dtMeshTile2 != null; dtMeshTile2 = dtMeshTile2.next)
			{
				if (dtMeshTile2.header.bmax != null && dtMeshTile2.header.x == x && dtMeshTile2.header.y == y && dtMeshTile2.header.layer == layer)
				{
					return getTileRef(dtMeshTile2);
				}
			}
			return 0u;
		}

		public dtMeshTile getTileByRef(uint _ref)
		{
			if (_ref == 0)
			{
				return null;
			}
			uint num = decodePolyIdTile(_ref);
			uint num2 = decodePolyIdSalt(_ref);
			if ((int)num >= m_maxTiles)
			{
				return null;
			}
			dtMeshTile dtMeshTile2 = m_tiles[num];
			if (dtMeshTile2.salt != num2)
			{
				return null;
			}
			return dtMeshTile2;
		}

		public int getMaxTiles()
		{
			return m_maxTiles;
		}

		public dtMeshTile getTile(int i)
		{
			return m_tiles[i];
		}

		public void calcTileLoc(float[] pos, ref int tx, ref int ty)
		{
			tx = UEMathUtil.Floor((pos[0] - m_orig[0]) / m_tileWidth);
			ty = UEMathUtil.Floor((pos[2] - m_orig[2]) / m_tileHeight);
		}

		public uint getTileAndPolyByRef(uint _ref, ref dtMeshTile tile, ref dtPoly poly)
		{
			if (_ref == 0)
			{
				return Globals.DT_FAILURE;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (ip >= (uint)m_tiles[it].header.polyCount)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			tile = m_tiles[it];
			poly = m_tiles[it].polys[ip];
			return Globals.DT_SUCCESS;
		}

		public void getTileAndPolyByRefUnsafe(uint _ref, ref dtMeshTile tile, ref dtPoly poly)
		{
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			tile = m_tiles[it];
			poly = m_tiles[it].polys[ip];
		}

		public bool isValidPolyRef(uint _ref)
		{
			if (_ref == 0)
			{
				return false;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return false;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header == null)
			{
				return false;
			}
			if (ip >= (uint)m_tiles[it].header.polyCount)
			{
				return false;
			}
			return true;
		}

		public uint removeTile(uint _ref, ref byte[] data, ref int dataSize)
		{
			if (_ref == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			uint num = decodePolyIdTile(_ref);
			uint num2 = decodePolyIdSalt(_ref);
			if ((int)num >= m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtMeshTile target = m_tiles[num];
			if (target.salt != num2)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			int num3 = Globals.computeTileHash(target.header.x, target.header.y, m_tileLutMask);
			dtMeshTile dtMeshTile2 = null;
			for (dtMeshTile dtMeshTile3 = m_posLookup[num3]; dtMeshTile3 != null; dtMeshTile3 = dtMeshTile3.next)
			{
				if (dtMeshTile3 == target)
				{
					if (dtMeshTile2 != null)
					{
						dtMeshTile2.next = dtMeshTile3.next;
					}
					else
					{
						m_posLookup[num3] = dtMeshTile3.next;
					}
					break;
				}
				dtMeshTile2 = dtMeshTile3;
			}
			dtMeshTile[] tiles = new dtMeshTile[32];
			int tilesAt = getTilesAt(target.header.x, target.header.y, tiles, 32);
			for (int i = 0; i < tilesAt; i++)
			{
				if (tiles[i] != target)
				{
					unconnectExtLinks(ref tiles[i], ref target);
				}
			}
			for (int j = 0; j < 8; j++)
			{
				tilesAt = getNeighbourTilesAt(target.header.x, target.header.y, j, ref tiles, 32);
				for (int k = 0; k < tilesAt; k++)
				{
					unconnectExtLinks(ref tiles[k], ref target);
				}
			}
			if ((target.flags & 1) == 1)
			{
				target.data = null;
				target.dataSize = 0;
				data = null;
				dataSize = 0;
			}
			else
			{
				data = target.data;
				dataSize = target.dataSize;
			}
			target.header.bmax = null;
			target.header.bmin = null;
			target.data = null;
			target.dataSize = 0;
			target.flags = 0;
			target.linksFreeList = 0u;
			target.polys = null;
			target.verts = null;
			target.links = null;
			target.detailMeshes = null;
			target.detailVerts = null;
			target.detailTris = null;
			target.bvTree = null;
			target.offMeshCons = null;
			target.salt = (target.salt + 1) & (uint)((1 << (int)m_saltBits) - 1);
			if (target.salt == 0)
			{
				target.salt++;
			}
			target.next = m_nextFree;
			m_nextFree = target;
			return Globals.DT_SUCCESS;
		}

		public uint getTileRef(dtMeshTile tile)
		{
			if (tile == null)
			{
				return 0u;
			}
			uint it = (uint)Array.IndexOf(m_tiles, tile);
			return encodePolyId(tile.salt, it, 0u);
		}

		public uint getPolyRefBase(dtMeshTile tile)
		{
			if (tile == null)
			{
				return 0u;
			}
			uint it = (uint)Array.IndexOf(m_tiles, tile);
			return encodePolyId(tile.salt, it, 0u);
		}

		public int getTileStateSize(dtMeshTile tile)
		{
			return 0;
		}

		public uint getOffMeshConnectionPolyEndPoints(uint prevRef, uint polyRef, float[] startPos, float[] endPos)
		{
			if (polyRef == 0)
			{
				return Globals.DT_FAILURE;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(polyRef, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtMeshTile dtMeshTile2 = m_tiles[it];
			if (ip >= (uint)dtMeshTile2.header.polyCount)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtPoly dtPoly2 = dtMeshTile2.polys[ip];
			if (dtPoly2.getType() != 1)
			{
				return Globals.DT_FAILURE;
			}
			int num = 0;
			int num2 = 1;
			for (uint num3 = dtPoly2.firstLink; num3 != Globals.DT_NULL_LINK; num3 = dtMeshTile2.links[num3].next)
			{
				if (dtMeshTile2.links[num3].edge == 0)
				{
					if (dtMeshTile2.links[num3]._ref != prevRef)
					{
						num = 1;
						num2 = 0;
					}
					break;
				}
			}
			float[] a = dtMeshTile2.verts.Slice(dtPoly2.verts[num] * 3, 3);
			float[] a2 = dtMeshTile2.verts.Slice(dtPoly2.verts[num2] * 3, 3);
			Globals.dtVcopy(startPos, a);
			Globals.dtVcopy(endPos, a2);
			return Globals.DT_SUCCESS;
		}

		public dtOffMeshConnection getOffMeshConnectionByRef(uint _ref)
		{
			if (_ref == 0)
			{
				return null;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return null;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header.bmax == null)
			{
				return null;
			}
			dtMeshTile dtMeshTile2 = m_tiles[it];
			if (ip >= (uint)dtMeshTile2.header.polyCount)
			{
				return null;
			}
			dtPoly dtPoly2 = dtMeshTile2.polys[ip];
			if (dtPoly2.getType() != 1)
			{
				return null;
			}
			uint num = ip - (uint)dtMeshTile2.header.offMeshBase;
			return dtMeshTile2.offMeshCons[num];
		}

		public uint setPolyFlags(uint _ref, ushort flags)
		{
			if (_ref == 0)
			{
				return Globals.DT_FAILURE;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header.bmax == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (ip >= (uint)m_tiles[it].header.polyCount)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			m_tiles[it].polys[ip].flags = flags;
			return Globals.DT_SUCCESS;
		}

		public uint getPolyFlags(uint _ref, ref ushort resultFlags)
		{
			if (_ref == 0)
			{
				return Globals.DT_FAILURE;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtMeshTile dtMeshTile2 = m_tiles[it];
			if (ip >= (uint)dtMeshTile2.header.polyCount)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			resultFlags = dtMeshTile2.polys[ip].flags;
			return Globals.DT_SUCCESS;
		}

		public uint setPolyArea(uint _ref, byte area)
		{
			if (_ref == 0)
			{
				return Globals.DT_FAILURE;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (ip >= (uint)m_tiles[it].header.polyCount)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			m_tiles[it].polys[ip].setArea(area);
			return Globals.DT_SUCCESS;
		}

		public uint getPolyArea(uint _ref, ref byte resultArea)
		{
			if (_ref == 0)
			{
				return Globals.DT_FAILURE;
			}
			uint salt;
			uint it;
			uint ip;
			decodePolyId(_ref, out salt, out it, out ip);
			if (it >= (uint)m_maxTiles)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (m_tiles[it].salt != salt || m_tiles[it].header == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtMeshTile dtMeshTile2 = m_tiles[it];
			if (ip >= (uint)dtMeshTile2.header.polyCount)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtPoly dtPoly2 = dtMeshTile2.polys[ip];
			resultArea = dtPoly2.getArea();
			return Globals.DT_SUCCESS;
		}
	}
}
