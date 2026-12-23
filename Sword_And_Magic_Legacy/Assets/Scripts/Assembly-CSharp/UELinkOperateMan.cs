using System.Collections.Generic;
using System.Xml;

public class UELinkOperateMan
{
	public enum LinkID
	{
		Decompose = 9,
		Charge = 104,
		HomeWelfare = 191
	}

	private enum OPERATE_TYPE
	{
		OPEN_DLG = 1,
		ADD_UIEFFECT = 2,
		NAVIGATE = 3
	}

	private List<OperateBase> mCurOperateList = new List<OperateBase>();

	public bool LinkOperate(LinkID id)
	{
		return LinkOperate((int)id, string.Empty);
	}

	public bool CheckOperate(int id)
	{
		UELinkOperateConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UELinkOperateConfig>(UEXmlConfigMan.ConfigType.LinkOperate);
		XmlElement linkInfoById = config.GetLinkInfoById(id);
		if (linkInfoById == null)
		{
			return false;
		}
		int num = UEXmlTools.GetInt(linkInfoById, "NeedLV");
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Level < num)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("OPERATE_NEED_LV"), num));
			return false;
		}
		int num2 = UEXmlTools.GetInt(linkInfoById, "NeedTask");
		if (num2 != 0 && UEGlobal.GetHostTaskMan() != null && !UEGlobal.GetHostTaskMan().IsTaskComplete((uint)num2))
		{
			UETaskDef.UETask taskTempByID = UEGlobal.GetTaskMan().GetTaskTempByID((uint)num2);
			if (taskTempByID != null)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("OPERATE_NEED_TASK"), UEGlobal.GetTaskMan().GetTaskNameStringByID(taskTempByID.taskName, taskTempByID.taskId)));
			}
			return false;
		}
		return true;
	}

	public bool LinkOperate(int id, string replaceParam = "")
	{
		if (CheckOperate(id))
		{
			mCurOperateList.Clear();
			UELinkOperateConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UELinkOperateConfig>(UEXmlConfigMan.ConfigType.LinkOperate);
			XmlElement linkInfoById = config.GetLinkInfoById(id);
			if (linkInfoById == null)
			{
				return false;
			}
			OperateBase operateBase = null;
			foreach (XmlElement item in linkInfoById)
			{
				operateBase = CreateOperate(item, replaceParam);
				if (operateBase != null)
				{
					mCurOperateList.Add(operateBase);
					operateBase.Begin();
				}
			}
			return true;
		}
		return false;
	}

	public void Tick(float deltime)
	{
		for (int i = 0; i < mCurOperateList.Count; i++)
		{
			if (mCurOperateList[i].isFinish)
			{
				OperateComplete(mCurOperateList[i]);
			}
			else
			{
				mCurOperateList[i].Tick(deltime);
			}
		}
	}

	private void OperateComplete(OperateBase operate)
	{
		mCurOperateList.Remove(operate);
		for (int i = 0; i < operate.nextOperateList.Count; i++)
		{
			mCurOperateList.Add(operate.nextOperateList[i]);
			operate.nextOperateList[i].Begin();
		}
	}

	public static OperateBase CreateOperate(XmlElement element, string replaceParam)
	{
		OperateBase operateBase = null;
		switch ((OPERATE_TYPE)UEXmlTools.GetInt(element, "type"))
		{
		case OPERATE_TYPE.OPEN_DLG:
			operateBase = new OperateDlgPanel();
			break;
		case OPERATE_TYPE.ADD_UIEFFECT:
			operateBase = new OperateAddEffect();
			break;
		case OPERATE_TYPE.NAVIGATE:
			operateBase = new OperateNavigation();
			break;
		}
		operateBase.Init(element, replaceParam);
		return operateBase;
	}
}
