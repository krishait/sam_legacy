using System.Collections.Generic;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class DlgWingViewPort : Dlg3DViewPort
{
	private struct WingData
	{
		public int id;

		public float scale;

		public float y_offset;

		public UEActorEntity entity;
	}

	public GameObject Parent;

	public GameObject RotateCollider;

	private bool IsResReady;

	private bool waitForModelLoaded;

	private Transform mTransform;

	private Dictionary<int, WingData> WingEntityDict = new Dictionary<int, WingData>();

	public UECounter WingCounter;

	public WING_CONFIG confData;

	private int mID;

	public override void OnInit()
	{
		base.OnInit();
		mTransform = UEMonoTools.NewGameObject().transform;
	}

	public void SetWingID(int id, float scale, float yOffset)
	{
		Dictionary<int, WingData> wingEntityDict = WingEntityDict;
		Dictionary<int, WingData>.Enumerator enumerator = wingEntityDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.entity != null)
			{
				enumerator.Current.Value.entity.Visible = false;
			}
		}
		mID = id;
		if (WingEntityDict.ContainsKey(id))
		{
			WingData value;
			WingEntityDict.TryGetValue(id, out value);
			if (value.entity != null)
			{
				value.entity.Visible = true;
			}
			return;
		}
		WingData value2 = new WingData
		{
			id = id,
			scale = scale,
			y_offset = yOffset
		};
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig((uint)id);
		if (wingConfig == null)
		{
			return;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(wingConfig.file_model);
		if (!string.IsNullOrEmpty(pathByID))
		{
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.WING))
			{
				value2.entity = UEEngineRoot.Scene.AddActor(pathByID);
				value2.entity.OnLoadResource = OnWingModelLoaded;
				value2.entity.Load();
			}
			WingEntityDict[value2.id] = value2;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (WingEntityDict.ContainsKey(mID) && WingEntityDict[mID].entity != null && IsResReady && waitForModelLoaded)
		{
			waitForModelLoaded = false;
			if (Parent != null)
			{
				UEMonoTools.SetChildIdentity(Parent.gameObject, mTransform.gameObject);
			}
			OnWingLoaded();
		}
	}

	private void OnWingModelLoaded(UEEntityMessageParam param)
	{
		if (!WingEntityDict.ContainsKey(mID) || param.LoadType != UEMODEL_TYPE.ENTITY || !param.IsAllLoaded)
		{
			return;
		}
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		for (int i = 0; i < lstWing.Count; i++)
		{
			WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(lstWing[i].tid);
			// Claude: skip a wing without config/model instead of stopping, so one broken entry doesn't hide every wing after it in the preview.
			if (wingConfig == null)
			{
				continue;
			}
			string pathByID = UEGlobal.GetDataMan().GetPathByID(wingConfig.file_model);
			if (string.IsNullOrEmpty(pathByID))
			{
				continue;
			}
			if (pathByID.Equals(param.Path))
			{
				int tid = (int)lstWing[i].tid;
				WingEntityDict[tid].entity.Parent = mTransform;
				WingEntityDict[tid].entity.Scale = new Vector3(130f * WingEntityDict[tid].scale, 130f * WingEntityDict[tid].scale, 130f * WingEntityDict[tid].scale);
				WingEntityDict[tid].entity.LocalPosition = new Vector3(0f, WingEntityDict[tid].y_offset, 0f);
				PlayWingAction(tid);
				IsResReady = true;
				waitForModelLoaded = true;
				break;
			}
		}
	}

	protected virtual void OnWingLoaded()
	{
		SetRotateOnDrag();
	}

	private void PlayWingAction(int id)
	{
		UEActionParam param = new UEActionParam(UEGlobal.GetActionNames().GetWingAct(WING_ACTION.WINGACT_SHOW));
		param.playTime = 0;
		param.restart = false;
		param.clipTime = 0f;
		param.playSpeed = 1f;
		WingEntityDict[id].entity.PlayAction(param);
	}

	public void SetRotateOnDrag()
	{
		UEMonoTools.RemoveComponentsInChildren<MeshCollider>(base.transform.gameObject);
		if (RotateCollider != null)
		{
			if (RotateCollider.GetComponent<BoxCollider>() == null)
			{
				UELogMan.LogError("_rotateCollider.GetComponent<BoxCollider>() == null");
			}
			if (RotateCollider != null)
			{
				SpinWithMouse orAddComponent = UEMonoTools.GetOrAddComponent<SpinWithMouse>(RotateCollider);
				orAddComponent.target = mTransform;
			}
		}
	}

	public override void OnShow()
	{
		if (WingEntityDict.ContainsKey(mID) && WingEntityDict[mID].entity != null)
		{
			WingEntityDict[mID].entity.Visible = true;
		}
		base.OnShow();
	}

	public override void OnHide()
	{
		if (WingEntityDict.ContainsKey(mID) && WingEntityDict[mID].entity != null)
		{
			WingEntityDict[mID].entity.Visible = false;
		}
		base.OnHide();
	}

	public override void Close()
	{
		base.Close();
		Dictionary<int, WingData>.Enumerator enumerator = WingEntityDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.entity != null)
			{
				UEEngineRoot.Scene.DelEntity(enumerator.Current.Value.entity);
			}
		}
		WingEntityDict.Clear();
		if (mTransform != null)
		{
			UEMonoTools.Destroy(mTransform.gameObject);
			mTransform = null;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		WingEntityDict = null;
	}
}
