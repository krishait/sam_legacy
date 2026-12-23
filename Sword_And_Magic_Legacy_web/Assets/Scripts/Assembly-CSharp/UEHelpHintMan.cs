using System;
using System.Collections.Generic;
using GNET.Common;
using UEEngine;
using UnityEngine;

public class UEHelpHintMan
{
	private UEHelpInfoConf mHelpInfoConf;

	private UEHelpEventConf mHelpEventConf;

	private UECounter mRepeatCounter;

	public Dictionary<uint, uint> mHelpTimes;

	private HelpInfo mCurHelpHint;

	private bool mCurHelpStarted;

	private bool mPanelOpened;

	private uint mCurHintTickCount;

	private Vector3 topLeft;

	private Vector3 bottomRight;

	private bool mHintSetSucceed;

	private bool mIsDlgHintShow;

	private bool mIsGuidMoving;

	private bool mIsGuidATK;

	private int clickTime;

	private Dictionary<int, int> mRepeatEventDic = new Dictionary<int, int>();

	private Dictionary<int, int> mRepeatEventTimeDic = new Dictionary<int, int>();

	private int mGuideSkillID = -1;

	private bool mCanGuideSkill = true;

	private bool isNeedToWait;

	private const int waitPeroid = 1000;

	public Transform AlignImg { get; set; }

	public DlgPanel AlignDlg { get; set; }

	public Transform CloseTrans { get; set; }

	public bool CanGuideSkill
	{
		get
		{
			return mCanGuideSkill;
		}
		set
		{
			mCanGuideSkill = value;
		}
	}

	public UEHelpHintMan()
	{
		mHelpTimes = new Dictionary<uint, uint>();
		mCurHelpHint = null;
		mCurHelpStarted = false;
		mPanelOpened = false;
		mCurHintTickCount = 0u;
		topLeft = new Vector3(0f, 0f, 0f);
		bottomRight = new Vector3(0f, 0f, 0f);
		mHintSetSucceed = false;
		mIsDlgHintShow = false;
		mIsGuidMoving = false;
		mIsGuidATK = false;
		AlignDlg = null;
		AlignImg = null;
		mGuideSkillID = -1;
		clickTime = 0;
		mRepeatCounter = new UECounter();
		mRepeatCounter.period = 1000u;
	}

	public void SetGuideSkill(int skillID)
	{
		mGuideSkillID = skillID;
	}

	public int GetGuideSkill()
	{
		return mGuideSkillID;
	}

	public bool IsGuideSkill(int skillID, int btnID)
	{
		if (mGuideSkillID > 0 && UEGlobal.GetSkillRuneMan() != null && mGuideSkillID == UEGlobal.GetSkillRuneMan().GetDefaultSkillID(UEGlobal.GetHostPlayer().Branch, btnID) && mGuideSkillID == skillID && (btnID == 1 || btnID == 2))
		{
			return true;
		}
		return false;
	}

	public bool Init()
	{
		if (UEXmlConfigMan.GetInstance() != null)
		{
			mHelpInfoConf = UEXmlConfigMan.GetInstance().GetConfig<UEHelpInfoConf>(UEXmlConfigMan.ConfigType.HelpInfo);
			mHelpEventConf = UEXmlConfigMan.GetInstance().GetConfig<UEHelpEventConf>(UEXmlConfigMan.ConfigType.HelpEvent);
			return true;
		}
		return false;
	}

	public HelpInfo GetCurHelpInfo()
	{
		return mCurHelpHint;
	}

	public uint GetHelpTriTimes(int helpId)
	{
		uint value = 0u;
		if (!mHelpTimes.TryGetValue((uint)helpId, out value))
		{
			mHelpTimes.Add((uint)helpId, 0u);
			return 0u;
		}
		return value;
	}

	public void SetHelpTrigTimes(uint helpId, uint times)
	{
		if (helpId != 0 && times >= 0)
		{
			if (!mHelpTimes.ContainsKey(helpId))
			{
				mHelpTimes.Add(helpId, times);
			}
			else
			{
				mHelpTimes[helpId] = times;
			}
		}
	}

