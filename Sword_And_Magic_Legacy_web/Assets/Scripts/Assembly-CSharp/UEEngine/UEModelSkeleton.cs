using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEDisplayName("模型骨骼")]
	[UEModelTypeName(UEMODEL_TYPE.SKELETON)]
	public class UEModelSkeleton : UEModelComponent
	{
		protected List<UEModelMixBoneData> mMixData = new List<UEModelMixBoneData>();

		protected string mMixBoneName = string.Empty;

		internal Animation innerAnimation;

		[UEEditorField(UEEditorFieldTypes.HasChildren)]
		public List<UEModelMixBoneData> MixBoneData
		{
			get
			{
				return mMixData;
			}
			set
			{
				mMixData = value;
			}
		}

		internal SkinnedMeshRenderer SkeletonRender { get; set; }

		internal Animation Animation
		{
			get
			{
				if (innerAnimation != null)
				{
					return innerAnimation;
				}
				if (base.CompObject == null)
				{
					return null;
				}
				innerAnimation = base.CompObject.GetComponent<Animation>();
				return innerAnimation;
			}
		}

		public UEModelSkeleton()
			: base(UEMODEL_TYPE.SKELETON)
		{
			mMixData.Add(new UEModelMixBoneData());
		}

		public bool IsObjectExist()
		{
			return base.CompObject != null;
		}

		internal Transform[] GetSkeletonTransform()
		{
			if (null == mCompObj)
			{
				return null;
			}
			return mCompObj.GetComponentsInChildren<Transform>(true);
		}

		public void ResetAnimation()
		{
			if (null != base.CompObject && Animation != null)
			{
				Animation.enabled = false;
				Animation.enabled = true;
			}
		}

		public Animation GetSkeletonAnimation()
		{
			if (null != base.CompObject)
			{
				return Animation;
			}
			return null;
		}

		public string[] GetUpMixBoneList()
		{
			return mMixData[0].UpBoneList;
		}

		public string[] GetDownMixBoneList()
		{
			return mMixData[0].DownBoneList;
		}

		public string[] GetMixBoneLstByType(UEActionMixType type)
		{
			switch (type)
			{
			case UEActionMixType.UpMix:
				return mMixData[0].UpBoneList;
			case UEActionMixType.DownMix:
				return mMixData[0].DownBoneList;
			default:
				return null;
			}
		}

		internal void SetAnimMixTransform(AnimationState state, UEActionMixType type)
		{
			if (null == state)
			{
				return;
			}
			string[] mixBoneLstByType = GetMixBoneLstByType(type);
			if (mixBoneLstByType == null)
			{
				return;
			}
			for (int i = 0; i < mixBoneLstByType.Length; i++)
			{
				Transform modelTransformByName = GetModelTransformByName(mixBoneLstByType[i]);
				if (null != modelTransformByName)
				{
					state.AddMixingTransform(modelTransformByName, false);
				}
			}
		}

		internal void SetSkinRenderer()
		{
			if (null == SkeletonRender && null != base.CompObject)
			{
				SkeletonRender = base.CompObject.AddComponent<SkinnedMeshRenderer>();
				SkeletonRender.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				SkeletonRender.receiveShadows = false;
			}
		}

		internal void RemoveSkinRenderer()
		{
			if (!(null != SkeletonRender))
			{
				return;
			}
			SkeletonRender.sharedMesh = null;
			SkeletonRender.bones = null;
			int num = SkeletonRender.sharedMaterials.Length;
			for (int i = 0; i < num; i++)
			{
				if (null != SkeletonRender.sharedMaterials[i])
				{
					UnityEngine.Object.Destroy(SkeletonRender.sharedMaterials[i]);
				}
			}
			UnityEngine.Object.Destroy(SkeletonRender);
			SkeletonRender = null;
		}

		public override void SetVisible(bool bv)
		{
			if (null != mCompObj)
			{
				mCompObj.SetActive(bv);
			}
		}

		internal override List<Renderer> GetActiveRenderer()
		{
			if (null == SkeletonRender)
			{
				return new List<Renderer>();
			}
			List<Renderer> list = new List<Renderer>();
			list.Add(SkeletonRender);
			return list;
		}

		internal override bool LoadModelPart(Action<UEEntityMessageParam> OnLoaded, string name = "")
		{
			base.LoadModelPart(OnLoaded, name);
			return Load();
		}

		internal override bool CloneData(UEModelComponent comp)
		{
			if (!base.CloneData(comp))
			{
				return false;
			}
			MixBoneData.Clear();
			UEModelSkeleton uEModelSkeleton = comp as UEModelSkeleton;
			if (uEModelSkeleton == null)
			{
				return false;
			}
			for (int i = 0; i < uEModelSkeleton.MixBoneData.Count; i++)
			{
				UEModelMixBoneData uEModelMixBoneData = new UEModelMixBoneData();
				if (uEModelMixBoneData.Clone(uEModelSkeleton.MixBoneData[i]))
				{
					MixBoneData.Add(uEModelMixBoneData);
				}
			}
			return true;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			MixBoneData.Clear();
			if (version < 34)
			{
				int num = fs.Reader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					UEModelMixBoneData uEModelMixBoneData = new UEModelMixBoneData();
					uEModelMixBoneData.Load(fs, version);
					MixBoneData.Add(uEModelMixBoneData);
				}
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			int count = MixBoneData.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				MixBoneData[i].Save(fs);
			}
			return true;
		}

		protected override bool OnLoadModelAsset(string name, UnityEngine.Object obj)
		{
			if (base.OnLoadModelAsset(name, obj))
			{
				if (null == mCompObj)
				{
					return false;
				}
				UnityEngine.Object.DontDestroyOnLoad(mCompObj);
				if (null == Animation)
				{
					Animation animation = mCompObj.AddComponent<Animation>();
					animation.playAutomatically = false;
					animation.cullingType = AnimationCullingType.AlwaysAnimate;
				}
				else
				{
					Animation.cullingType = AnimationCullingType.AlwaysAnimate;
				}
				mCompObj.SetActive(false);
			}
			if (base.UEModel.Entity != null)
			{
				base.UEModel.Entity.SendModelLoaded(base.ModelType, Name, OnResLoaded, string.Empty);
			}
			return true;
		}
	}
}
