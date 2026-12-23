public class UEDialogParam
{
	public enum DialogShowState
	{
		NOT_SHOW = 0,
		SHOW = 1,
		FINISHED = 2
	}

	public uint dialogTID;

	public TALK_PROC dialogTem;

	public uint cameraAni;

	public UECounter cnt = new UECounter();

	public DialogShowState dialogState;

	public string dialogMsg;

	public string GetMsg()
	{
		if (string.IsNullOrEmpty(dialogMsg))
		{
			return UEGlobal.GetDataMan().GetTalkTextByID(dialogTem.text);
		}
		return dialogMsg;
	}
}
