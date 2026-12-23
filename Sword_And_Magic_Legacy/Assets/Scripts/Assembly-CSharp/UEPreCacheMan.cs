using UEEngine;

public class UEPreCacheMan
{
	private static UEGamePreCacheMan mGamePreCacheMan;

	public static UEGamePreCacheMan GamePreCacheMan
	{
		get
		{
			if (mGamePreCacheMan == null)
			{
				mGamePreCacheMan = new UEGamePreCacheMan();
			}
			return mGamePreCacheMan;
		}
	}

	public static void PreLoadHostPlayerEffect()
	{
		if (UEScnPreCacheMan.NeedCache && UEEngineRoot.LoadFromBundle)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer == null)
			{
				UELogMan.LogError("preload host player effect error : hostplayer is null!");
			}
			else if (hostPlayer.PlayerEntity == null)
			{
				UELogMan.LogError("preload host player effect error : hostplayer PlayerEntity is not loaded!");
			}
			else
			{
				hostPlayer.PlayerEntity.PreLoadActionByBranch(hostPlayer.Branch, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.GAME_LIFE);
			}
		}
	}

	public static void PreCacheInGame(GAME_PRECACHE_DEFINE define)
	{
		if (UEScnPreCacheMan.NeedCache && UEEngineRoot.LoadFromBundle)
		{
			GamePreCacheMan.PreCache(define);
		}
	}

	public static bool IsSpecialMonster(int tid)
	{
		if (!UEScnPreCacheMan.NeedCache || !UEEngineRoot.LoadFromBundle)
		{
			return false;
		}
		return GamePreCacheMan.IsMonsterInLst(tid);
	}

	public static void ReleaseGamePreCache()
	{
		mGamePreCacheMan.Release();
	}
}
