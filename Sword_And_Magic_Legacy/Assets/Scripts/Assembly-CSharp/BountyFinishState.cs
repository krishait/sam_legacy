using GNET.Common;

public class BountyFinishState
{
	public uint taskID;

	public uint subTargetIndex;

	public uint quality;

	public void UnMarshal(OctetsStreamLE os)
	{
		taskID = os.unmarshal_uint();
		subTargetIndex = os.unmarshal_uint();
		quality = os.unmarshal_uint();
	}
}
