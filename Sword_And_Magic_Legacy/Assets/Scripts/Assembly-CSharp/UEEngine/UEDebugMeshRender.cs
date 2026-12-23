using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEDebugMeshRender : UEDebugRender
	{
		public const string MatPath = "Effect&SuoLian&convexmat";

		public GameObject ParentObj;

		public GameObject _MeshObj;

		public AABB AABB { get; set; }

		public void AddCollider()
		{
			if (null != _MeshObj)
			{
				MeshCollider component = _MeshObj.GetComponent<MeshCollider>();
				if (null == component)
				{
					_MeshObj.AddComponent<MeshCollider>();
				}
			}
		}

		public void Create(List<Vector3> vlist, List<int> ilist, List<Color> clist = null)
		{
			CreateMesh(vlist, ilist, clist);
			if (AABB != null)
			{
				PosList.Clear();
				Vector3 extents = AABB.Extents;
				float num = AABB.Extents.x * 2f;
				float num2 = AABB.Extents.y * 2f;
				float num3 = AABB.Extents.z * 2f;
				Vector3 center = AABB.Center;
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
				CreateLineRender();
			}
		}

		public void CreateMesh(List<Vector3> vlist, List<int> ilist, List<Color> clist)
		{
			if (null != _MeshObj)
			{
				Destroy();
			}
			if (vlist == null || ilist == null)
			{
				return;
			}
			MeshFilter meshFilter = null;
			if (null == _MeshObj)
			{
				_MeshObj = UEGameObjectUtil.NewGameObject("debugconvexdata");
				meshFilter = _MeshObj.AddComponent<MeshFilter>();
				MeshRenderer mr = _MeshObj.AddComponent<MeshRenderer>();
				if (UEEngineRoot.Root == null)
				{
					Material material = Resources.Load(UEEngineFileUtil.GetResourcesLoadPathByName("Effect&SuoLian&convexmat"), typeof(Material)) as Material;
					if (null == material)
					{
						material = new Material(Shader.Find("UE/Effect/Effect_additive"));
					}
					mr.sharedMaterial = material;
				}
				else
				{
					UEEngineRoot.ResMgr.GetAsset("Effect&SuoLian&convexmat", (string name, object obj) =>
					{
						mr.sharedMaterial = obj as Material;
					});
				}
			}
			else
			{
				meshFilter = _MeshObj.GetComponent<MeshFilter>();
			}
			Mesh mesh = new Mesh();
			mesh.vertices = vlist.ToArray();
			mesh.triangles = ilist.ToArray();
			if (clist != null)
			{
				mesh.colors = clist.ToArray();
			}
			List<Vector2> list = new List<Vector2>();
			foreach (Vector3 item in vlist)
			{
				list.Add(Vector2.zero);
			}
			mesh.uv = list.ToArray();
			mesh.RecalculateNormals();
			meshFilter.mesh = mesh;
			if (UEEngineRoot.IsEditor)
			{
				_MeshObj.layer = 28;
				AddCollider();
			}
		}

		public override void Destroy()
		{
			base.Destroy();
			if (null != _MeshObj)
			{
				MeshFilter component = _MeshObj.GetComponent<MeshFilter>();
				if (null != component)
				{
					UEGameObjectUtil.Destroy(component.sharedMesh);
				}
				UEGameObjectUtil.Destroy(_MeshObj);
				_MeshObj = null;
			}
		}
	}
}
