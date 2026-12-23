using UnityEngine;

public class DlgUpdateMsgBox : DlgChild
{
	public delegate void DelegateMsgBox(MB_BUTTON whickBtn, object info1 = null, object info2 = null, object info3 = null);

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

	public UISprite _sprite;

	public UISprite _reflectsprite;

	private DelegateMsgBox _msgBoxCallback;

	private object _info1;

	private object _info2;

	private object _info3;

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
		if (null != _btnOK)
		{
			_btnOK.SetOnClickCallback(OnClickOK);
		}
		if (null != _btnCancel)
		{
			_btnCancel.SetOnClickCallback(OnClickCancel);
		}
		if (null != _btnYes)
		{
			_btnYes.SetOnClickCallback(OnClickOK);
		}
		if (null != _btnNo)
		{
			_btnNo.SetOnClickCallback(OnClickCancel);
		}
		if (null != _btnOKCenter)
		{
			_btnOKCenter.SetOnClickCallback(OnClickOK);
		}
	}

	public void Init(string title, string text, MB_STYLE style, bool btnPosChange, DelegateMsgBox msgBoxCallback, object info1 = null, object info2 = null, object info3 = null)
	{
		base.Init();
		_title.text = title;
		_text.text = text;
		_msgBoxCallback = msgBoxCallback;
		_info1 = info1;
		_info2 = info2;
		_info3 = info3;
		ChangeStyle(style, btnPosChange);
		ChangeEmotion(_info1 as string[]);
	}

	private void ChangeEmotion(string[] emotion)
	{
		if (emotion == null || emotion.Length < 1)
		{
			return;
		}
		if (null != _sprite && _sprite.spriteName != emotion[0])
		{
			_sprite.spriteName = emotion[0];
			UIChangeSpriteAnim component = _sprite.GetComponent<UIChangeSpriteAnim>();
			if (null != component)
			{
				component._animSpriteNames = emotion;
				component.Reset();
			}
		}
		if (null != _reflectsprite && _reflectsprite.spriteName != emotion[0])
		{
			_reflectsprite.spriteName = emotion[0];
			UIChangeSpriteAnim component2 = _reflectsprite.GetComponent<UIChangeSpriteAnim>();
			if (null != component2)
			{
				component2._animSpriteNames = emotion;
				component2.Reset();
			}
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
		Hide();
	}
}
