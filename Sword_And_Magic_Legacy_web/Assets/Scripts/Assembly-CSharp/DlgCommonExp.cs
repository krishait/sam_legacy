using UnityEngine;

public class DlgCommonExp : DlgPanel
{
	public float DIVIDING_EXP_VALUE = -1f;

	public float DIVIDING_EXP_RATE = -1f;

	public DlgLargeExp _largeExp;

	public Transform _mainTask;

	public Transform _regionTask;

	public Transform _center;

	private IncExp mCurCmd;

	public override void OnInit()
	{
		base.OnInit();
		_largeExp = GetDialog<DlgLargeExp>();
		_largeExp.Hide();
	}

	public void ReceiveExp(UEGSS2CReceiveExp cmd, long curExp, int level)
	{
		if (!IsShow())
		{
			Show(true);
		}
		mCurCmd = new IncExp(cmd.exp, curExp, level);
		Vector3 vector = new Vector3(0f, 0f, 0f);
		switch (cmd.reason)
		{
		case 4:
		{
			UETaskMan taskMan = UEGlobal.GetTaskMan();
			if (taskMan == null)
			{
				break;
			}
			UETaskDef.UETask taskTempByID = taskMan.GetTaskTempByID((uint)cmd.param);
			if (taskTempByID != null)
			{
				if (taskTempByID.IsKeyTask())
				{
					vector = _mainTask.position;
				}
				else if (taskTempByID.IsRegionTask())
				{
					vector = _regionTask.position;
				}
			}
			break;
		}
		case 5:
		{
			UIManager uIMan2 = UEGlobal.GetUIMan();
			if (uIMan2 == null)
			{
				return;
			}
			vector = uIMan2.GetLastHitButton().gameObject.transform.position;
			break;
		}
		case 2:
			vector = cmd.pos;
			vector = Camera.main.WorldToScreenPoint(vector);
			vector.z = 0f;
			vector = UICamera.currentCamera.ScreenToWorldPoint(vector);
			break;
		default:
		{
			UIManager uIMan = UEGlobal.GetUIMan();
			if (uIMan == null)
			{
				return;
			}
			vector = _center.position;
			break;
		}
		}
		_largeExp.GetCurLevelNeedExp(mCurCmd.curLevel);
		float num = ((!(DIVIDING_EXP_VALUE > 0f)) ? (DIVIDING_EXP_RATE * (float)_largeExp.CurLevelNeedExp) : DIVIDING_EXP_VALUE);
		if ((float)mCurCmd.expInc < num)
		{
			DlgTip3DMan dlgTip3DMan = UEGlobal.GetUIMan().OpenDialog<DlgTip3DMan>();
			if (dlgTip3DMan != null)
			{
				dlgTip3DMan.ShowSmallExpTip(vector, mCurCmd.expInc);
			}
			if (!_largeExp.IsPlaying)
			{
				Hide();
			}
		}
		else if (!_largeExp.IsPlaying && UEGlobal.GetTipTweenMan() != null)
		{
			UEGlobal.GetTipTweenMan().AddTween(UETipTweenMan.TipTweenType.Exp, mCurCmd, vector);
		}
	}
}
