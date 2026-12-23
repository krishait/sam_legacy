using System.Collections.Generic;
using UnityEngine;

public class UELinkCoordBase : UEEditItemBase
{
	public int instanceId;

	public Vector3 pos;

	public int line;

	public override string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (line > 0)
			{
				name = string.Format(UEGlobal.GetString("CHAT_COORD_FORMAT_WITH_LINE"), value, (int)pos.x, (int)pos.z, line);
			}
			else
			{
				name = string.Format(UEGlobal.GetString("CHAT_COORD_FORMAT"), value, (int)pos.x, (int)pos.z);
			}
		}
	}

	public UELinkCoordBase(UEEditItemType type)
		: base(type)
	{
		pos = default(Vector3);
	}

	public void SetLinkInfo(int instanceId, Vector3 pos, int line = -1)
	{
		this.instanceId = instanceId;
		this.pos = pos;
		if (line == -1)
		{
			if (UEGlobal.GetServerListMan() != null)
			{
				this.line = UEGlobal.GetServerListMan().CurLineID;
			}
		}
		else
		{
			this.line = line;
		}
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}|{2}|{3}|{4}>", instanceId, line, pos.x.ToString("R"), pos.y.ToString("R"), pos.z.ToString("R"));
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count < 4)
		{
			return;
		}
		string[] array = list[3].Split('|');
		if (array != null && array.Length == 5)
		{
			int.TryParse(array[0], out instanceId);
			int.TryParse(array[1], out line);
			float result;
			if (float.TryParse(array[2], out result))
			{
				pos.x = result;
			}
			float result2;
			if (float.TryParse(array[3], out result2))
			{
				pos.y = result2;
			}
			float result3;
			if (float.TryParse(array[4], out result3))
			{
				pos.z = result3;
			}
		}
	}

	public override void DoLink()
	{
		if (UEGlobal.GetHostPlayer() != null)
		{
			UEHostInstr uEHostInstr = null;
			if (line > 0)
			{
				uEHostInstr = new UEHostInstr(UEHostInstr.INSTR_TYPE.INSTR_CHANGE_LINE);
				uEHostInstr.lineID = line;
			}
			UEGlobal.GetHostPlayer().NavToPos(pos, instanceId, uEHostInstr, true);
		}
	}

	public static UELinkCoordBase CreateLinkItem(UEEditItemType type, Vector3 moveDest, int instantId, int line = -1)
	{
		UELinkCoordBase uELinkCoordBase = UEEditItemBase.CreateItem(type) as UELinkCoordBase;
		if (uELinkCoordBase != null)
		{
			uELinkCoordBase.SetLinkInfo(instantId, moveDest, line);
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			if (insanceConf != null)
			{
				InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(instantId);
				if (instanceInfo != null)
				{
					uELinkCoordBase.Name = instanceInfo.Name;
				}
			}
			uELinkCoordBase.CreateContent();
		}
		return uELinkCoordBase;
	}
}
