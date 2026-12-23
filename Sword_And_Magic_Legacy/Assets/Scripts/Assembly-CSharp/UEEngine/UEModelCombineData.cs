using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEModelCombineData
	{
		private List<CombineInstance> mCombineInstances = new List<CombineInstance>();

		private List<Material> mMaterials = new List<Material>();

		private List<Transform> mBones = new List<Transform>();

		private Mesh _SharedMesh;

		public UEModelSkin ModelSkin { get; set; }

		public SkinnedMeshRenderer SkinRender { get; set; }

		public UETextureConfig TextureConfig { get; set; }

		public List<CombineInstance> CombineInstances
		{
			get
			{
				return mCombineInstances;
			}
			set
			{
				mCombineInstances = value;
			}
		}

		public List<Material> Materials
		{
			get
			{
				return mMaterials;
			}
			set
			{
				mMaterials = value;
			}
		}

		public List<Transform> Bones
		{
			get
			{
				return mBones;
			}
			set
			{
				mBones = value;
			}
		}

		public Mesh SharedMesh
		{
			get
			{
				return _SharedMesh;
			}
			set
			{
				_SharedMesh = value;
			}
		}

		public bool IsValid()
		{
			return mCombineInstances.Count > 0;
		}

		public void Clear()
		{
			SkinRender = null;
			TextureConfig = null;
			mCombineInstances.Clear();
			mMaterials.Clear();
			mBones.Clear();
			_SharedMesh = null;
		}

		public void CombineData(UEModelCombineData data)
		{
			mCombineInstances.AddRange(data.CombineInstances);
			mMaterials.AddRange(data.Materials);
			mBones.AddRange(data.Bones);
		}

		public void SetSkinRender(SkinnedMeshRenderer target)
		{
			if (null != SkinRender)
			{
				target.sharedMesh = SkinRender.sharedMesh;
				target.bones = Bones.ToArray();
				if (SkinRender.sharedMaterials == null || SkinRender.sharedMaterials.Length == 0)
				{
					return;
				}
				int num = SkinRender.sharedMaterials.Length;
				Material[] array = new Material[num];
				for (int i = 0; i < num; i++)
				{
					if (null != SkinRender.sharedMaterials[i])
					{
						array[i] = Object.Instantiate(SkinRender.sharedMaterials[i]);
						UEGameObjectUtil.FixObjectShaders(array[i]);
					}
				}
				target.sharedMaterials = array;
				return;
			}
			target.sharedMesh = new Mesh();
			target.sharedMesh.name = "SharedMesh";
			target.sharedMesh.CombineMeshes(CombineInstances.ToArray(), false, false);
			target.bones = Bones.ToArray();
			int count = Materials.Count;
			if (count > 0)
			{
				Material[] array2 = new Material[count];
				for (int j = 0; j < count; j++)
				{
					if (null != Materials[j])
					{
						array2[j] = Object.Instantiate(Materials[j]);
						UEGameObjectUtil.FixObjectShaders(array2[j]);
					}
				}
				target.sharedMaterials = array2;
			}
			target.sharedMesh.RecalculateBounds();
			target.sharedMesh.RecalculateNormals();
		}
	}
}
