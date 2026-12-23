using System;
using System.Collections;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UIPara : MonoBehaviour
{
	public enum Move_Stage
	{
		Move_Stage_First_Up = 0,
		Move_Stage_First_Down = 1,
		Move_Stage_Second_Up = 2,
		Move_Stage_Second_Down = 3,
		Move_Stage_Waiting = 4,
		Move_Stage_Third = 5,
		Move_Stage_End = 6
	}

	public Vector3 Velocity;

	public GameObject StartObj;

	public GameObject Ground;

	public GameObject EndObj;

	public GameObject SpriteRoot;

	public UILabel NumLabel;

	public UILabel MoneyLabel1;

	public uint SoundStart;

	public uint SoundDropOnGround;

	public long MoneyEachTime;

	public long MoneyGet;

	public float Gravity = 20f;

	public float WAITINGTIME = 5f;

	public float BACKTIME = 1.2f;

	public Vector2 ReBoundArea = new Vector2(0.4f, 0.8f);

	public Vector2 SpeedXArea = new Vector2(0.1f, 1.7f);

	public Vector2 SpeedYArea = new Vector2(3f, 5f);

	public float ScaleFactor = 1.5f;

	public float ScaleTime = 0.2f;

	public float RotateTime = 1f;

	public Vector3 RotateValue = new Vector3(0f, 0f, 2f);

	public float TouchDistance = 0.2f;

	public float TextDisappearTime = 1f;

	public float GroundDelta = 0.0415f;

	public bool SwitchSecondDrop = true;

	public int TipType;

	public long MoneyBase;

	public List<GameObject> SpritesLst = new List<GameObject>();

	public List<int> CurTouchTargets = new List<int>();

	public int Index;

	public List<UILabel> GoldAddLabels = new List<UILabel>();

	private Vector3 StartPos;

	private float VelocityY;

	private float mStartTime;

	private Vector3 mDis;

	private Move_Stage mMovePeriod;

	private List<UILabel> mTipMoneyList = new List<UILabel>();

	private List<GameObject> mTipMoneyObjLst = new List<GameObject>();

	private void Start()
	{
		mMovePeriod = Move_Stage.Move_Stage_First_Up;
		DlgButton componentInChildren = GetComponentInChildren<DlgButton>();
		if (componentInChildren != null)
		{
			componentInChildren.SetOnClickCallback(OnMoneyClicked);
		}
		Velocity.x = UnityEngine.Random.Range(SpeedXArea.x, SpeedXArea.y);
		Velocity.y = UnityEngine.Random.Range(SpeedYArea.x, SpeedYArea.y);
		VelocityY = Velocity.y;
		if (UnityEngine.Random.Range(0, 10) % 2 == 0)
		{
			Velocity = new Vector3(0f - Velocity.x, Velocity.y, Velocity.z);
		}
		if (StartObj != null)
		{
			StartPos = StartObj.transform.position;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(SoundStart);
		if (!string.IsNullOrEmpty(pathByID))
		{
			UEEngineRoot.SoundMan.PlaySoundByType(pathByID, UE_SOUND_TYPE.SOUND_UI, Vector3.zero);
		}
	}

	public void ReduceWaitTime()
	{
		if (mMovePeriod == Move_Stage.Move_Stage_Waiting)
		{
			WAITINGTIME -= 3f;
		}
	}

	public void OnMoneyClicked()
	{
		if (mMovePeriod != Move_Stage.Move_Stage_Waiting)
		{
			return;
		}
		mMovePeriod = Move_Stage.Move_Stage_Third;
		mStartTime = Time.realtimeSinceStartup;
		CalcCoins(Index);
		for (int i = 0; i < CurTouchTargets.Count; i++)
		{
			if (EndObj != null)
			{
				UISprite componentInChildren = GetComponentInChildren<UISprite>();
				if (componentInChildren != null)
				{
					Vector3[] array = UEUITools.RandomPoints(componentInChildren.gameObject.transform.position, EndObj.transform.position);
					iTween.MoveTo(SpritesLst[CurTouchTargets[i]].gameObject, iTween.Hash("path", array, "time", BACKTIME, "easetype", iTween.EaseType.easeInOutCubic));
				}
			}
			UIPara component = SpritesLst[CurTouchTargets[i]].GetComponent<UIPara>();
			if (!(component != null) || !(SpriteRoot != null))
			{
				continue;
			}
			component.mStartTime = Time.realtimeSinceStartup;
			component.mMovePeriod = Move_Stage.Move_Stage_Third;
			GameObject gameObject = UEMonoTools.NewGameObject();
			gameObject.transform.parent = SpriteRoot.transform;
			gameObject.transform.position = SpritesLst[CurTouchTargets[i]].transform.position + new Vector3(0f, 0.04f, 0f);
			gameObject.transform.localScale = base.transform.localScale;
			if (MoneyLabel1 != null)
			{
				UILabel uILabel = UEMonoTools.Instantiate(MoneyLabel1) as UILabel;
				uILabel.transform.parent = gameObject.transform;
				uILabel.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				if (TipType == 1)
				{
					uILabel.text = string.Format("{0} +{1}", UEGlobal.GetString("STRENGTHPOINT_VITAL"), component.MoneyGet);
				}
				else if (TipType == 0)
				{
					uILabel.text = string.Format("{0} +{1}", UEGlobal.GetString("MIDAS_GOLD"), component.MoneyGet);
				}
				mTipMoneyObjLst.Add(gameObject);
				mTipMoneyList.Add(uILabel);
			}
		}
		StartCoroutine(SimulateTipsTween());
	}

	public IEnumerator SimulateTipsTween()
	{
		for (int i = 0; i < mTipMoneyList.Count; i++)
		{
			mTipMoneyList[i].gameObject.SetActive(true);
			yield return new WaitForSeconds(0.1f);
		}
	}

	private void CalcCoins(int index)
	{
		UISprite componentInChildren = SpritesLst[index].GetComponentInChildren<UISprite>();
		CurTouchTargets.Clear();
		if (!(componentInChildren != null))
		{
			return;
		}
		for (int i = 0; i < 50; i++)
		{
			UISprite componentInChildren2 = SpritesLst[i].GetComponentInChildren<UISprite>();
			if (componentInChildren2 != null && SpritesLst[i].activeSelf && Mathf.Abs(componentInChildren.transform.position.x - componentInChildren2.transform.position.x) <= TouchDistance && Mathf.Abs(componentInChildren.transform.position.y - componentInChildren2.transform.position.y) <= TouchDistance)
			{
				CurTouchTargets.Add(i);
			}
		}
	}

	private void Update()
	{
		if (mMovePeriod == Move_Stage.Move_Stage_End)
		{
			Velocity.x = UnityEngine.Random.Range(SpeedXArea.x, SpeedXArea.y);
			Velocity.y = UnityEngine.Random.Range(SpeedYArea.x, SpeedYArea.y);
			VelocityY = Velocity.y;
			if (UnityEngine.Random.Range(0, 10) % 2 == 0)
			{
				Velocity = new Vector3(0f - Velocity.x, Velocity.y, Velocity.z);
			}
			if (mTipMoneyObjLst.Count > 0)
			{
				for (int i = 0; i < mTipMoneyObjLst.Count; i++)
				{
					UEMonoTools.Destroy(mTipMoneyObjLst[i]);
				}
			}
			mTipMoneyObjLst.Clear();
			mTipMoneyList.Clear();
			mMovePeriod = Move_Stage.Move_Stage_First_Up;
			base.gameObject.transform.position = StartPos;
			base.gameObject.SetActive(false);
		}
		else if (mMovePeriod == Move_Stage.Move_Stage_First_Up)
		{
			if (TipType == 0)
			{
				iTween.RotateBy(base.gameObject, RotateValue, RotateTime);
			}
			mDis = new Vector3(Velocity.x * Time.deltaTime, (float)((double)(Velocity.y * Time.deltaTime) + (double)(0.5f * Gravity) * Math.Pow(Time.deltaTime, 2.0)), 0f);
			base.transform.position += mDis;
			Velocity.y += (0f - Gravity) * Time.deltaTime;
			if (Velocity.y < 0f)
			{
				mMovePeriod = Move_Stage.Move_Stage_First_Down;
			}
		}
		else if (mMovePeriod == Move_Stage.Move_Stage_First_Down)
		{
			mDis = new Vector3(Velocity.x * Time.deltaTime, (float)((double)(Velocity.y * Time.deltaTime) + (double)(0.5f * Gravity) * Math.Pow(Time.deltaTime, 2.0)), 0f);
			base.transform.position += mDis;
			Velocity.y += (0f - Gravity) * Time.deltaTime;
			if (Ground != null && base.transform.position.y - GroundDelta < Ground.transform.position.y)
			{
				base.transform.position = new Vector3(base.transform.position.x, Ground.transform.position.y + GroundDelta, base.transform.position.z);
				string pathByID = UEGlobal.GetDataMan().GetPathByID(SoundDropOnGround);
				if (!string.IsNullOrEmpty(pathByID))
				{
					UEEngineRoot.SoundMan.PlaySoundByType(pathByID, UE_SOUND_TYPE.SOUND_QUEST, Vector3.zero);
				}
				if (!SwitchSecondDrop)
				{
					mMovePeriod = Move_Stage.Move_Stage_Waiting;
					mStartTime = Time.realtimeSinceStartup;
				}
				else
				{
					mMovePeriod = Move_Stage.Move_Stage_Second_Up;
					float num = UnityEngine.Random.Range(ReBoundArea.x, ReBoundArea.y);
					Velocity.y = VelocityY * num;
				}
			}
		}
		else if (mMovePeriod == Move_Stage.Move_Stage_Second_Up)
		{
			mDis = new Vector3(Velocity.x * Time.deltaTime, (float)((double)(Velocity.y * Time.deltaTime) + (double)(0.5f * Gravity) * Math.Pow(Time.deltaTime, 2.0)), 0f);
			base.transform.position += mDis;
			Velocity.y += (0f - Gravity) * Time.deltaTime;
			if (Velocity.y < 0f)
			{
				mMovePeriod = Move_Stage.Move_Stage_Second_Down;
				mStartTime = Time.realtimeSinceStartup;
			}
		}
		else if (mMovePeriod == Move_Stage.Move_Stage_Second_Down)
		{
			mDis = new Vector3(Velocity.x * Time.deltaTime, (float)((double)(Velocity.y * Time.deltaTime) + (double)(0.5f * Gravity) * Math.Pow(Time.deltaTime, 2.0)), 0f);
			base.transform.position += mDis;
			Velocity.y += (0f - Gravity) * Time.deltaTime;
			if (Ground != null && base.transform.position.y - GroundDelta < Ground.transform.position.y)
			{
				base.transform.position = new Vector3(base.transform.position.x, Ground.transform.position.y + GroundDelta, base.transform.position.z);
				string pathByID2 = UEGlobal.GetDataMan().GetPathByID(SoundDropOnGround);
				if (!string.IsNullOrEmpty(pathByID2))
				{
					UEEngineRoot.SoundMan.PlaySoundByType(pathByID2, UE_SOUND_TYPE.SOUND_UI, Vector3.zero);
				}
				mMovePeriod = Move_Stage.Move_Stage_Waiting;
				mStartTime = Time.realtimeSinceStartup;
			}
		}
		else if (mMovePeriod == Move_Stage.Move_Stage_Waiting)
		{
			if (Time.realtimeSinceStartup - mStartTime > WAITINGTIME)
			{
				OnMoneyClicked();
			}
		}
		else
		{
			if (mMovePeriod != Move_Stage.Move_Stage_Third || !(Time.realtimeSinceStartup - mStartTime > BACKTIME + 0.05f))
			{
				return;
			}
			mMovePeriod = Move_Stage.Move_Stage_End;
			Velocity = Vector3.zero;
			mStartTime = Time.realtimeSinceStartup;
			if (EndObj != null)
			{
				UEUITools.PlayTween(EndObj, 1);
			}
			if (!(NumLabel != null))
			{
				return;
			}
			if (TipType == 1)
			{
				DlgStrengthPoint dialog = UEGlobal.GetUIMan().GetDialog<DlgStrengthPoint>();
				if (dialog != null && dialog.IsShow())
				{
					dialog.SetStrengthNum(MoneyEachTime);
				}
			}
			else if (TipType == 0)
			{
				DlgMidas dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMidas>();
				if (dialog2 != null && dialog2.IsShow())
				{
					dialog2.SetGoldNum(MoneyEachTime);
				}
			}
		}
	}

	private void OnDestroy()
	{
		mTipMoneyList = null;
		if (mTipMoneyObjLst.Count > 0)
		{
			for (int i = 0; i < mTipMoneyObjLst.Count; i++)
			{
				UEMonoTools.Destroy(mTipMoneyObjLst[i]);
			}
		}
		mTipMoneyObjLst = null;
	}
}