	public void TrigHelpHint(int helpId)
	{
		if (mHelpInfoConf == null)
		{
			return;
		}
		HelpInfo helpInfo = mHelpInfoConf.GetHelpInfo(helpId);
		if (helpInfo == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		int num = ((hostPlayer != null) ? hostPlayer.Level : 0);
		if ((helpInfo.ReqProf > 0 && helpInfo.ReqProf != hostPlayer.Profession) || (helpInfo.ReqLvlMin >= 0 && helpInfo.ReqLvlMin > num) || (helpInfo.ReqLvlMax >= 0 && helpInfo.ReqLvlMax < num))
		{
			return;
		}
		uint helpTriTimes = GetHelpTriTimes(helpId);
		if (helpTriTimes < 0 || (helpTriTimes >= helpInfo.TrigTimesMax && helpInfo.TrigTimesMax > 0))
		{
			return;
		}
		if (mCurHelpHint != null)
		{
			EndCurHelpHint();
		}
		SetHelpTrigTimes((uint)helpId, helpTriTimes + 1);
		mCurHelpHint = helpInfo;
		mCurHelpStarted = false;
		mCurHintTickCount = 0u;
		if (mCurHelpHint.SkillUnFold)
		{
			hostPlayer.EnterPrepareFighting();
			DlgMainSkill dialog = UEGlobal.GetUIMan().GetDialog<DlgMainSkill>();
			if (dialog != null)
			{
				dialog.Unfold(true, false);
			}
		}
		if (mCurHelpHint.DelayStartCnt == 0)
		{
			StartCurHelpHint();
			mCurHintTickCount = 0u;
		}
		if (mCurHelpHint.UseCover)
		{
			ShowHintCover();
		}
	}

	public void StartCurHelpHint()
	{
		if (mCurHelpHint != null)
		{
			mCurHelpStarted = true;
			SDKMan.GetInstance().DataBreakPoint("Game_Help_Hint_Start", string.Format("id:{0}", mCurHelpHint.HelpId));
			if (!string.IsNullOrEmpty(mCurHelpHint.AlignImg))
			{
				string[] array = mCurHelpHint.AlignImg.Split('\\');
				mCurHelpHint.AlignDlg = array[0];
			}
			mIsDlgHintShow = false;
			mIsGuidMoving = false;
			mIsGuidATK = false;
		}
	}

	public void GetCloseObj()
	{
		if (mCurHelpHint.CloseType == 2)
		{
			CloseTrans = null;
		}
		else
		{
			if (mCurHelpHint.GestureType != 3 && mCurHelpHint.GestureType != 4 && mCurHelpHint.GestureType != 0)
			{
				return;
			}
			if (mCurHelpHint.TrigItemId > -1)
			{
				CloseTrans = GetObjByItemID((uint)mCurHelpHint.TrigItemId);
			}
			if (mCurHelpHint.TrigCell > -1)
			{
				if (mCurHelpHint.TrigCloseImg != null)
				{
					CloseTrans = GetObjByCellID(mCurHelpHint.TrigCloseImg, mCurHelpHint.TrigCell);
				}
				else
				{
					CloseTrans = GetObjByCellID(mCurHelpHint.AlignImg, mCurHelpHint.TrigCell);
				}
			}
			else if (mCurHelpHint.TrigCloseImg != null)
			{
				CloseTrans = GetObjByObjPath(mCurHelpHint.TrigCloseImg);
			}
			else
			{
				CloseTrans = AlignImg;
			}
			while (CloseTrans != null && !CloseTrans.Equals(DlgRoot.Instance) && CloseTrans.GetComponent<BoxCollider>() == null)
			{
				CloseTrans = CloseTrans.parent;
			}
			if (CloseTrans != null)
			{
				DlgButton component = CloseTrans.GetComponent<DlgButton>();
				if (component == null && mCurHelpHint.AlignImg != null)
				{
					UELogMan.LogError(mCurHelpHint.AlignImg + "xml配置错误 控件和父级控件都不是按钮");
				}
			}
			else
			{
				UELogMan.LogError(mCurHelpHint.AlignImg + "没有碰撞域");
			}
		}
	}

	public void UIGestureInput(UIManager.UIGestureType type, GameObject go)
	{
		if (mCurHelpHint == null || type != (UIManager.UIGestureType)mCurHelpHint.GestureType || !mPanelOpened || (type == UIManager.UIGestureType.PressDown && CloseTrans == null && type == UIManager.UIGestureType.PressUp && CloseTrans == null && type == UIManager.UIGestureType.Click && CloseTrans == null))
		{
			return;
		}
		switch (type)
		{
		case UIManager.UIGestureType.JoystickMove:
			EndCurHelpHint();
			break;
		case UIManager.UIGestureType.Click:
		case UIManager.UIGestureType.PressDown:
		case UIManager.UIGestureType.PressUp:
			if (!(CloseTrans == null) && go.Equals(CloseTrans.gameObject))
			{
				clickTime++;
				if (clickTime >= mCurHelpHint.ClickTime)
				{
					EndCurHelpHint();
					clickTime = 0;
				}
			}
			break;
		case UIManager.UIGestureType.CameraRotaion:
			EndCurHelpHint();
			break;
		}
	}

	public Transform GetObjByItemID(uint id)
	{
		if (AlignDlg != null)
		{
			DlgCellBase cellByID = AlignDlg.GetCellByID(id);
			if (cellByID != null)
			{
				return cellByID.transform;
			}
		}
		UELogMan.LogError("HelphintConfig  AlignItemId配置错误");
		return null;
	}

	public Transform GetObjByCellID(string str, int index)
	{
		string[] array = str.Split('\\');
		Transform transform = AlignDlg.transform;
		int num = 1;
		transform = transform.Find(array[num]);
		while (transform != null && transform.GetComponent<DlgGridViewBase>() == null)
		{
			num++;
			transform = transform.Find(array[num]);
		}
		if (transform == null)
		{
			UELogMan.LogError("HelphintConfig  CellID配置错误");
			return null;
		}
		DlgGridViewBase component = transform.GetComponent<DlgGridViewBase>();
		if (component != null)
		{
			return component.GetCell(index).transform.Find(array[array.Length - 1]);
		}
		UELogMan.LogError("HelphintConfig  CellID配置错误");
		return null;
	}

	public Transform GetObjByObjPath(string str)
	{
		string[] array = str.Split('\\');
		if (AlignDlg != null)
		{
			string text = null;
			for (int i = 1; i < array.Length - 1; i++)
			{
				text = text + array[i] + "/";
			}
			text += array[array.Length - 1];
			return AlignDlg.transform.Find(text);
		}
		UELogMan.LogError("HelphintConfig 配置错误 AlignImg 未找到");
		return null;
	}

	public void CloseHelphintDialog()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgHelpHint>();
		UEGlobal.GetUIMan().CloseDialog<DlgGuidMoving>();
		UEGlobal.GetUIMan().CloseDialog<DlgHintCover>();
	}

