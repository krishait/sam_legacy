using UEPlayerDef;
using UnityEngine;

public class DlgInstanceTime : DlgChild
{
	public enum DUNGEON_STATE
	{
		NORMAL = 0,
		DUNGEON_SUCCESS = 1
	}

	public enum INSTANCE_TYPE
	{
		DUNGEON = 0,
		ARENA = 1,
		INVADER = 2,
		LEAGUE_WAR = 3,
		BATTLE = 4,
		ARENA3V3 = 5,
		CHAOSWAR = 6,
		HOME_HOUSE = 7,
		TOWER = 8,
		CHAOSMAZE = 9,
		PLAYERTRANSFORM = 10,
		APOCALYPSE_MAZE = 11
	}

	public UIPlayTween _OpenTween;

	public UIPlayTween[] _passTween;

	public int _warningTime;

	public int _dyingWaringTime;

	public UIPlayTween[] _tween2;

	public UIPlayTween[] _tween3;

	private UIPlayTween[][] _tweens = new UIPlayTween[2][];

	public GameObject _dungeonGrade;

	public UISlider _clearanceSlider;

	public DlgButton _exitInstanceBtn;

	public UILabel _timeLabel;

	public UILabel _arenaleftTime;

	public UISlider[] _slider;

	public UILabel[] _starname;

	public UILabel[] _starvalue;

	public int DamageRatioLimit;

	private DYNAMIC_INSTANCE_CONFIG.EvaEntry[] ConfigEvaEntry = new DYNAMIC_INSTANCE_CONFIG.EvaEntry[2];

	public UIScrollBar[] _scrollbars;

	public UISprite[] _scrollForegrounds;

	public float UsedTime;

	public float LastLimit;

	public float GradeLimit;

	public int RealDamageRatio;

	private int preDamageRatio;

	public bool IsGradeCounting;

	private int[] groupid = new int[2];

	private const int newid = 62;

	public int pvpCntNotifyAniGroupId = 41;

	public int pvpCntResetAniGroupId = 42;

	protected DUNGEON_STATE mState;

	protected INSTANCE_TYPE mType;

	protected int mTempID;

	protected int second;

	protected int gradeSecond;

	private bool needTickSevereTime;

	private bool PlayedPassWarning;

	private bool PlayedFastWarning;

	private bool PlayedArenaWarning;

	public bool DungeonOpened;

	private int mLastToStringGradeSecond = -1;

	private int mLastToStringSecond = -1;

	public GameObject[] tweener2 = new GameObject[2];

	public GameObject[] tweener3 = new GameObject[2];

	private GameObject[][] tweeners = new GameObject[2][];

	public int BuffTimes { get; set; }

	public int SevereTimeLimit { get; set; }

