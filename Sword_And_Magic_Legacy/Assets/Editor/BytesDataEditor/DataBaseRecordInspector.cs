using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public class ParsedRecord
    {
        public uint ID;
        public uint IdName;
        public string ResolvedName = string.Empty;
        public DATA_BASE Obj;
        public bool IsParsed;
        public string ErrorMessage;
    }

    public static class DataBaseRecordInspector
    {
        private static DataMan s_cachedDataMan;
        private static Dictionary<uint, string> s_allNames = new Dictionary<uint, string>();
        private static Dictionary<uint, string> s_allTexts = new Dictionary<uint, string>();
        private static bool s_isLocalizationLoaded = false;

        // Foldout states for nested objects / arrays in inspector
        private static readonly Dictionary<string, bool> s_foldouts = new Dictionary<string, bool>();

        #region Localization Cache

        public static void EnsureLocalizationLoaded(string baseDataDir = "Assets/bundleresources/data")
        {
            if (s_isLocalizationLoaded && s_cachedDataMan != null) return;

            s_cachedDataMan = new DataMan();
            s_allNames.Clear();
            s_allTexts.Clear();

            string[] prefixes = new[] { "ru_", "en_", "zhcn_", "zhtw_", "id_", "th_" };
            string foundPrefix = "ru_";

            foreach (var p in prefixes)
            {
                if (File.Exists(Path.Combine(baseDataDir, $"{p}data_name_config.bytes")))
                {
                    foundPrefix = p;
                    break;
                }
            }

            LoadStringMapIntoDataMan(Path.Combine(baseDataDir, $"{foundPrefix}data_name_addon.bytes"), s_cachedDataMan.mDataNameAddon, s_allNames);
            LoadStringMapIntoDataMan(Path.Combine(baseDataDir, $"{foundPrefix}data_name_config.bytes"), s_cachedDataMan.mDataNameConfig, s_allNames);
            LoadStringMapIntoDataMan(Path.Combine(baseDataDir, $"{foundPrefix}data_name_essence.bytes"), s_cachedDataMan.mDataNameEssence, s_allNames);
            LoadStringMapIntoDataMan(Path.Combine(baseDataDir, $"{foundPrefix}data_name_talk.bytes"), s_cachedDataMan.mDataNameTalk, s_allNames);
            LoadStringMapIntoDataMan(Path.Combine(baseDataDir, $"{foundPrefix}data_text.bytes"), s_cachedDataMan.mDataText, s_allTexts);

            s_isLocalizationLoaded = true;
        }

        private static void LoadStringMapIntoDataMan(string filePath, IDStringMap targetMap, Dictionary<uint, string> combinedDict)
        {
            if (!File.Exists(filePath)) return;
            try
            {
                var entries = IDStringMapSerializer.Load(filePath);
                foreach (var e in entries)
                {
                    targetMap.Add(e.ID, e.Text);
                    if (!combinedDict.ContainsKey(e.ID))
                    {
                        combinedDict[e.ID] = e.Text;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DataBaseRecordInspector] Failed to load {filePath}: {ex.Message}");
            }
        }

        public static DataMan SharedDataMan
        {
            get
            {
                EnsureLocalizationLoaded();
                return s_cachedDataMan;
            }
        }

        public static string ResolveName(uint idName)
        {
            if (idName == 0) return string.Empty;
            EnsureLocalizationLoaded();
            if (s_allNames.TryGetValue(idName, out string val))
            {
                return val;
            }
            return string.Empty;
        }

        public static string ResolveText(uint textId)
        {
            if (textId == 0) return string.Empty;
            EnsureLocalizationLoaded();
            if (s_allTexts.TryGetValue(textId, out string val))
            {
                return val;
            }
            if (s_allNames.TryGetValue(textId, out string val2))
            {
                return val2;
            }
            return string.Empty;
        }

        #endregion

        #region Parsing & Deserialization

        public static ParsedRecord ParseRecord(DataBaseSectionData sec, DataBaseRecord rec)
        {
            var parsed = new ParsedRecord();
            try
            {
                if (rec.DecompressedData == null)
                {
                    DataBaseSerializer.DecompressRecord(sec, rec);
                }

                if (rec.DecompressedData == null || rec.DecompressedData.Length < sec.ElemSize)
                {
                    parsed.HasError("Помилка розпакування або недостатньо даних.");
                    return parsed;
                }

                parsed.ID = rec.ID;
                if (rec.DecompressedData.Length >= 8)
                {
                    parsed.IdName = BitConverter.ToUInt32(rec.DecompressedData, 4);
                }

                DATA_BASE obj = DataMan.CreateTypeData(sec.Type);
                if (obj == null)
                {
                    parsed.HasError($"Не вдалося створити тип даних для {sec.Type}");
                    return parsed;
                }

                obj.dataman = SharedDataMan;
                try
                {
                    using (MemoryStream ms = new MemoryStream(rec.DecompressedData))
                    {
                        obj.load(ms);
                    }
                }
                catch (Exception)
                {
                    // Older data_base files may have shorter records (smaller ElemSize).
                    // Parse a zero-padded copy so missing trailing fields become 0.
                    obj = DataMan.CreateTypeData(sec.Type);
                    obj.dataman = SharedDataMan;
                    byte[] padded = new byte[rec.DecompressedData.Length + 65536];
                    Buffer.BlockCopy(rec.DecompressedData, 0, padded, 0, rec.DecompressedData.Length);
                    using (MemoryStream ms = new MemoryStream(padded))
                    {
                        obj.load(ms);
                    }
                    parsed.ErrorMessage = "Запис не збігається з поточною структурою (старий формат?): відсутні поля заповнено нулями.";
                }

                parsed.Obj = obj;
                parsed.IsParsed = true;

                // Extract name
                if (obj is DATA_ADDON addon && !string.IsNullOrEmpty(addon.name))
                    parsed.ResolvedName = addon.name;
                else if (obj is DATA_CONFIG config && !string.IsNullOrEmpty(config.name))
                    parsed.ResolvedName = config.name;
                else if (obj is DATA_ESSENCE essence && !string.IsNullOrEmpty(essence.name))
                    parsed.ResolvedName = essence.name;
                else
                    parsed.ResolvedName = ResolveName(parsed.IdName);

                return parsed;
            }
            catch (Exception ex)
            {
                parsed.HasError($"Помилка парсингу: {ex.Message}");
                return parsed;
            }
        }

        private static void HasError(this ParsedRecord record, string msg)
        {
            record.IsParsed = false;
            record.ErrorMessage = msg;
        }

        #endregion

        #region Serialization

        public static byte[] SerializeRecord(DataBaseSectionData sec, ParsedRecord parsed)
        {
            if (parsed == null || parsed.Obj == null) return null;

            byte[] buffer = new byte[sec.ElemSize];
            using (MemoryStream ms = new MemoryStream(buffer))
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                var obj = parsed.Obj;
                if (obj is MOUNT_CONFIG mount)
                {
                    SerializeMountConfig(bw, mount, parsed.IdName);
                }
                else if (obj is COMMON_CULTIVATE_PACKAGE_CONFIG ccp)
                {
                    SerializeCultivatePackageConfig(bw, ccp, parsed.IdName);
                }
                else if (obj is HORCRUX_CONFIG horcrux)
                {
                    SerializeHorcruxConfig(bw, horcrux, parsed.IdName);
                }
                else if (obj is LATTICE_HORCRUX_CONFIG lattice)
                {
                    SerializeLatticeHorcruxConfig(bw, lattice, parsed.IdName);
                }
                else if (obj is DYNAMIC_INSTANCE_CONFIG dyn)
                {
                    SerializeDynamicInstanceConfig(bw, dyn, parsed.IdName);
                }
                else if (obj is BATTLE_FIELD_CONFIG bfc)
                {
                    SerializeBattleFieldConfig(bw, bfc, parsed.IdName);
                }
                else if (obj is ITEM_EXCHANGE_CONFIG iec)
                {
                    SerializeItemExchangeConfig(bw, iec, parsed.IdName);
                }
                else if (obj is EXCHANGE_STORE_CONFIG esc)
                {
                    SerializeExchangeStoreConfig(bw, esc, parsed.IdName);
                }
                else if (obj is DATA_ADDON addon)
                {
                    bw.Write(addon.id);
                    bw.Write(parsed.IdName);
                    WriteDeclaredFields(bw, obj.GetType(), obj);
                }
                else if (obj is DATA_CONFIG config)
                {
                    bw.Write(config.id);
                    bw.Write(parsed.IdName);
                    WriteDeclaredFields(bw, obj.GetType(), obj);
                }
                else if (obj is DATA_ESSENCE essence)
                {
                    bw.Write(essence.id);
                    bw.Write(parsed.IdName);
                    WriteDeclaredFields(bw, obj.GetType(), obj);
                    WriteItemProp(bw, essence.item_prop);
                }
                else if (obj is TALK_PROC talk)
                {
                    WriteDeclaredFields(bw, obj.GetType(), obj);
                }
                else
                {
                    WriteDeclaredFields(bw, obj.GetType(), obj);
                }

                if (ms.Position != sec.ElemSize)
                {
                    Debug.LogWarning($"[SerializeRecord] Розмір запису {sec.Type} відрізняється: записано {ms.Position}, очікувалося {sec.ElemSize}. Заповнено залишок.");
                }

                return buffer;
            }
        }

        private static void WriteItemProp(BinaryWriter bw, ITEM_PROP p)
        {
            bw.Write(p.item_quality);
            bw.Write(p.drop_model);
            bw.Write(p.icon_path);
            bw.Write(p.sell_price);
            bw.Write(p.pile_num_max);
            bw.Write(p.max_hold);
            bw.Write(p.proc_type);
            bw.Write(p.auction_type0);
            bw.Write(p.auction_type1);
            bw.Write(p.auction_type2);
            bw.Write(p.auction_price_min);
            bw.Write(p.auction_price_max);
        }

        private static void SerializeMountConfig(BinaryWriter bw, MOUNT_CONFIG mount, uint idName)
        {
            bw.Write(mount.id);
            bw.Write(idName);
            bw.Write(mount.mount_quality);
            bw.Write(mount.file_model);
            bw.Write(mount.file_icon);
            bw.Write(mount.prof_mask);
            bw.Write(mount.mount_height);
            bw.Write(mount.is_attacking_rideoff);
            bw.Write(mount.is_attacked_rideoff);
            bw.Write(mount.stand_type);
            bw.Write(mount.unlock_stage);
            bw.Write(mount.activate_effect_stage);
            if (mount.unlock_req_item != null)
            {
                for (int i = 0; i < mount.unlock_req_item.Length; i++)
                {
                    bw.Write(mount.unlock_req_item[i].unlock_req_item_tid);
                    bw.Write(mount.unlock_req_item[i].unlock_req_item_num);
                }
            }
            bw.Write(mount.is_relate_servant);
            if (mount.unlock_req_servant != null)
            {
                for (int j = 0; j < mount.unlock_req_servant.Length; j++)
                {
                    bw.Write(mount.unlock_req_servant[j].unlock_req_servant_tid);
                    bw.Write(mount.unlock_req_servant[j].unlock_req_servant_level);
                    bw.Write(mount.unlock_req_servant[j].unlock_req_servant_star);
                }
            }
            bw.Write(mount.unlock_req_mount_num);
            bw.Write(mount.unlock_req_mount_task_id1);
            bw.Write(mount.unlock_req_mount_task_finish_times1);
            bw.Write(mount.unlock_req_mount_task_id2);
            bw.Write(mount.unlock_req_mount_task_finish_times2);
            if (mount.unlock_mounts != null)
            {
                for (int k = 0; k < mount.unlock_mounts.Length; k++)
                {
                    bw.Write(mount.unlock_mounts[k].id);
                    bw.Write(mount.unlock_mounts[k].status);
                }
            }
            if (mount.stage_mount_ids != null && mount.stage_addon_package_ids != null)
            {
                for (int l = 0; l < mount.stage_mount_ids.Length; l++)
                {
                    bw.Write(mount.stage_mount_ids[l]);
                    bw.Write(mount.stage_addon_package_ids[l]);
                }
            }
            bw.Write(mount.is_unlock_broadcast);
            bw.Write(mount.min_broadcast_stage);
            bw.Write(mount.time_limit_active_task_tid);
            bw.Write(mount.time_limit_active_task_cnt);
            bw.Write(mount.time_limit);
            if (mount.mount_slot != null)
            {
                for (int m = 0; m < mount.mount_slot.Length; m++)
                {
                    bw.Write(mount.mount_slot[m].quality);
                    bw.Write(mount.mount_slot[m].upgrade_cfg_id);
                }
            }
            bw.Write(mount.CameraDistance);
            bw.Write(mount.link_limit);
            if (mount.link_actions != null)
            {
                for (int n = 0; n < mount.link_actions.Length; n++)
                {
                    bw.Write(mount.link_actions[n]);
                }
            }
        }

        private static void SerializeCultivatePackageConfig(BinaryWriter bw, COMMON_CULTIVATE_PACKAGE_CONFIG ccp, uint idName)
        {
            bw.Write(ccp.id);
            bw.Write(idName);
            bw.Write(ccp.unlock_task_id);
            bw.Write(ccp.unlock_item_id);
            bw.Write(ccp.unlock_item_num);
            bw.Write(ccp.unlock_system_type);
            bw.Write(ccp.unlock_system_id);
            bw.Write(ccp.unlock_system_status);
            bw.Write(ccp.active_stage);
            bw.Write(ccp.max_stage);
            if (ccp.addon_open_info != null)
            {
                for (int i = 0; i < ccp.addon_open_info.Length; i++)
                {
                    bw.Write(ccp.addon_open_info[i].addon_package_config_id);
                    bw.Write(ccp.addon_open_info[i].open_stage);
                }
            }
            if (ccp.cultivate_stage_config_ids != null && ccp.stage_addon_package_ids != null)
            {
                for (int j = 0; j < ccp.cultivate_stage_config_ids.Length; j++)
                {
                    bw.Write(ccp.cultivate_stage_config_ids[j]);
                    bw.Write(ccp.stage_addon_package_ids[j]);
                }
            }
        }

        private static void SerializeHorcruxConfig(BinaryWriter bw, HORCRUX_CONFIG h, uint idName)
        {
            bw.Write(h.id);
            bw.Write(idName);
            bw.Write(h.file_icon);
            WriteWeaponModel(bw, h.warrior_weapon);
            WriteWeaponModel(bw, h.mage_weapon);
            WriteWeaponModel(bw, h.demon_weapon);
            WriteWeaponModel(bw, h.dancer_weapon);
            WriteWeaponModel(bw, h.archer_weapon);
            WriteWeaponModel(bw, h.duelist_weapon);
            bw.Write(h.activate_effect_stage);
            if (h.unlockItems != null)
            {
                for (int i = 0; i < h.unlockItems.Length; i++)
                {
                    var ui = h.unlockItems[i] ?? new HORCRUX_CONFIG.UnlockItem();
                    bw.Write(ui.unlock_req_item_tid);
                    bw.Write(ui.unlock_req_item_num);
                }
            }
            bw.Write(h.activeStage);
            bw.Write(h.unlock_req_horcrux_num);
            if (h.unlockTasks != null)
            {
                for (int j = 0; j < h.unlockTasks.Length; j++)
                {
                    var ut = h.unlockTasks[j] ?? new HORCRUX_CONFIG.UnlockTask();
                    bw.Write(ut.unlock_taskId);
                    bw.Write(ut.task_num);
                    bw.Write(ut.task_desc_id);
                }
            }
            var uh = h.unlock_horcrux ?? new HORCRUX_CONFIG.UnlockHorcrux();
            bw.Write(uh.id);
            bw.Write(uh.status);
            bw.Write(h.maxStage);
            if (h.horcruxStageIds != null && h.stage_addon_package_ids != null)
            {
                for (int k = 0; k < h.horcruxStageIds.Length; k++)
                {
                    bw.Write(h.horcruxStageIds[k]);
                    bw.Write(h.stage_addon_package_ids[k]);
                }
            }
        }

        private static void WriteWeaponModel(BinaryWriter bw, HORCRUX_CONFIG.weapon_model wm)
        {
            wm = wm ?? new HORCRUX_CONFIG.weapon_model();
            bw.Write(wm.file_model_male);
            bw.Write(wm.file_model_female);
            bw.Write(wm.file_model_male_l);
            bw.Write(wm.file_model_female_l);
        }

        private static void SerializeLatticeHorcruxConfig(BinaryWriter bw, LATTICE_HORCRUX_CONFIG lhc, uint idName)
        {
            bw.Write(lhc.id);
            bw.Write(idName);
            bw.Write(lhc.horcrux_id);
            if (lhc.attrs != null)
            {
                for (int i = 0; i < lhc.attrs.Length; i++)
                {
                    var a = lhc.attrs[i] ?? new LATTICE_HORCRUX_CONFIG.latticeAttr();
                    bw.Write(a.attr_isOpen ? 1 : 0);
                    bw.Write(a.unlock_horcrux_level);
                    bw.Write(a.unlock_item_id);
                    bw.Write(a.unlock_item_num);
                    bw.Write(a.attr_id);
                }
            }
            if (lhc.upgradeInfo != null)
            {
                for (int j = 0; j < lhc.upgradeInfo.Length; j++)
                {
                    var u = lhc.upgradeInfo[j] ?? new LATTICE_HORCRUX_CONFIG.UpgradeInfo();
                    bw.Write(u.item_id);
                    bw.Write(u.item_num);
                    bw.Write(u.success_rate);
                    bw.Write(u.add_persent);
                }
            }
            bw.Write(lhc.wash_edge_item_id);
            bw.Write(lhc.wash_edge_cost_num);
            bw.Write(lhc.lock_edge_item_id);
            bw.Write(lhc.lock_one_edge_cost_num);
            bw.Write(lhc.lock_two_edge_cost_num);
            bw.Write(lhc.max_same_color_link_skill_id);
            if (lhc.max_same_color_link_level != null)
            {
                for (int k = 0; k < lhc.max_same_color_link_level.Length; k++)
                {
                    bw.Write(lhc.max_same_color_link_level[k]);
                }
            }
            bw.Write(lhc.power_up_skill_id);
            if (lhc.power_up_level != null)
            {
                for (int l = 0; l < lhc.power_up_level.Length; l++)
                {
                    bw.Write(lhc.power_up_level[l]);
                }
            }
        }

        private static void SerializeDynamicInstanceConfig(BinaryWriter bw, DYNAMIC_INSTANCE_CONFIG c, uint idName)
        {
            bw.Write(c.id);
            bw.Write(idName);
            bw.Write(c.type);
            bw.Write(c.difficulty);
            bw.Write(c.level_mode);
            bw.Write(c.id_instance);
            bw.Write(c.league_occupy_inst_id);
            bw.Write(c.level);
            bw.Write(c.auto_modify_level);
            bw.Write(c.enter_no_loading);
            bw.Write(c.leave_no_loading);
            bw.Write(c.born_valid_radius);
            bw.Write(c.can_ride);
            bw.Write(c.can_fly);
            bw.Write(c.resurrect_wait_seconds);
            bw.Write(c.start_battle_wait_seconds);
            bw.Write(c.force_dead_leave_inst);
            bw.Write(c.last_seconds);
            bw.Write(c.win_kill_monster_id);
            bw.Write(c.create_control_id);
            bw.Write(c.born_place_monster_id);
            bw.Write(c.resurrent_place_monster_id);
            bw.Write(c.commander_monster_id);
            bw.Write(c.auto_task);
            bw.Write(c.task_on_first_enter);
            bw.Write(c.count_down_on_finish);
            bw.Write(c.dungeon_type);
            bw.Write(c.min_team_members);
            bw.Write(c.max_team_members);
            bw.Write(c.daily_limit);
            bw.Write(c.shared_copy_id);
            bw.Write(c.copy_wipeout_id);
            bw.Write(c.daily_limit_reset_time.GetInt());
            bw.Write(c.min_player_level);
            bw.Write(c.max_player_level);
            bw.Write(c.min_vital_req);
            bw.Write(c.min_fight_value);
            for (int i = 0; i < 2; i++)
            {
                var pd = (c.premise_dungeon != null && i < c.premise_dungeon.Length && c.premise_dungeon[i] != null)
                    ? c.premise_dungeon[i] : new DYNAMIC_INSTANCE_CONFIG.PremiseDungeon();
                bw.Write(pd.premise_dungeon_id);
                bw.Write(pd.premise_dungeon_score);
            }
            var pi = c.premise_item ?? new DYNAMIC_INSTANCE_CONFIG.PremiseItem();
            bw.Write(pi.id);
            bw.Write(pi.count);
            bw.Write(pi.cost);
            for (int i = 0; i < 2; i++)
            {
                var ee = (c.eva_entry != null && i < c.eva_entry.Length && c.eva_entry[i] != null)
                    ? c.eva_entry[i] : new DYNAMIC_INSTANCE_CONFIG.EvaEntry();
                bw.Write(ee.eva_type);
                bw.Write(ee.eva_param);
            }
            for (int i = 0; i < 3; i++)
            {
                var ie = (c.instance_evaluate != null && i < c.instance_evaluate.Length && c.instance_evaluate[i] != null)
                    ? c.instance_evaluate[i] : new DYNAMIC_INSTANCE_CONFIG.InstanceEvaluate();
                bw.Write(ie.eva_exp);
                bw.Write(ie.eva_money);
                bw.Write(ie.repuId);
                bw.Write(ie.repuAmount);
                for (int j = 0; j < 3; j++)
                {
                    if (ie.evaItems != null && j < ie.evaItems.Length)
                    {
                        bw.Write(ie.evaItems[j].eva_item_tid);
                        bw.Write(ie.evaItems[j].eva_item_count);
                    }
                    else
                    {
                        bw.Write(0);
                        bw.Write(0);
                    }
                }
            }
            for (int i = 0; i < 3; i++)
            {
                var ri = (c.first_3star_reward_item != null && i < c.first_3star_reward_item.Length && c.first_3star_reward_item[i] != null)
                    ? c.first_3star_reward_item[i] : new DYNAMIC_INSTANCE_CONFIG.RewardItem();
                bw.Write(ri.tid);
                bw.Write(ri.count);
            }
            bw.Write(c.first_3star_reward_bind_cash);
            bw.Write(c.first_3star_reward_bind_money);
            bw.Write(c.first_3star_reward_exp);
            bw.Write(c.first_3star_reward_repu_tid);
            bw.Write(c.first_3star_reward_repu_amount);
            bw.Write(c.first_3star_reward_repu_display_item_id);
            bw.Write(c.is_relink);
            for (int i = 0; i < 3; i++) bw.Write((c.monster_damage_ratio != null && i < c.monster_damage_ratio.Length) ? c.monster_damage_ratio[i] : 0f);
            for (int i = 0; i < 3; i++) bw.Write((c.monster_defense_ratio != null && i < c.monster_defense_ratio.Length) ? c.monster_defense_ratio[i] : 0f);
            for (int i = 0; i < 3; i++) bw.Write((c.monster_hp_ratio != null && i < c.monster_hp_ratio.Length) ? c.monster_hp_ratio[i] : 0f);
            for (int i = 0; i < 3; i++) bw.Write((c.monster_bp_ratio != null && i < c.monster_bp_ratio.Length) ? c.monster_bp_ratio[i] : 0f);
            for (int i = 0; i < 4; i++)
            {
                var ot = (c.openTimes != null && i < c.openTimes.Length && c.openTimes[i] != null)
                    ? c.openTimes[i] : new OPEN_TIME();
                bw.Write(ot.open_time_type);
                bw.Write(ot.start.year);
                bw.Write(ot.start.month);
                bw.Write(ot.start.day);
                bw.Write(ot.start.hour);
                bw.Write(ot.start.min);
                bw.Write(ot.start.wday);
                bw.Write(ot.end.year);
                bw.Write(ot.end.month);
                bw.Write(ot.end.day);
                bw.Write(ot.end.hour);
                bw.Write(ot.end.min);
                bw.Write(ot.end.wday);
            }
            bw.Write(c.not_full_enter);
            bw.Write(c.robot_replacement);
            bw.Write(c.reborn_times_max);
            for (int i = 0; i < 5; i++)
            {
                if (c.tower_monster_datas != null && i < c.tower_monster_datas.Length)
                {
                    bw.Write(c.tower_monster_datas[i].monster_pack_id);
                    bw.Write(c.tower_monster_datas[i].monster_id);
                }
                else
                {
                    bw.Write(0u);
                    bw.Write(0);
                }
            }
        }

        private static void SerializeBattleFieldConfig(BinaryWriter bw, BATTLE_FIELD_CONFIG b, uint idName)
        {
            bw.Write(b.id);
            bw.Write(idName);
            bw.Write(b.instance_id);
            bw.Write(b.win_score);
            bw.Write(b.killer_score);
            bw.Write(b.killer_faction_score);
            bw.Write(b.assist_score);
            bw.Write(b.assist_faction_score);
            for (int i = 0; i < 4; i++)
            {
                var m = (b.monster_infos != null && i < b.monster_infos.Length) ? b.monster_infos[i] : default;
                bw.Write(m.monster_tid);
                bw.Write(m.damage_monster_coef);
                bw.Write(m.kill_monster_score);
                bw.Write(m.kill_monster_faction_score);
            }
            for (int i = 0; i < 4; i++)
            {
                var mi = (b.mine_infos != null && i < b.mine_infos.Length) ? b.mine_infos[i] : default;
                bw.Write(mi.mine_tid);
                bw.Write(mi.gather_mine_score);
                bw.Write(mi.gather_mine_faction_score);
            }
            bw.Write(b.base_exp);
            bw.Write(b.exp_fix_config);
            bw.Write(b.win_exp_coef);
            bw.Write(b.lose_exp_coef);
            bw.Write(b.win_item_coef);
            bw.Write(b.lose_item_coef);
            bw.Write(b.award_item_tid);
            for (int i = 0; i < 5; i++)
            {
                var a = (b.award_infos != null && i < b.award_infos.Length) ? b.award_infos[i] : default;
                bw.Write(a.threshold);
                bw.Write(a.award_item_num);
            }
            for (int i = 0; i < 4; i++)
            {
                var bi = (b.batch_infos != null && i < b.batch_infos.Length) ? b.batch_infos[i] : default;
                bw.Write(bi.level);
                bw.Write(bi.coef);
            }
        }

        private static void SerializeItemExchangeConfig(BinaryWriter bw, ITEM_EXCHANGE_CONFIG iec, uint idName)
        {
            bw.Write(iec.id);
            bw.Write(idName);
            bw.Write(iec.item_id);
            bw.Write(iec.item_count);
            bw.Write(iec.is_bind);
            bw.Write(iec.is_limited);
            bw.Write(iec.reset_type);
            bw.Write(iec.description);
            bw.Write(iec.confirm_again ? 1 : 0);
            bw.Write(iec.require_player_level_min);
            bw.Write(iec.require_player_level_max);
            bw.Write(iec.prof_mask);
            bw.Write(iec.require_fight_power);
            bw.Write(iec.require_exchanged);
            bw.Write(iec.require_task);
            bw.Write(iec.mutex_task);
            bw.Write(iec.require_repu);
            bw.Write(iec.require_repu_value);
            for (int i = 0; i < 6; i++)
            {
                if (iec.cost_items != null && i < iec.cost_items.Length)
                {
                    bw.Write(iec.cost_items[i].id);
                    bw.Write(iec.cost_items[i].count);
                }
                else
                {
                    bw.Write(0u);
                    bw.Write(0);
                }
            }
            bw.Write(iec.cost_money);
            bw.Write(iec.cost_bindcash);
            bw.Write(iec.cost_cash);
            bw.Write(iec.cost_repu);
            bw.Write(iec.cost_repu_value);
            bw.Write(iec.cost_store_exp);
            bw.Write(iec.unlock_need_league_lvl);
            bw.Write(iec.unlock_need_league_repu_id);
            bw.Write(iec.unlock_need_league_repu_val);
            bw.Write(iec.unlock_need_league_limit);
            bw.Write(iec.pack_exchange);
            bw.Write(iec.tower_layer);
        }

        private static void SerializeExchangeStoreConfig(BinaryWriter bw, EXCHANGE_STORE_CONFIG esc, uint idName)
        {
            bw.Write(esc.id);
            bw.Write(idName);
            bw.Write(esc.icon_path);
            bw.Write(esc.token_type);
            bw.Write(esc.store_name_id);
            bw.Write(esc.active_task_id);
            bw.Write(esc.is_random_store);
            bw.Write(esc.random_item_count);
            bw.Write(esc.mannual_reset_privce);
            for (int i = 0; i < 256; i++)
            {
                if (esc.store_items != null && i < esc.store_items.Length)
                {
                    bw.Write(esc.store_items[i].item_id);
                    bw.Write(esc.store_items[i].item_weight);
                }
                else
                {
                    bw.Write(0);
                    bw.Write(0);
                }
            }
            bw.Write(esc.daily_limit_item_tid);
        }

        private static void WriteDeclaredFields(BinaryWriter bw, Type type, object instance)
        {
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var f in fields)
            {
                if (f.IsLiteral || f.IsInitOnly) continue;
                object val = f.GetValue(instance);
                WriteValue(bw, f.FieldType, val);
            }
        }

        private static void WriteValue(BinaryWriter bw, Type type, object val)
        {
            if (val == null)
            {
                return;
            }

            if (type == typeof(int)) bw.Write((int)val);
            else if (type == typeof(uint)) bw.Write((uint)val);
            else if (type == typeof(long)) bw.Write((long)val);
            else if (type == typeof(ulong)) bw.Write((ulong)val);
            else if (type == typeof(short)) bw.Write((short)val);
            else if (type == typeof(ushort)) bw.Write((ushort)val);
            else if (type == typeof(byte)) bw.Write((byte)val);
            else if (type == typeof(sbyte)) bw.Write((sbyte)val);
            else if (type == typeof(float)) bw.Write((float)val);
            else if (type == typeof(double)) bw.Write((double)val);
            else if (type == typeof(bool))
            {
                // In game data files, booleans are read as ReadInt32() != 0
                bw.Write((bool)val ? 1 : 0);
            }
            else if (type.IsEnum)
            {
                Type underlying = Enum.GetUnderlyingType(type);
                if (underlying == typeof(uint))
                    bw.Write(Convert.ToUInt32(val));
                else
                    bw.Write(Convert.ToInt32(val));
            }
            else if (type.IsArray)
            {
                Array arr = (Array)val;
                Type elemType = type.GetElementType();
                if (type.GetArrayRank() == 1)
                {
                    for (int i = 0; i < arr.Length; i++)
                    {
                        WriteValue(bw, elemType, arr.GetValue(i));
                    }
                }
                else if (type.GetArrayRank() == 2)
                {
                    int dim0 = arr.GetLength(0);
                    int dim1 = arr.GetLength(1);
                    for (int i = 0; i < dim0; i++)
                    {
                        for (int j = 0; j < dim1; j++)
                        {
                            WriteValue(bw, elemType, arr.GetValue(i, j));
                        }
                    }
                }
            }
            else if (type.IsClass || (type.IsValueType && !type.IsPrimitive))
            {
                // Nested object / struct
                WriteDeclaredFields(bw, type, val);
            }
        }

        #endregion

        #region Inspector GUI

        public static bool DrawRecordFields(DataBaseSectionData sec, ParsedRecord parsed, string searchFilter)
        {
            if (parsed == null || parsed.Obj == null)
            {
                EditorGUILayout.HelpBox(parsed?.ErrorMessage ?? "Дані запису не завантажені.", MessageType.Warning);
                return false;
            }

            bool changed = false;

            // 1. Base Info Box
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("📌 Базова ідентифікація", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();

            // ID / TID
            long newID = EditorGUILayout.LongField("TID (ID):", parsed.ID);
            if (EditorGUI.EndChangeCheck())
            {
                parsed.ID = (uint)Mathf.Clamp(newID, 0, uint.MaxValue);
                SetObjId(parsed.Obj, parsed.ID);
                changed = true;
            }

            // idName & Localized Name
            if (parsed.Obj is DATA_ADDON || parsed.Obj is DATA_CONFIG || parsed.Obj is DATA_ESSENCE)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUI.BeginChangeCheck();
                long newIdName = EditorGUILayout.LongField("ID Назви (idName):", parsed.IdName);
                if (EditorGUI.EndChangeCheck())
                {
                    parsed.IdName = (uint)Mathf.Clamp(newIdName, 0, uint.MaxValue);
                    parsed.ResolvedName = ResolveName(parsed.IdName);
                    changed = true;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.PrefixLabel("Локалізована назва:");
                string nameDisplay = string.IsNullOrEmpty(parsed.ResolvedName) ? "<Назва відсутня>" : parsed.ResolvedName;
                EditorGUILayout.SelectableLabel(nameDisplay, EditorStyles.boldLabel, GUILayout.Height(18));
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            // 2. Specific Subclass Fields
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"⚙️ Поля конфігурації: {sec.Name}", EditorStyles.boldLabel);

            if (DrawObjectFields(parsed.Obj, parsed.Obj.GetType(), "", searchFilter))
            {
                changed = true;
            }

            // 3. Item Prop if DATA_ESSENCE
            if (parsed.Obj is DATA_ESSENCE essence)
            {
                EditorGUILayout.Space(4);
                bool fold = GetFoldout("ITEM_PROP", true);
                fold = EditorGUILayout.Foldout(fold, "🎒 Властивості предмета (ITEM_PROP)", true, EditorStyles.foldoutHeader);
                SetFoldout("ITEM_PROP", fold);
                if (fold)
                {
                    EditorGUI.indentLevel++;
                    if (DrawItemPropFields(ref essence.item_prop, searchFilter))
                    {
                        changed = true;
                    }
                    EditorGUI.indentLevel--;
                }
            }

            EditorGUILayout.EndVertical();

            return changed;
        }

        private static void SetObjId(DATA_BASE obj, uint id)
        {
            if (obj is DATA_ADDON addon) addon.id = id;
            else if (obj is DATA_CONFIG config) config.id = id;
            else if (obj is DATA_ESSENCE essence) essence.id = id;
            else if (obj is TALK_PROC talk) talk.id_talk = id;
        }

        private static bool DrawObjectFields(object instance, Type type, string pathPrefix, string filter)
        {
            bool changed = false;
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            foreach (var f in fields)
            {
                if (f.IsLiteral || f.IsInitOnly) continue;
                string fieldPath = string.IsNullOrEmpty(pathPrefix) ? f.Name : $"{pathPrefix}.{f.Name}";

                // Filter check
                if (!string.IsNullOrEmpty(filter) && !fieldPath.ToLower().Contains(filter.ToLower()))
                {
                    continue;
                }

                object val = f.GetValue(instance);
                Type fType = f.FieldType;

                if (DrawSingleField(f.Name, fieldPath, fType, val, out object newVal, filter))
                {
                    f.SetValue(instance, newVal);
                    changed = true;
                }
            }

            return changed;
        }

        private static bool DrawSingleField(string label, string pathKey, Type type, object curVal, out object newVal, string filter)
        {
            newVal = curVal;
            bool changed = false;

            if (type == typeof(int))
            {
                EditorGUI.BeginChangeCheck();
                int v = EditorGUILayout.IntField(label, (int)(curVal ?? 0));
                if (EditorGUI.EndChangeCheck()) { newVal = v; changed = true; }
            }
            else if (type == typeof(uint))
            {
                EditorGUI.BeginChangeCheck();
                long v = EditorGUILayout.LongField(label, Convert.ToInt64(curVal ?? 0));
                if (EditorGUI.EndChangeCheck()) { newVal = (uint)Mathf.Clamp(v, 0, uint.MaxValue); changed = true; }

                // If field name suggests text or description, show preview
                if (label.Contains("text") || label.Contains("desc"))
                {
                    string preview = ResolveText((uint)newVal);
                    if (!string.IsNullOrEmpty(preview))
                    {
                        EditorGUILayout.LabelField("   💬 " + preview, EditorStyles.wordWrappedMiniLabel);
                    }
                }
            }
            else if (type == typeof(short))
            {
                EditorGUI.BeginChangeCheck();
                int v = EditorGUILayout.IntField(label, (short)(curVal ?? 0));
                if (EditorGUI.EndChangeCheck()) { newVal = (short)Mathf.Clamp(v, short.MinValue, short.MaxValue); changed = true; }
            }
            else if (type == typeof(ushort))
            {
                EditorGUI.BeginChangeCheck();
                int v = EditorGUILayout.IntField(label, (ushort)(curVal ?? 0));
                if (EditorGUI.EndChangeCheck()) { newVal = (ushort)Mathf.Clamp(v, 0, ushort.MaxValue); changed = true; }
            }
            else if (type == typeof(byte))
            {
                EditorGUI.BeginChangeCheck();
                int v = EditorGUILayout.IntField(label, (byte)(curVal ?? 0));
                if (EditorGUI.EndChangeCheck()) { newVal = (byte)Mathf.Clamp(v, 0, 255); changed = true; }
            }
            else if (type == typeof(float))
            {
                EditorGUI.BeginChangeCheck();
                float v = EditorGUILayout.FloatField(label, (float)(curVal ?? 0f));
                if (EditorGUI.EndChangeCheck()) { newVal = v; changed = true; }
            }
            else if (type == typeof(double))
            {
                EditorGUI.BeginChangeCheck();
                double v = EditorGUILayout.DoubleField(label, (double)(curVal ?? 0.0));
                if (EditorGUI.EndChangeCheck()) { newVal = v; changed = true; }
            }
            else if (type == typeof(bool))
            {
                EditorGUI.BeginChangeCheck();
                bool v = EditorGUILayout.Toggle(label, (bool)(curVal ?? false));
                if (EditorGUI.EndChangeCheck()) { newVal = v; changed = true; }
            }
            else if (type.IsEnum)
            {
                EditorGUI.BeginChangeCheck();
                Enum v = EditorGUILayout.EnumPopup(label, (Enum)(curVal ?? Enum.ToObject(type, 0)));
                if (EditorGUI.EndChangeCheck()) { newVal = v; changed = true; }
            }
            else if (type == typeof(string))
            {
                EditorGUI.BeginChangeCheck();
                string v = EditorGUILayout.TextField(label, (string)(curVal ?? string.Empty));
                if (EditorGUI.EndChangeCheck()) { newVal = v; changed = true; }
            }
            else if (type.IsArray && type.GetArrayRank() == 1)
            {
                Array arr = (Array)curVal;
                if (arr == null)
                {
                    EditorGUILayout.LabelField(label, "<null>");
                    return false;
                }

                bool fold = GetFoldout(pathKey, false);
                fold = EditorGUILayout.Foldout(fold, $"{label} [{arr.Length}]", true);
                SetFoldout(pathKey, fold);

                if (fold)
                {
                    EditorGUI.indentLevel++;
                    Type elemType = type.GetElementType();
                    for (int i = 0; i < arr.Length; i++)
                    {
                        object elem = arr.GetValue(i);
                        string itemPath = $"{pathKey}[{i}]";
                        if (elemType.IsPrimitive || elemType.IsEnum || elemType == typeof(string))
                        {
                            if (DrawSingleField($"[{i}]", itemPath, elemType, elem, out object newElem, filter))
                            {
                                arr.SetValue(newElem, i);
                                changed = true;
                            }
                        }
                        else
                        {
                            bool itemFold = GetFoldout(itemPath, false);
                            itemFold = EditorGUILayout.Foldout(itemFold, $"[{i}] {elemType.Name}", true);
                            SetFoldout(itemPath, itemFold);
                            if (itemFold && elem != null)
                            {
                                EditorGUI.indentLevel++;
                                if (DrawObjectFields(elem, elemType, itemPath, filter))
                                {
                                    arr.SetValue(elem, i);
                                    changed = true;
                                }
                                EditorGUI.indentLevel--;
                            }
                        }
                    }
                    EditorGUI.indentLevel--;
                }
            }
            else if (type.IsArray && type.GetArrayRank() == 2)
            {
                Array arr = (Array)curVal;
                if (arr == null)
                {
                    EditorGUILayout.LabelField(label, "<null 2D>");
                    return false;
                }

                int dim0 = arr.GetLength(0);
                int dim1 = arr.GetLength(1);
                bool fold = GetFoldout(pathKey, false);
                fold = EditorGUILayout.Foldout(fold, $"{label} [{dim0}, {dim1}]", true);
                SetFoldout(pathKey, fold);

                if (fold)
                {
                    EditorGUI.indentLevel++;
                    Type elemType = type.GetElementType();
                    for (int i = 0; i < dim0; i++)
                    {
                        for (int j = 0; j < dim1; j++)
                        {
                            object elem = arr.GetValue(i, j);
                            string itemPath = $"{pathKey}[{i},{j}]";
                            if (DrawSingleField($"[{i},{j}]", itemPath, elemType, elem, out object newElem, filter))
                            {
                                arr.SetValue(newElem, i, j);
                                changed = true;
                            }
                        }
                    }
                    EditorGUI.indentLevel--;
                }
            }
            else if (type.IsClass || (type.IsValueType && !type.IsPrimitive))
            {
                if (curVal == null)
                {
                    EditorGUILayout.LabelField(label, "<null struct/class>");
                    return false;
                }

                bool fold = GetFoldout(pathKey, false);
                fold = EditorGUILayout.Foldout(fold, $"{label} ({type.Name})", true);
                SetFoldout(pathKey, fold);

                if (fold)
                {
                    EditorGUI.indentLevel++;
                    if (DrawObjectFields(curVal, type, pathKey, filter))
                    {
                        changed = true;
                    }
                    EditorGUI.indentLevel--;
                }
            }

            return changed;
        }

        private static bool DrawItemPropFields(ref ITEM_PROP prop, string filter)
        {
            bool changed = false;

            EditorGUI.BeginChangeCheck();
            int quality = EditorGUILayout.IntField("Якість (item_quality):", prop.item_quality);
            if (EditorGUI.EndChangeCheck()) { prop.item_quality = quality; changed = true; }

            EditorGUI.BeginChangeCheck();
            long dropModel = EditorGUILayout.LongField("Модель випадіння (drop_model):", prop.drop_model);
            if (EditorGUI.EndChangeCheck()) { prop.drop_model = (uint)dropModel; changed = true; }

            EditorGUI.BeginChangeCheck();
            long iconPath = EditorGUILayout.LongField("Іконка (icon_path):", prop.icon_path);
            if (EditorGUI.EndChangeCheck()) { prop.icon_path = (uint)iconPath; changed = true; }

            EditorGUI.BeginChangeCheck();
            int sellPrice = EditorGUILayout.IntField("Ціна продажу (sell_price):", prop.sell_price);
            if (EditorGUI.EndChangeCheck()) { prop.sell_price = sellPrice; changed = true; }

            EditorGUI.BeginChangeCheck();
            int pileMax = EditorGUILayout.IntField("Макс. у стаку (pile_num_max):", prop.pile_num_max);
            if (EditorGUI.EndChangeCheck()) { prop.pile_num_max = pileMax; changed = true; }

            EditorGUI.BeginChangeCheck();
            int maxHold = EditorGUILayout.IntField("Макс. володіння (max_hold):", prop.max_hold);
            if (EditorGUI.EndChangeCheck()) { prop.max_hold = maxHold; changed = true; }

            EditorGUI.BeginChangeCheck();
            long procType = EditorGUILayout.LongField("Тип обробки (proc_type):", prop.proc_type);
            if (EditorGUI.EndChangeCheck()) { prop.proc_type = (uint)procType; changed = true; }

            EditorGUILayout.LabelField("Аукціон (Auction)", EditorStyles.miniBoldLabel);
            EditorGUI.BeginChangeCheck();
            int auc0 = EditorGUILayout.IntField("Аукціон тип 0:", prop.auction_type0);
            int auc1 = EditorGUILayout.IntField("Аукціон тип 1:", prop.auction_type1);
            int auc2 = EditorGUILayout.IntField("Аукціон тип 2:", prop.auction_type2);
            long aucMin = EditorGUILayout.LongField("Мін. ціна:", prop.auction_price_min);
            long aucMax = EditorGUILayout.LongField("Макс. ціна:", prop.auction_price_max);
            if (EditorGUI.EndChangeCheck())
            {
                prop.auction_type0 = auc0;
                prop.auction_type1 = auc1;
                prop.auction_type2 = auc2;
                prop.auction_price_min = (uint)aucMin;
                prop.auction_price_max = (uint)aucMax;
                changed = true;
            }

            return changed;
        }

        private static bool GetFoldout(string key, bool defVal)
        {
            if (s_foldouts.TryGetValue(key, out bool val))
                return val;
            return defVal;
        }

        private static void SetFoldout(string key, bool val)
        {
            s_foldouts[key] = val;
        }

        #endregion
    }
}
