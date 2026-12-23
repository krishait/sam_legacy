internal class DlgRedPacketReceiverCell : DlgScrollCell
{
	public UILabel ReceiverName;

	public UILabel ReceivedAmount;

	public void Init(RedPacketSingleReceiverInfo info)
	{
		if (info != null)
		{
			ReceiverName.text = info.mReceiverName;
			ReceivedAmount.text = string.Empty + info.mReceivedAmount;
		}
	}
}
