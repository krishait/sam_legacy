using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHeadDlgMan : MonoBehaviour
{
	public enum HeadDlgType
	{
		Postfix = 0,
		Skill = 1,
		Hp = 2,
		Name = 3,
		LeagueName = 4,
		PlayerTitle = 5,
		Prefix = 6,
		Buff = 7,
		ID = 8,
		Pos = 9,
		State = 10,
		Speak = 11,
		HomeLandBillboard = 12,
		Count = 13
	}

	public List<string> emotionNames;

	private Action mOnShowCallback;

	public Transform _startPos;

	public UILabel _oriLabel;

	public DlgBuffCell _oriBuffCell;

	public DlgBgLabel _oriDlgLabel;

	public DlgNameSpLabel _oriDlgName;

	public DlgHPProgress _oriHp;

	public GameObject _oriSkill;

	public GameObject _oriTitle;

	public GameObject _oriHomeBillBoard;

	public static Transform Root;

	public Transform _hangPoint;

	public UI3DController _controller;

	public UEObject OwnerObj;

	public bool isUsed;

	private UEHeadDlgBase[] mTexts = new UEHeadDlgBase[13];

	public void InitInstance(UEObject obj)
	{
		OwnerObj = obj;
		base.gameObject.SetActive(true);
		Init();
		isUsed = true;
	}

	public void Close()
	{
		OwnerObj = null;
		isUsed = false;
		base.gameObject.SetActive(false);
		for (int i = 0; i < mTexts.Length; i++)
		{
			if (mTexts[i] != null)
			{
				mTexts[i].clear();
				mTexts[i].Show(false);
			}
		}
		mOnShowCallback = null;
	}

	public static Transform CreateHeadDlgRoot()
	{
		GameObject prefab = UEUITools.GetPrefab("Interface&Dialog&3DText&UEHeadDlgRoot");
		if (prefab == null)
		{
			UELogMan.LogError("cannot find ui path : UEHeadDlgRoot");
			return null;
		}
		GameObject gameObject = UEMonoTools.CreateChild(null, prefab);
		NGUITools.SetLayer(gameObject, 11);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<UIRoot>();
		return gameObject.transform;
	}

	public UILabel CreateLabel()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriLabel.gameObject);
		gameObject.transform.localScale = _oriLabel.gameObject.transform.localScale;
		gameObject.SetActive(false);
		return gameObject.GetComponent<UILabel>();
	}

	public DlgBuffCell CreateBuffCell()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriBuffCell.gameObject);
		gameObject.SetActive(false);
		return gameObject.GetComponent<DlgBuffCell>();
	}

	public DlgBgLabel CreateDlgLabel()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriDlgLabel.gameObject);
		gameObject.SetActive(false);
		return gameObject.GetComponent<DlgBgLabel>();
	}

	public DlgNameSpLabel CreateDlgNameSpLabel()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriDlgName.gameObject);
		gameObject.SetActive(false);
		return gameObject.GetComponent<DlgNameSpLabel>();
	}

	public DlgHPProgress CreateDlgHp()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriHp.gameObject);
		gameObject.SetActive(false);
		return gameObject.GetComponent<DlgHPProgress>();
	}

	public UISlider CreateDlgSkillProgress()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriSkill);
		gameObject.SetActive(false);
		return gameObject.GetComponent<UISlider>();
	}

	public GameObject CreatePlayerTitle()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriTitle);
		gameObject.SetActive(false);
		return gameObject;
	}

	public GameObject CreateHomeLandBillboard()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_controller.gameObject, _oriHomeBillBoard);
		gameObject.SetActive(false);
		return gameObject;
	}

	public void Init()
	{
		if (Root == null)
		{
			Root = CreateHeadDlgRoot();
		}
		base.transform.parent = Root;
		if (_oriLabel != null)
		{
			_oriLabel.gameObject.SetActive(false);
		}
		if (_oriBuffCell != null)
		{
			_oriBuffCell.gameObject.SetActive(false);
		}
		if (_oriDlgLabel != null)
		{
			_oriDlgLabel.gameObject.SetActive(false);
		}
		if (_oriDlgName != null)
		{
			_oriDlgName.gameObject.SetActive(false);
		}
		if (_oriHp != null)
		{
			_oriHp.gameObject.SetActive(false);
		}
		if (_oriSkill != null)
		{
			_oriSkill.gameObject.SetActive(false);
		}
		if (_oriTitle != null)
		{
			_oriTitle.gameObject.SetActive(false);
		}
		for (int i = 0; i < mTexts.Length; i++)
		{
			if (mTexts[i] != null)
			{
				mTexts[i].Tick();
			}
		}
	}

	private void Update()
	{
		if (OwnerObj == null)
		{
			Close();
		}
		if (_hangPoint != null)
		{
			base.transform.position = _hangPoint.position;
		}
		for (int i = 0; i < mTexts.Length; i++)
		{
			if (mTexts[i] != null)
			{
				mTexts[i].Tick();
			}
		}
		SamApplyHideNames();
	}

	private void SamApplyHideNames()
	{
		bool hidden = (SamClientSettings.HideOtherNames && OwnerObj is UEElsePlayer) || (SamClientSettings.HideOwnNames && OwnerObj != null && OwnerObj == UEGlobal.GetHostPlayer());
		SamHide(HeadDlgType.Name, hidden);
		SamHide(HeadDlgType.LeagueName, hidden);
		SamHide(HeadDlgType.PlayerTitle, hidden);
		SamHide(HeadDlgType.Prefix, hidden);
		SamHide(HeadDlgType.Postfix, hidden);
	}

	private void SamHide(HeadDlgType type, bool hidden)
	{
		UEHeadDlgBase uEHeadDlgBase = mTexts[(int)type];
		if (uEHeadDlgBase != null)
		{
			uEHeadDlgBase.SamSetHidden(hidden);
		}
	}

	public void UpdatePos()
	{
		float num = 0f;
		for (int i = 0; i < mTexts.Length; i++)
		{
			if (mTexts[i] != null && mTexts[i].IsShow())
			{
				num += mTexts[i].GetHeight() * 0.5f;
				Vector3 localPos = _startPos.localPosition + Vector3.up * num;
				mTexts[i].SetLocalPos(localPos);
				num += mTexts[i].GetHeight() * 0.5f;
			}
		}
	}

	public void SetScale(float scale)
	{
		_controller._scale = scale;
	}

	public void SetOriColor(Color color)
	{
		if (_oriLabel.color != color)
		{
			_oriLabel.color = color;
		}
	}

	public void Destroy()
	{
		if (null != base.gameObject)
		{
			UEMonoTools.Destroy(base.gameObject);
		}
	}

	public void SetHangPoint(Transform parent)
	{
		if (parent != null)
		{
			_hangPoint = parent;
			return;
		}
		base.transform.position = Vector3.zero;
		ShowAll(false);
	}

	public void ShowAll(bool show)
	{
		if (base.gameObject.activeSelf == show)
		{
			return;
		}
		base.gameObject.SetActive(show);
		if (show)
		{
			if (mOnShowCallback != null)
			{
				mOnShowCallback();
			}
			Update();
		}
	}

	public void SetColor(HeadDlgType type, Color color)
	{
		Get3DTextInstance(type).SetColor(color);
	}

	public UEHeadDlgBase Get3DTextInstance(HeadDlgType type)
	{
		if (mTexts[(int)type] == null)
		{
			switch (type)
			{
			case HeadDlgType.Postfix:
			case HeadDlgType.LeagueName:
			case HeadDlgType.Prefix:
			case HeadDlgType.ID:
			case HeadDlgType.Pos:
			case HeadDlgType.State:
				mTexts[(int)type] = new UEHeadDlgText(this);
				break;
			case HeadDlgType.Hp:
				mTexts[(int)type] = new UEHeadDlgHp(this);
				break;
			case HeadDlgType.Name:
				mTexts[(int)type] = new UEHeadDlgName(this);
				break;
			case HeadDlgType.Buff:
				mTexts[(int)type] = new UEHeadDlgBuff(this);
				break;
			case HeadDlgType.Speak:
				mTexts[(int)type] = new UEHeadDlgSpeak(this);
				break;
			case HeadDlgType.Skill:
				mTexts[(int)type] = new UEHeadDlgSkill(this);
				break;
			case HeadDlgType.PlayerTitle:
				mTexts[(int)type] = new UEHeadDlgPlayerTitle(this);
				break;
			case HeadDlgType.HomeLandBillboard:
				mTexts[(int)type] = new UEHeadDlgHomeBillboard(this);
				break;
			}
		}
		return mTexts[(int)type];
	}

	public UEHeadDlgBase TryGet3DTextInstance(HeadDlgType type)
	{
		return mTexts[(int)type];
	}

	public bool SetTitleID(HeadDlgType type, int id, long playerId)
	{
		if (type != HeadDlgType.PlayerTitle)
		{
			return false;
		}
		UEHeadDlgPlayerTitle uEHeadDlgPlayerTitle = Get3DTextInstance(HeadDlgType.PlayerTitle) as UEHeadDlgPlayerTitle;
		if (uEHeadDlgPlayerTitle != null)
		{
			return uEHeadDlgPlayerTitle.SetTitleID(id, playerId);
		}
		return false;
	}

	public bool SetHomeLandBoard(int Index, HOME_CONFIG config)
	{
		UEHeadDlgHomeBillboard uEHeadDlgHomeBillboard = Get3DTextInstance(HeadDlgType.HomeLandBillboard) as UEHeadDlgHomeBillboard;
		if (uEHeadDlgHomeBillboard != null)
		{
			return uEHeadDlgHomeBillboard.SetBillBoard(Index, config);
		}
		return false;
	}

	public void SetText(HeadDlgType type, string text)
	{
		if (type == HeadDlgType.Name)
		{
			UEHeadDlgName uEHeadDlgName = Get3DTextInstance(HeadDlgType.Name) as UEHeadDlgName;
			if (uEHeadDlgName != null)
			{
				uEHeadDlgName.SetText(text);
			}
		}
		else
		{
			UEHeadDlgText uEHeadDlgText = Get3DTextInstance(type) as UEHeadDlgText;
			if (uEHeadDlgText != null)
			{
				uEHeadDlgText.SetText(text);
			}
		}
	}

	public void SetMilitaryTitle(HeadDlgType type, int bigLevel, int smallLevel)
	{
		if (type == HeadDlgType.Name)
		{
			UEHeadDlgName uEHeadDlgName = Get3DTextInstance(HeadDlgType.Name) as UEHeadDlgName;
			if (uEHeadDlgName != null)
			{
				uEHeadDlgName.SetMilitaryTitle(bigLevel, smallLevel);
			}
		}
	}

	public DlgBuffCell GetBuffCell()
	{
		UEHeadDlgBuff uEHeadDlgBuff = Get3DTextInstance(HeadDlgType.Buff) as UEHeadDlgBuff;
		if (uEHeadDlgBuff != null)
		{
			return uEHeadDlgBuff.CuffCell;
		}
		return null;
	}

	public void SetShow(HeadDlgType type, bool isShow)
	{
		UEHeadDlgBase uEHeadDlgBase = mTexts[(int)type];
		if (uEHeadDlgBase != null && uEHeadDlgBase.IsShow() != isShow)
		{
			uEHeadDlgBase.Show(isShow);
			UpdatePos();
		}
	}

	public void TryToShowHp()
	{
		if (UEGlobal.GetCurWorld() == null || !UEPlayerUtil.IsDungeonInstanceId(UEGlobal.GetCurWorld().InstanceID))
		{
			return;
		}
		bool flag = false;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (OwnerObj is UENPC)
		{
			UENPC npc = OwnerObj as UENPC;
			if (hostPlayer.IsEnemyNPC(npc))
			{
				flag = true;
			}
		}
		if (OwnerObj is UEElsePlayer)
		{
			UEElsePlayer elseplayer = OwnerObj as UEElsePlayer;
			UEHostPlayer.REASON reason;
			if (hostPlayer.IsEnemyElsePlayer(elseplayer, out reason))
			{
				flag = true;
			}
		}
		if (flag)
		{
			UEHeadDlgHp uEHeadDlgHp = Get3DTextInstance(HeadDlgType.Hp) as UEHeadDlgHp;
			uEHeadDlgHp.AlwaysShow = true;
			uEHeadDlgHp.Show(true);
		}
	}

	internal void SetOnShowAllCallback(Action onShowCallback)
	{
		mOnShowCallback = onShowCallback;
	}

	private void OnDestroy()
	{
		mOnShowCallback = null;
		mTexts = null;
	}
}
