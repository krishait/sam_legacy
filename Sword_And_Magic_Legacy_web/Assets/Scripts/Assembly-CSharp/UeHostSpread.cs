using GNET.Common;
using GNET.Rpcdata;

public class UeHostSpread
{
	public LongVector mOnline_member;

	public Spread mInfo;

	public void UpdateInfo(Spread info, LongVector online_member)
	{
		mInfo = info;
		mOnline_member = online_member;
	}

	public void BindSpreadCode(string code)
	{
		char[] array = code.ToCharArray();
		byte[] array2 = new byte[code.Length + 1];
		for (int i = 0; i < code.Length; i++)
		{
			if (!CommonUtility.IsLetterOrNum(array[i]))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GENERALIZE_NUM_INVALIDE"));
				return;
			}
			array2[i] = (byte)array[i];
		}
		array2[code.Length] = 0;
		UEC2SCmd.BindSpreadCode(array2);
	}

	public void RequestInfo()
	{
		UEC2SDlv.GetSpreadInfo();
	}

	public SpreadMember GetSpreadLeader()
	{
		if (mInfo != null)
		{
			return mInfo.leader;
		}
		return null;
	}

	public RpcDataVector<SpreadMember> GetFollowers()
	{
		if (mInfo != null)
		{
			return mInfo.followers;
		}
		return null;
	}

	public LongVector GetOnlineMember()
	{
		return mOnline_member;
	}
}
