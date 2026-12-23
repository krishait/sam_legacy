using System.Collections.Generic;
using System.Xml;

public abstract class OperateBase
{
	public bool isFinish;

	protected string param1 = string.Empty;

	public List<OperateBase> nextOperateList = new List<OperateBase>();

	public virtual void Init(XmlElement element, string replaceParam)
	{
		param1 = replaceParam;
		nextOperateList.Clear();
		OperateBase operateBase = null;
		foreach (XmlElement item in element)
		{
			operateBase = UELinkOperateMan.CreateOperate(item, replaceParam);
			if (operateBase != null)
			{
				nextOperateList.Add(operateBase);
			}
		}
	}

	public virtual void Begin()
	{
	}

	public virtual void Tick(float deltime)
	{
	}

	public virtual void End()
	{
		isFinish = true;
	}
}
