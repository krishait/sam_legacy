using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class SkillsCsvHandler
    {
        public static void ExportSectionToCsv(SkillSectionData section, string filePath)
        {
            if (section == null || section.Records == null) return;

            var sb = new StringBuilder();

            switch (section.SectionIndex)
            {
                case 0: // SKILL_ESSENCE
                    sb.AppendLine("ID,Name,DisplayNameId,LocalizedName,IconPath,MaskCharacter,LevelMax,Type,Origin,UseType,TimeType,MoveType,TimeDisplayType,PrayTime,CooldownId,ExpCooldownTime,CooldownId2,ExpCooldownTime2,IgnoreBigControl,ExpMpValuePremise,SelectTargetType,PlayerStateRequired,BuffPremise,ExpPrayPursueDistance,ExpPrayMaxDistance,LearnId,ExpFightValue,FightValueType,ProcessIds");
                    foreach (var rec in section.Records)
                    {
                        var e = rec.ParsedData as SkillExpTypes.SKILL_ESSENCE;
                        if (e == null)
                        {
                            SkillsDataSerializer.ParseRecord(0, rec);
                            e = rec.ParsedData as SkillExpTypes.SKILL_ESSENCE;
                        }
                        if (e == null) continue;

                        string pids = e.process_id != null ? string.Join(";", e.process_id) : "";
                        sb.AppendLine(string.Join(",", new string[]
                        {
                            e.id.ToString(),
                            EscapeCsv(e.name),
                            e.display_name.ToString(),
                            EscapeCsv(rec.LocalizedName ?? ""),
                            e.icon_path.ToString(),
                            e.mask_character.ToString(),
                            e.level_max.ToString(),
                            e.type.ToString(),
                            e.origin.ToString(),
                            e.use_type.ToString(),
                            e.time_type.ToString(),
                            e.move_type.ToString(),
                            e.time_display_type.ToString(),
                            e.pray_time.ToString(),
                            e.cooldown_id.ToString(),
                            e.exp_cooldown_time.ToString(),
                            e.cooldown_id2.ToString(),
                            e.exp_cooldown_time2.ToString(),
                            e.ignore_big_control ? "1" : "0",
                            e.exp_mp_value_premise.ToString(),
                            e.select_target_type.ToString(),
                            e.player_state_required.ToString(),
                            e.buff_premise.ToString(),
                            e.exp_pray_pursue_distance.ToString(),
                            e.exp_pray_max_distance.ToString(),
                            e.learn_id.ToString(),
                            e.exp_fight_value.ToString(),
                            e.fight_value_type.ToString(),
                            EscapeCsv(pids)
                        }));
                    }
                    break;

                case 1: // SKILL_PROCESS
                    sb.AppendLine("ID,Name,Type,DamageType,ReqMpType,ExpReqMapValue,ExpDuration,PlayerDirAdjust,CameraAdjust,ImmuneMask,MoveType,MoveStyle,ExpMoveDisScale,MoveParam,ExpMoveDisMin,ExpMoveDisMax,RangeType,ExpRangeParam1,ExpRangeParam2,TargetType,ExpMaxCoverage,TargetAffectDt,TargetAffectDl,ExpTargetAffectFs,IdSummonMonster,ExpCountMax");
                    foreach (var rec in section.Records)
                    {
                        var p = rec.ParsedData as SkillExpTypes.SKILL_PROCESS;
                        if (p == null)
                        {
                            SkillsDataSerializer.ParseRecord(1, rec);
                            p = rec.ParsedData as SkillExpTypes.SKILL_PROCESS;
                        }
                        if (p == null) continue;

                        sb.AppendLine(string.Join(",", new string[]
                        {
                            p.id.ToString(),
                            EscapeCsv(p.name),
                            p.type.ToString(),
                            p.damage_type.ToString(),
                            p.req_mp_type.ToString(),
                            p.exp_req_map_value.ToString(),
                            p.exp_duration.ToString(),
                            p.player_dir_adjust.ToString(),
                            p.camera_adjust.ToString(),
                            p.immune_mask.ToString(),
                            p.move_type.ToString(),
                            p.move_style.ToString(),
                            p.exp_move_dis_scale.ToString(),
                            p.move_param.ToString(),
                            p.exp_move_dis_min.ToString(),
                            p.exp_move_dis_max.ToString(),
                            p.range_type.ToString(),
                            p.exp_range_param1.ToString(),
                            p.exp_range_param2.ToString(),
                            p.target_type.ToString(),
                            p.exp_max_coverage.ToString(),
                            p.target_affect_dt.ToString(),
                            p.target_affect_dl.ToString(),
                            p.exp_target_affect_fs.ToString(),
                            p.id_summon_monster.ToString(),
                            p.exp_count_max.ToString()
                        }));
                    }
                    break;

                case 2: // SKILL_EFFECT
                    sb.AppendLine("ID,Name,ExecuteWay,Mask");
                    foreach (var rec in section.Records)
                    {
                        var eff = rec.ParsedData as SkillExpTypes.SKILL_EFFECT;
                        if (eff == null)
                        {
                            SkillsDataSerializer.ParseRecord(2, rec);
                            eff = rec.ParsedData as SkillExpTypes.SKILL_EFFECT;
                        }
                        if (eff == null) continue;

                        sb.AppendLine(string.Join(",", new string[]
                        {
                            eff.id.ToString(),
                            EscapeCsv(eff.name),
                            EscapeCsv(eff.execute_way),
                            EscapeCsv(eff.mask)
                        }));
                    }
                    break;

                case 3: // SKILL_BUFF
                    sb.AppendLine("ID,Name,AttNameId,LocalizedName,Icon,Priority,AttachVisualId,ActivateVisualId,TakeEffectDes,BuffDes,ShaderId,Type,LevelLowerLimit,LevelUpperLimit,TimeType,Duration,IsCountBuff,BuffCount,Debuff");
                    foreach (var rec in section.Records)
                    {
                        var b = rec.ParsedData as SkillExpTypes.SKILL_BUFF;
                        if (b == null)
                        {
                            SkillsDataSerializer.ParseRecord(3, rec);
                            b = rec.ParsedData as SkillExpTypes.SKILL_BUFF;
                        }
                        if (b == null) continue;

                        sb.AppendLine(string.Join(",", new string[]
                        {
                            b.id.ToString(),
                            EscapeCsv(b.name),
                            b.attNameID.ToString(),
                            EscapeCsv(rec.LocalizedName ?? ""),
                            b.icon.ToString(),
                            b.priority.ToString(),
                            b.attach_visual_id.ToString(),
                            b.activate_visual_id.ToString(),
                            b.takeEffectDes.ToString(),
                            b.buffdes.ToString(),
                            b.shaderid.ToString(),
                            b.type.ToString(),
                            b.level_lower_limit.ToString(),
                            b.level_upper_limit.ToString(),
                            b.time_type.ToString(),
                            b.duration.ToString(),
                            b.is_count_buff ? "1" : "0",
                            b.buff_count.ToString(),
                            b.debuff.ToString()
                        }));
                    }
                    break;

                case 4: // SKILL_LEARN
                    sb.AppendLine("ID,Name,SkillId,InitUnlockLevel,InitUnlockMoney,InitUnlockToolId,InitUnlockToolNum,UpgradeToolId");
                    foreach (var rec in section.Records)
                    {
                        var l = rec.ParsedData as SkillExpTypes.SKILL_LEARN;
                        if (l == null)
                        {
                            SkillsDataSerializer.ParseRecord(4, rec);
                            l = rec.ParsedData as SkillExpTypes.SKILL_LEARN;
                        }
                        if (l == null) continue;

                        sb.AppendLine(string.Join(",", new string[]
                        {
                            l.id.ToString(),
                            EscapeCsv(l.name),
                            l.skill_id.ToString(),
                            l.init_unlock_level.ToString(),
                            l.init_unlock_money.ToString(),
                            l.init_unlock_tool_id.ToString(),
                            l.init_unlock_tool_num.ToString(),
                            l.upgrade_tool_id.ToString()
                        }));
                    }
                    break;
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static (int updated, int added) ImportSectionFromCsv(SkillSectionData section, string filePath)
        {
            if (section == null || !File.Exists(filePath)) return (0, 0);

            var rows = ParseCsvFile(filePath);
            if (rows.Count < 2) return (0, 0);

            var header = rows[0].Select(h => h.Trim()).ToList();
            var dictRecords = section.Records.ToDictionary(r => r.ID, r => r);

            int updated = 0;
            int added = 0;

            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                if (row.Count == 0 || string.IsNullOrWhiteSpace(row[0])) continue;

                if (!uint.TryParse(row[0].Trim(), out uint id)) continue;

                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int c = 0; c < Math.Min(header.Count, row.Count); c++)
                {
                    map[header[c]] = row[c];
                }

                if (!dictRecords.TryGetValue(id, out SkillRecord rec))
                {
                    string recName = map.TryGetValue("Name", out string nm) ? nm : "New Skill";
                    rec = SkillsDataSerializer.CreateNewRecord(section.SectionIndex, id, recName);
                    rec.Index = section.Records.Count;
                    section.Records.Add(rec);
                    dictRecords[id] = rec;
                    added++;
                }
                else
                {
                    updated++;
                }

                if (rec.ParsedData == null)
                {
                    SkillsDataSerializer.ParseRecord(section.SectionIndex, rec);
                }

                // Apply mapped fields
                ApplyFieldsToSkill(section.SectionIndex, rec, map);
                rec.IsModified = true;
                rec.RawBytes = SkillsDataSerializer.SerializeSkillRecord(section.SectionIndex, rec.ParsedData, rec.RawBytes);
            }

            return (updated, added);
        }

        private static void ApplyFieldsToSkill(int sectionIndex, SkillRecord rec, Dictionary<string, string> map)
        {
            if (map.TryGetValue("Name", out string name))
            {
                rec.ParsedData.name = name;
                rec.InternalName = name;
            }

            switch (sectionIndex)
            {
                case 0:
                {
                    var e = (SkillExpTypes.SKILL_ESSENCE)rec.ParsedData;
                    if (map.TryGetValue("DisplayNameId", out string dn) && uint.TryParse(dn, out uint dnVal)) e.display_name = dnVal;
                    if (map.TryGetValue("IconPath", out string ip) && uint.TryParse(ip, out uint ipVal)) e.icon_path = ipVal;
                    if (map.TryGetValue("LevelMax", out string lm) && int.TryParse(lm, out int lmVal)) e.level_max = lmVal;
                    if (map.TryGetValue("Type", out string tp) && uint.TryParse(tp, out uint tpVal)) e.type = tpVal;
                    if (map.TryGetValue("PrayTime", out string pt) && int.TryParse(pt, out int ptVal)) e.pray_time = ptVal;
                    if (map.TryGetValue("CooldownId", out string ci) && int.TryParse(ci, out int ciVal)) e.cooldown_id = ciVal;
                    if (map.TryGetValue("ExpCooldownTime", out string ct) && uint.TryParse(ct, out uint ctVal)) e.exp_cooldown_time = ctVal;
                    if (map.TryGetValue("IgnoreBigControl", out string ig) && int.TryParse(ig, out int igVal)) e.ignore_big_control = igVal != 0;
                    if (map.TryGetValue("LearnId", out string li) && uint.TryParse(li, out uint liVal)) e.learn_id = liVal;
                    if (map.TryGetValue("ExpFightValue", out string fv) && uint.TryParse(fv, out uint fvVal)) e.exp_fight_value = fvVal;
                    if (map.TryGetValue("ProcessIds", out string pidsStr) && !string.IsNullOrEmpty(pidsStr))
                    {
                        var parts = pidsStr.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < Math.Min(16, parts.Length); i++)
                        {
                            if (uint.TryParse(parts[i].Trim(), out uint pid)) e.process_id[i] = pid;
                        }
                    }
                    rec.LocalizedName = SkillsDataSerializer.ResolveSkillText(e.display_name);
                    break;
                }
                case 1:
                {
                    var p = (SkillExpTypes.SKILL_PROCESS)rec.ParsedData;
                    if (map.TryGetValue("Type", out string tp) && int.TryParse(tp, out int tpVal)) p.type = tpVal;
                    if (map.TryGetValue("DamageType", out string dt) && int.TryParse(dt, out int dtVal)) p.damage_type = dtVal;
                    if (map.TryGetValue("ExpDuration", out string dur) && uint.TryParse(dur, out uint durVal)) p.exp_duration = durVal;
                    if (map.TryGetValue("RangeType", out string rt) && int.TryParse(rt, out int rtVal)) p.range_type = rtVal;
                    if (map.TryGetValue("TargetType", out string tt) && int.TryParse(tt, out int ttVal)) p.target_type = ttVal;
                    if (map.TryGetValue("IdSummonMonster", out string sm) && int.TryParse(sm, out int smVal)) p.id_summon_monster = smVal;
                    break;
                }
                case 2:
                {
                    var eff = (SkillExpTypes.SKILL_EFFECT)rec.ParsedData;
                    if (map.TryGetValue("ExecuteWay", out string ew)) eff.execute_way = ew;
                    if (map.TryGetValue("Mask", out string msk)) eff.mask = msk;
                    break;
                }
                case 3:
                {
                    var b = (SkillExpTypes.SKILL_BUFF)rec.ParsedData;
                    if (map.TryGetValue("AttNameId", out string an) && int.TryParse(an, out int anVal)) b.attNameID = anVal;
                    if (map.TryGetValue("Icon", out string ic) && uint.TryParse(ic, out uint icVal)) b.icon = icVal;
                    if (map.TryGetValue("Priority", out string pr) && int.TryParse(pr, out int prVal)) b.priority = prVal;
                    if (map.TryGetValue("Type", out string tp) && uint.TryParse(tp, out uint tpVal)) b.type = tpVal;
                    if (map.TryGetValue("Duration", out string dur) && int.TryParse(dur, out int durVal)) b.duration = durVal;
                    if (map.TryGetValue("Debuff", out string db) && int.TryParse(db, out int dbVal)) b.debuff = dbVal;
                    rec.LocalizedName = SkillsDataSerializer.ResolveSkillText((uint)b.attNameID);
                    break;
                }
                case 4:
                {
                    var l = (SkillExpTypes.SKILL_LEARN)rec.ParsedData;
                    if (map.TryGetValue("SkillId", out string si) && int.TryParse(si, out int siVal)) l.skill_id = siVal;
                    if (map.TryGetValue("InitUnlockLevel", out string ul) && int.TryParse(ul, out int ulVal)) l.init_unlock_level = ulVal;
                    if (map.TryGetValue("InitUnlockMoney", out string um) && int.TryParse(um, out int umVal)) l.init_unlock_money = umVal;
                    if (map.TryGetValue("InitUnlockToolId", out string ti) && int.TryParse(ti, out int tiVal)) l.init_unlock_tool_id = tiVal;
                    if (map.TryGetValue("InitUnlockToolNum", out string tn) && int.TryParse(tn, out int tnVal)) l.init_unlock_tool_num = tnVal;
                    if (map.TryGetValue("UpgradeToolId", out string ut) && int.TryParse(ut, out int utVal)) l.upgrade_tool_id = utVal;
                    break;
                }
            }
        }

        private static string EscapeCsv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "\"\"";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        private static List<List<string>> ParseCsvFile(string filePath)
        {
            var rows = new List<List<string>>();
            string content = File.ReadAllText(filePath, Encoding.UTF8);

            var curRow = new List<string>();
            var curField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char c = content[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '"')
                        {
                            curField.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        curField.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        curRow.Add(curField.ToString());
                        curField.Clear();
                    }
                    else if (c == '\r')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '\n') i++;
                        curRow.Add(curField.ToString());
                        curField.Clear();
                        rows.Add(curRow);
                        curRow = new List<string>();
                    }
                    else if (c == '\n')
                    {
                        curRow.Add(curField.ToString());
                        curField.Clear();
                        rows.Add(curRow);
                        curRow = new List<string>();
                    }
                    else
                    {
                        curField.Append(c);
                    }
                }
            }

            if (curField.Length > 0 || curRow.Count > 0)
            {
                curRow.Add(curField.ToString());
                rows.Add(curRow);
            }

            return rows;
        }
    }
}
