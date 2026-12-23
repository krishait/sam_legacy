namespace UniLua
{
	public class ExpDesc
	{
		public struct IndData
		{
			public int T;

			public int Idx;

			public ExpKind Vt;
		}

		public ExpKind Kind;

		public int Info;

		public IndData Ind;

		public double NumberValue;

		public int ExitTrue;

		public int ExitFalse;

		public void CopyFrom(ExpDesc e)
		{
			Kind = e.Kind;
			Info = e.Info;
			Ind = e.Ind;
			NumberValue = e.NumberValue;
			ExitTrue = e.ExitTrue;
			ExitFalse = e.ExitFalse;
		}
	}
}
