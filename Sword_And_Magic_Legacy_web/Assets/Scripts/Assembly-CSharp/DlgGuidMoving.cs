using System.Collections;
using UEEngine;
using UnityEngine;

public class DlgGuidMoving : DlgPanel
{
	public const float EFFECT_DURATION = 1f;

	public const int SHOW_TWEEN_ID = 0;

	public UILabel[] _contextLabel;

	public Transform _moving;

	public Transform _attacking;

	public GameObject _effectLoad;

	public Transform _attackPosLoad;

	public string _effect;

	public static bool showEnd;

	private Transform ObjToAlign;

	private Vector3 mDestPoint;

	private Vector2 mDestSize;

	private bool mIsAlignToImg;

	private Transform DlgRoot;

	private bool mIsOpenSkills;

	private bool mTryShowJoystick;

	private bool mTryShowAttack;

	private UECounter mJoyCounter;

	private UECounter mAttackCunter;

	private const int TICK_TIME = 300;

	public string HintText { get; set; }

	public int HintType { get; set; }

	public Vector3 toLeftUp { get; set; }

	public Vector3 toRightDown { get; set; }

	public Vector3 toLeftDown { get; set; }

	public Vector3 toRightUp { get; set; }

	public override void OnInit()
	{
		base.OnInit();
		DlgRoot = base.transform.parent;
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && _effect != null && _effectLoad != null)
		{
			uIMan.AddEffect(_effect, _effectLoad.transform);
		}
		mIsOpenSkills = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		showEnd = true;
		mIsAlignToImg = true;
	}

	public bool AlignToImage(Transform trans)
	{
		mIsAlignToImg = true;
		ObjToAlign = trans;
		if (ObjToAlign == null || !ObjToAlign.gameObject.activeSelf)
		{
			UELogMan.LogMsg("obj is disabled");
			return false;
		}
		Transform transform = null;
		transform = ((!mIsAlignToImg) ? DlgRoot : ObjToAlign.parent);
		mDestPoint = ObjToAlign.transform.localPosition;
		UISprite component = ObjToAlign.GetComponent<UISprite>();
		if (component != null)
		{
			mDestSize = new Vector2(component.width, component.height);
		}
		toLeftUp = transform.TransformPoint(new Vector3(mDestPoint.x - mDestSize.x / 2f, mDestPoint.y + mDestSize.y / 2f, mDestPoint.z));
		toRightDown = transform.TransformPoint(new Vector3(mDestPoint.x + mDestSize.x / 2f, mDestPoint.y - mDestSize.y / 2f, mDestPoint.z));
		toRightUp = transform.TransformPoint(new Vector3(mDestPoint.x + mDestSize.x / 2f, mDestPoint.y + mDestSize.y / 2f, mDestPoint.z));
		toLeftDown = transform.TransformPoint(new Vector3(mDestPoint.x - mDestSize.x / 2f, mDestPoint.y - mDestSize.y / 2f, mDestPoint.z));
		return true;
	}

	// PC: the tutorial names the keyboard keys instead of the virtual joystick / attack button.
	private void ApplyPCHintText()
	{
		if (!UEKeybordInput.IsPCInput())
		{
			return;
		}
		DlgMainSkill.EnableKeyHintsForTutorial();
		if (_contextLabel == null)
		{
			return;
		}
		if (HintType == 2 && _contextLabel.Length > 0 && _contextLabel[0] != null)
		{
			_contextLabel[0].text = string.Format(PCLocalization.GetString("PC_GUIDE_MOVE"), "[ffd200]W A S D[-]");
		}
		else if (HintType == 3 && _contextLabel.Length > 1 && _contextLabel[1] != null)
		{
			_contextLabel[1].text = string.Format(PCLocalization.GetString("PC_GUIDE_ATTACK"), "[ffd200]" + PCInputConfig.GetKeyName(PCInputConfig.Instance.KeyNormalAttack) + "[-]");
		}
	}

	public void ShowInfo()
	{
		base.gameObject.SetActive(true);
		switch (HintType)
		{
		case 2:
			if (!string.IsNullOrEmpty(HintText))
			{
				_contextLabel[0].text = HintText;
			}
			_attacking.gameObject.SetActive(false);
			_moving.gameObject.SetActive(false);
			_effectLoad.gameObject.SetActive(true);
			mTryShowJoystick = true;
			StartCoroutine(OpenJoystick());
			break;
		case 3:
			if (!string.IsNullOrEmpty(HintText))
			{
				_contextLabel[1].text = HintText;
			}
			_moving.gameObject.SetActive(false);
			if (mIsOpenSkills)
			{
				mIsOpenSkills = false;
				_attacking.position = _attackPosLoad.position;
				_attacking.localPosition += new Vector3((0f - mDestSize.x) / 2f, mDestSize.y / 2f, 0f);
				_effectLoad.transform.position = _attackPosLoad.position;
				_effectLoad.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
				_effectLoad.SetActive(false);
				_effectLoad.SetActive(true);
				mTryShowAttack = true;
				StartCoroutine(OpenAttackButton());
			}
			else
			{
				UEMonoTools.Destroy(_effectLoad);
				_attacking.position = toLeftUp;
				_attacking.gameObject.SetActive(true);
				UEUITools.PlayTween(base.gameObject, 0);
			}
			break;
		}
		ApplyPCHintText();
	}

	public IEnumerator OpenAttackButton()
	{
		yield return new WaitForSeconds(1f);
		ShowAttack();
	}

	private void ShowAttack()
	{
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		if (dialog != null && mTryShowAttack)
		{
			dialog.ShowSkillBtns(true);
			_attacking.gameObject.SetActive(true);
			UEUITools.PlayTween(base.gameObject, 0);
			mTryShowAttack = false;
			ApplyPCHintText();
		}
	}

	public IEnumerator OpenJoystick()
	{
		yield return new WaitForSeconds(1f);
		ShowJoystick();
	}

	private void ShowJoystick()
	{
		if (mTryShowJoystick)
		{
			UEGlobal.GetUIMan().OpenDialog<DlgJoystick>();
			_moving.gameObject.SetActive(true);
			UEUITools.PlayTween(base.gameObject, 0);
			mTryShowJoystick = false;
			ApplyPCHintText();
		}
	}

	public override void ResetLayer()
	{
		SetTopLayer();
	}

	protected override void Update()
	{
		base.Update();
		if (mTryShowJoystick)
		{
			if (mJoyCounter == null)
			{
				mJoyCounter = new UECounter();
				mJoyCounter.period = 1000u;
			}
			if (mJoyCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
			{
				mJoyCounter.Reset();
				ShowJoystick();
			}
		}
		if (mTryShowAttack)
		{
			if (mAttackCunter == null)
			{
				mAttackCunter = new UECounter();
				mAttackCunter.period = 1000u;
			}
			if (mAttackCunter.IncCounter((uint)(Time.deltaTime * 1000f)))
			{
				mAttackCunter.Reset();
				ShowAttack();
			}
		}
	}
}
