using System.Collections.Generic;

public class RedPacketReceivedInfo
{
	public byte mSenderProf;

	public byte mSenderGender;

	public string mLuckyDogName;

	public int mLuckyDogAmount;

	public int mReceivedNum;

	public int mTotalNum;

	public List<RedPacketSingleReceiverInfo> mReceiverList = new List<RedPacketSingleReceiverInfo>();
}
