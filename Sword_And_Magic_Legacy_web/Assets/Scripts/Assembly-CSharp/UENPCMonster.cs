using UEEngine;
using UnityEngine;

public class UENPCMonster : UENPC
{
	private float mOrigTouchRadius = 1f;

	public UENPCMonster(UENPCMan manager)
		: base(manager)
	{
		base.ClassID = OBJECT_CLASS.OCID_MONSTERNPC;
	}

	public void UpdateTouchRadius(float destStrongFact = 1f)
	{
		if (destStrongFact < 1f)
		{
			base.TouchRadius = mOrigTouchRadius * destStrongFact;
		}
		else
		{
			base.TouchRadius = mOrigTouchRadius;
		}
	}

	public override bool Init(InfoNPC info)
	{
		if (!base.Init(info))
		{
			return false;
		}
		DATA_TYPE dt;
		base.MonDataConf = UEGlobal.GetDataMan().GetData(base.TID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
		if (base.MonDataConf == null)
		{
			return false;
		}
		MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData(base.SourceTID, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
		base.UseGroundNormal = base.MonDataConf.stand_mode == 0;
		mOrigTouchRadius = base.MonDataConf.size;
		if (mONSTER_CONFIG != null)
		{
			mOrigTouchRadius = mONSTER_CONFIG.size;
		}
		base.Level = info.level;
		mStrongFactor = Mathf.Clamp(info.strong_factor, base.MonDataConf.strong_min, base.MonDataConf.strong_max);
		SetDestStrongFactor(mStrongFactor, 0u);
		UpdateTouchRadius(mStrongFactor);
		if ((info.state & 0x80000000000L) == 0)
		{
			base.NamePrefix = UEGlobal.GetDataMan().GetTextByID(base.MonDataConf.title_text_id);
			base.Name = base.MonDataConf.name;
		}
		LOADPRIORITY priority = LOADPRIORITY.HIGH;
		if (UEPreCacheMan.IsSpecialMonster((int)base.TID))
		{
			priority = LOADPRIORITY.HIGHEST;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(base.MonDataConf.file_model);
		LoadNPCModel(pathByID, priority);
		return true;
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
	}

	public override bool CanSelectByTab()
	{
		if (base.MonDataConf != null && base.MonDataConf.can_select_by_tab == 0)
		{
			return false;
		}
		if (!base.CanSelectByTab())
		{
			return false;
		}
		return true;
	}

	public override Color32 GetNameColor()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return base.GetNameColor();
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE)
		{
			if ((base.CampMask & 0x20) != 0)
			{
				return UEUtility.GetObjectNameColor(11);
			}
			if ((base.CampMask & 0x10) != 1)
			{
				return UEUtility.GetObjectNameColor(12);
			}
		}
		if (dungeon != null && dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR)
		{
			return UEUtility.GetObjectNameColor(12);
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
		{
			return UECampBattleMan.GetCampColor(UECampBattleMan.GetNpcCamp(this));
		}
		int idx = 0;
		if (base.FSM.GetCurStateID() == STATE_ID.STATE_DEAD)
		{
			idx = 4;
		}
		else if (hostPlayer.BattleCamp == UENetDef.BATTLE_CAMP.NONE)
		{
			idx = ((base.MonDataConf != null && base.MonDataConf.name_color > 0) ? UEUtility.GetNPCTemplateNameColorIndex(base.MonDataConf.name_color) : ((base.Level - hostPlayer.Level <= -20) ? 1 : ((base.Level - hostPlayer.Level < 20) ? 2 : 3)));
		}
		return UEUtility.GetObjectNameColor(idx);
	}
}
