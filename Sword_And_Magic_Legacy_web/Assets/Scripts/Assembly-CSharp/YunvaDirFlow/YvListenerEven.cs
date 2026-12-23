namespace YunvaDirFlow
{
	public enum YvListenerEven : uint
	{
		onYvDidStartServiceResp = 0u,
		onYvDidFailStartServiceResp = 1u,
		onYvDidStopServiceResp = 2u,
		onYvTimeFlowBalanceResp = 3u,
		onYvFlowStatusWarningResp = 4u,
		onYvDirFlowException = 5u,
		onYvDirFlowStatus = 6u
	}
}
