public class UELeagueDef
{
	public const int LEAGUE_LEVEL_PRE = 0;

	public const int LEAGUE_LVL_FULL = 10;

	public const int LEAGUE_DATA_RELOAD_TIME_THRESHOLD = 60;

	public const int LEAGUE_DISMISS_BUFF = 1296000;

	public const int LEAGUE_REFERENCEE_NUM = 3;

	public const int LEAGUE_REPUTATION_MAX_COUNT = 4;

	public static int[,] LEAGUE_RIGTH_DICT = new int[21, 4]
	{
		{ 0, 5, 0, 0 },
		{ 1, 5, 2, 2 },
		{ 2, 5, 3, 3 },
		{ 3, 5, 3, 3 },
		{ 4, 5, 2, 2 },
		{ 5, 5, 4, 4 },
		{ 6, 5, 4, 4 },
		{ 7, 5, 3, 3 },
		{ 8, 5, 3, 3 },
		{ 9, 5, 2, 2 },
		{ 10, 5, 5, 5 },
		{ 11, 5, 3, 3 },
		{ 12, 5, 4, 4 },
		{ 13, 5, 3, 3 },
		{ 14, 5, 5, 5 },
		{ 15, 4, 0, 0 },
		{ 16, 5, 5, 5 },
		{ 17, 5, 4, 3 },
		{ 18, 5, 4, 3 },
		{ 19, 5, 4, 3 },
		{ 20, 4, 1, 1 }
	};

	public static int[] LEAGUE_RIGHT_MASK = new int[21]
	{
		1, 4, 8, 16, 32, 64, 128, 256, 512, 1024,
		16384, 32768, 131072, 2097152, 4194304, 8388608, 67108864, 134217728, 268435456, 536870912,
		1073741824
	};
}
