namespace UniLua
{
	public class Undump
	{
		private BinaryBytesReader Reader;

		private Undump(BinaryBytesReader reader)
		{
			Reader = reader;
		}

		public static LuaProto LoadBinary(ILuaState lua, ILoadInfo loadinfo, string name)
		{
			try
			{
				BinaryBytesReader reader = new BinaryBytesReader(loadinfo);
				Undump undump = new Undump(reader);
				undump.LoadHeader();
				return undump.LoadFunction();
			}
			catch (UndumpException ex)
			{
				LuaState luaState = (LuaState)lua;
				luaState.O_PushString(string.Format("{0}: {1} precompiled chunk", name, ex.Why));
				luaState.D_Throw(ThreadStatus.LUA_ERRSYNTAX);
				return null;
			}
		}

		private int LoadInt()
		{
			return Reader.ReadInt();
		}

		private byte LoadByte()
		{
			return Reader.ReadByte();
		}

		private byte[] LoadBytes(int count)
		{
			return Reader.ReadBytes(count);
		}

		private string LoadString()
		{
			return Reader.ReadString();
		}

		private bool LoadBoolean()
		{
			return LoadByte() != 0;
		}

		private double LoadNumber()
		{
			return Reader.ReadDouble();
		}

		private void LoadHeader()
		{
			byte[] array = LoadBytes(18);
			byte sizeOfSizeT = array[8];
			Reader.SizeOfSizeT = sizeOfSizeT;
		}

		private Instruction LoadInstruction()
		{
			return (Instruction)Reader.ReadUInt();
		}

		private LuaProto LoadFunction()
		{
			LuaProto luaProto = new LuaProto();
			luaProto.LineDefined = LoadInt();
			luaProto.LastLineDefined = LoadInt();
			luaProto.NumParams = LoadByte();
			luaProto.IsVarArg = LoadBoolean();
			luaProto.MaxStackSize = LoadByte();
			LoadCode(luaProto);
			LoadConstants(luaProto);
			LoadUpvalues(luaProto);
			LoadDebug(luaProto);
			return luaProto;
		}

		private void LoadCode(LuaProto proto)
		{
			int num = LoadInt();
			proto.Code.Clear();
			for (int i = 0; i < num; i++)
			{
				proto.Code.Add(LoadInstruction());
			}
		}

		private void LoadConstants(LuaProto proto)
		{
			int num = LoadInt();
			proto.K.Clear();
			for (int i = 0; i < num; i++)
			{
				int num2 = LoadByte();
				StkId stkId = new StkId();
				switch (num2)
				{
				case 0:
					stkId.V.SetNilValue();
					proto.K.Add(stkId);
					break;
				case 1:
					stkId.V.SetBValue(LoadBoolean());
					proto.K.Add(stkId);
					break;
				case 3:
					stkId.V.SetNValue(LoadNumber());
					proto.K.Add(stkId);
					break;
				case 4:
					stkId.V.SetSValue(LoadString());
					proto.K.Add(stkId);
					break;
				default:
					throw new UndumpException("LoadConstants unknown type: " + num2);
				}
			}
			num = LoadInt();
			proto.P.Clear();
			for (int j = 0; j < num; j++)
			{
				proto.P.Add(LoadFunction());
			}
		}

		private void LoadUpvalues(LuaProto proto)
		{
			int num = LoadInt();
			proto.Upvalues.Clear();
			for (int i = 0; i < num; i++)
			{
				proto.Upvalues.Add(new UpvalDesc
				{
					Name = null,
					InStack = LoadBoolean(),
					Index = LoadByte()
				});
			}
		}

		private void LoadDebug(LuaProto proto)
		{
			proto.Source = LoadString();
			int num = LoadInt();
			proto.LineInfo.Clear();
			for (int i = 0; i < num; i++)
			{
				proto.LineInfo.Add(LoadInt());
			}
			num = LoadInt();
			proto.LocVars.Clear();
			for (int j = 0; j < num; j++)
			{
				proto.LocVars.Add(new LocVar
				{
					VarName = LoadString(),
					StartPc = LoadInt(),
					EndPc = LoadInt()
				});
			}
			num = LoadInt();
			for (int k = 0; k < num; k++)
			{
				proto.Upvalues[k].Name = LoadString();
			}
		}
	}
}