	public void EndCurHelpHint(bool timeout = false)
	{
		if (mCurHelpHint == null)
		{
			return;
		}
		SDKMan.GetInstance().DataBreakPoint("Game_Help_Hint_End", string.Format("id:{0} timeout:{1}", mCurHelpHint.HelpId, timeout));
		if (mCurHelpHint.UseCover)
		{
			HideHintCover();
		}
		if (mCurHelpHint.FrameType == 4 && AlignImg != null)
		{
			DlgButton component = AlignImg.GetComponent<DlgButton>();
			if (component != null)
			{
				component.ShowSurroundEffect(false);
			}
		}
		DlgHelpHint dialog = UEGlobal.GetUIMan().GetDialog<DlgHelpHint>();
		if (dialog != null && dialog.gameObject.activeSelf)
		{
			if (mCurHelpHint.NextHelp <= 0)
			{
				UEUITools.ResetTween(dialog.gameObject, 1, true);
				UEUITools.PlayTween(dialog, 1, false);
				dialog.Close();
			}
			else
			{
				dialog.Hide();
			}
		}
		DlgGuidMoving dialog2 = UEGlobal.GetUIMan().GetDialog<DlgGuidMoving>();
		if (dialog2 != null && dialog2.gameObject.activeSelf)
		{
			if (mCurHelpHint.NextHelp <= 0)
			{
				dialog2.Close();
			}
			else
			{
				dialog2.Hide();
			}
		}
		if (mCurHelpHint != null && mCurHelpHint.TrigTalk != 0)
		{
			UEGlobal.GetDialogMan().ShowTalk(mCurHelpHint.TrigTalk, UETalkType.NONE, string.Empty);
		}
		mCurHelpStarted = false;
		mCurHintTickCount = 0u;
		int nextHelp = mCurHelpHint.NextHelp;
		mCurHelpHint = null;
		AlignDlg = null;
		AlignImg = null;
		CloseTrans = null;
		mHintSetSucceed = false;
		mPanelOpened = false;
		if (nextHelp > 0)
		{
			TrigHelpHint(nextHelp);
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			uIMan.UIGesture = (UIManager.UIGestureAction)Delegate.Remove(uIMan.UIGesture, new UIManager.UIGestureAction(UIGestureInput));
		}
	}

