using GNET.Common;

public class UEGSS2CEquipData : UEGSCmd
{
	public ushort crc;

	public long idPlayer;

	public byte effectLvl;

	public uint weaponID;

	public UEGSS2CEquipData()
		: base(88)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		crc = os.unmarshal_ushort();
		idPlayer = os.unmarshal_long();
		effectLvl = os.unmarshal_byte();
		weaponID = os.unmarshal_uint();
	}
}
