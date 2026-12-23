using System.Collections.Generic;

public class UESacrificeHelp : UEEditItemBase
{
	public long RoleId;

	public int AltarId;

	public int SacrificeId;

	public int AltarToken;

	public UESacrificeHelp()
		: base(UEEditItemType.Sacrifice)
	{
	}

	public override string Serialize()
	{
		return base.Serialize() + string.Format("<{0}|{1}|{2}|{3}>", RoleId, SacrificeId, AltarToken, AltarId);
	}

	public override void DoLink()
	{
		if (RoleId != UEGlobal.GetHostPlayerID())
		{
			if (UEGlobal.IsLimited(58))
			{
				UEGlobal.ShowNotify(UEGlobal.GetLimitedErrorTip(58));
			}
			else
			{
				UEC2SDlv.HelpSacrifice(RoleId, AltarToken, true);
			}
		}
	}

	public override void UnserializeContent(string content)
	{
		base.UnserializeContent(content);
		List<string> list = UEEditItemBase.SplitContent(content);
		if (list.Count >= 4)
		{
			string[] array = list[3].Split('|');
			if (array != null && array.Length == 4)
			{
				long.TryParse(array[0], out RoleId);
				int.TryParse(array[1], out SacrificeId);
				int.TryParse(array[2], out AltarToken);
				int.TryParse(array[3], out AltarId);
			}
		}
	}
}
