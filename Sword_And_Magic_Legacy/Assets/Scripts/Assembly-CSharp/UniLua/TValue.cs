namespace UniLua
{
	public struct TValue
	{
		private const ulong CLOSURE_LUA = 0uL;

		private const ulong CLOSURE_CS = 1uL;

		private const ulong CLOSURE_LCS = 2uL;

		private const ulong BOOLEAN_FALSE = 0uL;

		private const ulong BOOLEAN_TRUE = 1uL;

		public int Tt;

		public double NValue;

		public ulong UInt64Value;

		public object OValue;

		public override int GetHashCode()
		{
			return Tt.GetHashCode() ^ NValue.GetHashCode() ^ UInt64Value.GetHashCode() ^ ((OValue == null) ? 305419896 : OValue.GetHashCode());
		}

		public override bool Equals(object o)
		{
			if (!(o is TValue))
			{
				return false;
			}
			return Equals((TValue)o);
		}

		public bool Equals(TValue o)
		{
			if (Tt != o.Tt || NValue != o.NValue || UInt64Value != o.UInt64Value)
			{
				return false;
			}
			switch (Tt)
			{
			case 0:
				return true;
			case 1:
				return BValue() == o.BValue();
			case 3:
				return NValue == o.NValue;
			case 9:
				return UInt64Value == o.UInt64Value;
			case 4:
				return SValue() == o.SValue();
			default:
				return object.ReferenceEquals(OValue, o.OValue);
			}
		}

		public static bool operator ==(TValue lhs, TValue rhs)
		{
			return lhs.Equals(rhs);
		}

		public static bool operator !=(TValue lhs, TValue rhs)
		{
			return !lhs.Equals(rhs);
		}

		internal bool TtIsNil()
		{
			return Tt == 0;
		}

		internal bool TtIsBoolean()
		{
			return Tt == 1;
		}

		internal bool TtIsNumber()
		{
			return Tt == 3;
		}

		internal bool TtIsUInt64()
		{
			return Tt == 9;
		}

		internal bool TtIsString()
		{
			return Tt == 4;
		}

		internal bool TtIsTable()
		{
			return Tt == 5;
		}

		internal bool TtIsFunction()
		{
			return Tt == 6;
		}

		internal bool TtIsThread()
		{
			return Tt == 8;
		}

		internal bool ClIsLuaClosure()
		{
			return UInt64Value == 0;
		}

		internal bool ClIsCsClosure()
		{
			return UInt64Value == 1;
		}

		internal bool ClIsLcsClosure()
		{
			return UInt64Value == 2;
		}

		internal bool BValue()
		{
			return UInt64Value != 0;
		}

		internal string SValue()
		{
			return (string)OValue;
		}

		internal LuaTable HValue()
		{
			return OValue as LuaTable;
		}

		internal LuaLClosureValue ClLValue()
		{
			return (LuaLClosureValue)OValue;
		}

		internal LuaCsClosureValue ClCsValue()
		{
			return (LuaCsClosureValue)OValue;
		}

		internal LuaUserDataValue RawUValue()
		{
			return OValue as LuaUserDataValue;
		}

		internal void SetNilValue()
		{
			Tt = 0;
			NValue = 0.0;
			UInt64Value = 0uL;
			OValue = null;
		}

		internal void SetBValue(bool v)
		{
			Tt = 1;
			NValue = 0.0;
			UInt64Value = (ulong)((!v) ? 0 : 1);
			OValue = null;
		}

		internal void SetObj(ref TValue v)
		{
			Tt = v.Tt;
			NValue = v.NValue;
			UInt64Value = v.UInt64Value;
			OValue = v.OValue;
		}

		internal void SetNValue(double v)
		{
			Tt = 3;
			NValue = v;
			UInt64Value = 0uL;
			OValue = null;
		}

		internal void SetUInt64Value(ulong v)
		{
			Tt = 9;
			NValue = 0.0;
			UInt64Value = v;
			OValue = null;
		}

		internal void SetSValue(string v)
		{
			Tt = 4;
			NValue = 0.0;
			UInt64Value = 0uL;
			OValue = v;
		}

		internal void SetHValue(LuaTable v)
		{
			Tt = 5;
			NValue = 0.0;
			UInt64Value = 0uL;
			OValue = v;
		}

		internal void SetThValue(LuaState v)
		{
			Tt = 8;
			NValue = 0.0;
			UInt64Value = 0uL;
			OValue = v;
		}

		internal void SetPValue(object v)
		{
			Tt = 2;
			NValue = 0.0;
			UInt64Value = 0uL;
			OValue = v;
		}

		internal void SetClLValue(LuaLClosureValue v)
		{
			Tt = 6;
			NValue = 0.0;
			UInt64Value = 0uL;
			OValue = v;
		}

		internal void SetClCsValue(LuaCsClosureValue v)
		{
			Tt = 6;
			NValue = 0.0;
			UInt64Value = 1uL;
			OValue = v;
		}

		internal void SetClLcsValue(CSharpFunctionDelegate v)
		{
			Tt = 6;
			NValue = 0.0;
			UInt64Value = 2uL;
			OValue = v;
		}

		public override string ToString()
		{
			if (TtIsString())
			{
				return string.Format("(string, {0})", SValue());
			}
			if (TtIsNumber())
			{
				return string.Format("(number, {0})", NValue);
			}
			if (TtIsNil())
			{
				return "(nil)";
			}
			return string.Format("(type:{0})", Tt);
		}
	}
}
