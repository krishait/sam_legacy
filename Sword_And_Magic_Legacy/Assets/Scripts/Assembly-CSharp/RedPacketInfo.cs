public class RedPacketInfo
{
	public bool mHasReceived;

	public uint mRedPacketID;

	public long mSenderID;

	public string mSenderName;

	public int mTotalAmout;

	public int mReceivedAmount;

	public RedPacketType mRedPacketType;

	public RedPacketReceivedInfo mReceivedInfo;

	public RedPacketInfo(uint RedPacketID, long SenderID, string SenderName, RedPacketType PacketType, int TotalAmount)
	{
		mHasReceived = false;
		mReceivedAmount = 0;
		mReceivedInfo = null;
		mRedPacketID = RedPacketID;
		mSenderID = SenderID;
		mSenderName = SenderName;
		mRedPacketType = PacketType;
		mTotalAmout = TotalAmount;
	}

	public bool HasReceived()
	{
		return mHasReceived;
	}

	public void AddReceiverInfo(RedPacketReceivedInfo ReceivedInfo)
	{
		mHasReceived = true;
		mReceivedInfo = ReceivedInfo;
	}
}
