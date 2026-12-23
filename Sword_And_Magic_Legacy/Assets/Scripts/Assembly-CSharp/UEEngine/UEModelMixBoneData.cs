using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEModelMixBoneData
	{
		public const string Format_MixBoneCount = "MixBoneCount: ";

		public const string Format_MixBone = "MixBone: ";

		public const string msUpBoneExt = "_UpBone";

		public const string msDownBoneExt = "_DownBone";

		private List<string> nlist = new List<string>();

		protected string mUpName = string.Empty;

		protected string mDownName = string.Empty;

		protected string[] mUpBoneList;

		protected string[] mDownBoneList;

		[UEDisplayName("上半身融合骨骼名字")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string UpName
		{
			get
			{
				return mUpName;
			}
			set
			{
				mUpName = value;
				SetUpBoneName(mUpName);
			}
		}

		[UEDisplayName("上半身融合骨骼")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string[] UpBoneList
		{
			get
			{
				return mUpBoneList;
			}
			set
			{
				mUpBoneList = value;
			}
		}

		[UEDisplayName("下半身融合骨骼名字")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string DownName
		{
			get
			{
				return mDownName;
			}
			set
			{
				mDownName = value;
				SetDownBoneName(mDownName);
			}
		}

		[UEDisplayName("下半身融合骨骼")]
		[UEPropertyShow(UEPropertyShowType.ReadOnly)]
		public string[] DownBoneList
		{
			get
			{
				return mDownBoneList;
			}
			set
			{
				mDownBoneList = value;
			}
		}

		public UEModelMixBoneData()
		{
			mDownBoneList = new string[0];
			mUpBoneList = new string[0];
		}

		protected void Clear()
		{
			UpBoneList = null;
			DownBoneList = null;
		}

		public bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			Clear();
			int num = fs.Reader.ReadInt32();
			UpBoneList = new string[num];
			for (int i = 0; i < num; i++)
			{
				UpBoneList[i] = EditSLBinary.LoadString(fs);
			}
			int num2 = fs.Reader.ReadInt32();
			DownBoneList = new string[num2];
			for (int j = 0; j < num2; j++)
			{
				DownBoneList[j] = EditSLBinary.LoadString(fs);
			}
			return true;
		}

		public bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			int num = ((UpBoneList != null) ? UpBoneList.Length : 0);
			fs.Writer.Write(num);
			for (int i = 0; i < num; i++)
			{
				EditSLBinary.SaveString(fs, UpBoneList[i]);
			}
			num = ((DownBoneList != null) ? DownBoneList.Length : 0);
			fs.Writer.Write(num);
			for (int j = 0; j < num; j++)
			{
				EditSLBinary.SaveString(fs, DownBoneList[j]);
			}
			return true;
		}

		internal bool Clone(UEModelMixBoneData data)
		{
			Clear();
			int num = data.UpBoneList.Length;
			UpBoneList = new string[num];
			for (int i = 0; i < num; i++)
			{
				UpBoneList[i] = data.UpBoneList[i];
			}
			int num2 = data.DownBoneList.Length;
			DownBoneList = new string[num2];
			for (int j = 0; j < num2; j++)
			{
				DownBoneList[j] = data.DownBoneList[j];
			}
			return true;
		}

		public void SetUpBoneName(string name)
		{
			Object objectInResources = UEEngineRoot.ResMgr.GetObjectInResources(name);
			if (!(null != objectInResources))
			{
				return;
			}
			GameObject gameObject = UEGameObjectUtil.Instantiate(objectInResources) as GameObject;
			if (!(null != gameObject))
			{
				return;
			}
			nlist.Clear();
			Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
			Transform[] array = componentsInChildren;
			foreach (Transform transform in array)
			{
				if (transform.name != gameObject.transform.name)
				{
					nlist.Add(transform.name);
				}
			}
			UpBoneList = nlist.ToArray();
			UEGameObjectUtil.Destroy(gameObject);
			nlist.Clear();
		}

		public void SetDownBoneName(string name)
		{
			Object objectInResources = UEEngineRoot.ResMgr.GetObjectInResources(name);
			if (!(null != objectInResources))
			{
				return;
			}
			GameObject gameObject = UEGameObjectUtil.Instantiate(objectInResources) as GameObject;
			if (!(null != gameObject))
			{
				return;
			}
			nlist.Clear();
			Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
			Transform[] array = componentsInChildren;
			foreach (Transform transform in array)
			{
				if (transform.name != gameObject.transform.name)
				{
					nlist.Add(transform.name);
				}
			}
			DownBoneList = nlist.ToArray();
			UEGameObjectUtil.Destroy(gameObject);
			nlist.Clear();
		}
	}
}
