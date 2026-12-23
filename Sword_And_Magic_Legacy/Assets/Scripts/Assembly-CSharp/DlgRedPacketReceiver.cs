internal class DlgRedPacketReceiver : DlgChild
{
	public UISprite SenderAvatar;

	public UILabel SenderName;

	public UILabel ReceivedNum;

	public UILabel LuckyDogName;

	public UILabel LuckyDogAmount;

	public DlgScrollView RedPacketReceiverView;

	public RedPacketInfo mInfo;

	public void Init(RedPacketInfo info)
	{
		base.Init();
		if (info != null && info.mReceivedInfo != null)
		{
			mInfo = info;
			if (SenderName != null)
			{
				SenderName.text = info.mSenderName;
			}
			if (ReceivedNum != null)
			{
				ReceivedNum.text = string.Empty + info.mReceivedInfo.mReceivedNum + "/" + info.mReceivedInfo.mTotalNum;
			}
			if (LuckyDogAmount != null)
			{
				LuckyDogAmount.text = string.Empty + info.mReceivedInfo.mLuckyDogAmount;
			}
			if (LuckyDogName != null)
			{
				LuckyDogName.text = info.mReceivedInfo.mLuckyDogName;
			}
			if (SenderAvatar != null)
			{
				UEUITools.SetSpriteName(SenderAvatar, UEPlayerUtil.GetHeadIcon(info.mReceivedInfo.mSenderProf, info.mReceivedInfo.mSenderGender));
			}
			if (RedPacketReceiverView != null)
			{
				RedPacketReceiverView.Init(info.mReceivedInfo.mReceiverList.Count, OnCreateScrollCell);
				RedPacketReceiverView.UpdateView();
			}
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgRedPacketReceiverCell dlgRedPacketReceiverCell = cell as DlgRedPacketReceiverCell;
		if (dlgRedPacketReceiverCell != null)
		{
			dlgRedPacketReceiverCell.Init(mInfo.mReceivedInfo.mReceiverList[index]);
		}
	}
}