	public void ShowHintCover()
	{
		DlgHintCover dlgHintCover = UEGlobal.GetUIMan().OpenDialog<DlgHintCover>();
		if (!(dlgHintCover == null))
		{
			UERobot robot = UEGlobal.GetRobot();
			if (robot != null)
			{
				robot.SetRun(false);
			}
			dlgHintCover.ShowHintALL(mCurHelpHint.CoverType);
		}
	}

	public void SetHintCover()
	{
		DlgHintCover dlgHintCover = UEGlobal.GetUIMan().OpenDialog<DlgHintCover>();
		if (dlgHintCover == null)
		{
			return;
		}
		Vector3 vector = new Vector3(-Screen.width / 2, Screen.height / 2, 0f);
		Vector3 vector2 = new Vector3(Screen.width / 2, -Screen.height / 2, 0f);
		if (Vector3.Distance(vector, vector2) > 0f && Vector3.Distance(topLeft, bottomRight) >= 0f)
		{
			if (dlgHintCover.SetHintCover(vector, vector2, topLeft, bottomRight, mCurHelpHint.CoverType))
			{
				dlgHintCover.Show();
			}
			else
			{
				dlgHintCover.Hide();
			}
		}
		if (CloseTrans != null)
		{
			UIDragScrollView component = CloseTrans.GetComponent<UIDragScrollView>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	public void HideHintCover()
	{
		if (CloseTrans != null)
		{
			UIDragScrollView component = CloseTrans.GetComponent<UIDragScrollView>();
			if (component != null)
			{
				component.enabled = true;
			}
		}
		DlgHintCover dialog = UEGlobal.GetUIMan().GetDialog<DlgHintCover>();
		if (dialog != null && dialog.active)
		{
			dialog.ShowHintALL(mCurHelpHint.CoverType);
			dialog.Hide();
		}
	}

	public void Tick(uint deltime)
	{
		if (mCurHelpHint == null)
		{
			CloseHelphintDialog();
		}
		else
		{
			mCurHintTickCount += deltime;
			if (!mCurHelpStarted)
			{
				if (mCurHintTickCount >= mCurHelpHint.DelayStartCnt)
				{
					StartCurHelpHint();
					mCurHintTickCount = 0u;
				}
			}
			else
			{
				if (mCurHelpHint.HintType == 0 || mCurHelpHint.HintType == 1 || mCurHelpHint.HintType == 9)
				{
					if (!mPanelOpened)
					{
						if (AlignDlg == null)
						{
							if (!string.IsNullOrEmpty(mCurHelpHint.AlignDlg))
							{
								AlignDlg = UEGlobal.GetUIMan().GetDialog(mCurHelpHint.AlignDlg);
							}
							if (mCurHelpHint.DungeonId != -1)
							{
								DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
								if (dialog != null)
								{
									AlignDlg = dialog;
									if (dialog.GetCurrentSelectCell().Index != dialog.GetDungeonCell((uint)mCurHelpHint.DungeonId).Index)
									{
										dialog.ScrollToDungeonCell((uint)mCurHelpHint.DungeonId);
									}
									DlgDungeonCell dungeonCell = dialog.GetDungeonCell((uint)mCurHelpHint.DungeonId);
									if (dungeonCell != null && dungeonCell.IsFolding)
									{
										dialog.SelectDungeonCell((uint)mCurHelpHint.DungeonId);
									}
								}
							}
							if (mCurHelpHint.ActivityId != -1)
							{
								UEActivityMan activityMan = UEGlobal.GetActivityMan();
								if (activityMan != null)
								{
									UEActivity activity = activityMan.GetActivity(mCurHelpHint.ActivityId);
									if (activity != null)
									{
										switch (activity.GetParentType())
										{
										case ACTIVITY_PARENT_TYPE.NORMAL:
										{
											DlgActivity dialog3 = UEGlobal.GetUIMan().GetDialog<DlgActivity>();
											if (dialog3 != null)
											{
												AlignDlg = dialog3;
												DlgActivityCell activityCellByID2 = dialog3.GetActivityCellByID(mCurHelpHint.ActivityId);
												if (activityCellByID2 != null)
												{
													dialog3.ActivityView.ScrollToCell(activityCellByID2.Index);
													isNeedToWait = true;
												}
											}
											break;
										}
										case ACTIVITY_PARENT_TYPE.PVP:
										{
											DlgArenaChoice dialog2 = UEGlobal.GetUIMan().GetDialog<DlgArenaChoice>();
											if (dialog2 != null)
											{
												AlignDlg = dialog2;
												DlgActivityCell activityCellByID = dialog2.GetActivityCellByID(mCurHelpHint.ActivityId);
												if (activityCellByID != null)
												{
													dialog2.ActivityView.ScrollToCell(activityCellByID.Index);
													isNeedToWait = true;
												}
											}
											break;
										}
										}
									}
								}
							}
						}
						if (mCurHelpHint.UseCover && !coverCanshow())
						{
							HideHintCover();
						}
						if (AlignDlg != null && AlignDlg.ShowState == UIShowState.Show)
						{
							if (mCurHelpHint.DungeonId != -1)
							{
								DlgDungeon dialog4 = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
								if (dialog4 != null)
								{
									DlgDungeonCell currentSelectCell = dialog4.GetCurrentSelectCell();
									if (currentSelectCell == null || !currentSelectCell.isFoldFinish)
									{
										return;
									}
								}
							}
							if (mCurHelpHint.ActivityId != -1)
							{
								UEActivityMan activityMan2 = UEGlobal.GetActivityMan();
								if (activityMan2 != null)
								{
									UEActivity activity2 = activityMan2.GetActivity(mCurHelpHint.ActivityId);
									if (activity2 != null)
									{
										switch (activity2.GetParentType())
										{
										case ACTIVITY_PARENT_TYPE.NORMAL:
										{
											DlgActivity dialog6 = UEGlobal.GetUIMan().GetDialog<DlgActivity>();
											if (dialog6 != null)
											{
												DlgActivityCell activityCellByID4 = dialog6.GetActivityCellByID(mCurHelpHint.ActivityId);
												if (activityCellByID4 == null)
												{
													return;
												}
											}
											break;
										}
										case ACTIVITY_PARENT_TYPE.PVP:
										{
											DlgArenaChoice dialog5 = UEGlobal.GetUIMan().GetDialog<DlgArenaChoice>();
											if (dialog5 != null)
											{
												DlgActivityCell activityCellByID3 = dialog5.GetActivityCellByID(mCurHelpHint.ActivityId);
												if (activityCellByID3 == null)
												{
													return;
												}
											}
											break;
										}
										}
									}
								}
							}
							if (isNeedToWait)
							{
								if (mCurHintTickCount <= 1000)
								{
									return;
								}
								isNeedToWait = false;
								mCurHintTickCount = 0u;
							}
							mPanelOpened = true;
							if (!AlignToObj())
							{
								EndCurHelpHint();
								return;
							}
						}
					}
					else if (!mIsDlgHintShow && !ShowHelpHintDlg())
					{
						EndCurHelpHint();
						return;
					}
				}
				else if (mCurHelpHint.HintType == 2)
				{
					if (!mIsGuidMoving)
					{
						ShowGuidMove();
						mPanelOpened = true;
					}
				}
				else if (mCurHelpHint.HintType == 3)
				{
					UEGlobal.GetUIMan().OpenDialog<DlgTargetMain>();
					AlignDlg = UEGlobal.GetUIMan().GetDialog<DlgMain>();
					if (AlignDlg == null)
					{
						AlignDlg = UEGlobal.GetUIMan().OpenDialog<DlgMain>();
					}
					if (!mPanelOpened)
					{
						if (AlignDlg != null && AlignDlg.ShowState == UIShowState.Show)
						{
							mPanelOpened = true;
							if (!AlignToObj())
							{
								EndCurHelpHint();
								return;
							}
						}
					}
					else if (!mIsGuidATK)
					{
						ShowGuidATK();
					}
				}
				else
				{
					if (mCurHelpHint.HintType != 10)
					{
						EndCurHelpHint();
						return;
					}
					if (mCurHelpHint.AlignImg != null)
					{
						if (mCurHelpHint.SkillBtnId >= 0)
						{
							if (UEGlobal.GetSkillRuneMan() != null)
							{
								SetGuideSkill(UEGlobal.GetSkillRuneMan().GetDefaultSkillID(UEGlobal.GetHostPlayer().Branch, mCurHelpHint.SkillBtnId));
							}
							else
							{
								SetGuideSkill(-1);
							}
						}
						UEGlobal.GetUIMan().OpenDialog(mCurHelpHint.AlignImg);
						EndCurHelpHint();
						return;
					}
				}
				if (mCurHintTickCount > mCurHelpHint.TimeOutCnt - 500 && mCurHelpHint.CloseType == 1 && mCurHelpHint.HintType == 0 && CloseTrans != null)
				{
					DlgButton component = CloseTrans.GetComponent<DlgButton>();
					if (component != null)
					{
						component.SimulateClick();
						component.SimulatePressDown();
						component.SimulatePressUp(false);
					}
				}
				if (mCurHelpHint != null && mCurHintTickCount > mCurHelpHint.TimeOutCnt)
				{
					EndCurHelpHint(true);
					return;
				}
			}
		}
		if (mRepeatCounter == null || !mRepeatCounter.IncCounter(deltime))
		{
			return;
		}
		mRepeatCounter.Reset();
		if (mHelpEventConf == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Dictionary<int, int>.Enumerator enumerator = mRepeatEventTimeDic.GetEnumerator();
		int num = 0;
		while (enumerator.MoveNext())
		{
			UEHelpEventConf.TaskAcceptEventInfo eventInfo = mHelpEventConf.GetEventInfo(enumerator.Current.Key);
			UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
			if (eventInfo != null)
			{
				if (hostTaskMan.IsTaskComplete((uint)eventInfo.TaskId))
				{
					list.Add(enumerator.Current.Key);
				}
				else if (mRepeatEventDic.ContainsKey(enumerator.Current.Key) && eventInfo.MaxTime > 0 && mRepeatEventDic[enumerator.Current.Key] >= eventInfo.MaxTime)
				{
					list.Add(enumerator.Current.Key);
				}
				else if (eventInfo.tickSeconds <= enumerator.Current.Value && mCurHelpHint == null)
				{
					num = enumerator.Current.Key;
				}
				else
				{
					list2.Add(enumerator.Current.Key);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (mRepeatEventTimeDic.ContainsKey(list[i]))
			{
				mRepeatEventTimeDic.Remove(list[i]);
			}
			if (mRepeatEventDic.ContainsKey(list[i]))
			{
				mRepeatEventDic.Remove(list[i]);
			}
		}
		if (mRepeatEventTimeDic.ContainsKey(num))
		{
			mRepeatEventTimeDic.Remove(num);
		}
		int num2 = 0;
		for (int j = 0; j < list2.Count; j++)
		{
			if (mRepeatEventTimeDic.ContainsKey(list2[j]))
			{
				num2 = mRepeatEventTimeDic[list2[j]] + 1;
				mRepeatEventTimeDic[list2[j]] = num2;
			}
		}
		if (num > 0)
		{
			OnHelpEvent(1, num);
		}
	}

	private bool AlignToObj()
	{
		if (mCurHelpHint.AlignItemId > 0)
		{
			AlignImg = GetObjByItemID((uint)mCurHelpHint.AlignItemId);
			if (AlignImg == null)
			{
				return false;
			}
		}
		else if (mCurHelpHint.CellID >= 0)
		{
			AlignImg = GetObjByCellID(mCurHelpHint.AlignImg, mCurHelpHint.CellID);
			if (AlignImg == null)
			{
				return false;
			}
		}
		else if (mCurHelpHint.DungeonId != -1 && mCurHelpHint.DungeonButton != -1)
		{
			DlgDungeon dialog = UEGlobal.GetUIMan().GetDialog<DlgDungeon>();
			if (dialog != null)
			{
				AlignImg = dialog.GetDungeonButton((uint)mCurHelpHint.DungeonId, mCurHelpHint.DungeonButton);
				if (AlignImg == null)
				{
					return false;
				}
			}
		}
		else if (mCurHelpHint.ActivityId != -1)
		{
			UEActivityMan activityMan = UEGlobal.GetActivityMan();
			if (activityMan != null)
			{
				UEActivity activity = activityMan.GetActivity(mCurHelpHint.ActivityId);
				if (activity != null)
				{
					switch (activity.GetParentType())
					{
					case ACTIVITY_PARENT_TYPE.NORMAL:
					{
						DlgActivity dialog3 = UEGlobal.GetUIMan().GetDialog<DlgActivity>();
						if (dialog3 != null)
						{
							AlignDlg = dialog3;
							DlgActivityCell activityCellByID2 = dialog3.GetActivityCellByID(mCurHelpHint.ActivityId);
							if (activityCellByID2 != null)
							{
								AlignImg = activityCellByID2.transform;
							}
							if (AlignImg == null)
							{
								return false;
							}
						}
						break;
					}
					case ACTIVITY_PARENT_TYPE.PVP:
					{
						DlgArenaChoice dialog2 = UEGlobal.GetUIMan().GetDialog<DlgArenaChoice>();
						if (dialog2 != null)
						{
							AlignDlg = dialog2;
							DlgActivityCell activityCellByID = dialog2.GetActivityCellByID(mCurHelpHint.ActivityId);
							if (activityCellByID != null)
							{
								AlignImg = activityCellByID.transform;
							}
							if (AlignImg == null)
							{
								return false;
							}
						}
						break;
					}
					}
				}
			}
		}
		else if (!string.IsNullOrEmpty(mCurHelpHint.AlignImg))
		{
			AlignImg = GetObjByObjPath(mCurHelpHint.AlignImg);
			if (AlignImg == null)
			{
				return false;
			}
		}
		GetCloseObj();
		return true;
	}

	private bool coverCanshow()
	{
		int[] alignRect = mCurHelpHint.AlignRect;
		if (alignRect != null && AlignDlg != null && alignRect[2] - alignRect[0] >= 0 && alignRect[1] - alignRect[3] >= 0)
		{
			if (AlignDlg.IsShow())
			{
				return true;
			}
		}
		else if (AlignDlg != null && AlignDlg.IsShow())
		{
			return true;
		}
		return false;
	}

	private bool ShowHelpHintDlg()
	{
		int[] alignRect = mCurHelpHint.AlignRect;
		DlgHelpHint dlgHelpHint = UEGlobal.GetUIMan().OpenDialog<DlgHelpHint>();
		if (dlgHelpHint != null)
		{
			dlgHelpHint.HintType = mCurHelpHint.HintType;
			dlgHelpHint.HintText = mCurHelpHint.HintText;
			dlgHelpHint.FrameType = mCurHelpHint.FrameType;
			dlgHelpHint.ModelID = mCurHelpHint.ModelID;
			dlgHelpHint.ModelNameID = mCurHelpHint.ModelNameID;
			dlgHelpHint.AudioID = mCurHelpHint.AudioID;
			if (alignRect != null && AlignDlg != null && alignRect[2] - alignRect[0] >= 0 && alignRect[1] - alignRect[3] >= 0)
			{
				mHintSetSucceed = dlgHelpHint.AlignToRect(AlignDlg.transform, alignRect);
				if (!mHintSetSucceed)
				{
					return false;
				}
			}
			else if (AlignImg != null)
			{
				mHintSetSucceed = dlgHelpHint.AlignToImage(AlignImg);
				if (!mHintSetSucceed)
				{
					return false;
				}
			}
			topLeft = dlgHelpHint.AlignCorners[1];
			bottomRight = dlgHelpHint.AlignCorners[3];
			if (mCurHelpHint.UseCover && mHintSetSucceed)
			{
				SetHintCover();
			}
			dlgHelpHint.ShowInfo();
			if (mHintSetSucceed)
			{
				UEUITools.PlayTween(dlgHelpHint, 1);
			}
			else
			{
				dlgHelpHint.Hide();
			}
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			uIMan.UIGesture = (UIManager.UIGestureAction)Delegate.Combine(uIMan.UIGesture, new UIManager.UIGestureAction(UIGestureInput));
		}
		mIsDlgHintShow = true;
		return true;
	}

	private void ShowGuidMove()
	{
		DlgGuidMoving dlgGuidMoving = UEGlobal.GetUIMan().OpenDialog<DlgGuidMoving>();
		if (dlgGuidMoving != null)
		{
			dlgGuidMoving.HintText = mCurHelpHint.HintText;
			dlgGuidMoving.HintType = mCurHelpHint.HintType;
			dlgGuidMoving.ShowInfo();
			UIManager uIMan = UEGlobal.GetUIMan();
			if (uIMan != null)
			{
				uIMan.UIGesture = (UIManager.UIGestureAction)Delegate.Combine(uIMan.UIGesture, new UIManager.UIGestureAction(UIGestureInput));
			}
		}
		mIsGuidMoving = true;
	}

	private void ShowGuidATK()
	{
		DlgGuidMoving dlgGuidMoving = UEGlobal.GetUIMan().OpenDialog<DlgGuidMoving>();
		if (!(dlgGuidMoving != null))
		{
			return;
		}
		dlgGuidMoving.HintText = mCurHelpHint.HintText;
		dlgGuidMoving.HintType = mCurHelpHint.HintType;
		if (AlignImg != null)
		{
			mHintSetSucceed = dlgGuidMoving.AlignToImage(AlignImg);
			if (!mHintSetSucceed)
			{
				EndCurHelpHint();
				return;
			}
			if (mHintSetSucceed)
			{
				topLeft = dlgGuidMoving.toLeftUp;
				bottomRight = dlgGuidMoving.toRightDown;
				if (mCurHelpHint.UseCover)
				{
					SetHintCover();
				}
				dlgGuidMoving.ShowInfo();
			}
			else
			{
				dlgGuidMoving.Hide();
			}
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			uIMan.UIGesture = (UIManager.UIGestureAction)Delegate.Combine(uIMan.UIGesture, new UIManager.UIGestureAction(UIGestureInput));
		}
		mIsGuidATK = true;
	}

	public void OnHelpEvent(int type, int eventID, int param = -1, string strparam = null)
	{
		if (mHelpEventConf == null)
		{
			return;
		}
		int eventHelpID = mHelpEventConf.GetEventHelpID(type, eventID, param, strparam);
		if (eventHelpID >= 0)
		{
			TrigHelpHint(eventHelpID);
			if (type != 1)
			{
				return;
			}
			UEHelpEventConf.TaskAcceptEventInfo eventInfo = mHelpEventConf.GetEventInfo(eventID);
			if (eventInfo != null && eventInfo.needCheckComplete)
			{
				if (mRepeatEventDic.ContainsKey(eventID))
				{
					mRepeatEventDic[eventID] += 1;
				}
				else
				{
					mRepeatEventDic[eventID] = 1;
				}
				mRepeatEventTimeDic[eventID] = 0;
			}
		}
		else if (mCurHelpHint != null && mCurHelpHint.HelpId == -eventHelpID)
		{
			EndCurHelpHint();
		}
	}

	public void ResetData()
	{
		mHelpTimes.Clear();
	}

	public OctetsStreamLE Marshal(OctetsStreamLE os)
	{
		os.marshal(mHelpTimes.Count);
		Dictionary<uint, uint>.Enumerator enumerator = mHelpTimes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			os.marshal(enumerator.Current.Key);
			os.marshal(enumerator.Current.Value);
		}
		return os;
	}

	public bool UnMarshal(OctetsStreamLE os, int version)
	{
		if (version < 2)
		{
			return true;
		}
		uint num = os.unmarshal_uint();
		mHelpTimes.Clear();
		for (int i = 0; i < num; i++)
		{
			uint key = os.unmarshal_uint();
			uint value = os.unmarshal_uint();
			if (!mHelpTimes.ContainsKey(key))
			{
				mHelpTimes.Add(key, value);
			}
		}
		return true;
	}
}
