using UnityEngine;

public class DlgMsgBox : DlgPanel
{
	public delegate void DelegateMsgBox(MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null);

	public enum MB_BUTTON
	{
		CANCLE = 0,
		OK = 1
	}

	public enum MB_STYLE
	{
		OK = 0,
		OK_CANCEL = 1,
		YES_NO = 2
	}

	public class MsgBoxPos
	{
		public int Index;

		public Vector2 Pos;

		public bool IsInUse;
	}

	public UILabel _title;

	public UILabel _text;

	public DlgButton _btnOK;

	public DlgButton _btnCancel;

	public DlgButton _btnOKCenter;

	public DlgButton _btnYes;

	public DlgButton _btnNo;

	public DlgButton _btnBackground;

	public UILabel _okBtnText;

	public UILabel _cancelBtnText;

	public string TitleStr;

	public string DescStr;

	private DelegateMsgBox _msgBoxCallback;

	private object _info1;

	private object _info2;

	private object _info3;

	private DlgMsgBoxManager _msgBoxManager;

	public UIPanel _uiPanel;

	public MsgBoxPos _boxPos;

	public int Depth
	{
		get
		{
			if (_uiPanel == null)
			{
				_uiPanel = GetComponent<UIPanel>();
			}
			if (_uiPanel == null)
			{
				return -1;
			}
			return _uiPanel.depth;
		}
		set
		{
			if (_uiPanel == null)
			{
				_uiPanel = GetComponent<UIPanel>();
			}
			if (!(_uiPanel == null))
			{
				_uiPanel.depth = value;
			}
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		_btnOK.SetOnClickCallback(OnClickOK);
		_btnCancel.SetOnClickCallback(OnClickCancel);
		_btnYes.SetOnClickCallback(OnClickOK);
		_btnNo.SetOnClickCallback(OnClickCancel);
		_btnOKCenter.SetOnClickCallback(OnClickOK);
		if (_btnBackground != null)
		{
			_btnBackground.SetOnClickCallback(OnClickBackground);
		}
	}

	public void Init(DlgMsgBoxManager msgBoxManager, string title, string text, MB_STYLE style, bool btnPosChange, DelegateMsgBox msgBoxCallback, object info1 = null, object info2 = null, object info3 = null)
	{
		Init(this);
		_msgBoxManager = msgBoxManager;
		_title.text = title;
		_text.text = text;
		TitleStr = title;
		DescStr = text;
		_msgBoxCallback = msgBoxCallback;
		_info1 = info1;
		_info2 = info2;
		_info3 = info3;
		ChangeStyle(style, btnPosChange);
	}

	public void SetBtnText(string okBtnText, string cancelBtnText)
	{
		if (_okBtnText != null)
		{
			_okBtnText.text = okBtnText;
		}
		if (_cancelBtnText != null)
		{
			_cancelBtnText.text = cancelBtnText;
		}
	}

	private void ChangeStyle(MB_STYLE style, bool btnPosChange)
	{
		_btnOK.Show(false);
		_btnCancel.Show(false);
		_btnOKCenter.Show(false);
		_btnYes.Show(false);
		_btnNo.Show(false);
		switch (style)
		{
		case MB_STYLE.OK:
			_btnOKCenter.Show(true);
			break;
		case MB_STYLE.OK_CANCEL:
			_btnOK.Show(true);
			_btnCancel.Show(true);
			break;
		case MB_STYLE.YES_NO:
			_btnYes.Show(true);
			_btnNo.Show(true);
			break;
		}
		if (btnPosChange)
		{
			UEMonoTools.ExchangePosition(_btnCancel.gameObject, _btnOK.gameObject);
			UEMonoTools.ExchangePosition(_btnNo.gameObject, _btnYes.gameObject);
		}
	}

	private void OnClickOK()
	{
		if (_msgBoxCallback != null)
		{
			_msgBoxCallback(MB_BUTTON.OK, _info1, _info2, _info3);
		}
		Close();
	}

	private void OnClickCancel()
	{
		if (_msgBoxCallback != null)
		{
			_msgBoxCallback(MB_BUTTON.CANCLE, _info1, _info2, _info3);
		}
		Close();
	}

	private void OnClickBackground()
	{
		_msgBoxManager.SetMsgBoxOnTop(this);
	}

	public void SetPos(MsgBoxPos boxPos)
	{
		_boxPos = boxPos;
		base.transform.localPosition = _boxPos.Pos;
	}

	public void SetParent(GameObject parent)
	{
		base.transform.parent = parent.transform;
	}

	public override void Close()
	{
		base.Close();
		_msgBoxManager.Remove(this);
	}

	public override void ResetLayer()
	{
		DlgMsgBoxManager dialog = UEGlobal.GetUIMan().GetDialog<DlgMsgBoxManager>();
		if (dialog != null)
		{
			SetLayer(dialog.GetLayer());
		}
		else
		{
			base.ResetLayer();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_msgBoxCallback = null;
	}
}
