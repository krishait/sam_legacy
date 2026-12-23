using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class SkillsDataSerializer
    {
        public static readonly string[] SectionNames = new string[]
        {
            "SKILL_ESSENCE (Основні властивості)",
            "SKILL_PROCESS (Процеси / Дії навичок)",
            "SKILL_EFFECT (Ефекти)",
            "SKILL_BUFF (Бафи / Дебафи)",
            "SKILL_LEARN (Вивчення / Рівні)"
        };

        private static Dictionary<uint, string> s_skillTexts = new Dictionary<uint, string>();
        private static bool s_localizationLoaded = false;

        public static void EnsureLocalizationLoaded(string baseDataDir = "Assets/bundleresources/data")
        {
            if (s_localizationLoaded) return;
            s_skillTexts.Clear();

            string[] prefixes = new[] { "ru_", "en_", "zhcn_", "zhtw_", "id_", "th_" };
            string foundPath = null;
            foreach (var p in prefixes)
            {
                string path = Path.Combine(baseDataDir, $"{p}skill_text.bytes");
                if (File.Exists(path))
                {
                    foundPath = path;
                    break;
                }
            }

            if (foundPath != null && File.Exists(foundPath))
            {
                try
                {
                    var entries = IDStringMapSerializer.Load(foundPath);
                    foreach (var e in entries)
                    {
                        s_skillTexts[e.ID] = e.Text;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SkillsDataSerializer] Не вдалося завантажити локалізацію навичок з {foundPath}: {ex.Message}");
                }
            }

            s_localizationLoaded = true;
        }

        public static string ResolveSkillText(uint textId)
        {
            if (textId == 0) return string.Empty;
            EnsureLocalizationLoaded();
            if (s_skillTexts.TryGetValue(textId, out string val))
            {
                return val;
            }
            return string.Empty;
        }

        public static (int h1, int h2, List<SkillSectionData> sections) Load(string filePath)
        {
            EnsureLocalizationLoaded();
            byte[] data = File.ReadAllBytes(filePath);
            using (MemoryStream ms = new MemoryStream(data))
            using (BinaryReader br = new BinaryReader(ms))
            {
                int h1 = br.ReadInt32();
                int h2 = br.ReadInt32();
                var sections = new List<SkillSectionData>();

                for (int s = 0; s < 5; s++)
                {
                    int itemSize = br.ReadInt32();
                    int count = br.ReadInt32();
                    var sec = new SkillSectionData
                    {
                        Name = SectionNames[s],
                        ItemSize = itemSize,
                        Count = count,
                        SectionIndex = s
                    };

                    for (int i = 0; i < count; i++)
                    {
                        byte[] raw = br.ReadBytes(itemSize);
                        uint id = (raw.Length >= 4) ? BitConverter.ToUInt32(raw, 0) : (uint)i;
                        var rec = new SkillRecord(i, id, raw);
                        ParseRecord(s, rec);
                        sec.Records.Add(rec);
                    }
                    sections.Add(sec);
                }

                return (h1, h2, sections);
            }
        }

        public static void ParseRecord(int sectionIndex, SkillRecord rec)
        {
            if (rec.RawBytes == null || rec.RawBytes.Length == 0) return;

            try
            {
                using (MemoryStream ms = new MemoryStream(rec.RawBytes))
                using (BinaryReader br = new BinaryReader(ms))
                {
                    switch (sectionIndex)
                    {
                        case 0: // SKILL_ESSENCE
                        {
                            var essence = new SkillExpTypes.SKILL_ESSENCE();
                            essence.ReadData(br);
                            rec.ID = essence.id;
                            rec.InternalName = essence.name;
                            rec.LocalizedName = ResolveSkillText(essence.display_name);
                            rec.ParsedData = essence;
                            break;
                        }
                        case 1: // SKILL_PROCESS
                        {
                            var proc = new SkillExpTypes.SKILL_PROCESS();
                            proc.ReadData(br);
                            rec.ID = proc.id;
                            rec.InternalName = proc.name;
                            rec.ParsedData = proc;
                            break;
                        }
                        case 2: // SKILL_EFFECT
                        {
                            var eff = new SkillExpTypes.SKILL_EFFECT();
                            eff.ReadData(br);
                            rec.ID = eff.id;
                            rec.InternalName = eff.name;
                            rec.ParsedData = eff;
                            break;
                        }
                        case 3: // SKILL_BUFF
                        {
                            var buff = new SkillExpTypes.SKILL_BUFF();
                            buff.ReadData(br);
                            rec.ID = buff.id;
                            rec.InternalName = buff.name;
                            rec.LocalizedName = ResolveSkillText((uint)buff.attNameID);
                            rec.ParsedData = buff;
                            break;
                        }
                        case 4: // SKILL_LEARN
                        {
                            var learn = new SkillExpTypes.SKILL_LEARN();
                            learn.ReadData(br);
                            rec.ID = learn.id;
                            rec.InternalName = learn.name;
                            rec.ParsedData = learn;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SkillsDataSerializer] Помилка парсингу секції {sectionIndex}, запис ID {rec.ID}: {ex.Message}");
            }
        }

        public static byte[] SerializeSkillRecord(int sectionIndex, SkillExpTypes.SKILL_DATA_BASE obj, byte[] fallbackBytes = null)
        {
            if (obj == null) return fallbackBytes;

            try
            {
                switch (sectionIndex)
                {
                    case 0:
                    {
                        byte[] buffer = new byte[232];
                        using (var bw = new BinaryWriter(new MemoryStream(buffer)))
                        {
                            var e = (SkillExpTypes.SKILL_ESSENCE)obj;
                            bw.Write(e.id);
                            WriteUnicodeString(bw, e.name, 32);
                            bw.Write(e.display_name);
                            bw.Write(e.icon_path);
                            bw.Write(e.mask_character);
                            bw.Write(e.level_max);
                            bw.Write(e.type);
                            bw.Write(e.origin);
                            bw.Write(e.use_type);
                            bw.Write(e.time_type);
                            bw.Write(e.move_type);
                            bw.Write(e.time_display_type);
                            bw.Write(e.pray_time);
                            bw.Write(e.cooldown_id);
                            bw.Write(e.exp_cooldown_time);
                            bw.Write(e.cooldown_id2);
                            bw.Write(e.exp_cooldown_time2);
                            bw.Write(e.ignore_big_control ? 1 : 0);
                            bw.Write(e.exp_mp_value_premise);
                            bw.Write(e.select_target_type);
                            bw.Write(e.player_state_required);
                            bw.Write(e.buff_premise);
                            bw.Write(e.exp_pray_pursue_distance);
                            bw.Write(e.exp_pray_max_distance);
                            bw.Write(e.learn_id);
                            bw.Write(e.exp_fight_value);
                            bw.Write(e.fight_value_type);
                            for (int i = 0; i < 16; i++)
                            {
                                uint pid = (e.process_id != null && i < e.process_id.Length) ? e.process_id[i] : 0;
                                bw.Write(pid);
                            }
                        }
                        return buffer;
                    }

                    case 1:
                    {
                        byte[] buffer = new byte[1728];
                        using (var bw = new BinaryWriter(new MemoryStream(buffer)))
                        {
                            var p = (SkillExpTypes.SKILL_PROCESS)obj;
                            bw.Write(p.id);
                            WriteUnicodeString(bw, p.name, 32);
                            bw.Write(p.type);
                            bw.Write(p.damage_type);
                            bw.Write(p.req_mp_type);
                            bw.Write(p.exp_req_map_value);
                            bw.Write(p.exp_duration);
                            bw.Write(p.player_dir_adjust);
                            bw.Write(p.camera_adjust);
                            bw.Write(p.exp_circle_break_condition);
                            bw.Write(p.exp_quit_condition);
                            bw.Write(p.exp_max_charge_time);
                            bw.Write(p.exp_skip_condition);
                            bw.Write(p.immune_mask);
                            for (int i = 0; i < 8; i++) bw.Write(p.exp_pre_ref_params != null && i < p.exp_pre_ref_params.Length ? p.exp_pre_ref_params[i] : 0);
                            for (int i = 0; i < 16; i++) bw.Write(p.exp_target_account_data != null && i < p.exp_target_account_data.Length ? p.exp_target_account_data[i] : 0);
                            bw.Write(p.move_type);
                            bw.Write(p.move_style);
                            bw.Write(p.exp_move_dis_scale);
                            bw.Write(p.move_param);
                            bw.Write(p.exp_move_dis_min);
                            bw.Write(p.exp_move_dis_max);
                            for (int i = 0; i < 64; i++) bw.Write(p.exp_self_account_data != null && i < p.exp_self_account_data.Length ? p.exp_self_account_data[i] : 0);
                            bw.Write(p.range_type);
                            bw.Write(p.exp_range_param1);
                            bw.Write(p.exp_range_param2);
                            bw.Write(p.target_type);
                            bw.Write(p.exp_max_coverage);
                            bw.Write(p.target_affect_dt);
                            bw.Write(p.target_affect_dl);
                            bw.Write(p.exp_target_affect_fs);
                            for (int l = 0; l < 12; l++)
                            {
                                var st = (p.states != null && l < p.states.Length && p.states[l] != null) ? p.states[l] : new SkillExpTypes.SKILL_PROCESS.State();
                                bw.Write(st.state_id);
                                for (int m = 0; m < 5; m++)
                                {
                                    var param = (st.exp_state_param != null && m < st.exp_state_param.Length) ? st.exp_state_param[m] : default;
                                    bw.Write(param.state_param);
                                    bw.Write(param.state_data);
                                }
                                bw.Write(st.exp_state_time);
                                bw.Write(st.exp_state_probability);
                            }
                            WriteSkillAction(bw, p.action);
                            WriteSkillAction(bw, p.servant_action);
                            WriteSkillAction(bw, p.following_action);
                            bw.Write(p.cam_modify_pitch);
                            bw.Write(p.cam_modify_yaw);
                            bw.Write(p.cam_modify_distance);
                            bw.Write(p.cam_modify_time);
                            WriteSkillAction(bw, p.victim_action);
                            bw.Write(p.cam_animation_path);
                            for (int n = 0; n < 8; n++)
                            {
                                var sub = (p.subobj != null && n < p.subobj.Length && p.subobj[n] != null) ? p.subobj[n] : new SkillExpTypes.SKILL_PROCESS.SubObj();
                                WriteSubObj(bw, sub);
                            }
                            bw.Write(p.id_summon_monster);
                            bw.Write((int)p.generate_type);
                            bw.Write(p.exp_gen_range);
                            bw.Write(p.exp_gen_angle);
                            bw.Write(p.exp_gen_distance);
                            bw.Write(p.exp_gen_time);
                            bw.Write(p.exp_gen_number);
                            bw.Write(p.exp_gen_maxhp);
                            bw.Write(p.exp_gen_level);
                            bw.Write(p.exp_gen_attack);
                            bw.Write((int)p.camp_type);
                            bw.Write((int)p.camp_mask);
                            bw.Write(p.count_ctrl_group_id);
                            bw.Write(p.exp_count_max);
                            bw.Write((int)p.max_proc_type);
                            bw.Write((int)p.summoner_die_proc);
                            bw.Write(p.min_judge_height);
                            bw.Write(p.max_judge_height);
                        }
                        return buffer;
                    }

                    case 2: // SKILL_EFFECT
                    {
                        byte[] buffer = new byte[196];
                        using (var bw = new BinaryWriter(new MemoryStream(buffer)))
                        {
                            var eff = (SkillExpTypes.SKILL_EFFECT)obj;
                            bw.Write(eff.id);
                            WriteUnicodeString(bw, eff.name, 32);
                            WriteUnicodeString(bw, eff.execute_way, 32);
                            WriteUnicodeString(bw, eff.mask, 32);
                        }
                        return buffer;
                    }

                    case 3: // SKILL_BUFF
                    {
                        byte[] buffer = new byte[308];
                        using (var bw = new BinaryWriter(new MemoryStream(buffer)))
                        {
                            var b = (SkillExpTypes.SKILL_BUFF)obj;
                            bw.Write(b.id);
                            WriteUnicodeString(bw, b.name, 32);
                            bw.Write(b.icon);
                            bw.Write(b.priority);
                            bw.Write(b.attach_visual_id);
                            bw.Write(b.activate_visual_id);
                            bw.Write(b.takeEffectDes);
                            bw.Write(b.buffdes);
                            bw.Write(b.reserved);
                            bw.Write(b.attNameID);
                            bw.Write(b.shaderid);
                            bw.Write(b.shape_change);
                            bw.Write(b.color_change);
                            bw.Write(b.type);
                            bw.Write(b.level_lower_limit);
                            bw.Write(b.level_upper_limit);
                            bw.Write(b.character_limit);
                            bw.Write(b.time_type);
                            bw.Write(b.duration);
                            bw.Write(b.is_count_buff ? 1 : 0);
                            bw.Write(b.buff_count);
                            bw.Write(b.debuff);
                            bw.Write(b.attrib_state_anti);
                            bw.Write(b.condition);
                            bw.Write(b.initial);
                            for (int i = 0; i < 3; i++)
                            {
                                var wc = (b.workConditon != null && i < b.workConditon.Length) ? b.workConditon[i] : default;
                                bw.Write(wc.condition_ex);
                                bw.Write(wc.condition_ex_param);
                                bw.Write(wc.condition_ex_max);
                            }
                            for (int j = 0; j < 5; j++)
                            {
                                var ef = (b.effect != null && j < b.effect.Length) ? b.effect[j] : default;
                                bw.Write(ef.effect);
                                bw.Write(ef.effect_data);
                                bw.Write(ef.effect_param);
                            }
                            for (int k = 0; k < 3; k++)
                            {
                                var qc = (b.quitCondition != null && k < b.quitCondition.Length) ? b.quitCondition[k] : default;
                                bw.Write(qc.condition_ex);
                                bw.Write(qc.condition_ex_param);
                            }
                            bw.Write(b.pile_up);
                            bw.Write(b.pile_num_max);
                            bw.Write(b.props);
                            bw.Write(b.doModifyCam ? 1 : 0);
                            bw.Write(b.camPitchMax);
                            bw.Write(b.camPitchMin);
                            bw.Write(b.camDistance);
                        }
                        return buffer;
                    }

                    case 4: // SKILL_LEARN
                    {
                        byte[] buffer = new byte[1532];
                        using (var bw = new BinaryWriter(new MemoryStream(buffer)))
                        {
                            var l = (SkillExpTypes.SKILL_LEARN)obj;
                            bw.Write(l.id);
                            WriteUnicodeString(bw, l.name, 32);
                            bw.Write(l.skill_id);
                            bw.Write(l.init_unlock_level);
                            bw.Write(l.init_unlock_money);
                            bw.Write(l.init_unlock_tool_id);
                            bw.Write(l.init_unlock_tool_num);
                            bw.Write(l.upgrade_tool_id);
                            for (int i = 0; i < 120; i++) bw.Write(l.upgradeMoney != null && i < l.upgradeMoney.Length ? l.upgradeMoney[i] : 0);
                            for (int i = 0; i < 120; i++) bw.Write(l.upgradetool_num != null && i < l.upgradetool_num.Length ? l.upgradetool_num[i] : 0);
                            for (int i = 0; i < 120; i++) bw.Write(l.upgradeContribute != null && i < l.upgradeContribute.Length ? l.upgradeContribute[i] : 0);
                        }
                        return buffer;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SkillsDataSerializer] Помилка серіалізації секції {sectionIndex}: {ex.Message}");
            }

            return fallbackBytes;
        }

        private static void WriteUnicodeString(BinaryWriter bw, string str, int charLen)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(str ?? string.Empty);
            byte[] buf = new byte[charLen * 2];
            Array.Copy(bytes, buf, Math.Min(bytes.Length, buf.Length));
            bw.Write(buf);
        }

        private static void WriteSkillAction(BinaryWriter bw, SkillExpTypes.SKILL_ACTION action)
        {
            action = action ?? new SkillExpTypes.SKILL_ACTION();
            bw.Write(action.exp_name);
            bw.Write(action.exp_action_time);
        }

        private static void WriteSubObj(BinaryWriter bw, SkillExpTypes.SKILL_PROCESS.SubObj sub)
        {
            sub = sub ?? new SkillExpTypes.SKILL_PROCESS.SubObj();
            bw.Write(sub.exp_subobj_id);
            bw.Write(sub.exp_subobj_gen_type);
            bw.Write(sub.exp_subobj_gen_angle);
            bw.Write(sub.exp_subobj_gen_distance);
            bw.Write(sub.exp_subobj_gen_prob);
            bw.Write(sub.exp_subobj_replace_perform_id);
            bw.Write(sub.exp_subobj_delay);
            bw.Write(sub.exp_subobj_is3ddir);
            bw.Write(sub.exp_subobj_height);
            bw.Write(sub.exp_subobj_size_ratio);
            for (int i = 0; i < 4; i++)
            {
                uint res = (sub.exp_reserved != null && i < sub.exp_reserved.Length) ? sub.exp_reserved[i] : 0;
                bw.Write(res);
            }
        }

        public static SkillRecord CreateNewRecord(int sectionIndex, uint id, string name = "New Skill")
        {
            SkillExpTypes.SKILL_DATA_BASE obj;
            switch (sectionIndex)
            {
                case 0: obj = new SkillExpTypes.SKILL_ESSENCE { id = id, name = name }; break;
                case 1: obj = new SkillExpTypes.SKILL_PROCESS { id = id, name = name }; break;
                case 2: obj = new SkillExpTypes.SKILL_EFFECT { id = id, name = name }; break;
                case 3: obj = new SkillExpTypes.SKILL_BUFF { id = id, name = name }; break;
                case 4: obj = new SkillExpTypes.SKILL_LEARN { id = id, name = name }; break;
                default: return null;
            }

            byte[] rawBytes = SerializeSkillRecord(sectionIndex, obj);
            var rec = new SkillRecord(0, id, rawBytes)
            {
                InternalName = name,
                ParsedData = obj,
                IsModified = true
            };
            return rec;
        }

        public static void Save(string filePath, int h1, int h2, List<SkillSectionData> sections, bool backup = true)
        {
            if (backup && File.Exists(filePath))
            {
                File.Copy(filePath, filePath + ".bak", true);
            }

            using (FileStream fs = File.Create(filePath))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(h1);
                bw.Write(h2);
                for (int s = 0; s < sections.Count; s++)
                {
                    var sec = sections[s];
                    bw.Write(sec.ItemSize);
                    bw.Write(sec.Records.Count);
                    for (int i = 0; i < sec.Records.Count; i++)
                    {
                        var rec = sec.Records[i];
                        if (rec.ParsedData != null)
                        {
                            rec.RawBytes = SerializeSkillRecord(s, rec.ParsedData, rec.RawBytes);
                        }
                        bw.Write(rec.RawBytes);
                    }
                }
            }
        }
    }
}
