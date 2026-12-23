using GNET.Common;

public class NotifySlotSetNum
{
	public uint slotID;

	public uint slotNum;

	public void UnMarshal(OctetsStreamLE os)
	{
		slotID = os.unmarshal_uint();
		slotNum = os.unmarshal_uint();
	}
}
