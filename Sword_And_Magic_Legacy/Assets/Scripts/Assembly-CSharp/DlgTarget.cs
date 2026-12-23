using UnityEngine;

public class DlgTarget : DlgChild
{
	public UILabel _name;

	public UILabel _lv;

	public DlgHPProgress _hpBar;

	public UISlider _breakValue;

	public UISlider _skillValue;

	public UILabel _skillNameLabel;

	public DlgButton _operateBtn;

	public DlgButton TargetBtn;

	public UILabel TargetLabel;

	public UISprite Icon;

	public DlgContainer DetailContainer;

	public DlgPlayerRage _playerRage;

	protected bool ChangeTarget;

	private long mPreTargetId;

	private long mCurTargetId;

	private long mTTId;

	private float mTotalTime;

	private float mCurTime;

	private bool mSkillForward;

	private TweenAlpha mSkillTweenAlpha;

	private TweenPosition mSkillTweenPostion;

	private float mDefaultAlpha;

	private Vector3 mDefaultPostion;

	private bool preRageState;

	public override void OnInit()
	{
		base.OnInit();
		if (_operateBtn != null)
		{
			_operateBtn.SetOnClickCallback(OnOperateClick);
		}
		if (TargetBtn != null)
		{
			TargetBtn.SetOnClickCallback(OnTargetClick);
		}
		if (_skillValue != null)
		{
			mSkillTweenAlpha = _skillValue.gameObject.GetComponent<TweenAlpha>();
			mSkillTweenPostion = _skillValue.gameObject.GetComponent<TweenPosition>();
			if (mSkillTweenAlpha != null)
			{
				mSkillTweenAlpha.onFinished.Add(new EventDelegate(SkillTweenOver));
			}
			mDefaultPostion = _skillValue.transform.localPosition;
			mDefaultAlpha = _skillValue.alpha;
		}
		if (_playerRage != null)
		{
			_playerRage.HideRageUI();
		}
	}

	public void TargetUpdate()
	{
		if (UEGlobal.GetHostPlayer() == null)
		{
			return;
		}
		long selTarget = UEGlobal.GetHostPlayer().GetSelTarget();
		if (selTarget == 0)
		{
			Hide();
			ShowOperateMenu(false);
			return;
		}
		mPreTargetId = mCurTargetId;
		if (selTarget != mCurTargetId)
		{
			mCurTargetId = selTarget;
			_skillValue.gameObject.SetActive(false);
			ShowOperateMenu(false);
		}
		if (UENetDef.IsPlayerID(selTarget))
		{
			UpdateTargetPlayer(selTarget);
		}
		else if (UENetDef.IsNPCID(selTarget))
		{
			UpdateTargetNpc(selTarget);
		}
		if (_skillValue.gameObject.activeSelf)
		{
			mCurTime += Time.deltaTime;
			if (mSkillForward)
			{
				_skillValue.value = mCurTime / mTotalTime;
			}
			else
			{
				_skillValue.value = 1f - mCurTime / mTotalTime;
			}
			if (mCurTime >= mTotalTime)
			{
				HideSkillProgress();
			}
		}
	}

