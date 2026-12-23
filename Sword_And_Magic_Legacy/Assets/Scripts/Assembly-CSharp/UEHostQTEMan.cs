using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHostQTEMan
{
	public enum QTE_RESULT
	{
		UNKNOWN = -1,
		BAD = 0,
		GOOD = 1,
		PERFECT = 2
	}

	public class UEQTEResult
	{
		public enum ResultUIStage
		{
			FIRST = 0,
			SECOND = 1,
			LAST = 2,
			FINISHED = 3
		}

		public DlgQTEResult _resultUI;

		public int _stageID;

		public float _startTime;

		public ResultUIStage _showStage;

		public const float _firstStageTime = 0.2f;

		public const float _firstStageOffset = 300f;

		public const float _secondStageMinTime = 0.5f;

		public const float _secondStageMoveSpeed = 2f;

		public const float _thirdStageTime = 0.2f;

		public const float _thirdStageSpeed = 1000f;
	}

	public class UEQTEBtn
	{
		public DlgQTEBtn uiBtn;

		public UECounter cnt = new UECounter();

		public UECounter delayCnt = new UECounter();

		public QTE_RESULT result = QTE_RESULT.UNKNOWN;
	}

	public class UEQTEDamageCell
	{
		public enum DamageCellMoveStage
		{
			FIRST = 0,
			SECOND = 1,
			LAST = 2,
			FINISHED = 3,
			START = 4
		}

		public DlgQTEDamageCell damageCellUI;

		public DamageCellMoveStage moveStage = DamageCellMoveStage.FINISHED;

		public float startTime;

		public const float _firstStageOffset = -200f;

		public const float _thirdStageOffset = 100f;

		public const float _firstStageTime = 0.2f;

		public const float _secondStageTime = 0.5f;

		public const float _thirdStageTime = 0.2f;
	}

	private int _curStageIndex;

	private List<UEQTEBtn> curQTEBtns = new List<UEQTEBtn>();

	private List<UEQTEResult> qteResultList = new List<UEQTEResult>();

	private List<int> damageList = new List<int>();

	private CHARACTER_CLASS_CONFIG _dataConfig;

	private GameObject _qteBtnObj;

	private GameObject _qteResultObj;

	private Object _clickBtnEffect;

	private Object _initBtnEffect;

	private DlgQTE _qtePanel;

	private bool _isStageFinished;

	private bool _isdamageShow;

	private float _curTotalDamage;

	private float _destTotalDamage;

	private float _damageIncSpeed;

	private UEQTEDamageCell _damageCell = new UEQTEDamageCell();

	private UECounter _quitCounter = new UECounter();

	private const float RESULT_BAD1 = 0.2f;

	private const float RESULT_GOOD1 = 0.4f;

	private const float RESULT_PERFECT = 0.6f;

	private const float RESULT_GOOD2 = 0.8f;

	private const float RESULT_BAD2 = 1f;

	private const float BAD_LEVEL = 0.5f;

	private const float GOOD_LEVEL = 1f;

	private const float PERFECT_LEVEL = 2f;

	private Color colorBad = new Color(58f / 255f, 242f / 255f, 179f / 255f, 1f);

	private Color colorGood = new Color(40f / 255f, 156f / 255f, 1f, 1f);

	private Color colorPerfect = new Color(1f, 162f / 255f, 0f, 1f);

	private List<UEQTEResult> deleteResulte = new List<UEQTEResult>();

	public int lastSendQTESkillId { get; set; }

	public void Init(CHARACTER_CLASS_CONFIG dataConfig)
	{
		if (dataConfig != null)
		{
			_dataConfig = dataConfig;
			_quitCounter.period = 200u;
			_quitCounter.pause = true;
		}
	}

	public void InitQTEEffectRes()
	{
		UEEngineRoot.ResMgr.GetAsset("Effect&UI&Prefabs&UI_ZS_QTE_AnNiu", QTEClickEffectLoadCallBack);
		UEEngineRoot.ResMgr.GetAsset("Effect&UI&Prefabs&UI_DianJin_Lan_XunHuan", QTEInitEffectLoadCallBack);
	}

	public void Close()
	{
		if (_qtePanel != null)
		{
			_qtePanel.Close();
			_qtePanel = null;
		}
		_qteBtnObj = null;
		_qteResultObj = null;
		_damageCell.damageCellUI = null;
		_quitCounter.Reset();
		_quitCounter.pause = true;
		_curStageIndex = 0;
		for (int i = 0; i < curQTEBtns.Count; i++)
		{
			if (curQTEBtns[i].uiBtn != null)
			{
				UEMonoTools.Destroy(curQTEBtns[i].uiBtn.gameObject);
			}
		}
		for (int j = 0; j < qteResultList.Count; j++)
		{
			if (qteResultList[j]._resultUI != null)
			{
				UEMonoTools.Destroy(qteResultList[j]._resultUI.gameObject);
			}
		}
		qteResultList.Clear();
		curQTEBtns.Clear();
		_damageIncSpeed = (_curTotalDamage = (_destTotalDamage = 0f));
		damageList.Clear();
		_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.FINISHED;
		_isdamageShow = false;
		_isStageFinished = false;
		lastSendQTESkillId = -1;
	}

	public void CreateUI()
	{
		_qtePanel = UEGlobal.GetUIMan().OpenDialog<DlgQTE>();
		_qteBtnObj = _qtePanel._qteBtnObj;
		_qteBtnObj.SetActive(false);
		_qteResultObj = _qtePanel._qteResult;
		_qteResultObj.SetActive(false);
		_damageCell.damageCellUI = _qtePanel._qteDamageCell;
		_damageCell.damageCellUI.Hide();
		_qtePanel._totalDamageText.text = "0";
		_damageCell.damageCellUI._damageText.text = "0";
		ResetQTEStage();
	}

	public void QTEClickEffectLoadCallBack(string resName, object obj)
	{
		_clickBtnEffect = obj as Object;
	}

	public void QTEInitEffectLoadCallBack(string resName, object obj)
	{
		_initBtnEffect = obj as Object;
	}

	public void QuitQTE()
	{
		_quitCounter.pause = false;
		for (int i = 0; i < damageList.Count; i++)
		{
			_destTotalDamage += damageList[i];
		}
		damageList.Clear();
		_damageCell.damageCellUI.Hide();
		_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.FINISHED;
		_damageIncSpeed = Mathf.Max(50f, (_destTotalDamage - _curTotalDamage) / 0.2f);
	}

	public void ResetQTEStage()
	{
		_quitCounter.Reset();
		_quitCounter.pause = true;
		_curStageIndex = 0;
		for (int i = 0; i < curQTEBtns.Count; i++)
		{
			if (curQTEBtns[i].uiBtn != null)
			{
				UEMonoTools.Destroy(curQTEBtns[i].uiBtn.gameObject);
				curQTEBtns[i].uiBtn = null;
			}
		}
		for (int j = 0; j < qteResultList.Count; j++)
		{
			if (qteResultList[j]._resultUI != null)
			{
				UEMonoTools.Destroy(qteResultList[j]._resultUI.gameObject);
			}
		}
		qteResultList.Clear();
		curQTEBtns.Clear();
		_qtePanel._qteDamageShowOffset.localPosition = new Vector3(300f, 0f, 0f);
		_qtePanel._totalDamageText.text = "0";
		_damageIncSpeed = (_curTotalDamage = (_destTotalDamage = 0f));
		damageList.Clear();
		_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.FINISHED;
		_damageCell.damageCellUI.Hide();
		_isdamageShow = false;
		_isStageFinished = false;
	}

	public void Tick(uint deltime)
	{
		if (_dataConfig == null)
		{
			return;
		}
		if (curQTEBtns.Count > 0)
		{
			bool flag = true;
			for (int i = 0; i < curQTEBtns.Count; i++)
			{
				if (curQTEBtns[i].result != QTE_RESULT.UNKNOWN)
				{
					if (curQTEBtns[i].uiBtn != null)
					{
						curQTEBtns[i].uiBtn.Hide();
					}
					continue;
				}
				if (curQTEBtns[i].cnt.pause)
				{
					flag = false;
					if (curQTEBtns[i].delayCnt.IncCounter(deltime))
					{
						if (curQTEBtns[i].uiBtn != null)
						{
							curQTEBtns[i].uiBtn.Show();
						}
						curQTEBtns[i].cnt.pause = false;
					}
					continue;
				}
				curQTEBtns[i].cnt.IncCounter(deltime);
				if (curQTEBtns[i].cnt.IsFull())
				{
					curQTEBtns[i].result = QTE_RESULT.BAD;
					CreateUIResult(curQTEBtns[i]);
					continue;
				}
				flag = false;
				if (curQTEBtns[i].uiBtn != null)
				{
					curQTEBtns[i].uiBtn.SetScale(1f - (float)curQTEBtns[i].cnt.counter / (float)curQTEBtns[i].cnt.period);
				}
			}
			if (flag)
			{
				OnStageEnd();
			}
		}
		deleteResulte.Clear();
		for (int j = 0; j < qteResultList.Count; j++)
		{
			UEQTEResult uEQTEResult = qteResultList[j];
			if (uEQTEResult._resultUI == null)
			{
				deleteResulte.Add(uEQTEResult);
				continue;
			}
			switch (uEQTEResult._showStage)
			{
			case UEQTEResult.ResultUIStage.FIRST:
			{
				float num5 = Time.time - uEQTEResult._startTime;
				if (num5 <= 0.2f)
				{
					float num6 = num5 / 0.2f;
					float num7 = (1f - num6) * 300f;
					Vector3 localPosition = uEQTEResult._resultUI._result.transform.localPosition;
					localPosition.x = num7;
					uEQTEResult._resultUI._result.transform.localPosition = localPosition;
					uEQTEResult._resultUI._result.color = new Color(1f, 1f, 1f, num6);
					Vector3 localPosition2 = uEQTEResult._resultUI._content.transform.localPosition;
					localPosition2.x = 0f - num7;
					uEQTEResult._resultUI._content.transform.localPosition = localPosition2;
					uEQTEResult._resultUI._content.color = new Color(1f, 1f, 1f, num6);
				}
				else
				{
					uEQTEResult._showStage = UEQTEResult.ResultUIStage.SECOND;
					uEQTEResult._startTime = Time.time;
					uEQTEResult._resultUI._content.color = new Color(1f, 1f, 1f, 1f);
					uEQTEResult._resultUI._result.color = new Color(1f, 1f, 1f, 1f);
				}
				break;
			}
			case UEQTEResult.ResultUIStage.SECOND:
			{
				float num3 = Time.time - uEQTEResult._startTime;
				if (num3 > 0.5f && ((_isStageFinished && _curStageIndex == uEQTEResult._stageID) || _curStageIndex > uEQTEResult._stageID))
				{
					uEQTEResult._showStage = UEQTEResult.ResultUIStage.LAST;
					uEQTEResult._startTime = Time.time;
				}
				else
				{
					float num4 = (float)deltime * 0.001f * 2f;
					uEQTEResult._resultUI._result.transform.localPosition += new Vector3(num4, 0f, 0f);
					uEQTEResult._resultUI._content.transform.localPosition += new Vector3(0f - num4, 0f, 0f);
				}
				break;
			}
			case UEQTEResult.ResultUIStage.LAST:
			{
				float num = Time.time - uEQTEResult._startTime;
				if (num <= 0.2f)
				{
					float a = 1f - num / 0.2f;
					float num2 = (float)deltime * 0.001f * 1000f;
					uEQTEResult._resultUI._result.transform.localPosition += new Vector3(num2, 0f, 0f);
					uEQTEResult._resultUI._result.color = new Color(1f, 1f, 1f, a);
					uEQTEResult._resultUI._content.transform.localPosition += new Vector3(0f - num2, 0f, 0f);
					uEQTEResult._resultUI._content.color = new Color(1f, 1f, 1f, a);
				}
				else
				{
					uEQTEResult._showStage = UEQTEResult.ResultUIStage.FINISHED;
					uEQTEResult._resultUI.Hide();
				}
				break;
			}
			case UEQTEResult.ResultUIStage.FINISHED:
				deleteResulte.Add(uEQTEResult);
				break;
			}
		}
		for (int k = 0; k < deleteResulte.Count; k++)
		{
			qteResultList.Remove(deleteResulte[k]);
			if (deleteResulte[k]._resultUI != null)
			{
				UEMonoTools.Destroy(deleteResulte[k]._resultUI.gameObject);
			}
			deleteResulte[k] = null;
		}
		if (_damageCell.damageCellUI != null)
		{
			if (damageList.Count > 0 && _damageCell.moveStage == UEQTEDamageCell.DamageCellMoveStage.FINISHED)
			{
				_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.FIRST;
				_damageCell.damageCellUI.Show();
				_damageCell.damageCellUI._damageText.text = damageList[0].ToString();
				_damageCell.startTime = Time.time;
			}
			switch (_damageCell.moveStage)
			{
			case UEQTEDamageCell.DamageCellMoveStage.FIRST:
			{
				float num11 = Time.time - _damageCell.startTime;
				if (num11 <= 0.2f)
				{
					float num12 = num11 / 0.2f;
					float x2 = (1f - num12) * -200f;
					_damageCell.damageCellUI.transform.localPosition = new Vector3(x2, 0f, 0f);
					_damageCell.damageCellUI._damageText.color = new Color(1f, 1f, 1f, num12);
					break;
				}
				if (damageList.Count > 1)
				{
					_destTotalDamage += damageList[0];
					_damageIncSpeed = Mathf.Max(50f, _destTotalDamage - _curTotalDamage);
					damageList.RemoveAt(0);
					_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.LAST;
				}
				else
				{
					_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.SECOND;
				}
				_damageCell.startTime = Time.time;
				break;
			}
			case UEQTEDamageCell.DamageCellMoveStage.SECOND:
			{
				float num10 = Time.time - _damageCell.startTime;
				if (!(num10 <= 0.5f))
				{
					_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.LAST;
					_damageCell.startTime = Time.time;
					if (damageList.Count < 1)
					{
						UELogMan.LogError("damage list count is 0!");
						break;
					}
					_destTotalDamage += damageList[0];
					_damageIncSpeed = Mathf.Max(50f, _destTotalDamage - _curTotalDamage);
					damageList.RemoveAt(0);
				}
				break;
			}
			case UEQTEDamageCell.DamageCellMoveStage.LAST:
			{
				float num8 = Time.time - _damageCell.startTime;
				if (num8 <= 0.2f)
				{
					float num9 = num8 / 0.2f;
					float x = num9 * 100f;
					_damageCell.damageCellUI.transform.localPosition = new Vector3(x, 0f, 0f);
					_damageCell.damageCellUI._damageText.color = new Color(1f, 1f, 1f, 1f - num9);
				}
				else
				{
					_damageCell.moveStage = UEQTEDamageCell.DamageCellMoveStage.FINISHED;
					_damageCell.damageCellUI.Hide();
				}
				break;
			}
			}
		}
		if (_destTotalDamage != _curTotalDamage)
		{
			_curTotalDamage += (float)deltime * 0.001f * _damageIncSpeed;
			if (_curTotalDamage > _destTotalDamage)
			{
				_curTotalDamage = _destTotalDamage;
			}
			_qtePanel._totalDamageText.text = "+" + (int)_curTotalDamage/*cast due to constrained. prefix*/;
		}
		else
		{
			if (_quitCounter.pause)
			{
				return;
			}
			if (!_quitCounter.IncCounter(deltime) && _qtePanel != null && _qtePanel._qteDamageShowOffset != null && _qtePanel._qteDamageShowOffset.transform != null)
			{
				Vector3 localPosition3 = _qtePanel._qteDamageShowOffset.transform.localPosition;
				localPosition3.x = 300f * (float)_quitCounter.counter / (float)_quitCounter.period;
				_qtePanel._qteDamageShowOffset.transform.localPosition = localPosition3;
				return;
			}
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.DoRealQuitQTE();
			}
		}
	}

	private void OnStageEnd()
	{
		float num = 0f;
		for (int i = 0; i < curQTEBtns.Count; i++)
		{
			if (curQTEBtns[i].uiBtn != null)
			{
				UEMonoTools.Destroy(curQTEBtns[i].uiBtn.gameObject);
				curQTEBtns[i].uiBtn = null;
			}
			switch (curQTEBtns[i].result)
			{
			case QTE_RESULT.BAD:
				num += 0.5f;
				break;
			case QTE_RESULT.GOOD:
				num++;
				break;
			case QTE_RESULT.PERFECT:
				num += 2f;
				break;
			case QTE_RESULT.UNKNOWN:
				UELogMan.LogError("QTE Stage is not end!");
				break;
			}
		}
		if (_dataConfig != null)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			lastSendQTESkillId = _dataConfig.qte_stage[_curStageIndex].trigger_skill_id;
			hostPlayer.skillHandeler.CastSkill(lastSendQTESkillId, true, (int)(num * (float)_dataConfig.qte_stage[_curStageIndex].valuePerLevel), true);
		}
		curQTEBtns.Clear();
		_curStageIndex++;
		_isStageFinished = true;
	}

	public void ShowQTE()
	{
		if (_qtePanel == null)
		{
			CreateUI();
		}
		if (_dataConfig == null || _curStageIndex >= _dataConfig.qte_stage_num)
		{
			return;
		}
		_isStageFinished = false;
		curQTEBtns.Clear();
		for (int i = 0; i < _dataConfig.qte_stage[_curStageIndex].btns.Length && _dataConfig.qte_stage[_curStageIndex].btns[i].show_duration_mill > 0; i++)
		{
			UEQTEBtn uEQTEBtn = new UEQTEBtn();
			uEQTEBtn.delayCnt.period = (uint)_dataConfig.qte_stage[_curStageIndex].btns[i].show_delay_mill;
			uEQTEBtn.cnt.period = (uint)_dataConfig.qte_stage[_curStageIndex].btns[i].show_duration_mill;
			CreateUIBtn(uEQTEBtn, i);
			if (uEQTEBtn.delayCnt.period != 0)
			{
				uEQTEBtn.cnt.pause = true;
				if (uEQTEBtn.uiBtn != null)
				{
					uEQTEBtn.uiBtn.Hide();
				}
			}
			curQTEBtns.Add(uEQTEBtn);
		}
	}

	private void CreateUIBtn(UEQTEBtn btn, int index)
	{
		if (!(_qteBtnObj != null) || _dataConfig == null)
		{
			return;
		}
		GameObject gameObject = UEMonoTools.Instantiate(_qteBtnObj) as GameObject;
		btn.uiBtn = gameObject.GetComponent<DlgQTEBtn>();
		float num = 1f;
		if (UIRoot.list != null && UIRoot.list.Count > 0)
		{
			num = UIRoot.list[0].pixelSizeAdjustment;
		}
		Vector3 localPosition = new Vector3((float)Screen.width * _dataConfig.qte_stage[_curStageIndex].btns[index].posX * num, (float)Screen.height * _dataConfig.qte_stage[_curStageIndex].btns[index].posY * num, 0f);
		gameObject.transform.parent = _qtePanel._qteBtnParent.transform;
		gameObject.transform.localPosition = localPosition;
		gameObject.transform.localScale = Vector3.one;
		if (btn.uiBtn != null)
		{
			btn.uiBtn.Init(_qtePanel, OnUIBtnClick);
			btn.uiBtn.Show();
			if (_initBtnEffect != null)
			{
				GameObject gameObject2 = UEMonoTools.Instantiate(_initBtnEffect) as GameObject;
				gameObject2.transform.parent = btn.uiBtn._effectNode;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localScale = Vector3.one;
				gameObject2.transform.localRotation = Quaternion.identity;
				UEGameObjectUtil.SetLayer(gameObject2, btn.uiBtn.gameObject.layer);
			}
			UEUITools.PlayTween(btn.uiBtn.gameObject, _qtePanel._btnStartTweenGroup);
		}
	}

	private void CreateUIResult(UEQTEBtn btn)
	{
		if (_qteResultObj != null && btn != null && btn.uiBtn != null && _qtePanel != null && _qtePanel._qteBtnParent != null)
		{
			GameObject gameObject = UEMonoTools.Instantiate(_qteResultObj) as GameObject;
			gameObject.transform.parent = _qtePanel._qteBtnParent.transform;
			gameObject.transform.localPosition = btn.uiBtn.transform.localPosition;
			gameObject.transform.localScale = Vector3.one;
			DlgQTEResult component = gameObject.GetComponent<DlgQTEResult>();
			component.Show();
			string name = string.Empty;
			int percent = 0;
			Color white = Color.white;
			switch (btn.result)
			{
			case QTE_RESULT.BAD:
				name = UEGlobal.GetString("QTE_BAD");
				percent = (int)((float)_dataConfig.qte_stage[_curStageIndex].valuePerLevel * 0.5f);
				white = colorBad;
				break;
			case QTE_RESULT.GOOD:
				name = UEGlobal.GetString("QTE_GOOD");
				percent = (int)((float)_dataConfig.qte_stage[_curStageIndex].valuePerLevel * 1f);
				white = colorGood;
				break;
			case QTE_RESULT.PERFECT:
				name = UEGlobal.GetString("QTE_PERFECT");
				percent = (int)((float)_dataConfig.qte_stage[_curStageIndex].valuePerLevel * 2f);
				white = colorPerfect;
				break;
			case QTE_RESULT.UNKNOWN:
				UELogMan.LogError("should not happen!");
				break;
			}
			component.SetSpriteName(name, percent, white);
			UEQTEResult uEQTEResult = new UEQTEResult();
			uEQTEResult._resultUI = component;
			uEQTEResult._stageID = _curStageIndex;
			uEQTEResult._startTime = Time.time;
			qteResultList.Add(uEQTEResult);
		}
	}

	private void OnUIBtnClick(DlgQTEBtn btn)
	{
		for (int i = 0; i < curQTEBtns.Count; i++)
		{
			if (curQTEBtns[i].uiBtn == btn && curQTEBtns[i].result == QTE_RESULT.UNKNOWN)
			{
				curQTEBtns[i].result = GetClickResult(curQTEBtns[i]);
				CreateUIResult(curQTEBtns[i]);
				ShowClickEffect(curQTEBtns[i]);
				break;
			}
		}
	}

	private void ShowClickEffect(UEQTEBtn btn)
	{
		if (_clickBtnEffect != null && btn != null && btn.uiBtn != null && _qtePanel != null && _qtePanel._qteBtnParent != null)
		{
			GameObject gameObject = UEMonoTools.Instantiate(_clickBtnEffect) as GameObject;
			gameObject.transform.parent = _qtePanel._qteBtnParent.transform;
			gameObject.transform.localPosition = btn.uiBtn.transform.localPosition;
			gameObject.transform.localScale = Vector3.one;
			UEGameObjectUtil.SetLayer(gameObject, _qtePanel._qteBtnParent.layer);
		}
	}

	private QTE_RESULT GetClickResult(UEQTEBtn btn)
	{
		if (btn == null)
		{
			return QTE_RESULT.UNKNOWN;
		}
		float num = (float)btn.cnt.counter / (float)btn.cnt.period;
		if (num <= 0.2f)
		{
			return QTE_RESULT.BAD;
		}
		if (num > 0.2f && num <= 0.4f)
		{
			return QTE_RESULT.GOOD;
		}
		if (num > 0.4f && num <= 0.6f)
		{
			return QTE_RESULT.PERFECT;
		}
		if (num > 0.6f && num <= 0.8f)
		{
			return QTE_RESULT.GOOD;
		}
		if (num > 0.8f && num <= 1f)
		{
			return QTE_RESULT.BAD;
		}
		return QTE_RESULT.UNKNOWN;
	}

	public void ShowSkillDamageInQTE(int skillID, int damage)
	{
		if (_dataConfig == null)
		{
			return;
		}
		bool flag = false;
		if (skillID == _dataConfig.qte_enter_skill_id)
		{
			flag = true;
		}
		if (!flag)
		{
			for (int i = 0; i < _dataConfig.qte_stage_num; i++)
			{
				if (_dataConfig.qte_stage[i].trigger_skill_id == skillID)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		damageList.Add(damage);
		if (!_isdamageShow)
		{
			TweenPosition tweenPosition = _qtePanel._qteDamageShowOffset.gameObject.GetComponent<TweenPosition>();
			if (tweenPosition == null)
			{
				tweenPosition = _qtePanel._qteDamageShowOffset.gameObject.AddComponent<TweenPosition>();
			}
			tweenPosition.from = _qtePanel._qteDamageShowOffset.localPosition;
			tweenPosition.to = Vector3.zero;
			tweenPosition.duration = 0.2f;
			tweenPosition.style = UITweener.Style.Once;
			tweenPosition.method = UITweener.Method.Linear;
			tweenPosition.Play();
			_isdamageShow = true;
		}
	}
}
