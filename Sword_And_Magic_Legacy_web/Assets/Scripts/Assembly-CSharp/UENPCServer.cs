using UEEngine;

public class UENPCServer : UENPC
{
	public NPC_CONFIG NPCDataConf { get; private set; }

	public UENPCServer(UENPCMan manager)
		: base(manager)
	{
		base.ClassID = OBJECT_CLASS.OCID_SERVNPC;
	}

	public override bool Init(InfoNPC info)
	{
		if (!base.Init(info))
		{
			return false;
		}
		DATA_TYPE dt;
		NPCDataConf = UEGlobal.GetDataMan().GetData(info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as NPC_CONFIG;
		if (NPCDataConf == null)
		{
			return false;
		}
		base.MonDataConf = UEGlobal.GetDataMan().GetData(NPCDataConf.id_src_monster, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
		if (base.MonDataConf == null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig == null)
			{
				return false;
			}
			base.MonDataConf = UEGlobal.GetDataMan().GetData(specialIDConfig.npc_monster_id_default, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
			if (base.MonDataConf == null)
			{
				UELogMan.LogError(string.Format("UENPCServer.Init error, no reffered monster data: {0}, {1}", NPCDataConf.id_src_monster, specialIDConfig.npc_monster_id_default));
				return false;
			}
		}
		base.UseGroundNormal = base.MonDataConf.stand_mode == 0;
		base.TouchRadius = base.MonDataConf.size;
		base.Level = info.level;
		if ((info.state & 0x80000000000L) == 0)
		{
			base.NamePrefix = UEGlobal.GetDataMan().GetTextByID(NPCDataConf.name_prefix_text_id);
			base.NamePostfix = UEGlobal.GetDataMan().GetTextByID(NPCDataConf.name_surfix_text_id);
			base.Name = NPCDataConf.name;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(NPCDataConf.file_model);
		LoadNPCModel(pathByID);
		return true;
	}

	public override bool CanSelect()
	{
		if (NPCDataConf == null)
		{
			return false;
		}
		return NPCDataConf.can_selected != 0 && !DoHaveState(2251799813685248uL) && !DoHaveState(17179869184uL);
	}
}
