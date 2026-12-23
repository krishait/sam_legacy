using UnityEngine;

public abstract class DlgLeagueActivityPush : DlgPanel
{
	public DlgButton GrayBtn;

	public DlgButton GoldBtn;

	protected bool mIsReady;

	protected int mLine;

	protected int mMapID;

	protected Vector3 mPos;

	public override void OnInit()
	{
		base.OnInit();
		if (GrayBtn != null)
		{
			GrayBtn.SetOnClickCallback(GrayBtnOnClick);
		}
		if (GoldBtn != null)
		{
			GoldBtn.SetOnClickCallback(ReadyBtnOnClick);
		}
	}

	private void GrayBtnOnClick()
	{
		if (HasAuthority())
		{
			ChooseTarget();
		}
		else
		{
			ShowNotify();
		}
	}

	protected abstract bool HasAuthority();

	protected abstract void ChooseTarget();

	protected abstract void ShowNotify();

	protected virtual void ReadyBtnOnClick()
	{
		if (HasAuthority())
		{
			ChooseTarget();
		}
		else
		{
			StartNavgate();
		}
	}

	public virtual void Init(bool isReady, int line, int mapID, Vector3 pos)
	{
		mIsReady = isReady;
		mLine = line;
		mMapID = mapID;
		mPos = pos;
		if (GrayBtn != null)
		{
			GrayBtn.Show(!mIsReady);
		}
		if (GoldBtn != null)
		{
			GoldBtn.Show(mIsReady);
		}
	}

	public void StartNavgate()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEHostInstr uEHostInstr = null;
			if (mLine > 0)
			{
				uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_CHANGE_LINE);
				uEHostInstr.lineID = mLine;
			}
			UEGlobal.GetHostPlayer().NavToPos(mPos, mMapID, uEHostInstr, true);
		}
	}
}
