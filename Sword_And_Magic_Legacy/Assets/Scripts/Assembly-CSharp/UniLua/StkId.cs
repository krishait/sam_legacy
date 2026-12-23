namespace UniLua
{
	public class StkId
	{
		public TValue V;

		private StkId[] List;

		public int Index { get; private set; }

		public void SetList(StkId[] list)
		{
			List = list;
		}

		public void SetIndex(int index)
		{
			Index = index;
		}

		public static StkId inc(ref StkId val)
		{
			StkId result = val;
			val = val.List[val.Index + 1];
			return result;
		}

		public override string ToString()
		{
			return string.Format(arg1: (!V.TtIsString()) ? "..." : V.SValue().Replace("\n", "»"), format: "StkId - {0} - {1}", arg0: LuaState.TypeName((LuaType)V.Tt));
		}
	}
}
