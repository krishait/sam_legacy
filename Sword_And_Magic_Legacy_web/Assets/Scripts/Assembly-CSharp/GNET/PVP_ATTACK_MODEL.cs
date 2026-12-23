namespace GNET
{
	public class PVP_ATTACK_MODEL
	{
		public static readonly sbyte PVPMODEL_JUSTICE = (sbyte)(~(PVP_MASK.PVPMASK_WHITE | PVP_MASK.PVPMASK_TEAM | PVP_MASK.PVPMASK_LEAGUE));

		public static readonly sbyte PVPMODEL_CONSORTIA = (sbyte)(~(PVP_MASK.PVPMASK_TEAM | PVP_MASK.PVPMASK_LEAGUE));
	}
}
