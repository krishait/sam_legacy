public class DlgDailyTask : DlgDatelyTaskBase
{
	public override void OnInit()
	{
		base.OnInit();
		RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Daily);
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshData(UETaskUIMan.TASK_DATELY_TYPE.Daily);
	}
}
