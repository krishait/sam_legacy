using GNET.Common;

public class NPCInfoChange2
{
	public long nid;

	public long ownerExclusive;

	public long teamExclusive;

	public byte incombat;

	public long portrait_roleId;

	public ulong state;

	public void UnMarshal(OctetsStreamLE os)
	{
		nid = os.unmarshal_long();
		ownerExclusive = os.unmarshal_long();
		teamExclusive = os.unmarshal_long();
		incombat = os.unmarshal_byte();
		portrait_roleId = os.unmarshal_long();
		state = os.unmarshal_ulong();
	}
}
