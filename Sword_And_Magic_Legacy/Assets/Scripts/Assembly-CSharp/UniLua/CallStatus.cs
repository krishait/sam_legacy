namespace UniLua
{
	public enum CallStatus
	{
		CIST_NONE = 0,
		CIST_LUA = 1,
		CIST_HOOKED = 2,
		CIST_REENTRY = 4,
		CIST_YIELDED = 8,
		CIST_YPCALL = 0x10,
		CIST_STAT = 0x20,
		CIST_TAIL = 0x40
	}
}
