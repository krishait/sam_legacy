public class DlgTargetMain : DlgPanel
{
	public DlgTarget NormalTarget;

	public DlgTarget BossTarget;

	public DlgElsePlayerBuff ElseBuff;

	private DlgTarget mCurTarget;

	public override void OnInit()
	{
		base.OnInit();
		if (NormalTarget != null)
		{
			NormalTarget.Hide();
		}
		if (BossTarget != null)
		{
			BossTarget.Hide();
		}
	}

	public DlgTarget GetCurTarget()
	{
		return mCurTarget;
	}

	public void TargetUpdate()
	{
		if (UEGlobal.GetHostPlayer() == null)
		{
			return;
		}
		DlgMain dialog = UEGlobal.GetUIMan().GetDialog<DlgMain>();
		bool flag = false;
		long selTarget = UEGlobal.GetHostPlayer().GetSelTarget();
		if (selTarget == 0)
		{
			if (BossTarget != null && BossTarget.IsShow())
			{
				BossTarget.TargetUpdate();
			}
			if (NormalTarget != null && NormalTarget.IsShow())
			{
				NormalTarget.TargetUpdate();
			}
			mCurTarget = null;
			if (ElseBuff != null)
			{
				ElseBuff.SetBuffInfo(null);
			}
			if (dialog != null)
			{
				dialog.ShowChangeViewBtn(true);
			}
			return;
		}
		if (UENetDef.IsNPCID(selTarget))
		{
			UENPC nPC = UEGlobal.GetNPC(selTarget);
			if (nPC != null && nPC.MonDataConf != null && nPC.MonDataConf.name_panel == 5)
			{
				flag = true;
			}
		}
		if (flag)
		{
			if (NormalTarget != null && NormalTarget.IsShow())
			{
				NormalTarget.Hide();
			}
			mCurTarget = BossTarget;
			BossTarget.TargetUpdate();
			if (dialog != null)
			{
				dialog.ShowChangeViewBtn(false);
			}
		}
		else
		{
			if (BossTarget != null && BossTarget.IsShow())
			{
				BossTarget.Hide();
			}
			mCurTarget = NormalTarget;
			NormalTarget.TargetUpdate();
			if (dialog != null)
			{
				dialog.ShowChangeViewBtn(true);
			}
		}
	}
}
