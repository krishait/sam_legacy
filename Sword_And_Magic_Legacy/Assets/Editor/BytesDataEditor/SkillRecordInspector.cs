using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class SkillRecordInspector
    {
        private static readonly Dictionary<string, bool> s_foldouts = new Dictionary<string, bool>();

        private static bool GetFoldout(string key, bool def = false)
        {
            if (!s_foldouts.TryGetValue(key, out bool val))
            {
                s_foldouts[key] = def;
                return def;
            }
            return val;
        }

        private static void SetFoldout(string key, bool val)
        {
            s_foldouts[key] = val;
        }

        public static bool DrawSkillRecord(int sectionIndex, SkillRecord record, string fieldSearchFilter = "")
        {
            if (record == null)
            {
                EditorGUILayout.HelpBox("Запис не обрано.", MessageType.Info);
                return false;
            }

            if (record.ParsedData == null)
            {
                SkillsDataSerializer.ParseRecord(sectionIndex, record);
            }

            if (record.ParsedData == null)
            {
                EditorGUILayout.HelpBox("Не вдалося розібрати структуру запису.", MessageType.Warning);
                return false;
            }

            bool changed = false;

            // 1. General Info Card
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"⚡ Інформація про навичку: ID {record.ID}", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            long newId = EditorGUILayout.LongField("ID навички:", (long)record.ID);
            if (EditorGUI.EndChangeCheck())
            {
                record.ID = (uint)Mathf.Clamp(newId, 0, uint.MaxValue);
                record.ParsedData.id = record.ID;
                changed = true;
            }

            EditorGUI.BeginChangeCheck();
            string newName = EditorGUILayout.TextField("Внутрішня назва (name):", record.ParsedData.name ?? string.Empty);
            if (EditorGUI.EndChangeCheck())
            {
                record.ParsedData.name = newName;
                record.InternalName = newName;
                changed = true;
            }

            if (!string.IsNullOrEmpty(record.LocalizedName))
            {
                EditorGUILayout.LabelField("Локалізована назва (ru):", record.LocalizedName, EditorStyles.boldLabel);
            }

            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);

            // 2. Section specific fields
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"⚙️ Поля конфігурації: {SkillsDataSerializer.SectionNames[sectionIndex]}", EditorStyles.boldLabel);

            switch (sectionIndex)
            {
                case 0: // SKILL_ESSENCE
                    if (DrawEssenceFields((SkillExpTypes.SKILL_ESSENCE)record.ParsedData, fieldSearchFilter)) changed = true;
                    break;
                case 1: // SKILL_PROCESS
                    if (DrawProcessFields((SkillExpTypes.SKILL_PROCESS)record.ParsedData, fieldSearchFilter)) changed = true;
                    break;
                case 2: // SKILL_EFFECT
                    if (DrawEffectFields((SkillExpTypes.SKILL_EFFECT)record.ParsedData, fieldSearchFilter)) changed = true;
                    break;
                case 3: // SKILL_BUFF
                    if (DrawBuffFields((SkillExpTypes.SKILL_BUFF)record.ParsedData, fieldSearchFilter)) changed = true;
                    break;
                case 4: // SKILL_LEARN
                    if (DrawLearnFields((SkillExpTypes.SKILL_LEARN)record.ParsedData, fieldSearchFilter)) changed = true;
                    break;
            }

            EditorGUILayout.EndVertical();

            if (changed)
            {
                record.IsModified = true;
                record.RawBytes = SkillsDataSerializer.SerializeSkillRecord(sectionIndex, record.ParsedData, record.RawBytes);
                if (record.ParsedData is SkillExpTypes.SKILL_ESSENCE ess)
                {
                    record.LocalizedName = SkillsDataSerializer.ResolveSkillText(ess.display_name);
                }
                else if (record.ParsedData is SkillExpTypes.SKILL_BUFF buf)
                {
                    record.LocalizedName = SkillsDataSerializer.ResolveSkillText((uint)buf.attNameID);
                }
            }

            return changed;
        }

        #region Section Drawers

        private static bool DrawEssenceFields(SkillExpTypes.SKILL_ESSENCE e, string filter)
        {
            bool changed = false;

            // display_name
            if (MatchesFilter("display_name", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("display_name (ID тексту):", (long)e.display_name);
                if (EditorGUI.EndChangeCheck()) { e.display_name = (uint)val; changed = true; }
                string txt = SkillsDataSerializer.ResolveSkillText(e.display_name);
                if (!string.IsNullOrEmpty(txt))
                {
                    EditorGUILayout.LabelField("   💬 " + txt, EditorStyles.wordWrappedMiniLabel);
                }
            }

            if (MatchesFilter("icon_path", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("icon_path (ID шляху):", (long)e.icon_path);
                if (EditorGUI.EndChangeCheck()) { e.icon_path = (uint)val; changed = true; }
            }

            if (MatchesFilter("level_max", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("level_max (Макс. рівень):", e.level_max);
                if (EditorGUI.EndChangeCheck()) { e.level_max = val; changed = true; }
            }

            if (MatchesFilter("type", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("type (Тип навички):", (long)e.type);
                if (EditorGUI.EndChangeCheck()) { e.type = (uint)val; changed = true; }
            }

            if (MatchesFilter("cooldown_id", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("cooldown_id 1:", e.cooldown_id);
                if (EditorGUI.EndChangeCheck()) { e.cooldown_id = val; changed = true; }
            }

            if (MatchesFilter("exp_cooldown_time", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("exp_cooldown_time 1:", (long)e.exp_cooldown_time);
                if (EditorGUI.EndChangeCheck()) { e.exp_cooldown_time = (uint)val; changed = true; }
            }

            if (MatchesFilter("pray_time", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("pray_time (Час касту/молитви):", e.pray_time);
                if (EditorGUI.EndChangeCheck()) { e.pray_time = val; changed = true; }
            }

            if (MatchesFilter("ignore_big_control", filter))
            {
                EditorGUI.BeginChangeCheck();
                bool val = EditorGUILayout.Toggle("ignore_big_control (Ігнор контролю):", e.ignore_big_control);
                if (EditorGUI.EndChangeCheck()) { e.ignore_big_control = val; changed = true; }
            }

            if (MatchesFilter("learn_id", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("learn_id (ID вивчення):", (long)e.learn_id);
                if (EditorGUI.EndChangeCheck()) { e.learn_id = (uint)val; changed = true; }
            }

            if (MatchesFilter("exp_fight_value", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("exp_fight_value (Бойова міць):", (long)e.exp_fight_value);
                if (EditorGUI.EndChangeCheck()) { e.exp_fight_value = (uint)val; changed = true; }
            }

            // Reflection-based for other simple fields
            if (DrawObjectFields(e, typeof(SkillExpTypes.SKILL_ESSENCE), "Essence", filter, 
                "id", "name", "display_name", "icon_path", "level_max", "type", "cooldown_id", "exp_cooldown_time", "pray_time", "ignore_big_control", "learn_id", "exp_fight_value", "process_id"))
            {
                changed = true;
            }

            // Process IDs array
            if (MatchesFilter("process_id", filter))
            {
                bool fold = GetFoldout("Essence.process_id", false);
                fold = EditorGUILayout.Foldout(fold, "Процеси навички (process_id, 16 слотів)", true, EditorStyles.foldoutHeader);
                SetFoldout("Essence.process_id", fold);
                if (fold)
                {
                    EditorGUI.indentLevel++;
                    if (e.process_id == null) e.process_id = new uint[16];
                    for (int i = 0; i < 16; i++)
                    {
                        EditorGUI.BeginChangeCheck();
                        long v = EditorGUILayout.LongField($"Слот {i}:", (long)e.process_id[i]);
                        if (EditorGUI.EndChangeCheck())
                        {
                            e.process_id[i] = (uint)Mathf.Clamp(v, 0, uint.MaxValue);
                            changed = true;
                        }
                    }
                    EditorGUI.indentLevel--;
                }
            }

            return changed;
        }

        private static bool DrawProcessFields(SkillExpTypes.SKILL_PROCESS p, string filter)
        {
            bool changed = false;

            if (MatchesFilter("type", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("type (Тип процесу):", p.type);
                if (EditorGUI.EndChangeCheck()) { p.type = val; changed = true; }
            }

            if (MatchesFilter("damage_type", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("damage_type (Тип шкоди):", p.damage_type);
                if (EditorGUI.EndChangeCheck()) { p.damage_type = val; changed = true; }
            }

            if (MatchesFilter("exp_duration", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("exp_duration (Тривалість):", (long)p.exp_duration);
                if (EditorGUI.EndChangeCheck()) { p.exp_duration = (uint)val; changed = true; }
            }

            if (MatchesFilter("range_type", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("range_type (Тип радіусу):", p.range_type);
                if (EditorGUI.EndChangeCheck()) { p.range_type = val; changed = true; }
            }

            if (MatchesFilter("target_type", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("target_type (Тип цілі):", p.target_type);
                if (EditorGUI.EndChangeCheck()) { p.target_type = val; changed = true; }
            }

            if (MatchesFilter("id_summon_monster", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("id_summon_monster (ID виклику):", p.id_summon_monster);
                if (EditorGUI.EndChangeCheck()) { p.id_summon_monster = val; changed = true; }
            }

            // Other fields
            if (DrawObjectFields(p, typeof(SkillExpTypes.SKILL_PROCESS), "Process", filter,
                "id", "name", "type", "damage_type", "exp_duration", "range_type", "target_type", "id_summon_monster",
                "states", "action", "servant_action", "following_action", "victim_action", "subobj",
                "exp_pre_ref_params", "exp_target_account_data", "exp_self_account_data"))
            {
                changed = true;
            }

            // States array
            if (MatchesFilter("states", filter))
            {
                bool fold = GetFoldout("Process.states", false);
                fold = EditorGUILayout.Foldout(fold, $"Стани / Бафи процесу ({p.states?.Length ?? 0})", true, EditorStyles.foldoutHeader);
                SetFoldout("Process.states", fold);
                if (fold && p.states != null)
                {
                    EditorGUI.indentLevel++;
                    for (int i = 0; i < p.states.Length; i++)
                    {
                        var st = p.states[i];
                        if (st == null) continue;
                        if (st.state_id == 0 && !GetFoldout($"Process.state_{i}", false)) continue;

                        bool sFold = GetFoldout($"Process.state_{i}", false);
                        sFold = EditorGUILayout.Foldout(sFold, $"Стан #{i}: ID {st.state_id}", true);
                        SetFoldout($"Process.state_{i}", sFold);
                        if (sFold)
                        {
                            EditorGUI.indentLevel++;
                            EditorGUI.BeginChangeCheck();
                            long sId = EditorGUILayout.LongField("state_id:", (long)st.state_id);
                            long sTime = EditorGUILayout.LongField("exp_state_time:", (long)st.exp_state_time);
                            long sProb = EditorGUILayout.LongField("exp_state_probability:", (long)st.exp_state_probability);
                            if (EditorGUI.EndChangeCheck())
                            {
                                st.state_id = (uint)sId;
                                st.exp_state_time = (uint)sTime;
                                st.exp_state_probability = (uint)sProb;
                                changed = true;
                            }
                            EditorGUI.indentLevel--;
                        }
                    }
                    EditorGUI.indentLevel--;
                }
            }

            return changed;
        }

        private static bool DrawEffectFields(SkillExpTypes.SKILL_EFFECT eff, string filter)
        {
            bool changed = false;

            if (MatchesFilter("execute_way", filter))
            {
                EditorGUI.BeginChangeCheck();
                string val = EditorGUILayout.TextField("execute_way (Спосіб виконання):", eff.execute_way ?? string.Empty);
                if (EditorGUI.EndChangeCheck()) { eff.execute_way = val; changed = true; }
            }

            if (MatchesFilter("mask", filter))
            {
                EditorGUI.BeginChangeCheck();
                string val = EditorGUILayout.TextField("mask (Маска ефекту):", eff.mask ?? string.Empty);
                if (EditorGUI.EndChangeCheck()) { eff.mask = val; changed = true; }
            }

            return changed;
        }

        private static bool DrawBuffFields(SkillExpTypes.SKILL_BUFF b, string filter)
        {
            bool changed = false;

            if (MatchesFilter("attNameID", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("attNameID (ID назви атрибуту):", b.attNameID);
                if (EditorGUI.EndChangeCheck()) { b.attNameID = val; changed = true; }
                string txt = SkillsDataSerializer.ResolveSkillText((uint)b.attNameID);
                if (!string.IsNullOrEmpty(txt))
                {
                    EditorGUILayout.LabelField("   💬 " + txt, EditorStyles.wordWrappedMiniLabel);
                }
            }

            if (MatchesFilter("duration", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("duration (Тривалість):", b.duration);
                if (EditorGUI.EndChangeCheck()) { b.duration = val; changed = true; }
            }

            if (MatchesFilter("priority", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("priority (Пріоритет):", b.priority);
                if (EditorGUI.EndChangeCheck()) { b.priority = val; changed = true; }
            }

            if (MatchesFilter("type", filter))
            {
                EditorGUI.BeginChangeCheck();
                long val = EditorGUILayout.LongField("type (Тип бафа):", (long)b.type);
                if (EditorGUI.EndChangeCheck()) { b.type = (uint)val; changed = true; }
            }

            if (MatchesFilter("debuff", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("debuff (Дебаф?):", b.debuff);
                if (EditorGUI.EndChangeCheck()) { b.debuff = val; changed = true; }
            }

            // Other fields
            if (DrawObjectFields(b, typeof(SkillExpTypes.SKILL_BUFF), "Buff", filter,
                "id", "name", "attNameID", "duration", "priority", "type", "debuff",
                "workConditon", "effect", "quitCondition"))
            {
                changed = true;
            }

            // Effects
            if (MatchesFilter("effect", filter))
            {
                bool fold = GetFoldout("Buff.effect", false);
                fold = EditorGUILayout.Foldout(fold, $"Ефекти бафа ({b.effect?.Length ?? 0})", true, EditorStyles.foldoutHeader);
                SetFoldout("Buff.effect", fold);
                if (fold && b.effect != null)
                {
                    EditorGUI.indentLevel++;
                    for (int i = 0; i < b.effect.Length; i++)
                    {
                        var ef = b.effect[i];
                        if (ef.effect == 0 && ef.effect_data == 0 && !GetFoldout($"Buff.eff_{i}", false)) continue;

                        bool efFold = GetFoldout($"Buff.eff_{i}", false);
                        efFold = EditorGUILayout.Foldout(efFold, $"Ефект #{i}: ID {ef.effect}", true);
                        SetFoldout($"Buff.eff_{i}", efFold);
                        if (efFold)
                        {
                            EditorGUI.indentLevel++;
                            EditorGUI.BeginChangeCheck();
                            long eid = EditorGUILayout.LongField("effect ID:", (long)ef.effect);
                            float edata = EditorGUILayout.FloatField("effect_data:", ef.effect_data);
                            int eparam = EditorGUILayout.IntField("effect_param:", ef.effect_param);
                            if (EditorGUI.EndChangeCheck())
                            {
                                b.effect[i].effect = (uint)eid;
                                b.effect[i].effect_data = edata;
                                b.effect[i].effect_param = eparam;
                                changed = true;
                            }
                            EditorGUI.indentLevel--;
                        }
                    }
                    EditorGUI.indentLevel--;
                }
            }

            return changed;
        }

        private static bool DrawLearnFields(SkillExpTypes.SKILL_LEARN l, string filter)
        {
            bool changed = false;

            if (MatchesFilter("skill_id", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("skill_id (ID навички):", l.skill_id);
                if (EditorGUI.EndChangeCheck()) { l.skill_id = val; changed = true; }
            }

            if (MatchesFilter("init_unlock_level", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("init_unlock_level (Рівень відкриття):", l.init_unlock_level);
                if (EditorGUI.EndChangeCheck()) { l.init_unlock_level = val; changed = true; }
            }

            if (MatchesFilter("init_unlock_money", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("init_unlock_money (Вартість монет):", l.init_unlock_money);
                if (EditorGUI.EndChangeCheck()) { l.init_unlock_money = val; changed = true; }
            }

            if (MatchesFilter("init_unlock_tool_id", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("init_unlock_tool_id (Предмет для розблокування):", l.init_unlock_tool_id);
                if (EditorGUI.EndChangeCheck()) { l.init_unlock_tool_id = val; changed = true; }
            }

            if (MatchesFilter("init_unlock_tool_num", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("init_unlock_tool_num (К-сть предметів):", l.init_unlock_tool_num);
                if (EditorGUI.EndChangeCheck()) { l.init_unlock_tool_num = val; changed = true; }
            }

            if (MatchesFilter("upgrade_tool_id", filter))
            {
                EditorGUI.BeginChangeCheck();
                int val = EditorGUILayout.IntField("upgrade_tool_id (Предмет покращення):", l.upgrade_tool_id);
                if (EditorGUI.EndChangeCheck()) { l.upgrade_tool_id = val; changed = true; }
            }

            // Upgrade arrays preview
            if (MatchesFilter("upgradeMoney", filter) && l.upgradeMoney != null)
            {
                bool fold = GetFoldout("Learn.upgradeMoney", false);
                fold = EditorGUILayout.Foldout(fold, $"Вартість покращення за рівнями (120 рівнів)", true, EditorStyles.foldoutHeader);
                SetFoldout("Learn.upgradeMoney", fold);
                if (fold)
                {
                    EditorGUI.indentLevel++;
                    for (int i = 0; i < Mathf.Min(10, l.upgradeMoney.Length); i++)
                    {
                        EditorGUI.BeginChangeCheck();
                        int v = EditorGUILayout.IntField($"Рівень {i + 1} монети:", l.upgradeMoney[i]);
                        if (EditorGUI.EndChangeCheck()) { l.upgradeMoney[i] = v; changed = true; }
                    }
                    EditorGUILayout.LabelField("... (перші 10 з 120 показано)");
                    EditorGUI.indentLevel--;
                }
            }

            return changed;
        }

        #endregion

        #region Helpers

        private static bool MatchesFilter(string fieldName, string filter)
        {
            if (string.IsNullOrEmpty(filter)) return true;
            return fieldName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool DrawObjectFields(object instance, Type type, string prefix, string filter, params string[] excludeNames)
        {
            bool changed = false;
            var excludeSet = new HashSet<string>(excludeNames, StringComparer.OrdinalIgnoreCase);
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            foreach (var f in fields)
            {
                if (f.IsLiteral || f.IsInitOnly) continue;
                if (excludeSet.Contains(f.Name)) continue;
                if (!MatchesFilter(f.Name, filter)) continue;

                object curVal = f.GetValue(instance);
                Type fType = f.FieldType;

                if (fType == typeof(int))
                {
                    EditorGUI.BeginChangeCheck();
                    int v = EditorGUILayout.IntField(f.Name, (int)(curVal ?? 0));
                    if (EditorGUI.EndChangeCheck()) { f.SetValue(instance, v); changed = true; }
                }
                else if (fType == typeof(uint))
                {
                    EditorGUI.BeginChangeCheck();
                    long v = EditorGUILayout.LongField(f.Name, Convert.ToInt64(curVal ?? 0));
                    if (EditorGUI.EndChangeCheck()) { f.SetValue(instance, (uint)Mathf.Clamp(v, 0, uint.MaxValue)); changed = true; }
                }
                else if (fType == typeof(float))
                {
                    EditorGUI.BeginChangeCheck();
                    float v = EditorGUILayout.FloatField(f.Name, (float)(curVal ?? 0f));
                    if (EditorGUI.EndChangeCheck()) { f.SetValue(instance, v); changed = true; }
                }
                else if (fType == typeof(bool))
                {
                    EditorGUI.BeginChangeCheck();
                    bool v = EditorGUILayout.Toggle(f.Name, (bool)(curVal ?? false));
                    if (EditorGUI.EndChangeCheck()) { f.SetValue(instance, v); changed = true; }
                }
                else if (fType == typeof(string))
                {
                    EditorGUI.BeginChangeCheck();
                    string v = EditorGUILayout.TextField(f.Name, (string)(curVal ?? string.Empty));
                    if (EditorGUI.EndChangeCheck()) { f.SetValue(instance, v); changed = true; }
                }
                else if (fType.IsEnum)
                {
                    EditorGUI.BeginChangeCheck();
                    Enum v = EditorGUILayout.EnumPopup(f.Name, (Enum)(curVal ?? Enum.ToObject(fType, 0)));
                    if (EditorGUI.EndChangeCheck()) { f.SetValue(instance, v); changed = true; }
                }
            }

            return changed;
        }

        #endregion
    }
}
