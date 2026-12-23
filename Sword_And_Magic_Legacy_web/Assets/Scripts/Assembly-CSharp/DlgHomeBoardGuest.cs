public class DlgHomeBoardGuest : DlgChild
{
	public enum OpenType
	{
		Normal = 0,
		AfterMining = 1
	}

	public DlgButton greatBtn;

	public DlgButton goodBtn;

	public DlgButton normalBtn;

	public UIInput newInput;

	public DlgButton sendBtn;

	public int limitLength = 40;

	private OpenType mType;

	private bool leaveMsgTooMuch;

	public void Init(OpenType type, bool LeaveMsgTooMuch = false)
	{
		mType = type;
		leaveMsgTooMuch = LeaveMsgTooMuch;
	}

	public override void OnInit()
	{
		base.OnInit();
		if (greatBtn != null)
		{
			greatBtn.SetOnClickCallback(GreatBtnOnClick);
		}
		if (goodBtn != null)
		{
			goodBtn.SetOnClickCallback(GoodBtnOnClick);
		}
		if (normalBtn != null)
		{
			normalBtn.SetOnClickCallback(NormalBtnOnClick);
		}
		if (sendBtn != null)
		{
			sendBtn.SetOnClickCallback(SendBtnOnClick);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (newInput != null && sendBtn != null)
		{
			sendBtn.SetEnable(!string.IsNullOrEmpty(newInput.value));
		}
	}

	public void GreatBtnOnClick()
	{
		newInput.value = UEGlobal.GetString("HOME_GUEST_MSG_GREATE");
	}

	public void GoodBtnOnClick()
	{
		newInput.value = UEGlobal.GetString("HOME_GUEST_MSG_GOOD");
	}

	public void NormalBtnOnClick()
	{
		newInput.value = UEGlobal.GetString("HOME_GUEST_MSG_NORAML");
	}

	public void SendBtnOnClick()
	{
		if (leaveMsgTooMuch && mType == OpenType.Normal)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_BOARD_LEAVE_MSG"));
			return;
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null || !(newInput != null))
		{
			return;
		}
		string text = UEGlobal.FilterBadWords(newInput.value);
		newInput.value = text;
		if (text.Length > limitLength)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_BOARD_LEAVE_MSG_LENGTH"), limitLength));
		}
		else if (!string.IsNullOrEmpty(text))
		{
			UEC2SDlv.SetHomeVisitorMessage(homelandMan.CurrentHouseOwnerId, UEGlobal.GetHostPlayerID(), text, (int)mType);
			if (mType == OpenType.AfterMining)
			{
				DlgPanel.CloseAll();
			}
		}
	}
}