	public override void OnInit()
	{
		base.OnInit();
		if (_exitInstanceBtn != null)
		{
			_exitInstanceBtn.SetOnClickCallback(ExitInstanceBtnOnClick);
		}
		_timeLabel.text = string.Empty;
		needTickSevereTime = true;
		PlayedPassWarning = false;
		PlayedFastWarning = false;
		DungeonOpened = false;
		PlayedArenaWarning = false;
		if (_tweens == null)
		{
			_tweens = new UIPlayTween[2][];
		}
		_tweens[0] = _tween2;
		_tweens[1] = _tween3;
		if (tweeners == null)
		{
			tweeners = new GameObject[2][];
		}
		tweeners[0] = tweener2;
		tweeners[1] = tweener3;
		if (ConfigEvaEntry == null)
		{
			ConfigEvaEntry = new DYNAMIC_INSTANCE_CONFIG.EvaEntry[2];
		}
		for (int i = 0; i < ConfigEvaEntry.Length; i++)
		{
			ConfigEvaEntry[i] = new DYNAMIC_INSTANCE_CONFIG.EvaEntry();
		}
		RealDamageRatio = 0;
		if (_scrollbars != null)
		{
			for (int j = 0; j < _scrollbars.Length; j++)
			{
				if (_scrollbars[j] != null)
				{
					_scrollbars[j].gameObject.SetActive(false);
				}
			}
		}
		if (_scrollForegrounds != null)
		{
			for (int k = 0; k < _scrollForegrounds.Length; k++)
			{
				if (_scrollForegrounds[k] != null)
				{
					_scrollForegrounds[k].gameObject.SetActive(false);
				}
			}
		}
		if (groupid == null)
		{
			groupid = new int[2];
		}
		if (CheckCrossArrayIsValid(_tweens, 0, 2))
		{
			groupid[0] = _tweens[0][2].tweenGroup;
		}
		if (CheckCrossArrayIsValid(_tweens, 1, 2))
		{
			groupid[1] = _tweens[1][2].tweenGroup;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (UEGlobal.GetDungeon() == null || DungeonOpened)
		{
			return;
		}
		switch (UEGlobal.GetDungeon().GetDungeonType())
		{
		case UEDungeon.DUNGEON_TYPE.SINGLE:
		case UEDungeon.DUNGEON_TYPE.TEAM:
			SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.DUNGEON);
			DungeonOpened = true;
			if (UEGlobal.GetDungeon().is_dyingTween_First_Play && UEGlobal.GetDungeon().is_FastTween_First_Play)
			{
				_OpenTween.ResetTween(true);
				_OpenTween.Play(true);
				ShowDyingTimes();
				UpdateDamageRatio(RealDamageRatio);
			}
			else
			{
				_OpenTween.ResetTween(false);
				ShowDyingTimes();
				UpdateDamageRatio(RealDamageRatio);
			}
			break;
		case UEDungeon.DUNGEON_TYPE.PVP:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.ARENA);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		case UEDungeon.DUNGEON_TYPE.TOWER:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.TOWER);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		case UEDungeon.DUNGEON_TYPE.ARENA3V3:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.ARENA3V3);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		case UEDungeon.DUNGEON_TYPE.BATTLE:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.BATTLE);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		case UEDungeon.DUNGEON_TYPE.CHAOS_WAR:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.CHAOSWAR);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		case UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.PLAYERTRANSFORM);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		case UEDungeon.DUNGEON_TYPE.HOME_HOUSE:
			SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.HOME_HOUSE);
			DungeonOpened = true;
			break;
		case UEDungeon.DUNGEON_TYPE.APOCALYPSE_MAZE:
			if (UEGlobal.GetDungeon().CountDownTime != 0)
			{
				SetInstanceInfo((int)UEGlobal.GetDungeon().CurTemplID, UEGlobal.GetDungeon().CountDownTime, UEGlobal.GetDungeon().DyingTimes, INSTANCE_TYPE.APOCALYPSE_MAZE);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		default:
			if (UEPlayerUtil.IsHostInChaosMazeMap())
			{
				SetSpecialInfo(0, 0u, 0u, INSTANCE_TYPE.CHAOSMAZE);
				DungeonOpened = true;
			}
			else
			{
				Hide();
			}
			break;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		mTempID = 0;
		DungeonOpened = false;
	}

	protected override void Tick()
	{
		if (UEGlobal.GetDungeon() == null || mState == DUNGEON_STATE.DUNGEON_SUCCESS || mState != DUNGEON_STATE.NORMAL)
		{
			return;
		}
		UsedTime = UEGlobal.GetDungeon().UsedTime;
		switch (mType)
		{
		case INSTANCE_TYPE.DUNGEON:
		{
			int num2 = FindStarIndex(DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_TIME_LIMIT);
			if (num2 >= 0 && num2 < _tweens.Length)
			{
				if (IsGradeCounting && UsedTime >= GradeLimit)
				{
					if (UEGlobal.GetDungeon().is_FastTween_First_Play)
					{
						if (CheckCrossArrayIsValid(_tweens, num2, 2) && CheckCrossArrayIsValid(_tweens, num2, 1))
						{
							_tweens[num2][2].StopAll();
							_tweens[num2][1].ResetTween(true);
							_tweens[num2][1].Play(true);
						}
						if (CheckArrayIsValid(_starvalue, num2))
						{
							_starvalue[num2].text = "00:00";
						}
						if (CheckArrayIsValid(_slider, num2))
						{
							_slider[num2].value = 0f;
						}
						IsGradeCounting = false;
						UEGlobal.GetDungeon().is_FastTween_First_Play = false;
					}
					else if (CheckCrossArrayIsValid(_tweens, num2, 1))
					{
						_tweens[num2][1].ResetTween(false);
					}
				}
				else
				{
					if (UsedTime + (float)_warningTime >= GradeLimit && !PlayedFastWarning)
					{
						if (UsedTime < GradeLimit)
						{
							if (CheckCrossArrayIsValid(_tweens, num2, 2))
							{
								_tweens[num2][2].ResetTween(true);
								_tweens[num2][2].Play(true);
							}
							PlayedFastWarning = true;
						}
					}
					else if (UsedTime >= GradeLimit && CheckCrossArrayIsValid(_tweens, num2, 1))
					{
						_tweens[num2][1].ResetTween(false);
					}
					int num3 = (int)(GradeLimit - UsedTime);
					if (num3 != gradeSecond)
					{
						gradeSecond = num3;
						UpdateGradeTime();
					}
				}
			}
			if (!(UsedTime >= LastLimit))
			{
				if (UsedTime + (float)_warningTime >= LastLimit && !PlayedPassWarning)
				{
					_passTween[2].ResetTween(true);
					_passTween[2].Play(true);
					PlayedPassWarning = true;
				}
				int num4 = (int)(LastLimit - UsedTime);
				if (num4 != second)
				{
					second = num4;
					UpdateSecTime();
				}
			}
			break;
		}
		case INSTANCE_TYPE.ARENA:
		case INSTANCE_TYPE.BATTLE:
		case INSTANCE_TYPE.ARENA3V3:
		case INSTANCE_TYPE.CHAOSWAR:
		case INSTANCE_TYPE.TOWER:
		case INSTANCE_TYPE.CHAOSMAZE:
		case INSTANCE_TYPE.PLAYERTRANSFORM:
		case INSTANCE_TYPE.APOCALYPSE_MAZE:
		{
			second = (int)UEGlobal.GetDungeon().CountDownTime;
			int num = (int)((float)second - UsedTime);
			if (!PlayedArenaWarning && num <= 10)
			{
				UEUITools.PlayTween(base.gameObject, pvpCntNotifyAniGroupId);
				PlayedArenaWarning = true;
			}
			string text = UIUtility.TimeToString(num);
			_arenaleftTime.text = text;
			if (num <= 0)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(false);
				mState = DUNGEON_STATE.DUNGEON_SUCCESS;
			}
			break;
		}
		case INSTANCE_TYPE.INVADER:
		case INSTANCE_TYPE.LEAGUE_WAR:
		case INSTANCE_TYPE.HOME_HOUSE:
			break;
		}
	}

	private void UpdateGradeTime()
	{
		if (mLastToStringGradeSecond == gradeSecond)
		{
			return;
		}
		int num = FindStarIndex(DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_TIME_LIMIT);
		if (num >= 0 && num < _tweens.Length)
		{
			mLastToStringGradeSecond = gradeSecond;
			string text = UIUtility.TimeToString(gradeSecond);
			if (CheckArrayIsValid(_starvalue, num))
			{
				_starvalue[num].text = text;
			}
			if (CheckArrayIsValid(_slider, num) && GradeLimit != 0f)
			{
				_slider[num].value = (GradeLimit - UsedTime) / GradeLimit;
			}
		}
	}

	private void UpdateSecTime()
	{
		if (mLastToStringSecond != second)
		{
			mLastToStringSecond = second;
			string text = UIUtility.TimeToString(second);
			_timeLabel.text = text;
			if (LastLimit - UsedTime <= 0f)
			{
				_clearanceSlider.value = 0f;
			}
			else
			{
				_clearanceSlider.value = (LastLimit - UsedTime) / LastLimit;
			}
		}
	}

	public void SetInstanceInfo(int tempID, uint period, uint curDyingTime, INSTANCE_TYPE instType)
	{
		PlayedFastWarning = false;
		if (tempID == mTempID)
		{
			return;
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConfig = UEDataUtil.GetDungeonConfig((uint)tempID);
		if (_scrollbars != null)
		{
			for (int i = 0; i < _scrollbars.Length; i++)
			{
				if (_scrollbars[i] != null)
				{
					_scrollbars[i].gameObject.SetActive(false);
				}
			}
		}
		if (_scrollForegrounds != null)
		{
			for (int j = 0; j < _scrollForegrounds.Length; j++)
			{
				if (_scrollForegrounds[j] != null)
				{
					_scrollForegrounds[j].gameObject.SetActive(false);
				}
			}
		}
		if (dungeonConfig != null)
		{
			for (int k = 0; k < dungeonConfig.eva_entry.Length; k++)
			{
				ConfigEvaEntry[k].eva_type = dungeonConfig.eva_entry[k].eva_type;
				ConfigEvaEntry[k].eva_param = dungeonConfig.eva_entry[k].eva_param;
				switch ((DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType)dungeonConfig.eva_entry[k].eva_type)
				{
				case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_DYING_TIMES:
					if (CheckCrossArrayIsValid(_tweens, k, 2))
					{
						if (CheckCrossArrayIsValid(tweeners, k, 0))
						{
							SetTargetTweenerToStyle(tweeners[k][0], _tweens[k][2].tweenGroup, UITweener.Style.Once);
						}
						if (CheckCrossArrayIsValid(tweeners, k, 1))
						{
							ChangeGOTweenerGroupID(tweeners[k][1], groupid[k], 62, false);
						}
						if (CheckCrossArrayIsValid(tweeners, k, 2))
						{
							ChangeGOTweenerGroupID(tweeners[k][2], groupid[k], 62, false);
						}
						groupid[k] = 62;
					}
					SevereTimeLimit = dungeonConfig.eva_entry[k].eva_param;
					BuffTimes = SevereTimeLimit - (int)curDyingTime;
					needTickSevereTime = true;
					if (CheckArrayIsValid(_starname, k))
					{
						_starname[k].text = UEGlobal.GetString("STAR_DYINGLIMIT");
					}
					if (CheckArrayIsValid(_starvalue, k))
					{
						_starvalue[k].text = string.Format(UEGlobal.GetString("SEVERE_TIME"), Mathf.Max(BuffTimes - 1, 0));
					}
					if (CheckArrayIsValid(_slider, k))
					{
						_slider[k].value = ((SevereTimeLimit != 0) ? ((float)BuffTimes / (float)SevereTimeLimit) : 0f);
					}
					break;
				case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_HURT:
				{
					if (CheckCrossArrayIsValid(_tweens, k, 2))
					{
						if (CheckCrossArrayIsValid(tweeners, k, 0))
						{
							SetTargetTweenerToStyle(tweeners[k][0], _tweens[k][2].tweenGroup, UITweener.Style.Once);
						}
						if (CheckCrossArrayIsValid(tweeners, k, 1))
						{
							ChangeGOTweenerGroupID(tweeners[k][1], groupid[k], 62, false);
						}
						if (CheckCrossArrayIsValid(tweeners, k, 2))
						{
							ChangeGOTweenerGroupID(tweeners[k][2], groupid[k], 62, false);
						}
						groupid[k] = 62;
					}
					DamageRatioLimit = dungeonConfig.eva_entry[k].eva_param;
					if (UEGlobal.GetDungeon() != null)
					{
						RealDamageRatio = UEGlobal.GetDungeon().RealDamageRatio;
					}
					else
					{
						RealDamageRatio = 0;
					}
					preDamageRatio = RealDamageRatio;
					if (CheckArrayIsValid(_starname, k))
					{
						_starname[k].text = UEGlobal.GetString("STAR_DAMAGERATIO");
					}
					if (CheckArrayIsValid(_starvalue, k))
					{
						_starvalue[k].text = string.Format(UEGlobal.GetString("DAMAGE_RATIO"), RealDamageRatio);
					}
					int num = 10;
					if (CheckArrayIsValid(_slider, k))
					{
						_slider[k].value = 0f;
						if (_slider[k].foregroundWidget != null)
						{
							num = _slider[k].foregroundWidget.depth;
						}
					}
					if (CheckArrayIsValid(_scrollbars, k))
					{
						_scrollbars[k].gameObject.SetActive(true);
						_scrollbars[k].value = (float)DamageRatioLimit / 100f;
					}
					if (CheckArrayIsValid(_scrollForegrounds, k))
					{
						_scrollForegrounds[k].gameObject.SetActive(true);
						_scrollForegrounds[k].depth = num + 2;
					}
					break;
				}
				case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_TIME_LIMIT:
					if (CheckCrossArrayIsValid(_tweens, k, 2))
					{
						if (CheckCrossArrayIsValid(tweeners, k, 0))
						{
							SetTargetTweenerToStyle(tweeners[k][0], _tweens[k][2].tweenGroup, UITweener.Style.Loop);
						}
						if (CheckCrossArrayIsValid(tweeners, k, 1))
						{
							ChangeGOTweenerGroupID(tweeners[k][1], groupid[k], _tweens[k][2].tweenGroup, false);
							SetTargetTweenerToStyle(tweeners[k][1], _tweens[k][2].tweenGroup, UITweener.Style.PingPong);
						}
						if (CheckCrossArrayIsValid(tweeners, k, 2))
						{
							ChangeGOTweenerGroupID(tweeners[k][2], groupid[k], _tweens[k][2].tweenGroup, false);
							SetTargetTweenerToStyle(tweeners[k][2], _tweens[k][2].tweenGroup, UITweener.Style.PingPong);
						}
						groupid[k] = _tweens[k][2].tweenGroup;
					}
					GradeLimit = dungeonConfig.eva_entry[k].eva_param;
					IsGradeCounting = true;
					if (CheckArrayIsValid(_starname, k))
					{
						_starname[k].text = UEGlobal.GetString("STAR_TIMELIMIT");
					}
					break;
				}
			}
			LastLimit = dungeonConfig.last_seconds;
			mType = instType;
			mState = DUNGEON_STATE.NORMAL;
			second = (int)period;
			gradeSecond = 0;
			if (mType == INSTANCE_TYPE.DUNGEON)
			{
				_dungeonGrade.SetActive(true);
				if (dungeonConfig.eva_entry[0].eva_param == 0 && dungeonConfig.eva_entry[1].eva_param == 0)
				{
					if (CheckArrayIsValid(_slider, 0))
					{
						_slider[0].gameObject.SetActive(false);
					}
					if (CheckArrayIsValid(_slider, 1))
					{
						_slider[1].gameObject.SetActive(false);
					}
				}
				else
				{
					if (CheckArrayIsValid(_slider, 0))
					{
						_slider[0].gameObject.SetActive(true);
					}
					if (CheckArrayIsValid(_slider, 1))
					{
						_slider[1].gameObject.SetActive(true);
					}
				}
			}
			else
			{
				_dungeonGrade.SetActive(false);
			}
			UEUITools.ResetTween(base.gameObject, pvpCntNotifyAniGroupId, true);
			UEUITools.ResetTween(base.gameObject, pvpCntResetAniGroupId, true);
			mTempID = tempID;
			if (mType == INSTANCE_TYPE.ARENA || mType == INSTANCE_TYPE.ARENA3V3)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(true);
				_exitInstanceBtn.Show(false);
				UEUITools.PlayTween(base.gameObject, 1);
				PlayedArenaWarning = false;
			}
			else if (mType == INSTANCE_TYPE.BATTLE)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(true);
				_exitInstanceBtn.Show(true);
			}
			else if (mType == INSTANCE_TYPE.CHAOSWAR)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(true);
				_exitInstanceBtn.Show(false);
			}
			else if (mType == INSTANCE_TYPE.PLAYERTRANSFORM)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(true);
				_exitInstanceBtn.Show(true);
			}
			else if (mType == INSTANCE_TYPE.TOWER)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(true);
				_exitInstanceBtn.Show(true);
				UEUITools.PlayTween(base.gameObject, 1);
				PlayedArenaWarning = false;
			}
			else if (mType == INSTANCE_TYPE.APOCALYPSE_MAZE)
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(true);
				_exitInstanceBtn.Show(false);
			}
			else
			{
				_arenaleftTime.transform.parent.gameObject.SetActive(false);
				_exitInstanceBtn.Show(true);
			}
			_passTween[1].StopAll();
			_passTween[2].StopAll();
			_passTween[1].ResetTween(true, true);
			_passTween[2].ResetTween(false, true);
			if (_tweens == null)
			{
				return;
			}
			for (int l = 0; l < _tweens.GetLength(0); l++)
			{
				if (CheckCrossArrayIsValid(_tweens, l, 1))
				{
					_tweens[l][1].StopAll();
					_tweens[l][1].ResetTween(true, true);
				}
				if (CheckCrossArrayIsValid(_tweens, l, 2))
				{
					_tweens[l][2].StopAll();
					_tweens[l][2].ResetTween(false, true);
				}
			}
		}
		else
		{
			Hide();
		}
	}

	public void SetSpecialInfo(int tempID, uint period, uint curDyingTime, INSTANCE_TYPE instType)
	{
		PlayedFastWarning = false;
		if (_scrollbars != null)
		{
			for (int i = 0; i < _scrollbars.Length; i++)
			{
				if (_scrollbars[i] != null)
				{
					_scrollbars[i].gameObject.SetActive(false);
				}
			}
		}
		if (_scrollForegrounds != null)
		{
			for (int j = 0; j < _scrollForegrounds.Length; j++)
			{
				if (_scrollForegrounds[j] != null)
				{
					_scrollForegrounds[j].gameObject.SetActive(false);
				}
			}
		}
		mType = instType;
		mState = DUNGEON_STATE.NORMAL;
		_dungeonGrade.SetActive(false);
		UEUITools.ResetTween(base.gameObject, pvpCntNotifyAniGroupId, true);
		UEUITools.ResetTween(base.gameObject, pvpCntResetAniGroupId, true);
		if (mType == INSTANCE_TYPE.CHAOSMAZE)
		{
			_arenaleftTime.transform.parent.gameObject.SetActive(true);
			_exitInstanceBtn.Show(true);
		}
		else
		{
			_arenaleftTime.transform.parent.gameObject.SetActive(false);
			_exitInstanceBtn.Show(true);
		}
		_passTween[1].StopAll();
		_passTween[2].StopAll();
		_passTween[1].ResetTween(true, true);
		_passTween[2].ResetTween(false, true);
		if (_tweens == null)
		{
			return;
		}
		for (int k = 0; k < _tweens.GetLength(0); k++)
		{
			if (CheckCrossArrayIsValid(_tweens, k, 1))
			{
				_tweens[k][1].StopAll();
				_tweens[k][1].ResetTween(true, true);
			}
			if (CheckCrossArrayIsValid(_tweens, k, 2))
			{
				_tweens[k][2].StopAll();
				_tweens[k][2].ResetTween(false, true);
			}
		}
	}

	public void DyingTimeInc()
	{
		if (UEGlobal.GetDungeon() != null && needTickSevereTime)
		{
			BuffTimes--;
			UEGlobal.GetDungeon().DyingTimes++;
			ShowDyingTimes();
		}
	}

	public void ShowDyingTimes()
	{
		if (UEGlobal.GetDungeon() == null)
		{
			return;
		}
		int num = FindStarIndex(DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_DYING_TIMES);
		if (num < 0 || num >= _tweens.Length)
		{
			return;
		}
		if (CheckArrayIsValid(_starvalue, num))
		{
			_starvalue[num].text = string.Format(UEGlobal.GetString("SEVERE_TIME"), Mathf.Max(BuffTimes - 1, 0));
		}
		if (CheckArrayIsValid(_slider, num))
		{
			_slider[num].value = (float)BuffTimes / (float)SevereTimeLimit;
		}
		if (BuffTimes > 0)
		{
			if (BuffTimes == _dyingWaringTime)
			{
				_OpenTween.ResetTween(false);
				_OpenTween.StopAll();
				if (CheckCrossArrayIsValid(_tweens, num, 2))
				{
					_tweens[num][2].ResetTween(true);
					_tweens[num][2].Play(true);
				}
			}
		}
		else if (UEGlobal.GetDungeon().is_dyingTween_First_Play)
		{
			if (CheckArrayIsValid(_slider, num))
			{
				_slider[num].value = 0f;
			}
			if (CheckCrossArrayIsValid(_tweens, num, 1))
			{
				_tweens[num][1].ResetTween(true);
				_tweens[num][1].Play(true);
			}
			if (CheckCrossArrayIsValid(_tweens, num, 2))
			{
				_tweens[num][2].StopAll();
			}
			needTickSevereTime = false;
			UEGlobal.GetDungeon().is_dyingTween_First_Play = false;
		}
		else
		{
			if (CheckCrossArrayIsValid(_tweens, num, 1))
			{
				_tweens[num][1].StopAll();
				_tweens[num][1].ResetTween(false);
			}
			if (CheckCrossArrayIsValid(_tweens, num, 2))
			{
				_tweens[num][2].StopAll();
			}
		}
	}

	public void FastTimeout()
	{
	}

	public void ExitInstanceBtnOnClick()
	{
		if (mType == INSTANCE_TYPE.BATTLE)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("BATTLE_EXIT_TIP"), UEGlobal.GetString("EXIT_DUNGEON_TITLE"), RealExitInstanceOnClick);
		}
		else if (mType == INSTANCE_TYPE.PLAYERTRANSFORM)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("PLAYER_TRANSFORM_EXIT_TIP"), string.Empty, RealExitInstanceOnClick);
		}
		else if (mType == INSTANCE_TYPE.HOME_HOUSE)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				if (hostPlayer.BindMode == BIND_MODE.BIND_HUG || hostPlayer.BindMode == BIND_MODE.BIND_HUGGED)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_CANNOT_LEAVE_BIND"));
				}
				else
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("HOME_EXIT_DES"), string.Empty, RealExitInstanceOnClick);
				}
			}
		}
		else if (mType == INSTANCE_TYPE.CHAOSMAZE || UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("CHAOSMAZE_EXIT_DES"), string.Empty, RealExitChaosMazeOnClick);
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("EXIT_DUNGEON_DES"), UEGlobal.GetString("EXIT_DUNGEON_TITLE"), RealExitInstanceOnClick);
		}
	}

	private void RealExitInstanceOnClick(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.CmdLeaveInstance();
			UEGlobal.GetUIMan().CloseDialog<DlgInstanceResult>();
		}
	}

	private void RealExitChaosMazeOnClick(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.ChaosMazeLeave();
		}
	}

	private int FindStarIndex(DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType inputtype)
	{
		if (ConfigEvaEntry == null)
		{
			return -1;
		}
		if (ConfigEvaEntry.Length == 0)
		{
			return -1;
		}
		for (int i = 0; i < ConfigEvaEntry.Length; i++)
		{
			if (ConfigEvaEntry[i].eva_type == (int)inputtype)
			{
				return i;
			}
		}
		return -1;
	}

	public void ShowResult()
	{
		for (int i = 0; i < ConfigEvaEntry.Length; i++)
		{
			switch ((DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType)ConfigEvaEntry[i].eva_type)
			{
			case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_DYING_TIMES:
				if (BuffTimes >= 0 && CheckCrossArrayIsValid(_tweens, i, 0))
				{
					_tweens[i][0].ResetTween(true);
					_tweens[i][0].Play(true);
				}
				break;
			case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_HURT:
				if (RealDamageRatio >= DamageRatioLimit && CheckCrossArrayIsValid(_tweens, i, 0))
				{
					_tweens[i][0].ResetTween(true);
					_tweens[i][0].Play(true);
				}
				break;
			case DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_TIME_LIMIT:
				if (UsedTime <= GradeLimit && CheckCrossArrayIsValid(_tweens, i, 0))
				{
					_tweens[i][0].ResetTween(true);
					_tweens[i][0].Play(true);
				}
				break;
			}
		}
	}

	public void UpdateDamageRatio(int newratio)
	{
		int num = FindStarIndex(DYNAMIC_INSTANCE_CONFIG.InstanceStarEvaType.INSTANCE_STAR_EVA_HURT);
		if (num < 0 || num >= _tweens.Length)
		{
			return;
		}
		preDamageRatio = RealDamageRatio;
		RealDamageRatio = newratio;
		if (CheckArrayIsValid(_slider, num))
		{
			_slider[num].value = (float)newratio / 100f;
		}
		if (CheckArrayIsValid(_starvalue, num))
		{
			_starvalue[num].text = string.Format(UEGlobal.GetString("DAMAGE_RATIO"), newratio);
		}
		if (RealDamageRatio < DamageRatioLimit)
		{
			if (preDamageRatio >= DamageRatioLimit)
			{
				if (CheckCrossArrayIsValid(_tweens, num, 1))
				{
					_tweens[num][1].ResetTween(true);
					_tweens[num][1].Play(true);
				}
			}
			else if (CheckCrossArrayIsValid(_tweens, num, 1))
			{
				_tweens[num][1].ResetTween(false);
			}
		}
		else if (RealDamageRatio >= DamageRatioLimit && CheckCrossArrayIsValid(_tweens, num, 1))
		{
			_tweens[num][1].StopAll();
			_tweens[num][1].ResetTween(true);
		}
	}

	private void SetTargetTweenerToStyle(GameObject go, int groupid, UITweener.Style style)
	{
		if (go == null)
		{
			return;
		}
		UITweener[] componentsInChildren = go.GetComponentsInChildren<UITweener>(true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tweenGroup == groupid)
			{
				componentsInChildren[i].style = style;
			}
		}
	}

	private bool CheckCrossArrayIsValid<T>(T[][] inputarray, int index1, int index2)
	{
		if (inputarray == null)
		{
			return false;
		}
		if (index1 < 0 || inputarray.Length <= index1)
		{
			return false;
		}
		if (inputarray[index1] == null)
		{
			return false;
		}
		if (index2 < 0 || inputarray[index1].Length <= index2)
		{
			return false;
		}
		if (inputarray[index1][index2] == null)
		{
			return false;
		}
		return true;
	}

	private bool CheckArrayIsValid<T>(T[] inputarray, int index)
	{
		if (inputarray == null)
		{
			return false;
		}
		if (index < 0)
		{
			return false;
		}
		if (inputarray.Length <= index)
		{
			return false;
		}
		if (inputarray[index] == null)
		{
			return false;
		}
		return true;
	}

	private void ChangeGOTweenerGroupID(GameObject go, int oldid, int newid, bool isbegin)
	{
		if (go == null)
		{
			return;
		}
		UITweener[] componentsInChildren = go.GetComponentsInChildren<UITweener>(true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tweenGroup == oldid)
			{
				componentsInChildren[i].tweenGroup = newid;
			}
			if (isbegin)
			{
				componentsInChildren[i].ForceResetToBeginning(true);
			}
			else
			{
				componentsInChildren[i].ForceResetToEnd();
			}
		}
	}
}
