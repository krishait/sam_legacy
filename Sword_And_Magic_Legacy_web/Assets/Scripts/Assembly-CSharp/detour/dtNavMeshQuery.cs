using System;

namespace detour
{
	public class dtNavMeshQuery
	{
		public delegate float delegate_frand();

		public dtNavMesh m_nav;

		public dtQueryData m_query = new dtQueryData();

		public dtNodeQueue m_openList;

		public dtNodePool m_nodePool;

		public dtNodePool m_tinyNodePool;

		public uint init(dtNavMesh nav, int maxNodes)
		{
			m_openList = new dtNodeQueue(maxNodes);
			m_nav = nav;
			if (m_nodePool == null || m_nodePool.getMaxNodes() < maxNodes)
			{
				m_nodePool = new dtNodePool(maxNodes, (int)Globals.dtNextPow2((uint)maxNodes / 4u));
				if (m_nodePool == null)
				{
					return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
				}
			}
			else
			{
				m_nodePool.clear();
			}
			if (m_tinyNodePool == null)
			{
				m_tinyNodePool = new dtNodePool(64, 32);
				if (m_tinyNodePool == null)
				{
					return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
				}
			}
			else
			{
				m_tinyNodePool.clear();
			}
			if (m_openList == null || m_openList.getCapacity() < maxNodes)
			{
				m_openList = new dtNodeQueue(maxNodes);
				if (m_openList == null)
				{
					return Globals.DT_FAILURE | Globals.DT_OUT_OF_MEMORY;
				}
			}
			else
			{
				m_openList.clear();
			}
			return Globals.DT_SUCCESS;
		}

