using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UEEngine
{
	public class UEScnGrassCombineMan
	{
		public struct CombineGrassHolder
		{
			public Mesh CombineMesh;

			public GameObject CombineGrassObj;

			public Material CombineMaterial;

			public List<UEScnGrass> CombineGrassList;

			public float StartTime;

			public bool IsIncrease;

			public float CurPow;

			public CombineGrassHolder(List<UEScnGrass> grassLst)
			{
				CombineGrassList = grassLst;
				CombineMesh = null;
				CombineGrassObj = null;
				CombineMaterial = null;
				StartTime = 0f;
				IsIncrease = false;
				CurPow = 0f;
			}

			public bool Create(Material mat)
			{
				CombineMesh = CombineGrassMesh(CombineGrassList);
				if (CombineMesh == null || null == mat)
				{
					return false;
				}
				CombineGrassObj = UEGameObjectUtil.NewGameObject();
				CombineGrassObj.name = "CombineGrass";
				MeshFilter meshFilter = CombineGrassObj.AddComponent<MeshFilter>();
				meshFilter.mesh = CombineMesh;
				MeshRenderer meshRenderer = CombineGrassObj.AddComponent<MeshRenderer>();
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
				CombineMaterial = new Material(mat);
				meshRenderer.sharedMaterial = CombineMaterial;
				StartTime = Time.time;
				IsIncrease = true;
				return true;
			}

			public void Destroy()
			{
				if (null != CombineMaterial)
				{
					UEGameObjectUtil.Destroy(CombineMaterial);
				}
				if (null != CombineMesh)
				{
					UEGameObjectUtil.Destroy(CombineMesh);
				}
				if (null != CombineGrassObj)
				{
					UEGameObjectUtil.Destroy(CombineGrassObj);
				}
			}
		}

		private float _showTime = 1.5f;

		private float _increaseSpeed = 10f;

		private float _decreaseSpeed = 5f;

		private Dictionary<UEScnSkillAffectedObjParam, List<CombineGrassHolder>> mAffectedGrassDic = new Dictionary<UEScnSkillAffectedObjParam, List<CombineGrassHolder>>();

		private Dictionary<Material, List<UEScnGrass>> mTempAffectedGrassDic = new Dictionary<Material, List<UEScnGrass>>();

		private List<UEScnSkillAffectedObjParam> mTempParamLst = new List<UEScnSkillAffectedObjParam>();

		public void UnLoad()
		{
			mTempAffectedGrassDic.Clear();
			mTempParamLst.Clear();
			if (mAffectedGrassDic.Count == 0)
			{
				return;
			}
			Dictionary<UEScnSkillAffectedObjParam, List<CombineGrassHolder>>.Enumerator enumerator = mAffectedGrassDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				List<CombineGrassHolder> value = enumerator.Current.Value;
				for (int i = 0; i < value.Count; i++)
				{
					value[i].Destroy();
				}
			}
			mAffectedGrassDic.Clear();
		}

		public void Update()
		{
			if (mAffectedGrassDic.Count <= 0)
			{
				return;
			}
			mTempParamLst.Clear();
			Dictionary<UEScnSkillAffectedObjParam, List<CombineGrassHolder>>.Enumerator enumerator = mAffectedGrassDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEScnSkillAffectedObjParam key = enumerator.Current.Key;
				List<CombineGrassHolder> value = enumerator.Current.Value;
				for (int i = 0; i < value.Count; i++)
				{
					CombineGrassHolder item = value[i];
					if (item.IsIncrease)
					{
						item.CurPow += _increaseSpeed * Time.deltaTime;
						if (item.CurPow > key.power)
						{
							item.CurPow = key.power;
						}
						if (Time.time - item.StartTime >= _showTime)
						{
							item.IsIncrease = false;
						}
					}
					else
					{
						item.CurPow -= _decreaseSpeed * Time.deltaTime;
					}
					float value2 = Mathf.Clamp(item.CurPow, 0f, 10f);
					item.CombineMaterial.SetFloat("_power", value2);
					if (!item.IsIncrease && item.CurPow <= 0f)
					{
						item.Destroy();
						SetActiveGrassList(item.CombineGrassList, true);
						value.Remove(item);
					}
				}
				if (value.Count <= 0)
				{
					mTempParamLst.Add(key);
				}
			}
			if (mTempParamLst.Count > 0)
			{
				for (int j = 0; j < mTempParamLst.Count; j++)
				{
					mAffectedGrassDic.Remove(mTempParamLst[j]);
				}
				mTempParamLst.Clear();
			}
		}

		public void OnEvent(UEScnSkillAffectedObjParam param, List<UEScnGrass> scnGrassList)
		{
			if (scnGrassList == null || scnGrassList.Count == 0)
			{
				return;
			}
			mTempAffectedGrassDic.Clear();
			for (int i = 0; i < scnGrassList.Count; i++)
			{
				UEScnGrass uEScnGrass = scnGrassList[i];
				if (uEScnGrass.IsActive() && uEScnGrass.IsInRange(param.centerPos, param.effectRadius))
				{
					Material grassMaterial = uEScnGrass.GetGrassMaterial();
					if (mTempAffectedGrassDic.ContainsKey(grassMaterial))
					{
						mTempAffectedGrassDic[grassMaterial].Add(uEScnGrass);
						continue;
					}
					List<UEScnGrass> list = new List<UEScnGrass>();
					list.Add(uEScnGrass);
					mTempAffectedGrassDic.Add(grassMaterial, list);
				}
			}
			if (mTempAffectedGrassDic.Count == 0)
			{
				return;
			}
			List<CombineGrassHolder> list2 = new List<CombineGrassHolder>();
			Dictionary<Material, List<UEScnGrass>>.Enumerator enumerator = mTempAffectedGrassDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				CombineGrassHolder item = new CombineGrassHolder(enumerator.Current.Value);
				if (item.Create(enumerator.Current.Key))
				{
					SetActiveGrassList(enumerator.Current.Value, false);
					list2.Add(item);
				}
			}
			if (list2.Count != 0)
			{
				mAffectedGrassDic.Add(param, list2);
			}
		}

		private static void SetActiveGrassList(List<UEScnGrass> grassList, bool isActive)
		{
			for (int i = 0; i < grassList.Count; i++)
			{
				UEScnGrass uEScnGrass = grassList[i];
				uEScnGrass.SetActive(isActive);
			}
		}

		private static Mesh CombineGrassMesh(List<UEScnGrass> grassList)
		{
			Mesh mesh = new Mesh();
			CombineInstance[] array = new CombineInstance[grassList.Count];
			for (int i = 0; i < grassList.Count; i++)
			{
				UEScnGrass uEScnGrass = grassList[i];
				if (uEScnGrass == null)
				{
					return null;
				}
				uEScnGrass.CombineGrassMesh(ref array[i]);
			}
			mesh.CombineMeshes(array);
			return mesh;
		}
	}
}
