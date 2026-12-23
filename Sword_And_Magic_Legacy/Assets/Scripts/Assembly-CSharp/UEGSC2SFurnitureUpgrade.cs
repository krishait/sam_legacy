using GNET.Common;

public class UEGSC2SFurnitureUpgrade : UEGSCmd
{
	public int dir;

	public int cellX;

	public int cellZ;

	public int statu;

	public uint gain_id;

	public uint config_id;

	public int previewId = -1;

	public int preindex;

	public UEGSC2SFurnitureUpgrade()
		: base(192)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(dir);
		octetsStreamLE.marshal(cellX);
		octetsStreamLE.marshal(cellZ);
		octetsStreamLE.marshal(statu);
		octetsStreamLE.marshal(gain_id);
		octetsStreamLE.marshal(config_id);
		octetsStreamLE.marshal(previewId);
		octetsStreamLE.marshal(preindex);
		return octetsStreamLE;
	}
}
