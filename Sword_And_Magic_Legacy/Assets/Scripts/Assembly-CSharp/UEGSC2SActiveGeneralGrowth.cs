using GNET.Common;

// Claude: C2S 242 ACTIVE_GENERAL_GROWTH (Animus activation). Handled by the gsext server extension.
//   type 0 = deactivate, 1 = activate lib/pack, 2 = query own state, 3 = query state of target_id
public class UEGSC2SActiveGeneralGrowth : UEGSCmd
{
	public byte type;

	public int lib_id;

	public int pack_id;

	public long target_id;

	public UEGSC2SActiveGeneralGrowth()
		: base(242)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(type);
		octetsStreamLE.marshal(lib_id);
		octetsStreamLE.marshal(pack_id);
		octetsStreamLE.marshal(target_id);
		return octetsStreamLE;
	}
}
