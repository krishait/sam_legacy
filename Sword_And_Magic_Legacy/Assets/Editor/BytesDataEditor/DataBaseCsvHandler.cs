using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class DataBaseCsvHandler
    {
        #region CSV Export

        public static (bool success, int count, string message) ExportSectionToCsv(DataBaseSectionData sec, string filePath)
        {
            if (sec == null || sec.Records == null || sec.Records.Count == 0)
            {
                return (false, 0, "Секція не містить записів для експорту.");
            }

            try
            {
                // Ensure all records in the section are decompressed and parsed
                var parsedList = new List<ParsedRecord>(sec.Records.Count);
                for (int i = 0; i < sec.Records.Count; i++)
                {
                    var rec = sec.Records[i];
                    if (rec.DecompressedData == null)
                    {
                        DataBaseSerializer.DecompressRecord(sec, rec);
                    }
                    if (rec.ParsedData == null)
                    {
                        rec.ParsedData = DataBaseRecordInspector.ParseRecord(sec, rec);
                    }
                    parsedList.Add(rec.ParsedData);
                }

                if (parsedList.Count == 0 || parsedList[0].Obj == null)
                {
                    return (false, 0, "Не вдалося розібрати записи секції для формування стовпців.");
                }

                // Determine column headers from the first valid record
                var headerCols = new List<string> { "TID", "idName", "Name" };
                var fieldPaths = new List<string>();
                CollectFieldPaths(parsedList[0].Obj, parsedList[0].Obj.GetType(), "", fieldPaths);

                // Add item_prop columns if DATA_ESSENCE
                if (parsedList[0].Obj is DATA_ESSENCE)
                {
                    fieldPaths.AddRange(new[]
                    {
                        "item_prop.item_quality",
                        "item_prop.drop_model",
                        "item_prop.icon_path",
                        "item_prop.sell_price",
                        "item_prop.pile_num_max",
                        "item_prop.max_hold",
                        "item_prop.proc_type",
                        "item_prop.auction_type0",
                        "item_prop.auction_type1",
                        "item_prop.auction_type2",
                        "item_prop.auction_price_min",
                        "item_prop.auction_price_max"
                    });
                }

                headerCols.AddRange(fieldPaths);

                var sb = new StringBuilder();

                // 1. Write Header Row
                for (int i = 0; i < headerCols.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append(EscapeCsv(headerCols[i]));
                }
                sb.AppendLine();

                // 2. Write Data Rows
                for (int r = 0; r < parsedList.Count; r++)
                {
                    var p = parsedList[r];
                    if (p == null || p.Obj == null) continue;

                    // Cache values in a lookup for this row
                    var rowValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    rowValues["TID"] = p.ID.ToString(CultureInfo.InvariantCulture);
                    rowValues["idName"] = p.IdName.ToString(CultureInfo.InvariantCulture);
                    rowValues["Name"] = p.ResolvedName ?? string.Empty;

                    ExtractFieldValues(p.Obj, p.Obj.GetType(), "", rowValues);

                    if (p.Obj is DATA_ESSENCE essence)
                    {
                        var prop = essence.item_prop;
                        rowValues["item_prop.item_quality"] = prop.item_quality.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.drop_model"] = prop.drop_model.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.icon_path"] = prop.icon_path.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.sell_price"] = prop.sell_price.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.pile_num_max"] = prop.pile_num_max.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.max_hold"] = prop.max_hold.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.proc_type"] = prop.proc_type.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.auction_type0"] = prop.auction_type0.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.auction_type1"] = prop.auction_type1.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.auction_type2"] = prop.auction_type2.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.auction_price_min"] = prop.auction_price_min.ToString(CultureInfo.InvariantCulture);
                        rowValues["item_prop.auction_price_max"] = prop.auction_price_max.ToString(CultureInfo.InvariantCulture);
                    }

                    for (int c = 0; c < headerCols.Count; c++)
                    {
                        if (c > 0) sb.Append(",");
                        string colName = headerCols[c];
                        rowValues.TryGetValue(colName, out string val);
                        sb.Append(EscapeCsv(val ?? string.Empty));
                    }
                    sb.AppendLine();
                }

                // Write with UTF-8 BOM so Excel opens it with proper encoding
                File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
                return (true, parsedList.Count, $"Експортовано {parsedList.Count:N0} рядків у файл {Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                return (false, 0, $"Помилка експорту в CSV: {ex.Message}");
            }
        }

        private static void CollectFieldPaths(object instance, Type type, string prefix, List<string> outPaths)
        {
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var f in fields)
            {
                if (f.IsLiteral || f.IsInitOnly) continue;
                string fieldPath = string.IsNullOrEmpty(prefix) ? f.Name : $"{prefix}.{f.Name}";
                Type fType = f.FieldType;

                if (IsSimpleType(fType))
                {
                    outPaths.Add(fieldPath);
                }
                else if (fType.IsArray && fType.GetArrayRank() == 1)
                {
                    Array arr = instance != null ? (Array)f.GetValue(instance) : null;
                    int len = arr != null ? arr.Length : 0;
                    Type elemType = fType.GetElementType();

                    for (int i = 0; i < len; i++)
                    {
                        string itemPath = $"{fieldPath}[{i}]";
                        if (IsSimpleType(elemType))
                        {
                            outPaths.Add(itemPath);
                        }
                        else
                        {
                            object elem = arr.GetValue(i);
                            CollectFieldPaths(elem, elemType, itemPath, outPaths);
                        }
                    }
                }
                else if (fType.IsArray && fType.GetArrayRank() == 2)
                {
                    Array arr = instance != null ? (Array)f.GetValue(instance) : null;
                    if (arr != null)
                    {
                        int dim0 = arr.GetLength(0);
                        int dim1 = arr.GetLength(1);
                        Type elemType = fType.GetElementType();
                        for (int i = 0; i < dim0; i++)
                        {
                            for (int j = 0; j < dim1; j++)
                            {
                                string itemPath = $"{fieldPath}[{i},{j}]";
                                outPaths.Add(itemPath);
                            }
                        }
                    }
                }
                else if (fType.IsClass || (fType.IsValueType && !fType.IsPrimitive))
                {
                    object subObj = instance != null ? f.GetValue(instance) : null;
                    CollectFieldPaths(subObj, fType, fieldPath, outPaths);
                }
            }
        }

        private static void ExtractFieldValues(object instance, Type type, string prefix, Dictionary<string, string> outValues)
        {
            if (instance == null) return;
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var f in fields)
            {
                if (f.IsLiteral || f.IsInitOnly) continue;
                string fieldPath = string.IsNullOrEmpty(prefix) ? f.Name : $"{prefix}.{f.Name}";
                Type fType = f.FieldType;
                object val = f.GetValue(instance);

                if (IsSimpleType(fType))
                {
                    outValues[fieldPath] = FormatSimpleValue(val);
                }
                else if (fType.IsArray && fType.GetArrayRank() == 1)
                {
                    Array arr = (Array)val;
                    if (arr != null)
                    {
                        Type elemType = fType.GetElementType();
                        for (int i = 0; i < arr.Length; i++)
                        {
                            string itemPath = $"{fieldPath}[{i}]";
                            object elem = arr.GetValue(i);
                            if (IsSimpleType(elemType))
                            {
                                outValues[itemPath] = FormatSimpleValue(elem);
                            }
                            else if (elem != null)
                            {
                                ExtractFieldValues(elem, elemType, itemPath, outValues);
                            }
                        }
                    }
                }
                else if (fType.IsArray && fType.GetArrayRank() == 2)
                {
                    Array arr = (Array)val;
                    if (arr != null)
                    {
                        int dim0 = arr.GetLength(0);
                        int dim1 = arr.GetLength(1);
                        for (int i = 0; i < dim0; i++)
                        {
                            for (int j = 0; j < dim1; j++)
                            {
                                string itemPath = $"{fieldPath}[{i},{j}]";
                                outValues[itemPath] = FormatSimpleValue(arr.GetValue(i, j));
                            }
                        }
                    }
                }
                else if (fType.IsClass || (fType.IsValueType && !fType.IsPrimitive))
                {
                    if (val != null)
                    {
                        ExtractFieldValues(val, fType, fieldPath, outValues);
                    }
                }
            }
        }

        #endregion

        #region CSV Import

        public static (bool success, int updatedCount, int addedCount, string message) ImportSectionFromCsv(DataBaseSectionData sec, string filePath)
        {
            var r = ImportSectionFromCsv(sec, filePath, false);
            return (r.success, r.updatedCount, r.addedCount, r.message);
        }

        /// <param name="replaceAll">true: records whose TID is not in the CSV are removed (full table replacement).
        /// Records present in both keep their current values for columns missing from the CSV.</param>
        public static (bool success, int updatedCount, int addedCount, int removedCount, string message) ImportSectionFromCsv(DataBaseSectionData sec, string filePath, bool replaceAll)
        {
            if (sec == null || sec.Records == null)
            {
                return (false, 0, 0, 0, "Секція не ініціалізована.");
            }

            if (!File.Exists(filePath))
            {
                return (false, 0, 0, 0, $"Файл {filePath} не знайдено.");
            }

            try
            {
                string text = File.ReadAllText(filePath, Encoding.UTF8);
                var rows = ParseCsvLines(text);
                if (rows.Count < 2)
                {
                    return (false, 0, 0, 0, "CSV файл порожній або містить лише заголовок.");
                }

                var headers = rows[0];
                int tidCol = -1;
                int idNameCol = -1;

                for (int c = 0; c < headers.Count; c++)
                {
                    string h = headers[c].Trim();
                    if (string.Equals(h, "TID", StringComparison.OrdinalIgnoreCase) || string.Equals(h, "id", StringComparison.OrdinalIgnoreCase))
                        tidCol = c;
                    else if (string.Equals(h, "idName", StringComparison.OrdinalIgnoreCase))
                        idNameCol = c;
                }

                if (tidCol < 0)
                {
                    return (false, 0, 0, 0, "У CSV файлі не знайдено обов'язкового стовпця 'TID'.");
                }

                // Map existing records by TID for fast lookup
                var recordMap = new Dictionary<uint, DataBaseRecord>();
                foreach (var r in sec.Records)
                {
                    recordMap[r.ID] = r;
                }

                int updatedCount = 0;
                int addedCount = 0;
                int removedCount = 0;
                var csvTids = new HashSet<uint>();

                for (int rIdx = 1; rIdx < rows.Count; rIdx++)
                {
                    var row = rows[rIdx];
                    if (row.Count <= tidCol) continue;

                    string tidStr = row[tidCol].Trim();
                    if (!uint.TryParse(tidStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint tid))
                    {
                        continue;
                    }
                    csvTids.Add(tid);

                    bool isNewRecord = false;
                    if (!recordMap.TryGetValue(tid, out var rec))
                    {
                        isNewRecord = true;
                        DATA_BASE newObj = DataMan.CreateTypeData(sec.Type);
                        if (newObj == null)
                        {
                            continue;
                        }

                        newObj.dataman = DataBaseRecordInspector.SharedDataMan;
                        var newParsed = new ParsedRecord
                        {
                            ID = tid,
                            IdName = tid,
                            Obj = newObj,
                            IsParsed = true
                        };

                        rec = new DataBaseRecord(sec.Records.Count, tid, (ushort)sec.ElemSize, null)
                        {
                            ParsedData = newParsed,
                            IsDecompressed = true,
                            IsModified = true
                        };
                    }
                    else
                    {
                        // Ensure existing record is decompressed and parsed
                        if (rec.DecompressedData == null)
                        {
                            DataBaseSerializer.DecompressRecord(sec, rec);
                        }
                        if (rec.ParsedData == null)
                        {
                            rec.ParsedData = DataBaseRecordInspector.ParseRecord(sec, rec);
                        }
                    }

                    var parsed = rec.ParsedData;
                    if (parsed == null || parsed.Obj == null) continue;

                    bool recordModified = false;

                    // Update idName if column present
                    if (idNameCol >= 0 && idNameCol < row.Count)
                    {
                        string idNameStr = row[idNameCol].Trim();
                        if (uint.TryParse(idNameStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint newIdName))
                        {
                            if (parsed.IdName != newIdName)
                            {
                                parsed.IdName = newIdName;
                                parsed.ResolvedName = DataBaseRecordInspector.ResolveName(newIdName);
                                recordModified = true;
                            }
                        }
                    }

                    // Apply each field column to the parsed object
                    for (int c = 0; c < headers.Count; c++)
                    {
                        if (c == tidCol || c == idNameCol) continue;
                        if (c >= row.Count) continue;

                        string colPath = headers[c].Trim();
                        if (string.Equals(colPath, "Name", StringComparison.OrdinalIgnoreCase)) continue; // Display column

                        string cellVal = row[c].Trim();

                        if (colPath.StartsWith("item_prop.", StringComparison.OrdinalIgnoreCase) && parsed.Obj is DATA_ESSENCE essence)
                        {
                            if (SetItemPropValue(ref essence.item_prop, colPath.Substring(10), cellVal))
                            {
                                recordModified = true;
                            }
                        }
                        else
                        {
                            if (SetObjectValueByPath(parsed.Obj, colPath, cellVal))
                            {
                                recordModified = true;
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(parsed.ResolvedName))
                    {
                        if (parsed.Obj is DATA_ADDON addon && !string.IsNullOrEmpty(addon.name))
                            parsed.ResolvedName = addon.name;
                        else if (parsed.Obj is DATA_CONFIG config && !string.IsNullOrEmpty(config.name))
                            parsed.ResolvedName = config.name;
                        else if (parsed.Obj is DATA_ESSENCE ess && !string.IsNullOrEmpty(ess.name))
                            parsed.ResolvedName = ess.name;
                        else
                            parsed.ResolvedName = DataBaseRecordInspector.ResolveName(parsed.IdName);
                    }

                    if (isNewRecord || recordModified)
                    {
                        byte[] newBytes = DataBaseRecordInspector.SerializeRecord(sec, parsed);
                        if (newBytes != null)
                        {
                            rec.DecompressedData = newBytes;
                            rec.ID = parsed.ID;
                            rec.CachedName = parsed.ResolvedName;
                            rec.IsModified = true;

                            if (isNewRecord)
                            {
                                if (sec.ElemSize == 0) sec.ElemSize = newBytes.Length;
                                sec.Records.Add(rec);
                                recordMap[tid] = rec;
                                addedCount++;
                            }
                            else
                            {
                                updatedCount++;
                            }
                        }
                    }
                }

                if (replaceAll)
                {
                    if (csvTids.Count == 0)
                        return (false, 0, 0, 0, "У CSV не знайдено жодного рядка з коректним TID. Таблицю не змінено.");
                    removedCount = sec.Records.RemoveAll(r => !csvTids.Contains(r.ID));
                }

                if (addedCount > 0 || removedCount > 0)
                {
                    sec.Records.Sort((a, b) => a.ID.CompareTo(b.ID));
                    for (int i = 0; i < sec.Records.Count; i++)
                    {
                        sec.Records[i].Index = i;
                    }
                    sec.RecordCount = (uint)sec.Records.Count;
                }

                string msg;
                if (updatedCount > 0 && addedCount > 0)
                    msg = $"Успішно оновлено {updatedCount:N0} та додано {addedCount:N0} нових записів для {sec.Name}!";
                else if (addedCount > 0)
                    msg = $"Успішно додано {addedCount:N0} нових записів для {sec.Name}!";
                else if (updatedCount > 0)
                    msg = $"Успішно оновлено {updatedCount:N0} записів для {sec.Name}!";
                else
                    msg = $"Змін у таблиці {sec.Name} не виявлено.";
                if (removedCount > 0)
                    msg = (updatedCount > 0 || addedCount > 0 ? msg + "\n" : "") + $"Видалено {removedCount:N0} записів, яких немає в CSV ({sec.Name}).";

                return (true, updatedCount, addedCount, removedCount, msg);
            }
            catch (Exception ex)
            {
                return (false, 0, 0, 0, $"Помилка імпорту з CSV: {ex.Message}");
            }
        }

        private static bool SetItemPropValue(ref ITEM_PROP prop, string propName, string strVal)
        {
            if (string.IsNullOrEmpty(strVal)) return false;
            switch (propName.ToLowerInvariant())
            {
                case "item_quality":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int q)) { prop.item_quality = q; return true; } break;
                case "drop_model":
                    if (uint.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint dm)) { prop.drop_model = dm; return true; } break;
                case "icon_path":
                    if (uint.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint ip)) { prop.icon_path = ip; return true; } break;
                case "sell_price":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sp)) { prop.sell_price = sp; return true; } break;
                case "pile_num_max":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int pm)) { prop.pile_num_max = pm; return true; } break;
                case "max_hold":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int mh)) { prop.max_hold = mh; return true; } break;
                case "proc_type":
                    if (uint.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint pt)) { prop.proc_type = pt; return true; } break;
                case "auction_type0":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int at0)) { prop.auction_type0 = at0; return true; } break;
                case "auction_type1":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int at1)) { prop.auction_type1 = at1; return true; } break;
                case "auction_type2":
                    if (int.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int at2)) { prop.auction_type2 = at2; return true; } break;
                case "auction_price_min":
                    if (uint.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint apmin)) { prop.auction_price_min = apmin; return true; } break;
                case "auction_price_max":
                    if (uint.TryParse(strVal, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint apmax)) { prop.auction_price_max = apmax; return true; } break;
            }
            return false;
        }

        private static bool SetObjectValueByPath(object root, string path, string strVal)
        {
            if (root == null || string.IsNullOrEmpty(path)) return false;

            string[] parts = path.Split(new char[] { '.' });
            object current = root;

            for (int pIdx = 0; pIdx < parts.Length; pIdx++)
            {
                string part = parts[pIdx];
                bool isLast = (pIdx == parts.Length - 1);

                // Check for array index: fieldName[index] or fieldName[i,j]
                int bracketOpen = part.IndexOf('[');
                if (bracketOpen >= 0 && part.EndsWith("]"))
                {
                    string fName = part.Substring(0, bracketOpen);
                    string indexStr = part.Substring(bracketOpen + 1, part.Length - bracketOpen - 2);

                    var f = current.GetType().GetField(fName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                    if (f == null) return false;

                    Array arr = (Array)f.GetValue(current);
                    if (arr == null) return false;

                    if (indexStr.IndexOf(',') >= 0)
                    {
                        // 2D Array
                        string[] dimParts = indexStr.Split(new char[] { ',' });
                        if (dimParts.Length == 2 &&
                            int.TryParse(dimParts[0], out int i) &&
                            int.TryParse(dimParts[1], out int j))
                        {
                            if (i >= arr.GetLength(0) || j >= arr.GetLength(1)) return false;
                            if (isLast)
                            {
                                object converted = ParseValue(strVal, f.FieldType.GetElementType());
                                arr.SetValue(converted, i, j);
                                return true;
                            }
                            else
                            {
                                current = arr.GetValue(i, j);
                            }
                        }
                    }
                    else
                    {
                        // 1D Array
                        if (int.TryParse(indexStr, out int idx))
                        {
                            if (idx >= arr.Length) return false;
                            Type elemType = f.FieldType.GetElementType();

                            if (isLast)
                            {
                                object converted = ParseValue(strVal, elemType);
                                arr.SetValue(converted, idx);
                                return true;
                            }
                            else
                            {
                                object elem = arr.GetValue(idx);
                                if (elem == null) return false;

                                // Recursively set inside element
                                string remainingPath = string.Join(".", parts, pIdx + 1, parts.Length - pIdx - 1);
                                bool subChanged = SetObjectValueByPath(elem, remainingPath, strVal);
                                if (subChanged)
                                {
                                    arr.SetValue(elem, idx); // Write back boxed struct
                                    return true;
                                }
                                return false;
                            }
                        }
                    }
                }
                else
                {
                    // Direct field
                    var f = current.GetType().GetField(part, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                    if (f == null) return false;

                    if (isLast)
                    {
                        object converted = ParseValue(strVal, f.FieldType);
                        f.SetValue(current, converted);
                        return true;
                    }
                    else
                    {
                        object child = f.GetValue(current);
                        if (child == null) return false;

                        string remainingPath = string.Join(".", parts, pIdx + 1, parts.Length - pIdx - 1);
                        bool subChanged = SetObjectValueByPath(child, remainingPath, strVal);
                        if (subChanged && f.FieldType.IsValueType)
                        {
                            f.SetValue(current, child); // Write back boxed struct
                            return true;
                        }
                        return subChanged;
                    }
                }
            }

            return false;
        }

        #endregion

        #region Helpers

        private static bool IsSimpleType(Type type)
        {
            return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal);
        }

        private static string FormatSimpleValue(object val)
        {
            if (val == null) return string.Empty;
            if (val is float f) return f.ToString(CultureInfo.InvariantCulture);
            if (val is double d) return d.ToString(CultureInfo.InvariantCulture);
            if (val is bool b) return b ? "1" : "0";
            if (val is Enum) return Convert.ToInt64(val).ToString(CultureInfo.InvariantCulture);
            return Convert.ToString(val, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static object ParseValue(string str, Type targetType)
        {
            if (string.IsNullOrEmpty(str))
            {
                if (targetType.IsValueType) return Activator.CreateInstance(targetType);
                return null;
            }

            if (targetType == typeof(int))
            {
                int.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out int res);
                return res;
            }
            if (targetType == typeof(uint))
            {
                uint.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out uint res);
                return res;
            }
            if (targetType == typeof(short))
            {
                short.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out short res);
                return res;
            }
            if (targetType == typeof(ushort))
            {
                ushort.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out ushort res);
                return res;
            }
            if (targetType == typeof(byte))
            {
                byte.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out byte res);
                return res;
            }
            if (targetType == typeof(sbyte))
            {
                sbyte.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out sbyte res);
                return res;
            }
            if (targetType == typeof(float))
            {
                float.TryParse(str, NumberStyles.Float, CultureInfo.InvariantCulture, out float res);
                return res;
            }
            if (targetType == typeof(double))
            {
                double.TryParse(str, NumberStyles.Float, CultureInfo.InvariantCulture, out double res);
                return res;
            }
            if (targetType == typeof(bool))
            {
                if (str == "1" || string.Equals(str, "true", StringComparison.OrdinalIgnoreCase)) return true;
                return false;
            }
            if (targetType.IsEnum)
            {
                if (long.TryParse(str, out long enumVal))
                {
                    return Enum.ToObject(targetType, enumVal);
                }
                try
                {
                    return Enum.Parse(targetType, str, true);
                }
                catch
                {
                    return Enum.ToObject(targetType, 0);
                }
            }
            if (targetType == typeof(string))
            {
                return str;
            }

            return Convert.ChangeType(str, targetType, CultureInfo.InvariantCulture);
        }

        private static string EscapeCsv(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            bool needsQuotes = field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r") || field.Contains(";");
            if (needsQuotes)
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }
            return field;
        }

        private static List<List<string>> ParseCsvLines(string csvText)
        {
            var rows = new List<List<string>>();
            if (string.IsNullOrEmpty(csvText)) return rows;

            // Detect separator (comma or semicolon)
            char separator = ',';
            int firstNewline = csvText.IndexOfAny(new[] { '\r', '\n' });
            string firstLine = firstNewline >= 0 ? csvText.Substring(0, firstNewline) : csvText;
            if (!firstLine.Contains(",") && firstLine.Contains(";"))
            {
                separator = ';';
            }

            using (var reader = new StringReader(csvText))
            {
                string line;
                var currentRow = new List<string>();
                var currentCell = new StringBuilder();
                bool insideQuotes = false;

                while ((line = reader.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        char c = line[i];

                        if (c == '"')
                        {
                            if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                currentCell.Append('"');
                                i++; // Skip escaped quote
                            }
                            else
                            {
                                insideQuotes = !insideQuotes;
                            }
                        }
                        else if (c == separator && !insideQuotes)
                        {
                            currentRow.Add(currentCell.ToString());
                            currentCell.Clear();
                        }
                        else
                        {
                            currentCell.Append(c);
                        }
                    }

                    if (!insideQuotes)
                    {
                        currentRow.Add(currentCell.ToString());
                        currentCell.Clear();
                        rows.Add(currentRow);
                        currentRow = new List<string>();
                    }
                    else
                    {
                        currentCell.Append("\n");
                    }
                }

                if (currentCell.Length > 0 || currentRow.Count > 0)
                {
                    currentRow.Add(currentCell.ToString());
                    rows.Add(currentRow);
                }
            }

            return rows;
        }

        #endregion
    }
}
