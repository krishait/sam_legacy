using System.Collections.Generic;

public class UETipMan
{
	public class UETipParam
	{
		public DlgTipMan.MessageType type;

		public string msg;
	}

	private static UETipMan msInstance;

	private Queue<UETipParam> mParams;

	public static UETipMan Instance
	{
		get
		{
			if (msInstance == null)
			{
				msInstance = new UETipMan();
			}
			return msInstance;
		}
	}

	private UETipMan()
	{
		mParams = new Queue<UETipParam>();
	}

	public void ShowNotify(string msg, DlgTipMan.MessageType type = DlgTipMan.MessageType.ERROR, bool showImmediately = true)
	{
		UETipParam uETipParam = new UETipParam();
		uETipParam.type = type;
		uETipParam.msg = msg;
		if (showImmediately)
		{
			ShowDlgTip(uETipParam);
		}
		else if (mParams != null)
		{
			mParams.Enqueue(uETipParam);
		}
	}

	public void Tick(float deltime)
	{
		if (mParams != null && mParams.Count > 0)
		{
			ShowDlgTip(mParams.Dequeue());
		}
	}

	private void ShowDlgTip(UETipParam param)
	{
		if (param == null)
		{
			return;
		}
		if (param.type == DlgTipMan.MessageType.SPECIAL)
		{
			DlgCommonSuccess dlgCommonSuccess = UEGlobal.GetUIMan().OpenDialog<DlgCommonSuccess>();
			if (dlgCommonSuccess != null)
			{
				dlgCommonSuccess.ShowMessage(param.msg);
			}
			return;
		}
		DlgTipMan dlgTipMan = UEGlobal.GetUIMan().OpenDialog<DlgTipMan>();
		if (dlgTipMan != null)
		{
			if (param.type == DlgTipMan.MessageType.ERROR)
			{
				dlgTipMan.ShowErrorTip(param.msg);
			}
			else if (param.type == DlgTipMan.MessageType.SUCCES)
			{
				dlgTipMan.ShowSuccessTip(param.msg);
			}
		}
	}
}