	protected void UpdateTargetPlayer(long iTargetID)
	{
		UEPlayer player = UEGlobal.GetPlayer(iTargetID);
		if (player == null || player.MaxHP == 0)
		{
			Hide();
			return;
		}
		Show();
		if (DetailContainer != null)
		{
			DetailContainer.Show(player.ShowDetailTarget());
		}
		if (Icon != null)
		{
			Icon.gameObject.SetActive(true);
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetProfIcon(player.Profession));
		}
		if (player.RenameTime > 0)
		{
			_name.text = player.Name;
			UIUtility.AppendDebugMaxHP(_name, player.CurHP, player.MaxHP);
		}
		else
		{
			_name.text = string.Empty;
		}
		_name.color = player.GetNameColor();
		_lv.text = UEGlobal.GetString("LEVEL") + player.Level;
		_lv.color = player.GetNameColor();
		if (player.MaxHP != 0)
		{
			if (mPreTargetId == mCurTargetId)
			{
				if (_hpBar != null)
				{
					_hpBar.SetValue(player.CurHP, player.MaxHP);
				}
				ChangeTarget = false;
			}
			else
			{
				if (_hpBar != null)
				{
					_hpBar.SetValue(player.CurHP, player.MaxHP, 1, false);
				}
				ChangeTarget = true;
			}
		}
		_breakValue.gameObject.SetActive(false);
		mTTId = player.GetSelTarget();
		UpdateTT();
		if (_playerRage != null)
		{
			_playerRage.SetPlayerId(iTargetID);
		}
	}

	protected virtual void UpdateTargetNpc(long iTargetID)
	{
		UENPC nPC = UEGlobal.GetNPC(iTargetID);
		if (nPC == null || nPC.MaxHP == 0)
		{
			Hide();
			return;
		}
		Show();
		if (DetailContainer != null)
		{
			DetailContainer.Show(nPC.ShowDetailTarget());
		}
		if (Icon != null)
		{
			Icon.gameObject.SetActive(false);
		}
		string text = nPC.Name;
		if (!_name.text.Equals(text))
		{
			_name.text = text;
		}
		UIUtility.AppendDebugMaxHP(_name, nPC.CurHP, nPC.MaxHP);
		if (nPC.GetNameColor() != _name.color)
		{
			_name.color = nPC.GetNameColor();
		}
		UEBloodArenaMan bloodArenaMan = UEGlobal.GetBloodArenaMan();
		if (bloodArenaMan != null && bloodArenaMan.IsInBloodArenaInstance())
		{
			if (_lv != null)
			{
				_lv.text = null;
			}
		}
		else
		{
			text = UEGlobal.GetString("LEVEL") + nPC.Level;
			if (!text.Equals(_lv.text))
			{
				_lv.text = text;
			}
			if (_lv.color != nPC.GetNameColor())
			{
				_lv.color = nPC.GetNameColor();
			}
		}
		if (nPC.MaxHP != 0)
		{
			if (mPreTargetId == mCurTargetId)
			{
				if (_hpBar != null)
				{
					_hpBar.SetValue(nPC.CurHP, nPC.MaxHP, nPC.GetHpBarNum());
				}
			}
			else if (_hpBar != null)
			{
				_hpBar.SetValue(nPC.CurHP, nPC.MaxHP, nPC.GetHpBarNum(), false);
			}
		}
		if (nPC.IsMonster() && nPC.MaxBP > 0)
		{
			_breakValue.gameObject.SetActive(true);
			_breakValue.value = (float)nPC.CurBP / (float)nPC.MaxBP;
		}
		else
		{
			_breakValue.gameObject.SetActive(false);
		}
		mTTId = nPC.GetSelTarget();
		UpdateTT();
		if (_playerRage != null)
		{
			_playerRage.HideRageUI();
		}
	}

	private void UpdateTT()
	{
		if (TargetBtn != null && TargetLabel != null)
		{
			UEObject uEObject = UEGlobal.GetObject(mTTId);
			string empty = string.Empty;
			if (uEObject != null && uEObject is UENPC)
			{
				empty = (uEObject as UENPC).Name;
			}
			else if (uEObject != null && uEObject is UEPlayer)
			{
				empty = (uEObject as UEPlayer).Name;
			}
			if (string.IsNullOrEmpty(empty) || mCurTargetId == mTTId)
			{
				TargetBtn.Show(false);
				return;
			}
			TargetLabel.text = empty;
			TargetBtn.Show(true);
		}
	}

	public virtual void ShowSkillProgress(bool forward, float totalTime, float currentTime, string skillName)
	{
		if (!(_skillValue == null))
		{
			mTotalTime = totalTime;
			mCurTime = currentTime;
			mSkillForward = forward;
			if (forward)
			{
				_skillValue.value = ((mTotalTime != 0f) ? (mCurTime / mTotalTime) : 0f);
			}
			else
			{
				_skillValue.value = ((mTotalTime != 0f) ? (1f - mCurTime / mTotalTime) : 1f);
			}
			if (mSkillTweenAlpha != null)
			{
				mSkillTweenAlpha.ResetToBeginning();
				mSkillTweenAlpha.enabled = false;
			}
			if (mSkillTweenPostion != null)
			{
				mSkillTweenPostion.RestToEnd();
				mSkillTweenPostion.enabled = false;
			}
			_skillValue.gameObject.SetActive(true);
			_skillNameLabel.text = skillName;
			_skillValue.transform.localPosition = mDefaultPostion;
			_skillValue.alpha = mDefaultAlpha;
		}
	}

	public virtual void HideSkillProgress()
	{
		_skillValue.gameObject.SetActive(false);
	}

	private void OnOperateClick()
	{
		if (UENetDef.IsPlayerID(mCurTargetId))
		{
			DlgTargetMenu dialog = UEGlobal.GetUIMan().GetDialog<DlgTargetMenu>();
			if ((dialog == null || !dialog.IsShow()) && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())
			{
				ShowOperateMenu(true);
			}
		}
	}

	private void OnTargetClick()
	{
		if (mTTId > 0 && mTTId != UEGlobal.GetHostPlayerID())
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				hostPlayer.UCSelectTarget(mTTId, true);
			}
		}
	}

	private void ShowOperateMenu(bool isShow)
	{
		if (isShow)
		{
			DlgTargetMenu dlgTargetMenu = UEGlobal.GetUIMan().OpenDialog<DlgTargetMenu>();
			if ((bool)dlgTargetMenu)
			{
				dlgTargetMenu.SetPlayer(mCurTargetId);
			}
		}
		else
		{
			UEGlobal.GetUIMan().HideDialog<DlgTargetMenu>();
		}
	}

	public virtual void InterruptSkill()
	{
		if (mSkillTweenAlpha != null)
		{
			mSkillTweenAlpha.ResetToBeginning();
			mSkillTweenAlpha.PlayForward();
			if (mSkillTweenPostion != null)
			{
				mSkillTweenPostion.ResetToBeginning();
				mSkillTweenPostion.PlayForward();
			}
		}
	}

	private void SkillTweenOver()
	{
		if (mSkillTweenPostion != null)
		{
			mSkillTweenPostion.enabled = false;
		}
		if (mSkillTweenAlpha != null)
		{
			mSkillTweenAlpha.enabled = false;
		}
		HideSkillProgress();
	}

	public override void OnHide()
	{
		base.OnHide();
		HideSkillProgress();
		if (_hpBar != null)
		{
			_hpBar.Clear();
		}
	}
}
