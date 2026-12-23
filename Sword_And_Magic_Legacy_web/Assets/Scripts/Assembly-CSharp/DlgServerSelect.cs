using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgServerSelect : DlgPanel
{
	public const int MAX_INFO_COUNT = 10;

	public DlgScrollView ServerZoneScroll;

	public DlgScrollView ServerInfoScroll;

	public DlgButton RefreshButton;

	private UEServerMan mServerMan;

	private int mTempSelectZone;

	// "Access code" field (clone of the login screen password field), built at runtime next to the Refresh button.
	private UIInput mAccessInput;

	public override void OnInit()
	{
		base.OnInit();
		if (null != RefreshButton)
		{
			RefreshButton.SetOnClickCallback(OnRefreshServerLst);
		}
	}

	public override void OnCreate()
	{
		base.OnCreate();
		if (mServerMan == null)
		{
			mServerMan = UEGlobal.GetServerListMan();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (mServerMan.SelectInfo == null)
		{
			mTempSelectZone = 0;
			SetSelectInfo(0);
			return;
		}
		DlgLogin dialog = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
		if (null != dialog)
		{
			dialog._mainLogin.Show();
		}
		Hide();
	}

	public void SetInfo()
	{
		if (mServerMan == null)
		{
			mServerMan = UEGlobal.GetServerListMan();
		}
		List<UEServerZoneInfo> showZoneLst = mServerMan.GetShowZoneLst();
		mTempSelectZone = mServerMan.SelectServerZone;
		EnsureAccessCodeInput();
		if (showZoneLst.Count == 0)
		{
			UELogMan.LogError("dlgserverselect setinfo info is empty!");
			return;
		}
		ServerZoneScroll.Init(showZoneLst.Count, null, OnSelectZoneInfo);
		ServerZoneScroll.UpdateView();
		for (int i = 0; i < showZoneLst.Count; i++)
		{
			SetZoneInfo(i, showZoneLst[i]);
		}
		UEServerZoneInfo zoneInfoByIndexInShow = mServerMan.GetZoneInfoByIndexInShow(mTempSelectZone);
		SetServerInfo(zoneInfoByIndexInShow);
		ServerZoneScroll.SelectCell(mTempSelectZone, false);
		SetRefreshState();
	}

	private void OnSelectZoneInfo(DlgGridCell cell, int index)
	{
		mTempSelectZone = index;
		UEServerZoneInfo zoneInfoByIndexInShow = mServerMan.GetZoneInfoByIndexInShow(index);
		SetServerInfo(zoneInfoByIndexInShow);
	}

	protected void SetZoneInfo(int index, UEServerZoneInfo zoneinfo)
	{
		if (index < 0 || index >= ServerZoneScroll.GetCellCount())
		{
			return;
		}
		DlgGridCell cell = ServerZoneScroll.GetCell(index);
		if (null == cell)
		{
			return;
		}
		if (zoneinfo == null)
		{
			cell.Hide();
			return;
		}
		cell.Show();
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (!(null == cellComponent))
		{
			cellComponent.text = zoneinfo.ZoneName;
		}
	}

	private void OnSelectServerInfo(DlgGridCell cell, int index)
	{
		SetSelectInfo(index);
	}

	private void SetSelectInfo(int index)
	{
		mServerMan.SelectServerZone = mTempSelectZone;
		mServerMan.SelectServerIdx = index;
		mServerMan.SetSelectID(mTempSelectZone, index);
		DlgLogin dialog = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
		if (null != dialog)
		{
			dialog.SetServerInfo();
			dialog._mainLogin.Show();
		}
		Hide();
	}

	protected void SetServerInfo(UEServerZoneInfo zoneinfo)
	{
		if (zoneinfo == null)
		{
			ResetServerInfo();
			return;
		}
		int count = zoneinfo.LstServerInfo.Count;
		ServerInfoScroll.Init(count, null, OnSelectServerInfo);
		ServerInfoScroll.UpdateView();
		for (int i = 0; i < count; i++)
		{
			DlgServerListCell dlgServerListCell = ServerInfoScroll.GetCell(i) as DlgServerListCell;
			if (null == dlgServerListCell)
			{
				ServerInfoScroll.GetCell(i).Hide();
			}
			else
			{
				dlgServerListCell.SetInfo(zoneinfo.GetServerInfo(i));
			}
		}
		ServerInfoScroll.SelectCell(mServerMan.GetSelectIndex(mTempSelectZone), false);
	}

	protected void ResetServerInfo()
	{
		for (int i = 0; i < ServerInfoScroll.GetCellCount(); i++)
		{
			DlgServerListCell dlgServerListCell = ServerInfoScroll.GetCell(i) as DlgServerListCell;
			if (null != dlgServerListCell)
			{
				dlgServerListCell.Hide();
			}
		}
	}

	private void SetRefreshState()
	{
		if (!(null == RefreshButton))
		{
			if (mServerMan != null && mServerMan.CanRefresh())
			{
				RefreshButton.enabled = true;
			}
			else
			{
				RefreshButton.enabled = false;
			}
		}
	}

	private void EnsureAccessCodeInput()
	{
		if (mAccessInput != null)
		{
			mAccessInput.defaultText = LoginScreenText.Get(LoginScreenText.ACCESS_CODE_HINT);
			return;
		}
		DlgLogin login = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
		if (null == login || null == login._password)
		{
			UELogMan.LogError("DlgServerSelect: no login password field to build the access code input from");
			return;
		}
		Transform parent = (null != RefreshButton) ? RefreshButton.transform.parent : base.transform;
		GameObject src = login._password.gameObject;
		// Clone while the source is inactive so no Awake/Start of the copy runs before it is cleaned up.
		bool srcActive = src.activeSelf;
		src.SetActive(false);
		GameObject go = Object.Instantiate(src, parent, false);
		src.SetActive(srcActive);
		go.name = "AccessCodeInput";
		NGUITools.SetLayer(go, parent.gameObject.layer);
		DlgObject[] dlgObjects = go.GetComponentsInChildren<DlgObject>(true);
		for (int i = 0; i < dlgObjects.Length; i++)
		{
			Object.DestroyImmediate(dlgObjects[i]);
		}
		UITweener[] tweens = go.GetComponentsInChildren<UITweener>(true);
		for (int j = 0; j < tweens.Length; j++)
		{
			Object.DestroyImmediate(tweens[j]);
		}
		UIAnchor[] anchors = go.GetComponentsInChildren<UIAnchor>(true);
		for (int k = 0; k < anchors.Length; k++)
		{
			Object.DestroyImmediate(anchors[k]);
		}
		UIStretch[] stretches = go.GetComponentsInChildren<UIStretch>(true);
		for (int l = 0; l < stretches.Length; l++)
		{
			Object.DestroyImmediate(stretches[l]);
		}
		UIRect[] rects = go.GetComponentsInChildren<UIRect>(true);
		for (int m = 0; m < rects.Length; m++)
		{
			if (!(rects[m] is UIPanel))
			{
				rects[m].SetAnchor((Transform)null);
			}
		}
		mAccessInput = go.GetComponent<UIInput>();
		if (null == mAccessInput)
		{
			Object.Destroy(go);
			return;
		}
		mAccessInput.savedAs = string.Empty;
		mAccessInput.onSubmit = new List<EventDelegate>();
		mAccessInput.onChange = new List<EventDelegate>();
		mAccessInput.onValidate = null;
		mAccessInput.validation = UIInput.Validation.None;
		mAccessInput.submitOnUnselect = false;
		mAccessInput.onReturnKey = UIInput.OnReturnKey.Submit;
		mAccessInput.characterLimit = 64;
		EventDelegate.Add(mAccessInput.onSubmit, OnAccessCodeSubmit);
		// Draw above the dialog's own widgets, keeping the clone's inner order.
		int baseDepth = 0;
		UIWidget[] panelWidgets = parent.GetComponentsInChildren<UIWidget>(true);
		for (int n = 0; n < panelWidgets.Length; n++)
		{
			if (!panelWidgets[n].transform.IsChildOf(go.transform))
			{
				baseDepth = Mathf.Max(baseDepth, panelWidgets[n].depth);
			}
		}
		UIWidget[] widgets = go.GetComponentsInChildren<UIWidget>(true);
		int minDepth = int.MaxValue;
		for (int num = 0; num < widgets.Length; num++)
		{
			minDepth = Mathf.Min(minDepth, widgets[num].depth);
		}
		for (int num2 = 0; num2 < widgets.Length; num2++)
		{
			widgets[num2].depth = widgets[num2].depth - minDepth + baseDepth + 1;
		}
		go.SetActive(true);
		mAccessInput.value = string.Empty;
		mAccessInput.defaultText = LoginScreenText.Get(LoginScreenText.ACCESS_CODE_HINT);
		// Left of the Refresh button, vertically centred on it.
		Bounds own = NGUIMath.CalculateRelativeWidgetBounds(go.transform, go.transform);
		if (null != RefreshButton)
		{
			Bounds btn = NGUIMath.CalculateRelativeWidgetBounds(parent, RefreshButton.transform);
			go.transform.localPosition = new Vector3(btn.min.x - 20f - own.max.x, btn.center.y - own.center.y, 0f);
		}
		else
		{
			go.transform.localPosition = new Vector3(-own.center.x, -260f, 0f);
		}
		NGUITools.MarkParentAsChanged(go);
	}

	private void OnAccessCodeSubmit()
	{
		if (null == mAccessInput || mServerMan == null)
		{
			return;
		}
		string code = mAccessInput.value;
		if (string.IsNullOrEmpty(code) || code.Trim().Length == 0)
		{
			return;
		}
		mAccessInput.value = string.Empty;
		int count = mServerMan.TryUnlockAccessCode(code);
		if (count <= 0)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Get(LoginScreenText.ACCESS_CODE_WRONG), string.Empty);
			return;
		}
		UELogMan.LogMsg("DlgServerSelect: access code accepted, servers: " + count);
		SetInfo();
		DlgLogin login = UEGlobal.GetUIMan().GetDialog<DlgLogin>();
		if (null != login)
		{
			login.SetServerInfo();
		}
		UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, LoginScreenText.Format(LoginScreenText.ACCESS_CODE_OK, count), string.Empty);
	}

	public void OnRefreshServerLst()
	{
		if (mServerMan != null)
		{
			mServerMan.StartDownLoadServerLst();
		}
	}
}
