using GNET.Common;

public class UEGSC2SUIOpenEventNotify : UEGSCmd
{
	public int event_type;

	public int event_id;

	public float touch_pos_x;

	public float touch_pos_y;

	public UEGSC2SUIOpenEventNotify()
		: base(134)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(event_type);
		octetsStreamLE.marshal(event_id);
		octetsStreamLE.marshal(touch_pos_x);
		octetsStreamLE.marshal(touch_pos_y);
		return octetsStreamLE;
	}
}
