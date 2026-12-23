using System.Xml;
using UEEngine;
using UnityEngine;

public class OperateNavigation : OperateBase
{
	private int mInstanceID;

	private Vector3 mDestPos;

	public override void Init(XmlElement element, string param1)
	{
		base.Init(element, param1);
		mInstanceID = UEXmlTools.GetInt(element, "instanceID");
		mDestPos = UEXmlTools.GetVector3(element, "destPos");
	}

	public override void Begin()
	{
		base.Begin();
		if (UEGlobal.GetHostPlayer() != null && !UEGlobal.GetHostPlayer().NavToPos(mDestPos, mInstanceID))
		{
			UELogMan.LogError("Link navagate error, mInstanceID == " + mInstanceID + ", mDestPos == " + mDestPos);
		}
		End();
	}
}
