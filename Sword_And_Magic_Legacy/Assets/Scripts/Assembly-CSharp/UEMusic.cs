using UnityEngine;

public class UEMusic
{
	protected float mBeginTime;

	protected float mLastTime;

	public UEBackGroundMusicConf PlayingMusic { get; set; }

	public void Clear()
	{
		mLastTime = 0f;
		PlayingMusic = null;
	}

	public bool PlayMusic(MUSIC_DEF def)
	{
		UEBackGroundMusic config = UEXmlConfigMan.GetInstance().GetConfig<UEBackGroundMusic>(UEXmlConfigMan.ConfigType.BackGroundMusic);
		if (config == null)
		{
			return false;
		}
		UEBackGroundMusicConf instanceInfo = config.GetInstanceInfo((int)def);
		if (instanceInfo == null || instanceInfo == PlayingMusic)
		{
			return false;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return false;
		}
		PlayingMusic = instanceInfo;
		mBeginTime = Time.realtimeSinceStartup;
		mLastTime = PlayingMusic.EndTime;
		curWorld.PlayBackMusic(PlayingMusic.Path, PlayingMusic.TransSecond);
		return true;
	}

	public void StopMusic(MUSIC_DEF def = MUSIC_DEF.NONE)
	{
		if (PlayingMusic != null && (def == MUSIC_DEF.NONE || PlayingMusic.InstID == (int)def))
		{
			PlayDefaultMusic();
			Clear();
		}
	}

	public void PlayDefaultMusic()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(curWorld.InstanceID);
			if (instanceInfo != null)
			{
				float transsec = ((PlayingMusic == null) ? 0f : PlayingMusic.TransSecond);
				curWorld.PlayBackMusic(instanceInfo.BackMusic, transsec);
			}
		}
	}

	public void Tick(uint deltime)
	{
		if (PlayingMusic != null && !(mLastTime <= 0f))
		{
			float num = Time.realtimeSinceStartup - mBeginTime;
			if (num >= mLastTime)
			{
				PlayDefaultMusic();
				Clear();
			}
		}
	}
}
