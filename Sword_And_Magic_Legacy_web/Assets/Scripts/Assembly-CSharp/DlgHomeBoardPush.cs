public class DlgHomeBoardPush : DlgPanel
{
	public DlgButton openBtn;

	private UECounter mCounter = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		mCounter.period = 1000u;
		mCounter.Reset();
		if (openBtn != null)
		{
			openBtn.SetOnClickCallback(OpenBtnOnClick);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter == null)
		{
			return;
		}
		mCounter.IncCounter(UEGlobal.GetRealTickTime());
		if (mCounter.IsFull())
		{
			bool isShow = false;
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null && homelandMan.CurrentHouseOwnerId == UEGlobal.GetHostPlayerID() && homelandMan.IsHostHaveGift())
			{
				isShow = true;
			}
			openBtn.ShowRedPoint(isShow);
			mCounter.Reset();
		}
	}

	public void OpenBtnOnClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			UEC2SDlv.GetHomeVisitorMessage(homelandMan.CurrentHouseOwnerId, UEGlobal.GetHostPlayerID());
			DlgHomeBoard dlgHomeBoard = UEGlobal.GetUIMan().OpenDialog<DlgHomeBoard>();
			if (dlgHomeBoard != null)
			{
				dlgHomeBoard.Init(DlgHomeBoard.OpenType.ByPushBtn);
			}
		}
	}
}