		public uint closestPointOnPoly(uint _ref, float[] pos, float[] closest)
		{
			dtMeshTile tile = null;
			dtPoly poly = null;
			if (Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(_ref, ref tile, ref poly)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (tile == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			closestPointOnPolyInTile(tile, poly, pos, closest);
			return Globals.DT_SUCCESS;
		}

		public uint findRandomPoint(dtQueryFilter filter, delegate_frand frand, ref uint randomRef, ref float[] randomPt)
		{
			dtMeshTile dtMeshTile2 = null;
			float num = 0f;
			for (int i = 0; i < m_nav.getMaxTiles(); i++)
			{
				dtMeshTile tile = m_nav.getTile(i);
				if (tile != null && tile.header != null)
				{
					num++;
					float num2 = frand();
					if (num2 * num <= 1f)
					{
						dtMeshTile2 = tile;
					}
				}
			}
			if (dtMeshTile2 == null)
			{
				return Globals.DT_FAILURE;
			}
			dtPoly dtPoly2 = null;
			uint num3 = 0u;
			uint polyRefBase = m_nav.getPolyRefBase(dtMeshTile2);
			float num4 = 0f;
			for (int j = 0; j < dtMeshTile2.header.polyCount; j++)
			{
				dtPoly dtPoly3 = dtMeshTile2.polys[j];
				if (dtPoly3.getType() != 0)
				{
					continue;
				}
				uint num5 = polyRefBase | (uint)j;
				if (filter.passFilter(num5, dtMeshTile2, dtPoly3))
				{
					float num6 = 0f;
					for (int k = 2; k < dtPoly3.vertCount; k++)
					{
						float[] a = dtMeshTile2.verts.Slice(dtPoly3.verts[0] * 3, 3);
						float[] b = dtMeshTile2.verts.Slice(dtPoly3.verts[k - 1] * 3, 3);
						float[] c = dtMeshTile2.verts.Slice(dtPoly3.verts[k] * 3, 3);
						num6 += Globals.dtTriArea2D(a, b, c);
					}
					num4 += num6;
					float num7 = frand();
					if (num7 * num4 <= num6)
					{
						dtPoly2 = dtPoly3;
						num3 = num5;
					}
				}
			}
			if (dtPoly2 == null)
			{
				return Globals.DT_FAILURE;
			}
			float[] sourceArray = dtMeshTile2.verts.Slice(dtPoly2.verts[0] * 3, 3);
			float[] array = new float[3 * Globals.DT_VERTS_PER_POLYGON];
			float[] areas = new float[Globals.DT_VERTS_PER_POLYGON];
			Array.Copy(sourceArray, 0, array, 0, 3);
			for (int l = 1; l < dtPoly2.vertCount; l++)
			{
				Array.Copy(dtMeshTile2.verts, dtPoly2.verts[l] * 3, array, l * 3, 3);
			}
			float s = frand();
			float t = frand();
			float[] _out = new float[3];
			Globals.dtRandomPointInConvexPoly(array, dtPoly2.vertCount, ref areas, s, t, ref _out);
			float height = 0f;
			uint polyHeight = getPolyHeight(num3, _out, ref height);
			if (Globals.dtStatusFailed(polyHeight))
			{
				return polyHeight;
			}
			_out[1] = height;
			Globals.dtVcopy(randomPt, _out);
			randomRef = num3;
			return Globals.DT_SUCCESS;
		}

		public uint findRandomPointAroundCircle(uint startRef, float[] centerPos, float radius, dtQueryFilter filter, delegate_frand frand, ref uint randomRef, ref float[] randomPt)
		{
			if (startRef == 0 || !m_nav.isValidPolyRef(startRef))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtMeshTile tile = null;
			dtPoly poly = null;
			m_nav.getTileAndPolyByRefUnsafe(startRef, ref tile, ref poly);
			if (!filter.passFilter(startRef, tile, poly))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			m_nodePool.clear();
			m_openList.clear();
			dtNode node = m_nodePool.getNode(startRef);
			Globals.dtVcopy(node.pos, centerPos);
			node.pidx = 0u;
			node.cost = 0f;
			node.total = 0f;
			node.id = startRef;
			node.flags = 1u;
			m_openList.push(node);
			uint num = Globals.DT_SUCCESS;
			float num2 = Globals.dtSqr(radius);
			float num3 = 0f;
			dtMeshTile dtMeshTile2 = null;
			dtPoly dtPoly2 = null;
			uint num4 = 0u;
			while (!m_openList.empty())
			{
				dtNode dtNode2 = m_openList.pop();
				dtNode2.flags &= 4294967294u;
				dtNode2.flags |= 2u;
				uint id = dtNode2.id;
				dtMeshTile tile2 = null;
				dtPoly poly2 = null;
				m_nav.getTileAndPolyByRefUnsafe(id, ref tile2, ref poly2);
				if (poly2.getType() == 0)
				{
					float num5 = 0f;
					for (int i = 2; i < poly2.vertCount; i++)
					{
						float[] a = tile2.verts.Slice(poly2.verts[0] * 3, 3);
						float[] b = tile2.verts.Slice(poly2.verts[i - 1] * 3, 3);
						float[] c = tile2.verts.Slice(poly2.verts[i] * 3, 3);
						num5 += Globals.dtTriArea2D(a, b, c);
					}
					num3 += num5;
					float num6 = frand();
					if (num6 * num3 <= num5)
					{
						dtMeshTile2 = tile2;
						dtPoly2 = poly2;
						num4 = id;
					}
				}
				uint num7 = 0u;
				dtMeshTile tile3 = null;
				dtPoly poly3 = null;
				if (dtNode2.pidx != 0)
				{
					num7 = m_nodePool.getNodeAtIdx(dtNode2.pidx).id;
				}
				if (num7 != 0)
				{
					m_nav.getTileAndPolyByRefUnsafe(num7, ref tile3, ref poly3);
				}
				for (uint num8 = poly2.firstLink; num8 != Globals.DT_NULL_LINK; num8 = tile2.links[num8].next)
				{
					dtLink dtLink2 = tile2.links[num8];
					uint num9 = dtLink2._ref;
					if (num9 != 0 && num9 != num7)
					{
						dtMeshTile tile4 = null;
						dtPoly poly4 = null;
						m_nav.getTileAndPolyByRefUnsafe(num9, ref tile4, ref poly4);
						if (filter.passFilter(num9, tile4, poly4))
						{
							float[] array = new float[3];
							float[] array2 = new float[3];
							if (getPortalPoints(id, poly2, tile2, num9, poly4, tile4, array, array2) != 0)
							{
								float t = 0f;
								float num10 = Globals.dtDistancePtSegSqr2D(centerPos, array, array2, ref t);
								if (!(num10 > num2))
								{
									dtNode node2 = m_nodePool.getNode(num9);
									if (node2 == null)
									{
										num |= Globals.DT_OUT_OF_NODES;
									}
									else if ((node2.flags & 2) == 0)
									{
										if (node2.flags == 0)
										{
											Globals.dtVlerp(ref node2.pos, array, array2, 0.5f);
										}
										float num11 = dtNode2.total + Globals.dtVdist(dtNode2.pos, node2.pos);
										if ((node2.flags & 1) == 0 || !(num11 >= node2.total))
										{
											node2.id = num9;
											node2.flags &= 4294967293u;
											node2.pidx = m_nodePool.getNodeIdx(dtNode2);
											node2.total = num11;
											if ((node2.flags & 1) != 0)
											{
												m_openList.modify(node2);
											}
											else
											{
												node2.flags = 1u;
												m_openList.push(node2);
											}
										}
									}
								}
							}
						}
					}
				}
			}
			if (dtPoly2 == null)
			{
				return Globals.DT_FAILURE;
			}
			float[] sourceArray = dtMeshTile2.verts.Slice(dtPoly2.verts[0] * 3, 3);
			float[] array3 = new float[3 * Globals.DT_VERTS_PER_POLYGON];
			float[] areas = new float[Globals.DT_VERTS_PER_POLYGON];
			Array.Copy(sourceArray, 0, array3, 0, 3);
			for (int j = 1; j < dtPoly2.vertCount; j++)
			{
				Array.Copy(dtMeshTile2.verts, dtPoly2.verts[j] * 3, array3, j * 3, 3);
			}
			float s = frand();
			float t2 = frand();
			float[] _out = new float[3];
			Globals.dtRandomPointInConvexPoly(array3, dtPoly2.vertCount, ref areas, s, t2, ref _out);
			float height = 0f;
			uint polyHeight = getPolyHeight(num4, _out, ref height);
			if (Globals.dtStatusFailed(num))
			{
				return polyHeight;
			}
			_out[1] = height;
			Globals.dtVcopy(randomPt, _out);
			randomRef = num4;
			return Globals.DT_SUCCESS;
		}

		public void closestPointOnPolyInTile(dtMeshTile tile, dtPoly poly, float[] pos, float[] closest)
		{
			if (poly.getType() == 1)
			{
				float[] array = tile.verts.Slice(poly.verts[0] * 3, 3);
				float[] v = tile.verts.Slice(poly.verts[1] * 3, 3);
				float num = Globals.dtVdist(pos, array);
				float num2 = Globals.dtVdist(pos, v);
				float t = num / (num + num2);
				Globals.dtVlerp(ref closest, array, v, t);
				return;
			}
			uint num3 = (uint)Array.IndexOf(tile.polys, poly);
			dtPolyDetail dtPolyDetail2 = tile.detailMeshes[num3];
			float num4 = Globals.FLT_MAX;
			for (int i = 0; i < dtPolyDetail2.triCount; i++)
			{
				byte[] array2 = tile.detailTris.Slice((int)((dtPolyDetail2.triBase + i) * 4), 3);
				ArraySegment<float>[] array3 = new ArraySegment<float>[3];
				for (int j = 0; j < 3; j++)
				{
					if (array2[j] < poly.vertCount)
					{
						array3[j] = new ArraySegment<float>(tile.verts, poly.verts[array2[j]] * 3, 3);
					}
					else
					{
						array3[j] = new ArraySegment<float>(tile.detailVerts, (int)((dtPolyDetail2.vertBase + (array2[j] - poly.vertCount)) * 3), 3);
					}
				}
				float[] closest2 = new float[3];
				float[] a = array3[0].Array.Slice(array3[0].Offset, array3[0].Count);
				float[] b = array3[1].Array.Slice(array3[1].Offset, array3[1].Count);
				float[] c = array3[2].Array.Slice(array3[2].Offset, array3[2].Count);
				Globals.dtClosestPtPointTriangle(ref closest2, pos, a, b, c);
				float num5 = Globals.dtVdistSqr(pos, closest2);
				if (num5 < num4)
				{
					Globals.dtVcopy(closest, closest2);
					num4 = num5;
				}
			}
		}

		private uint closestPointOnPolyBoundary(uint _ref, float[] pos, float[] closest)
		{
			dtMeshTile tile = null;
			dtPoly poly = null;
			if (Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(_ref, ref tile, ref poly)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			float[] array = new float[Globals.DT_VERTS_PER_POLYGON * 3];
			float[] ed = new float[Globals.DT_VERTS_PER_POLYGON];
			float[] et = new float[Globals.DT_VERTS_PER_POLYGON];
			int num = 0;
			for (int i = 0; i < poly.vertCount; i++)
			{
				Array.Copy(tile.verts, poly.verts[i] * 3, array, num * 3, 3);
				num++;
			}
			if (Globals.dtDistancePtPolyEdgesSqr(pos, array, num, ref ed, ref et))
			{
				Globals.dtVcopy(closest, pos);
			}
			else
			{
				float num2 = Globals.FLT_MAX;
				int num3 = -1;
				for (int j = 0; j < num; j++)
				{
					if (ed[j] < num2)
					{
						num2 = ed[j];
						num3 = j;
					}
				}
				float[] v = array.Slice(num3 * 3, 3);
				float[] v2 = array.Slice((num3 + 1) % num * 3, 3);
				Globals.dtVlerp(ref closest, v, v2, et[num3]);
			}
			return Globals.DT_SUCCESS;
		}

		public uint getPolyHeight(uint _ref, float[] pos, ref float height)
		{
			dtMeshTile tile = null;
			dtPoly poly = null;
			if (Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(_ref, ref tile, ref poly)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (poly.getType() == 1)
			{
				float[] array = tile.verts.Slice(poly.verts[0] * 3, 3);
				float[] array2 = tile.verts.Slice(poly.verts[1] * 3, 3);
				float num = Globals.dtVdist(pos, array);
				float num2 = Globals.dtVdist(pos, array2);
				float num3 = num / (num + num2);
				height = array[1] + (array2[1] - array[1]) * num3;
				return Globals.DT_SUCCESS;
			}
			uint num4 = (uint)Array.IndexOf(tile.polys, poly);
			dtPolyDetail dtPolyDetail2 = tile.detailMeshes[num4];
			for (int i = 0; i < dtPolyDetail2.triCount; i++)
			{
				byte[] array3 = tile.detailTris.Slice((int)((dtPolyDetail2.triBase + i) * 4), 3);
				ArraySegment<float>[] array4 = new ArraySegment<float>[3];
				for (int j = 0; j < 3; j++)
				{
					if (array3[j] < poly.vertCount)
					{
						array4[j] = new ArraySegment<float>(tile.verts, poly.verts[array3[j]] * 3, 3);
					}
					else
					{
						array4[j] = new ArraySegment<float>(tile.detailVerts, (int)((dtPolyDetail2.vertBase + (array3[j] - poly.vertCount)) * 3), 3);
					}
				}
				float h = -100f;
				float[] a = array4[0].Array.Slice(array4[0].Offset, array4[0].Count);
				float[] b = array4[1].Array.Slice(array4[1].Offset, array4[1].Count);
				float[] c = array4[2].Array.Slice(array4[2].Offset, array4[2].Count);
				if (Globals.dtClosestHeightPointTriangle(pos, a, b, c, ref h))
				{
					height = h;
					return Globals.DT_SUCCESS;
				}
			}
			return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
		}

		public uint findNearestPoly(float[] center, float[] extents, dtQueryFilter filter, out uint nearestRef, float[] nearestPt)
		{
			nearestRef = 0u;
			uint[] array = new uint[128];
			int polyCount = 0;
			if (Globals.dtStatusFailed(queryPolygons(center, extents, filter, array, ref polyCount, 128)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			uint num = 0u;
			float num2 = Globals.FLT_MAX;
			for (int i = 0; i < polyCount; i++)
			{
				uint num3 = array[i];
				float[] array2 = new float[3];
				closestPointOnPoly(num3, center, array2);
				float num4 = Globals.dtVdistSqr(center, array2);
				if (num4 < num2)
				{
					if (nearestPt != null)
					{
						Globals.dtVcopy(nearestPt, array2);
					}
					num2 = num4;
					num = num3;
				}
			}
			nearestRef = num;
			return Globals.DT_SUCCESS;
		}

		public uint findNearestPolyInTile(dtMeshTile tile, float[] center, float[] extents, dtQueryFilter filter, float[] nearestPt)
		{
			float[] dest = new float[3];
			float[] dest2 = new float[3];
			Globals.dtVsub(ref dest, center, extents);
			Globals.dtVadd(ref dest2, center, extents);
			uint[] array = new uint[128];
			int num = queryPolygonsInTile(tile, dest, dest2, filter, array, 128);
			uint result = 0u;
			float num2 = Globals.FLT_MAX;
			for (int i = 0; i < num; i++)
			{
				uint num3 = array[i];
				dtPoly poly = tile.polys[m_nav.decodePolyIdPoly(num3)];
				float[] array2 = new float[3];
				closestPointOnPolyInTile(tile, poly, center, array2);
				float num4 = Globals.dtVdistSqr(center, array2);
				if (num4 < num2)
				{
					Globals.dtVcopy(nearestPt, array2);
					num2 = num4;
					result = num3;
				}
			}
			return result;
		}

		public int queryPolygonsInTile(dtMeshTile tile, float[] qmin, float[] qmax, dtQueryFilter filter, uint[] polys, int maxPolys)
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
				array[0] = (ushort)((int)(bvQuantFactor * num) & 0xFFFE);
				array[1] = (ushort)((int)(bvQuantFactor * num2) & 0xFFFE);
				array[2] = (ushort)((int)(bvQuantFactor * num3) & 0xFFFE);
				array2[0] = (ushort)((int)(bvQuantFactor * num4 + 1f) | 1);
				array2[1] = (ushort)((int)(bvQuantFactor * num5 + 1f) | 1);
				array2[2] = (ushort)((int)(bvQuantFactor * num6 + 1f) | 1);
				uint polyRefBase = m_nav.getPolyRefBase(tile);
				int num7 = 0;
				int num8 = 0;
				while (num8 < tile.bvTree.Length)
				{
					bool flag = Globals.dtOverlapQuantBounds(array, array2, tile.bvTree[num8].bmin, tile.bvTree[num8].bmax);
					bool flag2 = tile.bvTree[num8].i >= 0;
					if (flag2 && flag)
					{
						uint num9 = polyRefBase | (uint)tile.bvTree[num8].i;
						if (filter.passFilter(num9, tile, tile.polys[tile.bvTree[num8].i]) && num7 < maxPolys)
						{
							polys[num7++] = num9;
						}
					}
					if (flag || flag2)
					{
						num8++;
						continue;
					}
					int num10 = -tile.bvTree[num8].i;
					num8 += num10;
				}
				return num7;
			}
			float[] mn = new float[3];
			float[] mx = new float[3];
			int num11 = 0;
			uint polyRefBase2 = m_nav.getPolyRefBase(tile);
			for (int i = 0; i < tile.header.polyCount; i++)
			{
				dtPoly dtPoly2 = tile.polys[i];
				if (dtPoly2.getType() == 1)
				{
					continue;
				}
				uint num12 = polyRefBase2 | (uint)i;
				if (filter.passFilter(num12, tile, dtPoly2))
				{
					float[] a = tile.verts.Slice(dtPoly2.verts[0] * 3, 3);
					Globals.dtVcopy(mn, a);
					Globals.dtVcopy(mx, a);
					for (int j = 1; j < dtPoly2.vertCount; j++)
					{
						a = tile.verts.Slice(dtPoly2.verts[j] * 3, 3);
						Globals.dtVmin(ref mn, a);
						Globals.dtVmax(ref mx, a);
					}
					if (Globals.dtOverlapBounds(qmin, qmax, mn, mx) && num11 < maxPolys)
					{
						polys[num11++] = num12;
					}
				}
			}
			return num11;
		}

		public uint queryPolygons(float[] center, float[] extents, dtQueryFilter filter, uint[] polys, ref int polyCount, int maxPolys)
		{
			float[] dest = new float[3];
			float[] dest2 = new float[3];
			Globals.dtVsub(ref dest, center, extents);
			Globals.dtVadd(ref dest2, center, extents);
			int tx = 0;
			int ty = 0;
			int tx2 = 0;
			int ty2 = 0;
			m_nav.calcTileLoc(dest, ref tx, ref ty);
			m_nav.calcTileLoc(dest2, ref tx2, ref ty2);
			dtMeshTile[] array = new dtMeshTile[32];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new dtMeshTile();
			}
			int num = 0;
			for (int j = ty; j <= ty2; j++)
			{
				for (int k = tx; k <= tx2; k++)
				{
					int tilesAt = m_nav.getTilesAt(k, j, array, 32);
					for (int l = 0; l < tilesAt; l++)
					{
						int destinationIndex = num;
						uint[] array2 = polys.Slice(num, maxPolys - num);
						num += queryPolygonsInTile(array[l], dest, dest2, filter, array2, maxPolys - num);
						Array.Copy(array2, 0, polys, destinationIndex, maxPolys - num);
						if (num >= maxPolys)
						{
							polyCount = num;
							return Globals.DT_SUCCESS | Globals.DT_BUFFER_TOO_SMALL;
						}
					}
				}
			}
			polyCount = num;
			return Globals.DT_SUCCESS;
		}

		public uint findPath(uint startRef, uint endRef, float[] startPos, float[] endPos, dtQueryFilter filter, uint[] path, ref int pathCount, int maxPath)
		{
			pathCount = 0;
			if (startRef == 0 || endRef == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (maxPath == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (!m_nav.isValidPolyRef(startRef) || !m_nav.isValidPolyRef(endRef))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (startRef == endRef)
			{
				path[0] = startRef;
				pathCount = 1;
				return Globals.DT_SUCCESS;
			}
			m_openList.clear();
			m_nodePool.clear();
			dtNode node = m_nodePool.getNode(startRef);
			Globals.dtVcopy(node.pos, startPos);
			node.pidx = 0u;
			node.cost = 0f;
			node.total = Globals.dtVdist(startPos, endPos) * Globals.H_SCALE;
			node.id = startRef;
			node.flags = 1u;
			m_openList.push(node);
			dtNode dtNode2 = node;
			float num = node.total;
			uint num2 = Globals.DT_SUCCESS;
			while (!m_openList.empty())
			{
				dtNode dtNode3 = m_openList.pop();
				dtNode3.flags &= 4294967294u;
				dtNode3.flags |= 2u;
				if (dtNode3.id == endRef)
				{
					dtNode2 = dtNode3;
					break;
				}
				uint id = dtNode3.id;
				dtMeshTile tile = null;
				dtPoly poly = null;
				m_nav.getTileAndPolyByRefUnsafe(id, ref tile, ref poly);
				uint num3 = 0u;
				dtMeshTile tile2 = null;
				dtPoly poly2 = null;
				if (dtNode3.pidx != 0)
				{
					num3 = m_nodePool.getNodeAtIdx(dtNode3.pidx).id;
				}
				if (num3 != 0)
				{
					m_nav.getTileAndPolyByRefUnsafe(num3, ref tile2, ref poly2);
				}
				for (uint num4 = poly.firstLink; num4 != Globals.DT_NULL_LINK; num4 = tile.links[num4].next)
				{
					uint num5 = tile.links[num4]._ref;
					if (num5 != 0 && num5 != num3)
					{
						dtMeshTile tile3 = null;
						dtPoly poly3 = null;
						m_nav.getTileAndPolyByRefUnsafe(num5, ref tile3, ref poly3);
						if (filter.passFilter(num5, tile3, poly3))
						{
							dtNode node2 = m_nodePool.getNode(num5);
							if (node2 == null)
							{
								num2 |= Globals.DT_OUT_OF_NODES;
							}
							else
							{
								if (node2.flags == 0)
								{
									getEdgeMidPoint(id, poly, tile, num5, poly3, tile3, node2.pos);
								}
								float num6 = 0f;
								float num7 = 0f;
								if (num5 == endRef)
								{
									float cost = filter.getCost(dtNode3.pos, node2.pos, num3, tile2, poly2, id, tile, poly, num5, tile3, poly3);
									float cost2 = filter.getCost(node2.pos, endPos, id, tile, poly, num5, tile3, poly3, 0u, null, null);
									num6 = dtNode3.cost + cost + cost2;
									num7 = 0f;
								}
								else
								{
									float cost3 = filter.getCost(dtNode3.pos, node2.pos, num3, tile2, poly2, id, tile, poly, num5, tile3, poly3);
									num6 = dtNode3.cost + cost3;
									num7 = Globals.dtVdist(node2.pos, endPos) * Globals.H_SCALE;
								}
								float num8 = num6 + num7;
								if (((node2.flags & 1) == 0 || !(num8 >= node2.total)) && ((node2.flags & 2) == 0 || !(num8 >= node2.total)))
								{
									node2.pidx = m_nodePool.getNodeIdx(dtNode3);
									node2.id = num5;
									node2.flags &= 4294967293u;
									node2.cost = num6;
									node2.total = num8;
									if ((node2.flags & 1) != 0)
									{
										m_openList.modify(node2);
									}
									else
									{
										node2.flags |= 1u;
										m_openList.push(node2);
									}
									if (num7 < num)
									{
										num = num7;
										dtNode2 = node2;
									}
								}
							}
						}
					}
				}
			}
			if (dtNode2.id != endRef)
			{
				num2 |= Globals.DT_PARTIAL_RESULT;
			}
			dtNode dtNode4 = null;
			dtNode dtNode5 = dtNode2;
			do
			{
				dtNode nodeAtIdx = m_nodePool.getNodeAtIdx(dtNode5.pidx);
				dtNode5.pidx = m_nodePool.getNodeIdx(dtNode4);
				dtNode4 = dtNode5;
				dtNode5 = nodeAtIdx;
			}
			while (dtNode5 != null);
			dtNode5 = dtNode4;
			int num9 = 0;
			do
			{
				path[num9++] = dtNode5.id;
				if (num9 >= maxPath)
				{
					num2 |= Globals.DT_BUFFER_TOO_SMALL;
					break;
				}
				dtNode5 = m_nodePool.getNodeAtIdx(dtNode5.pidx);
			}
			while (dtNode5 != null);
			pathCount = num9;
			return num2;
		}

		public uint initSlicedFindPath(uint startRef, uint endRef, float[] startPos, float[] endPos, dtQueryFilter filter)
		{
			m_query.status = Globals.DT_FAILURE;
			m_query.startRef = startRef;
			m_query.endRef = endRef;
			Globals.dtVcopy(m_query.startPos, startPos);
			Globals.dtVcopy(m_query.endPos, endPos);
			m_query.filter = filter;
			if (startRef == 0 || endRef == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (!m_nav.isValidPolyRef(startRef) || !m_nav.isValidPolyRef(endRef))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (startRef == endRef)
			{
				m_query.status = Globals.DT_SUCCESS;
				return Globals.DT_SUCCESS;
			}
			m_nodePool.clear();
			m_openList.clear();
			dtNode node = m_nodePool.getNode(startRef);
			Globals.dtVcopy(node.pos, startPos);
			node.pidx = 0u;
			node.cost = 0f;
			node.total = Globals.dtVdist(startPos, endPos) * Globals.H_SCALE;
			node.id = startRef;
			node.flags = 1u;
			m_openList.push(node);
			m_query.status = Globals.DT_IN_PROGRESS;
			m_query.lastBestNode = node;
			m_query.lastBestNodeCost = node.total;
			return m_query.status;
		}

		public uint updateSlicedFindPath(int maxIter, ref int doneIters)
		{
			if (!Globals.dtStatusInProgress(m_query.status))
			{
				return m_query.status;
			}
			if (!m_nav.isValidPolyRef(m_query.startRef) || !m_nav.isValidPolyRef(m_query.endRef))
			{
				m_query.status = Globals.DT_FAILURE;
				return Globals.DT_FAILURE;
			}
			int num = 0;
			while (num < maxIter && !m_openList.empty())
			{
				num++;
				dtNode dtNode2 = m_openList.pop();
				dtNode2.flags &= 4294967294u;
				dtNode2.flags |= 2u;
				if (dtNode2.id == m_query.endRef)
				{
					m_query.lastBestNode = dtNode2;
					uint num2 = m_query.status & Globals.DT_STATUS_DETAIL_MASK;
					m_query.status = Globals.DT_SUCCESS | num2;
					doneIters = num;
					return m_query.status;
				}
				uint id = dtNode2.id;
				dtMeshTile tile = null;
				dtPoly poly = null;
				if (Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(id, ref tile, ref poly)))
				{
					m_query.status = Globals.DT_FAILURE;
					doneIters = num;
					return m_query.status;
				}
				uint num3 = 0u;
				dtMeshTile tile2 = null;
				dtPoly poly2 = null;
				if (dtNode2.pidx != 0)
				{
					num3 = m_nodePool.getNodeAtIdx(dtNode2.pidx).id;
				}
				if (num3 != 0 && Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(num3, ref tile2, ref poly2)))
				{
					m_query.status = Globals.DT_FAILURE;
					doneIters = num;
					return m_query.status;
				}
				for (uint num4 = poly.firstLink; num4 != Globals.DT_NULL_LINK; num4 = tile.links[num4].next)
				{
					uint num5 = tile.links[num4]._ref;
					if (num5 != 0 && num5 != num3)
					{
						dtMeshTile tile3 = null;
						dtPoly poly3 = null;
						m_nav.getTileAndPolyByRefUnsafe(num5, ref tile3, ref poly3);
						if (m_query.filter.passFilter(num5, tile3, poly3))
						{
							dtNode node = m_nodePool.getNode(num5);
							if (node == null)
							{
								m_query.status |= Globals.DT_OUT_OF_NODES;
							}
							else
							{
								if (node.flags == 0)
								{
									getEdgeMidPoint(id, poly, tile, num5, poly3, tile3, node.pos);
								}
								float num6 = 0f;
								float num7 = 0f;
								if (num5 == m_query.endRef)
								{
									float cost = m_query.filter.getCost(dtNode2.pos, node.pos, num3, tile2, poly2, id, tile, poly, num5, tile3, poly3);
									float cost2 = m_query.filter.getCost(node.pos, m_query.endPos, id, tile, poly, num5, tile3, poly3, 0u, null, null);
									num6 = dtNode2.cost + cost + cost2;
									num7 = 0f;
								}
								else
								{
									float cost3 = m_query.filter.getCost(dtNode2.pos, node.pos, num3, tile2, poly2, id, tile, poly, num5, tile3, poly3);
									num6 = dtNode2.cost + cost3;
									num7 = Globals.dtVdist(node.pos, m_query.endPos) * Globals.H_SCALE;
								}
								float num8 = num6 + num7;
								if (((node.flags & 1) == 0 || !(num8 >= node.total)) && ((node.flags & 2) == 0 || !(num8 >= node.total)))
								{
									node.pidx = m_nodePool.getNodeIdx(dtNode2);
									node.id = num5;
									node.flags &= 4294967293u;
									node.cost = num6;
									node.total = num8;
									if ((node.flags & 1) != 0)
									{
										m_openList.modify(node);
									}
									else
									{
										node.flags |= 1u;
										m_openList.push(node);
									}
									if (num7 < m_query.lastBestNodeCost)
									{
										m_query.lastBestNodeCost = num7;
										m_query.lastBestNode = node;
									}
								}
							}
						}
					}
				}
			}
			if (m_openList.empty())
			{
				uint num9 = m_query.status & Globals.DT_STATUS_DETAIL_MASK;
				m_query.status = Globals.DT_SUCCESS | num9;
			}
			doneIters = num;
			return m_query.status;
		}

		public uint finalizeSlicedFindPath(uint[] path, ref int pathCount, int maxPath)
		{
			pathCount = 0;
			if (Globals.dtStatusFailed(m_query.status))
			{
				m_query.status = 0u;
				return Globals.DT_FAILURE;
			}
			int num = 0;
			if (m_query.startRef == m_query.endRef)
			{
				path[num++] = m_query.startRef;
			}
			else
			{
				if (m_query.lastBestNode.id != m_query.endRef)
				{
					m_query.status |= Globals.DT_PARTIAL_RESULT;
				}
				dtNode dtNode2 = null;
				dtNode dtNode3 = m_query.lastBestNode;
				do
				{
					dtNode nodeAtIdx = m_nodePool.getNodeAtIdx(dtNode3.pidx);
					dtNode3.pidx = m_nodePool.getNodeIdx(dtNode2);
					dtNode2 = dtNode3;
					dtNode3 = nodeAtIdx;
				}
				while (dtNode3 != null);
				dtNode3 = dtNode2;
				do
				{
					path[num++] = dtNode3.id;
					if (num >= maxPath)
					{
						m_query.status |= Globals.DT_BUFFER_TOO_SMALL;
						break;
					}
					dtNode3 = m_nodePool.getNodeAtIdx(dtNode3.pidx);
				}
				while (dtNode3 != null);
			}
			uint num2 = m_query.status & Globals.DT_STATUS_DETAIL_MASK;
			m_query.status = 0u;
			pathCount = num;
			return Globals.DT_SUCCESS | num2;
		}

		public uint finalizeSlicedFindPathPartial(uint[] existing, int existingSize, uint[] path, ref int pathCount, int maxPath)
		{
			pathCount = 0;
			if (existingSize == 0)
			{
				return Globals.DT_FAILURE;
			}
			if (Globals.dtStatusFailed(m_query.status))
			{
				m_query.status = 0u;
				return Globals.DT_FAILURE;
			}
			int num = 0;
			if (m_query.startRef == m_query.endRef)
			{
				path[num++] = m_query.startRef;
			}
			else
			{
				dtNode dtNode2 = null;
				dtNode dtNode3 = null;
				for (int num2 = existingSize - 1; num2 >= 0; num2--)
				{
					dtNode3 = m_nodePool.findNode(existing[num2]);
					if (dtNode3 != null)
					{
						break;
					}
				}
				if (dtNode3 == null)
				{
					m_query.status |= Globals.DT_PARTIAL_RESULT;
					dtNode3 = m_query.lastBestNode;
				}
				do
				{
					dtNode nodeAtIdx = m_nodePool.getNodeAtIdx(dtNode3.pidx);
					dtNode3.pidx = m_nodePool.getNodeIdx(dtNode2);
					dtNode2 = dtNode3;
					dtNode3 = nodeAtIdx;
				}
				while (dtNode3 != null);
				dtNode3 = dtNode2;
				do
				{
					path[num++] = dtNode3.id;
					if (num >= maxPath)
					{
						m_query.status |= Globals.DT_BUFFER_TOO_SMALL;
						break;
					}
					dtNode3 = m_nodePool.getNodeAtIdx(dtNode3.pidx);
				}
				while (dtNode3 != null);
			}
			uint num3 = m_query.status & Globals.DT_STATUS_DETAIL_MASK;
			m_query.status = 0u;
			pathCount = num;
			return Globals.DT_SUCCESS | num3;
		}

		public uint findStraightPath(float[] startPos, float[] endPos, uint[] path, int pathSize, float[] straightPath, byte[] straightPathFlags, uint[] straightPathRefs, ref int straightPathCount, int maxStraightPath)
		{
			straightPathCount = 0;
			if (maxStraightPath == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (path[0] == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			int num = 0;
			float[] array = new float[3];
			if (Globals.dtStatusFailed(closestPointOnPolyBoundary(path[0], startPos, array)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			Array.Copy(array, 0, straightPath, num * 3, 3);
			if (straightPathFlags != null)
			{
				straightPathFlags[num] = 1;
			}
			if (straightPathRefs != null)
			{
				straightPathRefs[num] = path[0];
			}
			num++;
			if (num >= maxStraightPath)
			{
				straightPathCount = num;
				return Globals.DT_SUCCESS | Globals.DT_BUFFER_TOO_SMALL;
			}
			float[] array2 = new float[3];
			if (Globals.dtStatusFailed(closestPointOnPolyBoundary(path[pathSize - 1], endPos, array2)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (pathSize > 1)
			{
				float[] array3 = new float[3];
				float[] array4 = new float[3];
				float[] array5 = new float[3];
				Globals.dtVcopy(array3, array);
				Globals.dtVcopy(array4, array3);
				Globals.dtVcopy(array5, array3);
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				byte b = 0;
				byte b2 = 0;
				uint num5 = path[0];
				uint num6 = path[0];
				for (int i = 0; i < pathSize; i++)
				{
					float[] array6 = new float[3];
					float[] array7 = new float[3];
					byte fromType = 0;
					byte toType = 0;
					if (i + 1 < pathSize)
					{
						if (Globals.dtStatusFailed(getPortalPoints(path[i], path[i + 1], array6, array7, ref fromType, ref toType)))
						{
							if (Globals.dtStatusFailed(closestPointOnPolyBoundary(path[i], endPos, array2)))
							{
								return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
							}
							Array.Copy(array2, 0, straightPath, num * 3, 3);
							if (straightPathFlags != null)
							{
								straightPathFlags[num] = 0;
							}
							if (straightPathRefs != null)
							{
								straightPathRefs[num] = path[i];
							}
							num = (straightPathCount = num + 1);
							return Globals.DT_SUCCESS | Globals.DT_PARTIAL_RESULT | ((num >= maxStraightPath) ? Globals.DT_BUFFER_TOO_SMALL : 0);
						}
						if (i == 0)
						{
							float t = 0f;
							if (Globals.dtDistancePtSegSqr2D(array3, array6, array7, ref t) < Globals.dtSqr(0.001f))
							{
								continue;
							}
						}
					}
					else
					{
						Globals.dtVcopy(array6, array2);
						Globals.dtVcopy(array7, array2);
						toType = 0;
					}
					if (Globals.dtTriArea2D(array3, array5, array7) <= 0f)
					{
						if (!Globals.dtVequal(array3, array5) && !(Globals.dtTriArea2D(array3, array4, array7) > 0f))
						{
							Globals.dtVcopy(array3, array4);
							num2 = num3;
							byte b3 = 0;
							if (num5 == 0)
							{
								b3 = 2;
							}
							else if (b == 1)
							{
								b3 = 4;
							}
							uint num7 = num5;
							float[] p = straightPath.Slice((num - 1) * 3, 3);
							if (!Globals.dtVequal(p, array3))
							{
								Array.Copy(array3, 0, straightPath, num * 3, 3);
								if (straightPathFlags != null)
								{
									straightPathFlags[num] = b3;
								}
								if (straightPathRefs != null)
								{
									straightPathRefs[num] = num7;
								}
								num++;
								if (b3 == 2 || num >= maxStraightPath)
								{
									straightPathCount = num;
									return Globals.DT_SUCCESS | ((num >= maxStraightPath) ? Globals.DT_BUFFER_TOO_SMALL : 0);
								}
							}
							else
							{
								if (straightPathFlags != null)
								{
									straightPathFlags[num - 1] = b3;
								}
								if (straightPathRefs != null)
								{
									straightPathRefs[num - 1] = num7;
								}
							}
							Globals.dtVcopy(array4, array3);
							Globals.dtVcopy(array5, array3);
							num3 = num2;
							num4 = num2;
							i = num2;
							continue;
						}
						Globals.dtVcopy(array5, array7);
						num6 = ((i + 1 < pathSize) ? path[i + 1] : 0u);
						b2 = toType;
						num4 = i;
					}
					if (!(Globals.dtTriArea2D(array3, array4, array6) >= 0f))
					{
						continue;
					}
					if (Globals.dtVequal(array3, array4) || Globals.dtTriArea2D(array3, array5, array6) < 0f)
					{
						Globals.dtVcopy(array4, array6);
						num5 = ((i + 1 < pathSize) ? path[i + 1] : 0u);
						b = toType;
						num3 = i;
						continue;
					}
					Globals.dtVcopy(array3, array5);
					num2 = num4;
					byte b4 = 0;
					if (num6 == 0)
					{
						b4 = 2;
					}
					else if (b2 == 1)
					{
						b4 = 4;
					}
					uint num8 = num6;
					float[] p2 = straightPath.Slice((num - 1) * 3, 3);
					if (!Globals.dtVequal(p2, array3))
					{
						Array.Copy(array3, 0, straightPath, num * 3, 3);
						if (straightPathFlags != null)
						{
							straightPathFlags[num] = b4;
						}
						if (straightPathRefs != null)
						{
							straightPathRefs[num] = num8;
						}
						num++;
						if (b4 == 2 || num >= maxStraightPath)
						{
							straightPathCount = num;
							return Globals.DT_SUCCESS | ((num >= maxStraightPath) ? Globals.DT_BUFFER_TOO_SMALL : 0);
						}
					}
					else
					{
						if (straightPathFlags != null)
						{
							straightPathFlags[num - 1] = b4;
						}
						if (straightPathRefs != null)
						{
							straightPathRefs[num - 1] = num8;
						}
					}
					Globals.dtVcopy(array4, array3);
					Globals.dtVcopy(array5, array3);
					num3 = num2;
					num4 = num2;
					i = num2;
				}
			}
			float[] p3 = straightPath.Slice((num - 1) * 3, 3);
			if (num > 0 && Globals.dtVequal(p3, array2))
			{
				num--;
			}
			if (num < maxStraightPath)
			{
				Array.Copy(array2, 0, straightPath, num * 3, 3);
				if (straightPathFlags != null)
				{
					straightPathFlags[num] = 2;
				}
				if (straightPathRefs != null)
				{
					straightPathRefs[num] = 0u;
				}
				num++;
			}
			straightPathCount = num;
			return Globals.DT_SUCCESS | ((num >= maxStraightPath) ? Globals.DT_BUFFER_TOO_SMALL : 0);
		}

		public uint moveAlongSurface(uint startRef, float[] startPos, float[] endPos, dtQueryFilter filter, float[] resultPos, uint[] visited, ref int visitedCount, int maxVisitedSize)
		{
			visitedCount = 0;
			if (startRef == 0)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (!m_nav.isValidPolyRef(startRef))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			uint num = Globals.DT_SUCCESS;
			dtNode[] array = new dtNode[48];
			int num2 = 0;
			m_tinyNodePool.clear();
			dtNode node = m_tinyNodePool.getNode(startRef);
			node.pidx = 0u;
			node.cost = 0f;
			node.total = 0f;
			node.id = startRef;
			node.flags = 2u;
			array[num2++] = node;
			float[] dest = new float[3];
			float num3 = Globals.FLT_MAX;
			dtNode dtNode2 = null;
			Globals.dtVcopy(dest, startPos);
			float[] dest2 = new float[3];
			float num4 = 0f;
			Globals.dtVlerp(ref dest2, startPos, endPos, 0.5f);
			num4 = Globals.dtSqr(Globals.dtVdist(startPos, endPos) / 2f + 0.001f);
			float[] array2 = new float[Globals.DT_VERTS_PER_POLYGON * 3];
			while (num2 > 0)
			{
				dtNode dtNode3 = array[0];
				for (int i = 0; i < num2 - 1; i++)
				{
					array[i] = array[i + 1];
				}
				num2--;
				uint id = dtNode3.id;
				dtMeshTile tile = null;
				dtPoly poly = null;
				m_nav.getTileAndPolyByRefUnsafe(id, ref tile, ref poly);
				int vertCount = poly.vertCount;
				for (int j = 0; j < vertCount; j++)
				{
					Array.Copy(tile.verts, poly.verts[j] * 3, array2, j * 3, 3);
				}
				if (Globals.dtPointInPolygon(endPos, array2, vertCount))
				{
					dtNode2 = dtNode3;
					Globals.dtVcopy(dest, endPos);
					break;
				}
				int num5 = 0;
				int num6 = poly.vertCount - 1;
				while (num5 < poly.vertCount)
				{
					int num7 = 0;
					uint[] array3 = new uint[8];
					if ((poly.neis[num6] & Globals.DT_EXT_LINK) != 0)
					{
						for (uint num8 = poly.firstLink; num8 != Globals.DT_NULL_LINK; num8 = tile.links[num8].next)
						{
							dtLink dtLink2 = tile.links[num8];
							if (dtLink2.edge == num6 && dtLink2._ref != 0)
							{
								dtMeshTile tile2 = null;
								dtPoly poly2 = null;
								m_nav.getTileAndPolyByRefUnsafe(dtLink2._ref, ref tile2, ref poly2);
								if (filter.passFilter(dtLink2._ref, tile2, poly2) && num7 < 8)
								{
									array3[num7++] = dtLink2._ref;
								}
							}
						}
					}
					else if (poly.neis[num6] != 0)
					{
						uint num9 = (uint)(poly.neis[num6] - 1);
						uint num10 = m_nav.getPolyRefBase(tile) | num9;
						if (filter.passFilter(num10, tile, tile.polys[num9]))
						{
							array3[num7++] = num10;
						}
					}
					if (num7 == 0)
					{
						float[] array4 = array2.Slice(num6 * 3, 3);
						float[] array5 = array2.Slice(num5 * 3, 3);
						float t = 0f;
						float num11 = Globals.dtDistancePtSegSqr2D(endPos, array4, array5, ref t);
						if (num11 < num3)
						{
							Globals.dtVlerp(ref dest, array4, array5, t);
							num3 = num11;
							dtNode2 = dtNode3;
						}
					}
					else
					{
						for (int k = 0; k < num7; k++)
						{
							dtNode node2 = m_tinyNodePool.getNode(array3[k]);
							if (node2 != null && (node2.flags & 2) == 0)
							{
								float[] p = array2.Slice(num6 * 3, 3);
								float[] q = array2.Slice(num5 * 3, 3);
								float t2 = 0f;
								float num12 = Globals.dtDistancePtSegSqr2D(dest2, p, q, ref t2);
								if (!(num12 > num4) && num2 < 48)
								{
									node2.pidx = m_tinyNodePool.getNodeIdx(dtNode3);
									node2.flags |= 2u;
									array[num2++] = node2;
								}
							}
						}
					}
					num6 = num5++;
				}
			}
			int num13 = 0;
			if (dtNode2 != null)
			{
				dtNode dtNode4 = null;
				dtNode dtNode5 = dtNode2;
				do
				{
					dtNode nodeAtIdx = m_tinyNodePool.getNodeAtIdx(dtNode5.pidx);
					dtNode5.pidx = m_tinyNodePool.getNodeIdx(dtNode4);
					dtNode4 = dtNode5;
					dtNode5 = nodeAtIdx;
				}
				while (dtNode5 != null);
				dtNode5 = dtNode4;
				do
				{
					visited[num13++] = dtNode5.id;
					if (num13 >= maxVisitedSize)
					{
						num |= Globals.DT_BUFFER_TOO_SMALL;
						break;
					}
					dtNode5 = m_tinyNodePool.getNodeAtIdx(dtNode5.pidx);
				}
				while (dtNode5 != null);
			}
			Globals.dtVcopy(resultPos, dest);
			visitedCount = num13;
			return num;
		}

		public uint getPortalPoints(uint from, uint to, float[] left, float[] right, ref byte fromType, ref byte toType)
		{
			dtMeshTile tile = null;
			dtPoly poly = null;
			if (Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(from, ref tile, ref poly)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			fromType = poly.getType();
			dtMeshTile tile2 = null;
			dtPoly poly2 = null;
			if (Globals.dtStatusFailed(m_nav.getTileAndPolyByRef(to, ref tile2, ref poly2)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			toType = poly2.getType();
			return getPortalPoints(from, poly, tile, to, poly2, tile2, left, right);
		}

		public uint getPortalPoints(uint from, dtPoly fromPoly, dtMeshTile fromTile, uint to, dtPoly toPoly, dtMeshTile toTile, float[] left, float[] right)
		{
			dtLink dtLink2 = null;
			for (uint num = fromPoly.firstLink; num != Globals.DT_NULL_LINK; num = fromTile.links[num].next)
			{
				if (fromTile.links[num]._ref == to)
				{
					dtLink2 = fromTile.links[num];
					break;
				}
			}
			if (dtLink2 == null)
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (fromPoly.getType() == 1)
			{
				for (uint num2 = fromPoly.firstLink; num2 != Globals.DT_NULL_LINK; num2 = fromTile.links[num2].next)
				{
					if (fromTile.links[num2]._ref == to)
					{
						int edge = fromTile.links[num2].edge;
						Array.Copy(fromTile.verts, fromPoly.verts[edge] * 3, left, 0, 3);
						Array.Copy(fromTile.verts, fromPoly.verts[edge] * 3, right, 0, 3);
						return Globals.DT_SUCCESS;
					}
				}
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			if (toPoly.getType() == 1)
			{
				for (uint num3 = toPoly.firstLink; num3 != Globals.DT_NULL_LINK; num3 = toTile.links[num3].next)
				{
					if (toTile.links[num3]._ref == from)
					{
						int edge2 = toTile.links[num3].edge;
						Array.Copy(toTile.verts, toPoly.verts[edge2] * 3, left, 0, 3);
						Array.Copy(toTile.verts, toPoly.verts[edge2] * 3, right, 0, 3);
						return Globals.DT_SUCCESS;
					}
				}
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			int num4 = fromPoly.verts[dtLink2.edge];
			int num5 = fromPoly.verts[(dtLink2.edge + 1) % fromPoly.vertCount];
			Array.Copy(fromTile.verts, num4 * 3, left, 0, 3);
			Array.Copy(fromTile.verts, num5 * 3, right, 0, 3);
			if (dtLink2.side != byte.MaxValue && (dtLink2.bmin != 0 || dtLink2.bmax != byte.MaxValue))
			{
				float num6 = 1f / 255f;
				float t = (float)(int)dtLink2.bmin * num6;
				float t2 = (float)(int)dtLink2.bmax * num6;
				float[] v = fromTile.verts.Slice(num4 * 3, 3);
				float[] v2 = fromTile.verts.Slice(num5 * 3, 3);
				Globals.dtVlerp(ref left, v, v2, t);
				Globals.dtVlerp(ref right, v, v2, t2);
			}
			return Globals.DT_SUCCESS;
		}

		public uint getEdgeMidPoint(uint from, uint to, float[] mid)
		{
			float[] array = new float[3];
			float[] array2 = new float[3];
			byte fromType = 0;
			byte toType = 0;
			if (Globals.dtStatusFailed(getPortalPoints(from, to, array, array2, ref fromType, ref toType)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			mid[0] = (array[0] + array2[0]) * 0.5f;
			mid[1] = (array[1] + array2[1]) * 0.5f;
			mid[2] = (array[2] + array2[2]) * 0.5f;
			return Globals.DT_SUCCESS;
		}

		public uint getEdgeMidPoint(uint from, dtPoly fromPoly, dtMeshTile fromTile, uint to, dtPoly toPoly, dtMeshTile toTile, float[] mid)
		{
			float[] array = new float[3];
			float[] array2 = new float[3];
			if (Globals.dtStatusFailed(getPortalPoints(from, fromPoly, fromTile, to, toPoly, toTile, array, array2)))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			mid[0] = (array[0] + array2[0]) * 0.5f;
			mid[1] = (array[1] + array2[1]) * 0.5f;
			mid[2] = (array[2] + array2[2]) * 0.5f;
			return Globals.DT_SUCCESS;
		}

		public uint raycast(uint startRef, float[] startPos, float[] endPos, dtQueryFilter filter, ref float t, float[] hitNormal, uint[] path, ref int pathCount, int maxPath)
		{
			t = 0f;
			pathCount = 0;
			if (startRef == 0 || !m_nav.isValidPolyRef(startRef))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			uint num = startRef;
			float[] array = new float[Globals.DT_VERTS_PER_POLYGON * 3];
			int num2 = 0;
			hitNormal[0] = 0f;
			hitNormal[1] = 0f;
			hitNormal[2] = 0f;
			uint num3 = Globals.DT_SUCCESS;
			while (num != 0)
			{
				dtMeshTile tile = null;
				dtPoly poly = null;
				m_nav.getTileAndPolyByRefUnsafe(num, ref tile, ref poly);
				int num4 = 0;
				for (int i = 0; i < poly.vertCount; i++)
				{
					Array.Copy(tile.verts, poly.verts[i] * 3, array, num4 * 3, 3);
					num4++;
				}
				float tmin = 0f;
				float tmax = 0f;
				int segMin = 0;
				int segMax = 0;
				if (!Globals.dtIntersectSegmentPoly2D(startPos, endPos, array, num4, ref tmin, ref tmax, ref segMin, ref segMax))
				{
					pathCount = num2;
					return num3;
				}
				if (tmax > t)
				{
					t = tmax;
				}
				if (num2 < maxPath)
				{
					path[num2++] = num;
				}
				else
				{
					num3 |= Globals.DT_BUFFER_TOO_SMALL;
				}
				if (segMax == -1)
				{
					t = Globals.FLT_MAX;
					pathCount = num2;
					return num3;
				}
				uint num5 = 0u;
				for (uint num6 = poly.firstLink; num6 != Globals.DT_NULL_LINK; num6 = tile.links[num6].next)
				{
					dtLink dtLink2 = tile.links[num6];
					if (dtLink2.edge == segMax)
					{
						dtMeshTile tile2 = null;
						dtPoly poly2 = null;
						m_nav.getTileAndPolyByRefUnsafe(dtLink2._ref, ref tile2, ref poly2);
						if (poly2.getType() != 1 && filter.passFilter(dtLink2._ref, tile2, poly2))
						{
							if (dtLink2.side == byte.MaxValue)
							{
								num5 = dtLink2._ref;
								break;
							}
							if (dtLink2.bmin == 0 && dtLink2.bmax == byte.MaxValue)
							{
								num5 = dtLink2._ref;
								break;
							}
							int num7 = poly.verts[dtLink2.edge];
							int num8 = poly.verts[(dtLink2.edge + 1) % poly.vertCount];
							float[] array2 = tile.verts.Slice(num7 * 3, 3);
							float[] array3 = tile.verts.Slice(num8 * 3, 3);
							if (dtLink2.side == 0 || dtLink2.side == 4)
							{
								float a = array2[2] + (array3[2] - array2[2]) * ((float)(int)dtLink2.bmin * (1f / 255f));
								float b = array2[2] + (array3[2] - array2[2]) * ((float)(int)dtLink2.bmax * (1f / 255f));
								if (a > b)
								{
									Globals.dtSwap(ref a, ref b);
								}
								float num9 = startPos[2] + (endPos[2] - startPos[2]) * tmax;
								if (num9 >= a && num9 <= b)
								{
									num5 = dtLink2._ref;
									break;
								}
							}
							else if (dtLink2.side == 2 || dtLink2.side == 6)
							{
								float a2 = array2[0] + (array3[0] - array2[0]) * ((float)(int)dtLink2.bmin * (1f / 255f));
								float b2 = array2[0] + (array3[0] - array2[0]) * ((float)(int)dtLink2.bmax * (1f / 255f));
								if (a2 > b2)
								{
									Globals.dtSwap(ref a2, ref b2);
								}
								float num10 = startPos[0] + (endPos[0] - startPos[0]) * tmax;
								if (num10 >= a2 && num10 <= b2)
								{
									num5 = dtLink2._ref;
									break;
								}
							}
						}
					}
				}
				if (num5 == 0)
				{
					int num11 = segMax;
					int num12 = ((segMax + 1 < num4) ? (segMax + 1) : 0);
					float num13 = array[num12 * 3] - array[num11 * 3];
					float num14 = array[num12 * 3 + 2] - array[num11 * 3 + 2];
					hitNormal[0] = num14;
					hitNormal[1] = 0f;
					hitNormal[2] = 0f - num13;
					Globals.dtVnormalize(ref hitNormal);
					pathCount = num2;
					return num3;
				}
				num = num5;
			}
			pathCount = num2;
			return num3;
		}

		private uint findLocalNeighbourhood(uint startRef, float[] centerPos, float radius, dtQueryFilter filter, uint[] resultRef, uint[] resultParent, ref int resultCount, int maxResult)
		{
			resultCount = 0;
			if (startRef == 0 || !isValidPolyRef(startRef, filter))
			{
				return Globals.DT_FAILURE | Globals.DT_INVALID_PARAM;
			}
			dtNode[] array = new dtNode[48];
			int num = 0;
			m_tinyNodePool.clear();
			dtNode node = m_tinyNodePool.getNode(startRef);
			node.pidx = 0u;
			node.id = startRef;
			node.flags = 2u;
			array[num++] = node;
			float num2 = Globals.dtSqr(radius);
			float[] array2 = new float[Globals.DT_VERTS_PER_POLYGON * 3];
			float[] array3 = new float[Globals.DT_VERTS_PER_POLYGON * 3];
			uint num3 = Globals.DT_SUCCESS;
			int num4 = 0;
			if (num4 < maxResult)
			{
				resultRef[num4] = node.id;
				if (resultParent != null)
				{
					resultParent[num4] = 0u;
				}
				num4++;
			}
			else
			{
				num3 |= Globals.DT_BUFFER_TOO_SMALL;
			}
			while (num > 0)
			{
				dtNode dtNode2 = array[0];
				for (int i = 0; i < num - 1; i++)
				{
					array[i] = array[i + 1];
				}
				num--;
				uint id = dtNode2.id;
				dtMeshTile tile = null;
				dtPoly poly = null;
				m_nav.getTileAndPolyByRefUnsafe(id, ref tile, ref poly);
				for (uint num5 = poly.firstLink; num5 != Globals.DT_NULL_LINK; num5 = tile.links[num5].next)
				{
					dtLink dtLink2 = tile.links[num5];
					uint num6 = dtLink2._ref;
					if (num6 != 0)
					{
						dtNode node2 = m_tinyNodePool.getNode(num6);
						if (node2 != null && (node2.flags & 2) == 0)
						{
							dtMeshTile tile2 = null;
							dtPoly poly2 = null;
							m_nav.getTileAndPolyByRefUnsafe(num6, ref tile2, ref poly2);
							if (poly2.getType() != 1 && filter.passFilter(num6, tile2, poly2))
							{
								float[] array4 = new float[3];
								float[] array5 = new float[3];
								if (getPortalPoints(id, poly, tile, num6, poly2, tile2, array4, array5) != 0)
								{
									float t = 0f;
									float num7 = Globals.dtDistancePtSegSqr2D(centerPos, array4, array5, ref t);
									if (!(num7 > num2))
									{
										node2.flags |= 2u;
										node2.pidx = m_tinyNodePool.getNodeIdx(dtNode2);
										int vertCount = poly2.vertCount;
										for (int j = 0; j < vertCount; j++)
										{
											int num8 = j * 3;
											int num9 = poly2.verts[j] * 3;
											array2[num8] = tile2.verts[num9];
											array2[num8 + 1] = tile2.verts[num9 + 1];
											array2[num8 + 2] = tile2.verts[num9 + 2];
										}
										bool flag = false;
										for (int k = 0; k < num4; k++)
										{
											uint num10 = resultRef[k];
											bool flag2 = false;
											for (uint num11 = poly.firstLink; num11 != Globals.DT_NULL_LINK; num11 = tile.links[num11].next)
											{
												if (tile.links[num11]._ref == num10)
												{
													flag2 = true;
													break;
												}
											}
											if (!flag2)
											{
												dtMeshTile tile3 = null;
												dtPoly poly3 = null;
												m_nav.getTileAndPolyByRefUnsafe(num10, ref tile3, ref poly3);
												int vertCount2 = poly3.vertCount;
												for (int l = 0; l < vertCount2; l++)
												{
													int num12 = l * 3;
													int num13 = poly3.verts[l] * 3;
													array3[num12] = tile3.verts[num13];
													array3[num12 + 1] = tile3.verts[num13 + 1];
													array3[num12 + 2] = tile3.verts[num13 + 2];
												}
												if (Globals.dtOverlapPolyPoly2D(array2, vertCount, array3, vertCount2))
												{
													flag = true;
													break;
												}
											}
										}
										if (!flag)
										{
											if (num4 < maxResult)
											{
												resultRef[num4] = num6;
												if (resultParent != null)
												{
													resultParent[num4] = id;
												}
												num4++;
											}
											else
											{
												num3 |= Globals.DT_BUFFER_TOO_SMALL;
											}
											if (num < 48)
											{
												array[num++] = node2;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			resultCount = num4;
			return num3;
		}

		public bool isValidPolyRef(uint _ref, dtQueryFilter filter)
		{
			dtMeshTile tile = null;
			dtPoly poly = null;
			uint tileAndPolyByRef = m_nav.getTileAndPolyByRef(_ref, ref tile, ref poly);
			if (Globals.dtStatusFailed(tileAndPolyByRef))
			{
				return false;
			}
			if (!filter.passFilter(_ref, tile, poly))
			{
				return false;
			}
			return true;
		}

		public bool isInClosedList(uint _ref)
		{
			if (m_nodePool == null)
			{
				return false;
			}
			dtNode dtNode2 = m_nodePool.findNode(_ref);
			return dtNode2 != null && (dtNode2.flags & 2) != 0;
		}
	}
}
