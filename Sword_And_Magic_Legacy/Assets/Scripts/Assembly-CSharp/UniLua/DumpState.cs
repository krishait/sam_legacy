using System;
using System.Collections.Generic;

namespace UniLua
{
	internal class DumpState
	{
		private delegate void DumpItemDelegate<T>(T item);

		private LuaWriter Writer;

		private bool Strip;

		private DumpStatus Status;

		private const string LUAC_TAIL = "\u0019\u0093\r\n\u001a\n";

		private static int VERSION = ("5"[0] - 48) * 16 + ("2"[0] - 48);

		private static int LUAC_HEADERSIZE = "\u001bLua".Length + 2 + 6 + "\u0019\u0093\r\n\u001a\n".Length;

		private const int FORMAT = 0;

		private const int ENDIAN = 1;

		private DumpState()
		{
		}

		public static DumpStatus Dump(LuaProto proto, LuaWriter writer, bool strip)
		{
			DumpState dumpState = new DumpState();
			dumpState.Writer = writer;
			dumpState.Strip = strip;
			dumpState.Status = DumpStatus.OK;
			dumpState.DumpHeader();
			dumpState.DumpFunction(proto);
			return dumpState.Status;
		}

		private byte[] BuildHeader()
		{
			byte[] array = new byte[LUAC_HEADERSIZE];
			int num = 0;
			for (int i = 0; i < "\u001bLua".Length; i++)
			{
				array[num++] = (byte)"\u001bLua"[i];
			}
			array[num++] = (byte)VERSION;
			array[num++] = 0;
			array[num++] = 1;
			array[num++] = 4;
			array[num++] = 4;
			array[num++] = 4;
			array[num++] = 8;
			array[num++] = 0;
			for (int j = 0; j < "\u0019\u0093\r\n\u001a\n".Length; j++)
			{
				array[num++] = (byte)"\u0019\u0093\r\n\u001a\n"[j];
			}
			return array;
		}

		private void DumpHeader()
		{
			byte[] bytes = BuildHeader();
			DumpBlock(bytes);
		}

		private void DumpBool(bool value)
		{
			DumpByte((byte)(value ? 1 : 0));
		}

		private void DumpInt(int value)
		{
			DumpBlock(BitConverter.GetBytes(value));
		}

		private void DumpUInt(uint value)
		{
			DumpBlock(BitConverter.GetBytes(value));
		}

		private void DumpString(string value)
		{
			if (value == null)
			{
				DumpUInt(0u);
				return;
			}
			DumpUInt((uint)(value.Length + 1));
			for (int i = 0; i < value.Length; i++)
			{
				DumpByte((byte)value[i]);
			}
			DumpByte(0);
		}

		private void DumpByte(byte value)
		{
			byte[] bytes = new byte[1] { value };
			DumpBlock(bytes);
		}

		private void DumpCode(LuaProto proto)
		{
			DumpVector(proto.Code, (Instruction ins) =>
			{
				DumpBlock(BitConverter.GetBytes((uint)ins));
			});
		}

		private void DumpConstants(LuaProto proto)
		{
			DumpVector(proto.K, (StkId k) =>
			{
				int tt = k.V.Tt;
				DumpByte((byte)tt);
				switch (tt)
				{
				case 0:
					break;
				case 1:
					DumpBool(k.V.BValue());
					break;
				case 3:
					DumpBlock(BitConverter.GetBytes(k.V.NValue));
					break;
				case 4:
					DumpString(k.V.SValue());
					break;
				default:
					Utl.Assert(false);
					break;
				}
			});
			DumpVector(proto.P, (LuaProto p) =>
			{
				DumpFunction(p);
			});
		}

		private void DumpUpvalues(LuaProto proto)
		{
			DumpVector(proto.Upvalues, (UpvalDesc upval) =>
			{
				DumpByte((byte)(upval.InStack ? 1 : 0));
				DumpByte((byte)upval.Index);
			});
		}

		private void DumpDebug(LuaProto proto)
		{
			DumpString((!Strip) ? proto.Source : null);
			DumpVector((!Strip) ? proto.LineInfo : null, (int line) =>
			{
				DumpInt(line);
			});
			DumpVector((!Strip) ? proto.LocVars : null, (LocVar locvar) =>
			{
				DumpString(locvar.VarName);
				DumpInt(locvar.StartPc);
				DumpInt(locvar.EndPc);
			});
			DumpVector((!Strip) ? proto.Upvalues : null, (UpvalDesc upval) =>
			{
				DumpString(upval.Name);
			});
		}

		private void DumpFunction(LuaProto proto)
		{
			DumpInt(proto.LineDefined);
			DumpInt(proto.LastLineDefined);
			DumpByte((byte)proto.NumParams);
			DumpByte((byte)(proto.IsVarArg ? 1 : 0));
			DumpByte(proto.MaxStackSize);
			DumpCode(proto);
			DumpConstants(proto);
			DumpUpvalues(proto);
			DumpDebug(proto);
		}

		private void DumpVector<T>(IList<T> list, DumpItemDelegate<T> dumpItem)
		{
			if (list == null)
			{
				DumpInt(0);
				return;
			}
			DumpInt(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				dumpItem(list[i]);
			}
		}

		private void DumpBlock(byte[] bytes)
		{
			DumpBlock(bytes, 0, bytes.Length);
		}

		private void DumpBlock(byte[] bytes, int start, int length)
		{
			if (Status == DumpStatus.OK)
			{
				Status = Writer(bytes, start, length);
			}
		}
	}
}
