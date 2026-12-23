using GNET.Common;

public class UEGSC2SOfflineRobot : UEGSCmd
{
	public enum SKILL_TYPE
	{
		ST_NORMAL = 0,
		ST_AOE = 1,
		ST_CONTROL = 2,
		ST_DEFENSE = 3,
		ST_SMASH = 4,
		ST_SERVANT = 5,
		ST_COUNT = 6
	}

	public byte skills_setting;

	public byte auto_resurrect;

	public byte auto_clear_fatigue;

	public UEGSC2SOfflineRobot()
		: base(91)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(skills_setting);
		octetsStreamLE.marshal(auto_resurrect);
		octetsStreamLE.marshal(auto_clear_fatigue);
		return octetsStreamLE;
	}
}
