using System.Collections.Generic;
using UnityEngine;

public class UETipTweenMan
{
	public interface ITipTween
	{
		float GetNextTipTime();
	}

	public enum TipTweenType
	{
		Exp = 0,
		LvlUp = 1,
		FightPoint = 2,
		Prop = 3,
		ServerLevelChange = 4
	}

	public abstract class TipTweenBase
	{
		protected object[] mParams;

		protected UETipTweenMan mTipTweenMan;

		private UECounter mCurCounter = new UECounter();

		public abstract bool DoPlayTween();

		public virtual void SetParam(object[] p)
		{
			mParams = p;
		}

		public void Tick(uint deltime)
		{
			if (mCurCounter != null)
			{
				mCurCounter.IncCounter(deltime);
				if (mCurCounter.IsFull())
				{
					FinishTween();
					mCurCounter.Reset();
				}
			}
		}

		protected float GetNextTipTime(DlgChild dlg)
		{
			ITipTween tipTween = dlg as ITipTween;
			if (tipTween != null)
			{
				return tipTween.GetNextTipTime();
			}
			return 0f;
		}

		protected void StartCounter(DlgChild dlg)
		{
			mCurCounter.period = (uint)(GetNextTipTime(dlg) * 1000f);
			mCurCounter.Reset();
		}

		protected void FinishTween()
		{
			if (mTipTweenMan != null)
			{
				mTipTweenMan.FinishTween(this);
			}
		}
	}

	public class TipTweenFightPower : TipTweenBase
	{
		public TipTweenFightPower(UETipTweenMan tipTweenMan)
		{
			mTipTweenMan = tipTweenMan;
		}

		public override bool DoPlayTween()
		{
			DlgFightPower dlgFightPower = UEGlobal.GetUIMan().GetDialog<DlgFightPower>();
			if (dlgFightPower == null)
			{
				dlgFightPower = UEGlobal.GetUIMan().OpenDialog<DlgFightPower>();
			}
			if (dlgFightPower != null)
			{
				int prePower = 0;
				int curPower = 0;
				if (mParams != null && mParams.Length >= 2)
				{
					prePower = (int)mParams[0];
					curPower = (int)mParams[1];
				}
				dlgFightPower.SetPower(prePower, curPower);
				StartCounter(dlgFightPower);
				return true;
			}
			return false;
		}
	}

	public class TipTweenExp : TipTweenBase
	{
		public TipTweenExp(UETipTweenMan tipTweenMan)
		{
			mTipTweenMan = tipTweenMan;
		}

		public override bool DoPlayTween()
		{
			DlgLargeExp dialog = UEGlobal.GetUIMan().GetDialog<DlgLargeExp>();
			if (dialog != null && !dialog.IsPlaying)
			{
				dialog.Show(true);
				IncExp inc = null;
				Vector3 pos = Vector3.zero;
				if (mParams != null && mParams.Length >= 2)
				{
					inc = (IncExp)mParams[0];
					pos = (Vector3)mParams[1];
				}
				dialog.PlayTween(inc, pos);
				StartCounter(dialog);
				return true;
			}
			return false;
		}
	}

	public class TipTweenLvlUp : TipTweenBase
	{
		public TipTweenLvlUp(UETipTweenMan tipTweenMan)
		{
			mTipTweenMan = tipTweenMan;
		}

		public override bool DoPlayTween()
		{
			DlgLevelUp dlgLevelUp = UEGlobal.GetUIMan().OpenDialog<DlgLevelUp>();
			if (dlgLevelUp != null)
			{
				StartCounter(dlgLevelUp);
				return true;
			}
			return false;
		}
	}

	public class TipTweenProp : TipTweenBase
	{
		public TipTweenProp(UETipTweenMan tipTweenMan)
		{
			mTipTweenMan = tipTweenMan;
		}

		public override bool DoPlayTween()
		{
			DlgTipProp dlgTipProp = UEGlobal.GetUIMan().OpenDialog<DlgTipProp>();
			if (dlgTipProp != null)
			{
				List<DlgTipProp.PlayerPropInc> incList = null;
				if (mParams != null && mParams.Length >= 1)
				{
					incList = (List<DlgTipProp.PlayerPropInc>)mParams[0];
				}
				dlgTipProp.Init(incList);
				StartCounter(dlgTipProp);
				return true;
			}
			return false;
		}
	}

	public class TipTweenServerLevel : TipTweenBase
	{
		public TipTweenServerLevel(UETipTweenMan tipTweenMan)
		{
			mTipTweenMan = tipTweenMan;
		}

		public override bool DoPlayTween()
		{
			DlgServerLevelUp dlgServerLevelUp = UEGlobal.GetUIMan().OpenDialog<DlgServerLevelUp>();
			if (dlgServerLevelUp != null && dlgServerLevelUp.CanShow())
			{
				StartCounter(dlgServerLevelUp);
				return true;
			}
			return false;
		}
	}

	public const int MAX_COUNT = 10;

	public Queue<TipTweenBase> mTipTweens;

	public UETipTweenMan()
	{
		mTipTweens = new Queue<TipTweenBase>();
	}

	public void AddTween(TipTweenType type, params object[] args)
	{
		if (mTipTweens != null && mTipTweens.Count >= 10)
		{
			return;
		}
		TipTweenBase tipTweenBase = CreateTipTween(type);
		if (tipTweenBase != null)
		{
			tipTweenBase.SetParam(args);
			mTipTweens.Enqueue(tipTweenBase);
			if (mTipTweens.Count <= 1 && !tipTweenBase.DoPlayTween())
			{
				mTipTweens.Dequeue();
			}
		}
	}

	public void FinishTween(TipTweenBase tipTween)
	{
		if (tipTween != null && mTipTweens.Count > 0 && mTipTweens.Peek() == tipTween)
		{
			mTipTweens.Dequeue();
			if (mTipTweens.Count > 0 && !mTipTweens.Peek().DoPlayTween())
			{
				mTipTweens.Dequeue();
			}
		}
	}

	public void ClearTips()
	{
		if (mTipTweens != null)
		{
			mTipTweens.Clear();
		}
	}

	public void Tick(uint deltime)
	{
		if (mTipTweens != null && mTipTweens.Count > 0 && mTipTweens.Peek() != null)
		{
			mTipTweens.Peek().Tick(deltime);
		}
	}

	private TipTweenBase CreateTipTween(TipTweenType type)
	{
		switch (type)
		{
		case TipTweenType.Exp:
			return new TipTweenExp(this);
		case TipTweenType.LvlUp:
			return new TipTweenLvlUp(this);
		case TipTweenType.FightPoint:
			return new TipTweenFightPower(this);
		case TipTweenType.Prop:
			return new TipTweenProp(this);
		case TipTweenType.ServerLevelChange:
			return new TipTweenServerLevel(this);
		default:
			return null;
		}
	}
}
