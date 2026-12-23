using System.Collections.Generic;
using GNET.Common;

public class UEGSS2CTaskList : UEGSCmd
{
	public List<InfoTask> _taskList = new List<InfoTask>();

	public List<uint> _achievementList = new List<uint>();

	public List<BountyFinishState> _bountyFinishState = new List<BountyFinishState>();

	public FinishedTaskInfo _finishedTaskList = new FinishedTaskInfo();

	public TaskFinishCounterInfo _taskFinishCounterInfo = new TaskFinishCounterInfo();

	public UEGSS2CTaskList()
		: base(115)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		uint num = os.unmarshal_uint();
		for (uint num2 = 0u; num2 < num; num2++)
		{
			InfoTask infoTask = new InfoTask();
			infoTask.UnMarshal(os);
			_taskList.Add(infoTask);
		}
		num = os.unmarshal_uint();
		for (uint num3 = 0u; num3 < num; num3++)
		{
			_achievementList.Add(os.unmarshal_uint());
		}
		num = os.unmarshal_uint();
		for (uint num4 = 0u; num4 < num; num4++)
		{
			BountyFinishState bountyFinishState = new BountyFinishState();
			bountyFinishState.UnMarshal(os);
			_bountyFinishState.Add(bountyFinishState);
		}
		_finishedTaskList.UnMarshal(os);
		_taskFinishCounterInfo.UnMarshal(os);
	}
}
