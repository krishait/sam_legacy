using GNET.Common;

public class UEGSC2SLearnSkill : UEGSCmd
{
	public ushort skill_id;

	public byte is_unLock;

	public byte is_useContribute;

	public UEGSC2SLearnSkill()
		: base(50)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skill_id);
		octetsStreamLE.marshal(is_unLock);
		octetsStreamLE.marshal(is_useContribute);
		return octetsStreamLE;
	}
}
