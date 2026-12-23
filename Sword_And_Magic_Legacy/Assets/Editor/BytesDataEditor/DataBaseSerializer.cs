using System;
using System.Collections.Generic;
using System.IO;
using ComponentAce.Compression.Libs.zlib;
using UEEngine;

namespace SAM.Editor.BytesData
{
    public static class DataBaseSerializer
    {
        public static (uint ver, uint dataVer, List<DataBaseSectionData> sections, byte[] trailing) Load(string filePath)
        {
            byte[] fileBytes = File.ReadAllBytes(filePath);
            using (MemoryStream ms = new MemoryStream(fileBytes))
            using (BinaryReader br = new BinaryReader(ms))
            {
                uint ver = br.ReadUInt32();
                uint dataVer = br.ReadUInt32();
                var sections = new List<DataBaseSectionData>();

                for (int dt = 1; dt < (int)DATA_TYPE.DT_MAX; dt++)
                {
                    DATA_TYPE dataType = (DATA_TYPE)dt;
                    if (ms.Length - ms.Position < 8)
                        break; // older file with fewer sections
                    uint num = br.ReadUInt32();
                    int elemSize = br.ReadInt32();

                    var sec = new DataBaseSectionData
                    {
                        Type = dataType,
                        Name = dataType.ToString(),
                        ElemSize = elemSize,
                        RecordCount = num
                    };

                    if (num > 0)
                    {
                        byte[] idxBytes = br.ReadBytes((int)(num * 6));
                        uint compSize = br.ReadUInt32();
                        byte[] compData = br.ReadBytes((int)compSize);

                        int curCompOffset = 0;
                        for (int i = 0; i < num; i++)
                        {
                            int idxOffset = i * 6;
                            uint id = BitConverter.ToUInt32(idxBytes, idxOffset);
                            ushort compLen = BitConverter.ToUInt16(idxBytes, idxOffset + 4);

                            byte[] chunk = new byte[compLen];
                            Buffer.BlockCopy(compData, curCompOffset, chunk, 0, compLen);
                            curCompOffset += compLen;

                            sec.Records.Add(new DataBaseRecord(i, id, compLen, chunk));
                        }
                    }

                    sections.Add(sec);
                }

                int remaining = (int)(ms.Length - ms.Position);
                byte[] trailing = (remaining > 0) ? br.ReadBytes(remaining) : new byte[0];

                return (ver, dataVer, sections, trailing);
            }
        }

        public static byte[] DecompressRecord(DataBaseSectionData sec, DataBaseRecord record)
        {
            if (record.IsDecompressed && record.DecompressedData != null)
                return record.DecompressedData;

            byte[] dest = new byte[sec.ElemSize];
            UEZLibError err = UEZLib.zLibUnCompress(dest, record.CompressedData);
            if (err == UEZLibError.GZ_OK)
            {
                record.DecompressedData = dest;
                record.IsDecompressed = true;
                return dest;
            }

            return null;
        }

        public static byte[] CompressBuffer(byte[] uncompressed, int level = 6)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (ZOutputStream zos = new ZOutputStream(ms, level))
                {
                    zos.Write(uncompressed, 0, uncompressed.Length);
                    zos.finish();
                    return ms.ToArray();
                }
            }
        }

        public static void Save(string filePath, uint ver, uint dataVer, List<DataBaseSectionData> sections, byte[] trailing, bool backup = true)
        {
            if (backup && File.Exists(filePath))
            {
                File.Copy(filePath, filePath + ".bak", true);
            }

            using (FileStream fs = File.Create(filePath))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(ver);
                bw.Write(dataVer);

                for (int s = 0; s < sections.Count; s++)
                {
                    var sec = sections[s];
                    uint num = (uint)sec.Records.Count;
                    bw.Write(num);
                    bw.Write(sec.ElemSize);

                    if (num > 0)
                    {
                        byte[] idxBytes = new byte[num * 6];
                        using (MemoryStream compMs = new MemoryStream())
                        {
                            for (int i = 0; i < sec.Records.Count; i++)
                            {
                                var rec = sec.Records[i];
                                if ((rec.IsModified || rec.CompressedData == null) && rec.DecompressedData != null)
                                {
                                    byte[] recompressed = CompressBuffer(rec.DecompressedData);
                                    rec.CompressedData = recompressed;
                                    rec.OriginalCompressedLen = (ushort)recompressed.Length;
                                    rec.IsModified = false;
                                }

                                int idxOffset = i * 6;
                                byte[] idBytes = BitConverter.GetBytes(rec.ID);
                                Buffer.BlockCopy(idBytes, 0, idxBytes, idxOffset, 4);
                                byte[] lenBytes = BitConverter.GetBytes((ushort)rec.CompressedData.Length);
                                Buffer.BlockCopy(lenBytes, 0, idxBytes, idxOffset + 4, 2);

                                compMs.Write(rec.CompressedData, 0, rec.CompressedData.Length);
                            }

                            bw.Write(idxBytes);
                            bw.Write((uint)compMs.Length);
                            byte[] allComp = compMs.ToArray();
                            bw.Write(allComp);
                        }
                    }
                }

                if (trailing != null && trailing.Length > 0)
                {
                    bw.Write(trailing);
                }
            }
        }
    }
}
