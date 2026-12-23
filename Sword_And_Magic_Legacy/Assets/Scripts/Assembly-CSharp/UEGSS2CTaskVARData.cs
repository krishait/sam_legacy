using GNET.Common;
using UEEngine;

public class UEGSS2CTaskVARData : UEGSCmd
{
	public TaskNotifyBase taskBase = new TaskNotifyBase();

	public NotifyNewTask notifyNewTask;

	public NotifySlotSetNum notifySlotSetNum;

	public NotifyTaskFinished notifyTaskFinished;

	public NotifyTaskError notifyTaskError;

	public NotifySubTargetFinished notifySubTargetFinished;

	public NotifyProtectObj notifyProtectObj;

	public NotifyFinishTime notifyFinishTime;

	public UEGSS2CTaskVARData()
		: base(116)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		taskBase.UnMarshal(os);
		switch (taskBase.reason)
		{
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_NEW:
			notifyNewTask = new NotifyNewTask();
			notifyNewTask.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_SLOT_SET_NUM:
			notifySlotSetNum = new NotifySlotSetNum();
			notifySlotSetNum.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_FINISHED:
			notifyTaskFinished = new NotifyTaskFinished();
			notifyTaskFinished.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_ERROR_CODE:
			notifyTaskError = new NotifyTaskError();
			notifyTaskError.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_COMPLETE:
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_GIVE_UP:
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_COMPLETE_AWARD:
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_REMOVE_FINISH_RECORD:
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_CLEAR_FIN_REC:
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_SUB_FINISHED:
			notifySubTargetFinished = new NotifySubTargetFinished();
			notifySubTargetFinished.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_PROTECT_OBJ:
			notifyProtectObj = new NotifyProtectObj();
			notifyProtectObj.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_FINISH_TIME:
			notifyFinishTime = new NotifyFinishTime();
			notifyFinishTime.UnMarshal(os);
			break;
		case UETaskDef.ServerNotification.TASK_SVR_NOTIFY_DEBUG_ACTIVE_LIST:
		{
			uint num = os.unmarshal_uint();
			string text = "cur Active Tasks,size = " + num + " : ";
			for (uint num2 = 0u; num2 < num; num2++)
			{
				text += os.unmarshal_uint();
				text = ((num2 + 1 >= num) ? (text + ".") : (text + ","));
			}
			UELogMan.LogError(text);
			break;
		}
		default:
			UELogMan.LogError("unprocessed task cmd reason! " + taskBase.reason);
			break;
		}
	}
}
