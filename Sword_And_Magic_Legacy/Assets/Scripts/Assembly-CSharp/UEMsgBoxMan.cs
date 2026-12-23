using System.Collections.Generic;

public class UEMsgBoxMan
{
	public class UEMsgBoxParam
	{
		public DlgMsgBox.MB_STYLE type;

		public string text;

		public string tittle;

		public DlgMsgBox.DelegateMsgBox msgBoxCallBack;

		public object info1;

		public object info2;

		public object info3;

		public bool btnPosChange;

		public bool isTopest;
	}

	private static UEMsgBoxMan msInstance;

	private Queue<UEMsgBoxParam> mParams;

	public static UEMsgBoxMan Instance
	{
		get
		{
			if (msInstance == null)
			{
				msInstance = new UEMsgBoxMan();
			}
			return msInstance;
		}
	}

	private UEMsgBoxMan()
	{
		mParams = new Queue<UEMsgBoxParam>();
	}

	public void PopupMsgBox(DlgMsgBox.MB_STYLE type, string text, string tittle, DlgMsgBox.DelegateMsgBox msgBoxCallBack = null, object info1 = null, object info2 = null, object info3 = null, bool btnPosChange = false, bool isTopest = false, bool showImmediately = false)
	{
		UEMsgBoxParam uEMsgBoxParam = new UEMsgBoxParam();
		uEMsgBoxParam.type = type;
		uEMsgBoxParam.text = text;
		uEMsgBoxParam.tittle = tittle;
		uEMsgBoxParam.msgBoxCallBack = msgBoxCallBack;
		uEMsgBoxParam.info1 = info1;
		uEMsgBoxParam.info2 = info2;
		uEMsgBoxParam.info3 = info3;
		uEMsgBoxParam.btnPosChange = btnPosChange;
		uEMsgBoxParam.isTopest = isTopest;
		if (showImmediately)
		{
			ShowDlgMsgBox(uEMsgBoxParam);
		}
		else if (mParams != null)
		{
			mParams.Enqueue(uEMsgBoxParam);
		}
	}

	public void Tick(float deltime)
	{
		if (mParams != null && mParams.Count > 0)
		{
			ShowDlgMsgBox(mParams.Dequeue());
		}
	}

	private void ShowDlgMsgBox(UEMsgBoxParam param)
	{
		if (param != null)
		{
			DlgMsgBoxManager dlgMsgBoxManager = UEGlobal.GetUIMan().OpenDialog<DlgMsgBoxManager>();
			DlgMsgBox dlgMsgBox = dlgMsgBoxManager.PopupMsgBox(param.type, param.text, param.tittle, param.msgBoxCallBack, param.btnPosChange, param.info1, param.info2, param.info3);
			if (param.isTopest && dlgMsgBox != null)
			{
				dlgMsgBox.ChangeDepth(UIDepthType.Toppest);
			}
		}
	}
}
