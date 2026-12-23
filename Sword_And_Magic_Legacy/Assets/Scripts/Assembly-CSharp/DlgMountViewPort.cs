using System.Collections.Generic;
#if UNITY_EDITOR
using System.Globalization;
using System.IO;
using System.Text;
#endif
using UEEngine;
using UENPCDef;
using UnityEngine;

public class DlgMountViewPort : Dlg3DViewPort
{
	private struct MountData
	{
		public int id;

		public float scale;

		public float y_offset;

		public UEActorEntity entity;
	}

	public GameObject Parent;

	public GameObject RotateCollider;

	private Dictionary<int, MountData> MountEntityDict = new Dictionary<int, MountData>();

	private bool IsResReady;

	private bool waitForModelLoaded;

	private Transform mTransform;

	private int mID;

	public override void OnInit()
	{
		base.OnInit();
		mTransform = UEMonoTools.NewGameObject().transform;
	}

	public void SetMountID(int id, float scale, float yOffset)
	{
		Dictionary<int, MountData> mountEntityDict = MountEntityDict;
		Dictionary<int, MountData>.Enumerator enumerator = mountEntityDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.entity != null)
			{
				enumerator.Current.Value.entity.Visible = false;
			}
		}
		mID = id;
		if (MountEntityDict.ContainsKey(id))
		{
			MountData value;
			MountEntityDict.TryGetValue(id, out value);
			if (value.entity != null)
			{
				value.entity.Visible = true;
				if (Parent != null && mTransform != null)
				{
					UEMonoTools.SetChildIdentity(Parent.gameObject, mTransform.gameObject);
				}
				OnMountLoaded();
				PlayAction(id);
			}
			return;
		}
		MountData value2 = new MountData
		{
			id = id,
			scale = scale,
			y_offset = yOffset
		};
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)id);
		if (mountConfig == null)
		{
			return;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(mountConfig.file_model);
		if (!string.IsNullOrEmpty(pathByID))
		{
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MOUNT))
			{
				value2.entity = UEEngineRoot.Scene.AddActor(pathByID);
				value2.entity.OnLoadResource = OnMountModelLoaded;
				value2.entity.Load();
			}
			MountEntityDict[value2.id] = value2;
		}
	}

	protected override void Tick()
	{
		base.Tick();
#if UNITY_EDITOR
		EditorTuneKeys();
#endif
		if (MountEntityDict.ContainsKey(mID) && MountEntityDict[mID].entity != null && IsResReady && waitForModelLoaded)
		{
			waitForModelLoaded = false;
			if (Parent != null)
			{
				UEMonoTools.SetChildIdentity(Parent.gameObject, mTransform.gameObject);
			}
			OnMountLoaded();
			PlayAction(mID);
		}
	}

