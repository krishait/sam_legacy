namespace UniLua
{
	public enum ExpKind
	{
		VVOID = 0,
		VNIL = 1,
		VTRUE = 2,
		VFALSE = 3,
		VK = 4,
		VKNUM = 5,
		VNONRELOC = 6,
		VLOCAL = 7,
		VUPVAL = 8,
		VINDEXED = 9,
		VJMP = 10,
		VRELOCABLE = 11,
		VCALL = 12,
		VVARARG = 13
	}
}
