using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class TaskRecordInspector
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

        public static Color GetQualityColor(uint quality)
        {
            switch (quality)
            {
                case 0: return Color.white;
                case 1: return new Color(0.2f, 0.85f, 0.2f);
                case 2: return new Color(0.25f, 0.65f, 1f);
                case 3: return new Color(0.75f, 0.35f, 1f);
                case 4: return new Color(1f, 0.6f, 0.1f);
                case 5: return new Color(1f, 0.25f, 0.25f);
                default: return Color.yellow;
            }
        }

        public static bool DrawTaskRecord(TaskRecord record, string fieldSearchFilter = "")
        {
            if (record == null || record.ParsedTask == null)
            {
                EditorGUILayout.HelpBox("Завдання не обрано.", MessageType.Info);
                return false;
            }

            var t = record.ParsedTask;
            bool changed = false;

            // 1. Task Header / Identity Card
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            GUI.color = GetQualityColor(t.taskQuality);
            GUILayout.Label($"📜 Завдання ID: {t.taskId}", EditorStyles.boldLabel);
            GUI.color = Color.white;
            GUILayout.FlexibleSpace();
            GUILayout.Label($"Якість: {t.taskQuality}  |  Тип: {t.taskType}", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            // Task Name
            if (MatchesFilter("taskName", fieldSearchFilter))
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUI.BeginChangeCheck();
                long newNameId = EditorGUILayout.LongField("ID назви (taskName):", (long)t.taskName);
                if (EditorGUI.EndChangeCheck())
                {
                    t.taskName = (uint)Mathf.Clamp(newNameId, 0, uint.MaxValue);
                    changed = true;
                }
                EditorGUILayout.EndHorizontal();

                string nameTxt = TasksDataSerializer.ResolveTaskName(t.taskName);
                if (!string.IsNullOrEmpty(nameTxt))
                {
                    EditorGUILayout.LabelField("   💬 Назва: " + nameTxt, EditorStyles.boldLabel);
                }
            }

            // Task Desc
            if (MatchesFilter("taskDesc", fieldSearchFilter))
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUI.BeginChangeCheck();
                long newDescId = EditorGUILayout.LongField("ID опису (taskDesc):", (long)t.taskDesc);
                if (EditorGUI.EndChangeCheck())
                {
                    t.taskDesc = (uint)Mathf.Clamp(newDescId, 0, uint.MaxValue);
                    changed = true;
                }
                EditorGUILayout.EndHorizontal();

                string descTxt = TasksDataSerializer.ResolveTaskDesc(t.taskDesc);
                if (!string.IsNullOrEmpty(descTxt))
                {
                    EditorGUILayout.LabelField("   📖 Опис: " + descTxt, EditorStyles.wordWrappedMiniLabel);
                }
            }

            // Quality & Type
            if (MatchesFilter("quality", fieldSearchFilter) || MatchesFilter("type", fieldSearchFilter))
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUI.BeginChangeCheck();
                long newQ = EditorGUILayout.LongField("Якість (taskQuality):", (long)t.taskQuality);
                if (EditorGUI.EndChangeCheck()) { t.taskQuality = (uint)Mathf.Clamp(newQ, 0, uint.MaxValue); changed = true; }

                EditorGUI.BeginChangeCheck();
                var newType = (UETaskDef.TaskType)EditorGUILayout.EnumPopup("Тип (taskType):", t.taskType);
                if (EditorGUI.EndChangeCheck()) { t.taskType = newType; changed = true; }
                EditorGUILayout.EndHorizontal();
            }

            if (MatchesFilter("canBeShown", fieldSearchFilter))
            {
                EditorGUI.BeginChangeCheck();
                bool show = EditorGUILayout.Toggle("Відображати в списку (canBeShown):", t.canBeShown);
                if (EditorGUI.EndChangeCheck()) { t.canBeShown = show; changed = true; }
            }

            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(4);

            // 2. Navigation
            bool navFold = GetFoldout("Task.Nav", true);
            navFold = EditorGUILayout.Foldout(navFold, "🧭 Навігація та локація (Navigation)", true, EditorStyles.foldoutHeader);
            SetFoldout("Task.Nav", navFold);
            if (navFold)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUI.indentLevel++;

                EditorGUI.BeginChangeCheck();
                int mapId = EditorGUILayout.IntField("Map ID:", t.navParam.mapID);
                float posX = EditorGUILayout.FloatField("Pos X:", t.navParam.pos.pos.x);
                float posY = EditorGUILayout.FloatField("Pos Y:", t.navParam.pos.pos.y);
                float posZ = EditorGUILayout.FloatField("Pos Z:", t.navParam.pos.pos.z);
                float radius = EditorGUILayout.FloatField("Радіус пошуку (navRadius):", t.navRadius);
                bool forceTrace = EditorGUILayout.Toggle("Примусове відстеження (forceTrace):", t.forceTrace);
                long regionId = EditorGUILayout.LongField("Region ID:", (long)t.regionId);
                if (EditorGUI.EndChangeCheck())
                {
                    t.navParam.mapID = mapId;
                    t.navParam.pos.pos.x = posX;
                    t.navParam.pos.pos.y = posY;
                    t.navParam.pos.pos.z = posZ;
                    t.navRadius = radius;
                    t.forceTrace = forceTrace;
                    t.regionId = (uint)Mathf.Clamp(regionId, 0, uint.MaxValue);
                    changed = true;
                }

                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.Space(4);

            // 3. Time, Redo & Rules
            bool rulesFold = GetFoldout("Task.Rules", false);
            rulesFold = EditorGUILayout.Foldout(rulesFold, "⏱️ Правила, час та повторення (Rules & Redo)", true, EditorStyles.foldoutHeader);
            SetFoldout("Task.Rules", rulesFold);
            if (rulesFold)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUI.indentLevel++;

                EditorGUI.BeginChangeCheck();
                long timeLimit = EditorGUILayout.LongField("Ліміт часу (timeLimit, сек):", (long)t.timeLimit);
                long timeInterval = EditorGUILayout.LongField("Інтервал (timeInterval):", (long)t.timeInterval);
                long freq = EditorGUILayout.LongField("Доступна частота (availFrequency):", (long)t.availFrequency);
                bool canRedo = EditorGUILayout.Toggle("Можна повторювати (canRedo):", t.canRedo);
                bool canRedoFail = EditorGUILayout.Toggle("Повтор після провалу (canRedoAfterFailure):", t.canRedoAfterFailure);
                bool manualTrig = EditorGUILayout.Toggle("Ручний запуск клієнтом (clientTrigManually):", t.clientTrigManually);
                long maxCount = EditorGUILayout.LongField("Макс. к-сть завершень (maxFinishCount):", (long)t.maxFinishCount);
                if (EditorGUI.EndChangeCheck())
                {
                    t.timeLimit = (uint)Mathf.Clamp(timeLimit, 0, uint.MaxValue);
                    t.timeInterval = (uint)Mathf.Clamp(timeInterval, 0, uint.MaxValue);
                    t.availFrequency = (uint)Mathf.Clamp(freq, 0, uint.MaxValue);
                    t.canRedo = canRedo;
                    t.canRedoAfterFailure = canRedoFail;
                    t.clientTrigManually = manualTrig;
                    t.maxFinishCount = (uint)Mathf.Clamp(maxCount, 0, uint.MaxValue);
                    changed = true;
                }

                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.Space(4);

            // 4. Targets Summary
            bool targetsFold = GetFoldout("Task.Targets", true);
            targetsFold = EditorGUILayout.Foldout(targetsFold, $"🎯 Цілі завдання ({t.taskTargets?.Count ?? 0})", true, EditorStyles.foldoutHeader);
            SetFoldout("Task.Targets", targetsFold);
            if (targetsFold && t.taskTargets != null)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUI.indentLevel++;

                for (int i = 0; i < t.taskTargets.Count; i++)
                {
                    var target = t.taskTargets[i];
                    string detail = FormatTarget(target);
                    EditorGUILayout.LabelField($"Ціль #{i + 1}: {target.finishMethod} {detail}", EditorStyles.boldLabel);
                }

                if (t.taskTargets.Count == 0)
                {
                    EditorGUILayout.LabelField("Цілей немає (пряме завершення).", EditorStyles.miniLabel);
                }

                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.Space(4);

            // 5. Completion Rewards (Finish Ops)
            bool rewardsFold = GetFoldout("Task.Rewards", true);
            rewardsFold = EditorGUILayout.Foldout(rewardsFold, $"🎁 Нагороди за виконання ({t.taskFinishOps?.Count ?? 0})", true, EditorStyles.foldoutHeader);
            SetFoldout("Task.Rewards", rewardsFold);
            if (rewardsFold && t.taskFinishOps != null)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUI.indentLevel++;

                for (int i = 0; i < t.taskFinishOps.Count; i++)
                {
                    var op = t.taskFinishOps[i];
                    string details = FormatOperation(op);
                    EditorGUILayout.LabelField($"Нагорода #{i + 1}: {op.taskOpertaion} {details}", EditorStyles.boldLabel);
                }

                if (t.taskFinishOps.Count == 0)
                {
                    EditorGUILayout.LabelField("Нагород немає.", EditorStyles.miniLabel);
                }

                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }

            EditorGUILayout.Space(4);

            // 6. Delivery Conditions
            bool condsFold = GetFoldout("Task.Conds", false);
            condsFold = EditorGUILayout.Foldout(condsFold, $"📋 Умови отримання ({t.taskDeliverConds?.Count ?? 0})", true, EditorStyles.foldoutHeader);
            SetFoldout("Task.Conds", condsFold);
            if (condsFold && t.taskDeliverConds != null)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUI.indentLevel++;

                for (int i = 0; i < t.taskDeliverConds.Count; i++)
                {
                    var cond = t.taskDeliverConds[i];
                    EditorGUILayout.LabelField($"Умова #{i + 1}: {cond.deliverCondType}", EditorStyles.boldLabel);
                }

                if (t.taskDeliverConds.Count == 0)
                {
                    EditorGUILayout.LabelField("Умов отримання немає (доступно завжди).", EditorStyles.miniLabel);
                }

                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }

            if (changed)
            {
                record.IsModified = true;
                TasksDataSerializer.UpdateTaskRawBytesHeader(record);
            }

            return changed;
        }

        private static string FormatTarget(UETaskDef.UETask.TaskTarget target)
        {
            if (target == null) return "";
            if (target.targetMonParam != null && target.targetMonParam.targetMonTIDs != null)
                return $"(Монстри: {string.Join(";", target.targetMonParam.targetMonTIDs)} x{target.targetMonParam.targetMonNum})";
            if (target.targetItemParam != null)
                return $"(Предмет ID: {target.targetItemParam.targetItemTID} x{target.targetItemParam.targetItemNum})";
            if (target.reachSiteParam != null)
                return $"(Локація ID: {target.reachSiteParam.reachRegionID})";
            if (target.descriptID != 0)
                return $"(Опис ID: {target.descriptID})";
            return "";
        }

        private static string FormatOperation(UETaskDef.UETask.TaskOperation op)
        {
            if (op == null) return "";
            if (op.expParam != null) return $"(EXP: {op.expParam.awardExp})";
            if (op.moneyParam != null) return $"(Монети: {op.moneyParam.money})";
            if (op.bindCashParam != null) return $"(Прив'язані алмази: {op.bindCashParam.awardBindCash})";
            if (op.itemParam != null && op.itemParam.awardItems != null && op.itemParam.awardItems.Length > 0)
                return $"(Предмет ID: {op.itemParam.awardItems[0].itemTemplID}, к-сть: {op.itemParam.awardItems[0].itemNum})";
            if (op.titleParam != null) return $"(Титул ID: {op.titleParam.awardTitle})";
            if (op.buffParam != null) return $"(Баф ID: {op.buffParam.awardBuffID})";
            if (op.skillParam != null) return $"(Навичка ID: {op.skillParam.awardSkillID})";
            return "";
        }

        private static bool MatchesFilter(string fieldName, string filter)
        {
            if (string.IsNullOrEmpty(filter)) return true;
            return fieldName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
