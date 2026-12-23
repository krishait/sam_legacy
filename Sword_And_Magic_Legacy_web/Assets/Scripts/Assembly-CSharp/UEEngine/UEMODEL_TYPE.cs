namespace UEEngine
{
	public enum UEMODEL_TYPE
	{
		[UEDisplayName("无")]
		NONE = 0,
		[UEDisplayName("骨骼")]
		SKELETON = 1,
		[UEDisplayName("蒙皮")]
		SKIN = 2,
		[UEDisplayName("挂件")]
		ATTACH = 3,
		[UEDisplayName("动画")]
		ANIMATION = 4,
		[UEDisplayName("动态凸包")]
		DYNCOV = 5,
		[UEDisplayName("实体")]
		ENTITY = 6,
		SKIN_LOAD = 7
	}
}
