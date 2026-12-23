using UnityEngine;

public class DlgApocalypseMazeCell : DlgGridCell
{
	public UISprite normalMapWorld_Sprite;

	public UISprite specialType_Sprite;

	public UISprite instancePass_Sprite;

	public UILabel normalMapWorldName_Label;

	private UEHostApocalypseMaze mApocalypseMan;

	private int mMazeGridIndex;

	private UEHostApocalypseMaze.MazeGridInfo mMazeGridInfo;

	private UECounter mRefreshCounter = new UECounter();

	private const uint mRefreshPeriod = 1000u;

	public override void OnInit()
	{
		base.OnInit();
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (mRefreshCounter.IncCounter(cnt))
		{
			mRefreshCounter.Reset();
			RefreshCell();
		}
	}

	public void RefreshCell()
	{
		UpdateMazeGridInfo();
	}

	public void SetMazeGridInfo(int mazeGridIndex)
	{
		SetCellEmpty();
		mApocalypseMan = UEGlobal.GetApocalypseMazeMan();
		mRefreshCounter.period = 1000u;
		mRefreshCounter.Reset();
		mMazeGridIndex = mazeGridIndex;
		UpdateMazeGridInfo();
	}

	private void UpdateMazeGridInfo()
	{
		if (mApocalypseMan != null && mApocalypseMan.curFloorInfo != null && mApocalypseMan.curFloorInfo.gridInfos.Count > mMazeGridIndex && mMazeGridIndex >= 0)
		{
			mMazeGridInfo = mApocalypseMan.curFloorInfo.gridInfos[mMazeGridIndex];
			UpdateCellUI();
		}
		else
		{
			SetCellEmpty();
		}
	}

	private void UpdateCellUI()
	{
		if (mMazeGridInfo != null && mApocalypseMan != null)
		{
			if (mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_CANNOT_GO)
			{
				if (normalMapWorld_Sprite != null)
				{
					normalMapWorld_Sprite.spriteName = string.Empty;
				}
				if (specialType_Sprite != null)
				{
					specialType_Sprite.spriteName = string.Empty;
				}
				if (instancePass_Sprite != null)
				{
					instancePass_Sprite.spriteName = string.Empty;
				}
				if (normalMapWorldName_Label != null)
				{
					normalMapWorldName_Label.text = string.Empty;
				}
				return;
			}
			if (mApocalypseMan.IsInPlayerCurrentPosition(mMazeGridIndex))
			{
				if (normalMapWorld_Sprite != null)
				{
					normalMapWorld_Sprite.spriteName = string.Empty;
				}
				if (specialType_Sprite != null)
				{
					specialType_Sprite.spriteName = string.Empty;
				}
				if (instancePass_Sprite != null)
				{
					instancePass_Sprite.spriteName = string.Empty;
				}
				if (mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_NORMAL || mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID)
				{
					if (normalMapWorldName_Label != null)
					{
						normalMapWorldName_Label.text = mApocalypseMan.GetMapWorldTypeName(mMazeGridInfo.worldType);
					}
				}
				else if (normalMapWorldName_Label != null)
				{
					normalMapWorldName_Label.text = mApocalypseMan.GetSpeicalGridTypeName(mMazeGridInfo.gridType);
				}
				return;
			}
			if (mMazeGridInfo.isPass)
			{
				if (normalMapWorld_Sprite != null)
				{
					normalMapWorld_Sprite.spriteName = string.Empty;
				}
				if (specialType_Sprite != null)
				{
					specialType_Sprite.spriteName = string.Empty;
				}
				if (instancePass_Sprite != null)
				{
					UEUITools.SetSpriteName(instancePass_Sprite, mApocalypseMan.GetGridPassIconPath());
				}
				if (mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_NORMAL || mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID)
				{
					if (normalMapWorldName_Label != null)
					{
						normalMapWorldName_Label.text = mApocalypseMan.GetMapWorldTypeName(mMazeGridInfo.worldType);
					}
				}
				else if (normalMapWorldName_Label != null)
				{
					normalMapWorldName_Label.text = mApocalypseMan.GetSpeicalGridTypeName(mMazeGridInfo.gridType);
				}
				return;
			}
			if (instancePass_Sprite != null)
			{
				instancePass_Sprite.spriteName = string.Empty;
			}
			if (mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_NORMAL || mMazeGridInfo.gridType == UEHostApocalypseMaze.MAP_GRID_TYPE.APOCALYPSE_MAZE_INVALID)
			{
				if (specialType_Sprite != null)
				{
					specialType_Sprite.spriteName = string.Empty;
				}
				if (normalMapWorld_Sprite != null)
				{
					string mapWorldIconPath = mApocalypseMan.GetMapWorldIconPath(mMazeGridInfo.worldType);
					UEUITools.SetSpriteName(normalMapWorld_Sprite, mapWorldIconPath);
				}
				if (normalMapWorldName_Label != null)
				{
					normalMapWorldName_Label.text = mApocalypseMan.GetMapWorldTypeName(mMazeGridInfo.worldType);
				}
			}
			else
			{
				if (normalMapWorld_Sprite != null)
				{
					normalMapWorld_Sprite.spriteName = string.Empty;
				}
				if (specialType_Sprite != null)
				{
					string specialGridIconPath = mApocalypseMan.GetSpecialGridIconPath(mMazeGridInfo.gridType, mMazeGridInfo.specialEventTid);
					UEUITools.SetSpriteName(specialType_Sprite, specialGridIconPath);
				}
				if (normalMapWorldName_Label != null)
				{
					normalMapWorldName_Label.text = mApocalypseMan.GetSpeicalGridTypeName(mMazeGridInfo.gridType);
				}
			}
		}
		else
		{
			SetCellEmpty();
		}
	}

	private void SetCellEmpty()
	{
		if (normalMapWorld_Sprite != null)
		{
			normalMapWorld_Sprite.spriteName = string.Empty;
		}
		if (specialType_Sprite != null)
		{
			specialType_Sprite.spriteName = string.Empty;
		}
		if (instancePass_Sprite != null)
		{
			instancePass_Sprite.spriteName = string.Empty;
		}
		if (normalMapWorldName_Label != null)
		{
			normalMapWorldName_Label.text = string.Empty;
		}
	}
}