#if UNITY_EDITOR
	// Claude 2026-11-08: editor-only manual tuning of the preview size/height, saved into Mount.txt.
	//   Ctrl + Up/Down          scale +/- 0.1   (with Shift +/- 0.02)
	//   Ctrl + PageUp/PageDown  yOffset +/- 10  (with Shift +/- 2)
	//   Ctrl + R                back to the values the preview was opened with
	//   Ctrl + S or F6          write scale/yOffset into this mount's row of Mount.txt
	private string mTuneMsg = string.Empty;

	private float mTuneMsgTime;

	private static string MountTxtPath
	{
		get
		{
			return Application.dataPath + "/bundleresources/config/uidata/Mount.txt";
		}
	}

	private void EditorTuneKeys()
	{
		if (MountEntityDict == null || !MountEntityDict.ContainsKey(mID) || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		bool ctrl = UnityEngine.Input.GetKey(KeyCode.LeftControl) || UnityEngine.Input.GetKey(KeyCode.RightControl);
		bool shift = UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift);
		bool save = UnityEngine.Input.GetKeyDown(KeyCode.F6) || (ctrl && UnityEngine.Input.GetKeyDown(KeyCode.S));
		if (!ctrl && !save)
		{
			return;
		}
		MountData d = MountEntityDict[mID];
		float ds = 0f;
		float dy = 0f;
		if (UnityEngine.Input.GetKeyDown(KeyCode.UpArrow)) ds = shift ? 0.02f : 0.1f;
		if (UnityEngine.Input.GetKeyDown(KeyCode.DownArrow)) ds = shift ? -0.02f : -0.1f;
		if (UnityEngine.Input.GetKeyDown(KeyCode.PageUp)) dy = shift ? 2f : 10f;
		if (UnityEngine.Input.GetKeyDown(KeyCode.PageDown)) dy = shift ? -2f : -10f;
		bool reset = ctrl && UnityEngine.Input.GetKeyDown(KeyCode.R);
		if (ds != 0f || dy != 0f || reset)
		{
			if (reset)
			{
				UIDataMount row = FindXmlRow(mID);
				if (row != null && mOpenValues.ContainsKey(mID))
				{
					Vector2 v = mOpenValues[mID];
					row.scale = v.x;
					row.yOffset = v.y;
				}
				if (mOpenValues.ContainsKey(mID))
				{
					d.scale = mOpenValues[mID].x;
					d.y_offset = mOpenValues[mID].y;
				}
			}
			else
			{
				RememberOpenValues(mID, d);
				d.scale = Mathf.Max(0.02f, Mathf.Round((d.scale + ds) * 100f) / 100f);
				d.y_offset = Mathf.Round(d.y_offset + dy);
			}
			ApplyTune(d);
			ShowTuneMsg(string.Format(CultureInfo.InvariantCulture, "tid {0}: scale {1:0.##}  yOffset {2:0.##}", mID, d.scale, d.y_offset));
		}
		if (save)
		{
			SaveToMountTxt(d);
		}
	}

	private Dictionary<int, Vector2> mOpenValues = new Dictionary<int, Vector2>();

	private void RememberOpenValues(int id, MountData d)
	{
		if (!mOpenValues.ContainsKey(id))
		{
			mOpenValues[id] = new Vector2(d.scale, d.y_offset);
		}
	}

	private static UIDataMount FindXmlRow(int id)
	{
		UEMountMan man = UEGlobal.GetMountMan();
		if (man == null || man.mMountXmlData == null)
		{
			return null;
		}
		for (int i = 0; i < man.mMountXmlData.Count; i++)
		{
			if (man.mMountXmlData[i] != null && man.mMountXmlData[i].tid == (uint)id)
			{
				return man.mMountXmlData[i];
			}
		}
		return null;
	}

	private void ApplyTune(MountData d)
	{
		MountEntityDict[d.id] = d;
		UIDataMount row = FindXmlRow(d.id);
		if (row != null)
		{
			// keep the new values when the mount is selected again in this session
			row.scale = d.scale;
			row.yOffset = d.y_offset;
		}
		if (d.entity != null)
		{
			d.entity.Scale = new Vector3(130f * d.scale, 130f * d.scale, 130f * d.scale);
			d.entity.LocalPosition = new Vector3(0f, d.y_offset, 0f);
		}
	}

	private void SaveToMountTxt(MountData d)
	{
		try
		{
			string path = MountTxtPath;
			string text = File.ReadAllText(path, new UTF8Encoding(false));
			string eol = text.Contains("\r\n") ? "\r\n" : "\n";
			string[] lines = text.Split(new string[] { eol }, System.StringSplitOptions.None);
			int colTid = -1, colScale = -1, colY = -1, hits = 0;
			string tid = d.id.ToString(CultureInfo.InvariantCulture);
			for (int i = 0; i < lines.Length; i++)
			{
				string[] c = lines[i].Split('\t');
				if (colTid < 0)
				{
					int a = System.Array.IndexOf(c, "tid"), b = System.Array.IndexOf(c, "scale"), e = System.Array.IndexOf(c, "yOffset");
					if (a >= 0 && b >= 0 && e >= 0) { colTid = a; colScale = b; colY = e; }
					continue;
				}
				if (c.Length <= Mathf.Max(colTid, Mathf.Max(colScale, colY)) || c[colTid].Trim() != tid)
				{
					continue;
				}
				c[colScale] = d.scale.ToString("0.##", CultureInfo.InvariantCulture);
				c[colY] = d.y_offset.ToString("0.##", CultureInfo.InvariantCulture);
				lines[i] = string.Join("\t", c);
				hits++;
			}
			if (colTid < 0 || hits == 0)
			{
				ShowTuneMsg("Mount.txt: no row with tid " + tid);
				UELogMan.LogError("DlgMountViewPort: Mount.txt has no row with tid " + tid);
				return;
			}
			File.WriteAllText(path, string.Join(eol, lines), new UTF8Encoding(false));
			mOpenValues[d.id] = new Vector2(d.scale, d.y_offset);
			string msg = string.Format(CultureInfo.InvariantCulture, "SAVED Mount.txt tid {0}: scale {1:0.##} yOffset {2:0.##}", tid, d.scale, d.y_offset);
			ShowTuneMsg(msg);
			UnityEngine.Debug.Log("[DlgMountViewPort] " + msg);
		}
		catch (System.Exception ex)
		{
			ShowTuneMsg("Mount.txt save failed: " + ex.Message);
			UELogMan.LogError("DlgMountViewPort: Mount.txt save failed: " + ex);
		}
	}

	private void ShowTuneMsg(string msg)
	{
		mTuneMsg = msg;
		mTuneMsgTime = Time.realtimeSinceStartup;
	}

	private void OnGUI()
	{
		if (string.IsNullOrEmpty(mTuneMsg) || Time.realtimeSinceStartup - mTuneMsgTime > 4f || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		GUIStyle st = new GUIStyle(GUI.skin.box);
		st.fontSize = 18;
		st.alignment = TextAnchor.MiddleLeft;
		GUI.Box(new Rect(10f, 10f, 560f, 34f), mTuneMsg, st);
	}
#endif

	private void OnMountModelLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType != UEMODEL_TYPE.ENTITY || !param.IsAllLoaded)
		{
			return;
		}

		foreach (KeyValuePair<int, MountData> kvp in MountEntityDict)
		{
			int tid = kvp.Key;
			MountData mountData = kvp.Value;
			if (mountData.entity == null)
			{
				continue;
			}

			MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig((uint)tid);
			if (mountConfig == null)
			{
				continue;
			}

			string pathByID = UEGlobal.GetDataMan().GetPathByID(mountConfig.file_model);
			if (string.IsNullOrEmpty(pathByID) || !pathByID.Equals(param.Path))
			{
				continue;
			}

			mountData.entity.Parent = mTransform;
			mountData.entity.Scale = new Vector3(130f * mountData.scale, 130f * mountData.scale, 130f * mountData.scale);
			mountData.entity.LocalPosition = new Vector3(0f, mountData.y_offset, 0f);
			if (tid == mID)
			{
				PlayAction(mID);
				IsResReady = true;
				waitForModelLoaded = true;
			}
		}
	}

	protected virtual void OnMountLoaded()
	{
		SetRotateOnDrag();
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

	private void PlayAction(int id)
	{
		NPC_ACTION act = NPC_ACTION.ACT_STAND;
		string nPCActionName = UEGlobal.GetActionNames().GetNPCActionName(act);
		if (!string.IsNullOrEmpty(nPCActionName))
		{
			UEActionParam param = new UEActionParam(nPCActionName);
			param.playTime = 0;
			param.restart = false;
			param.clipTime = 0f;
			param.playSpeed = 1f;
			UEObjectUtil.EntityPlayQueueAction(MountEntityDict[id].entity, param);
		}
	}

	public override void OnShow()
	{
		if (MountEntityDict.ContainsKey(mID) && MountEntityDict[mID].entity != null)
		{
			MountEntityDict[mID].entity.Visible = true;
		}
		base.OnShow();
	}

	public override void OnHide()
	{
		if (MountEntityDict.ContainsKey(mID) && MountEntityDict[mID].entity != null)
		{
			MountEntityDict[mID].entity.Visible = false;
		}
		base.OnHide();
	}

	public override void Close()
	{
		base.Close();
		Dictionary<int, MountData>.Enumerator enumerator = MountEntityDict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.entity != null)
			{
				UEEngineRoot.Scene.DelEntity(enumerator.Current.Value.entity);
			}
		}
		MountEntityDict.Clear();
		if (mTransform != null)
		{
			UEMonoTools.Destroy(mTransform.gameObject);
			mTransform = null;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		MountEntityDict = null;
	}
}
