namespace UniLua
{
	public class LuaCsClosureValue
	{
		public CSharpFunctionDelegate F;

		public StkId[] Upvals;

		public LuaCsClosureValue(CSharpFunctionDelegate f)
		{
			F = f;
		}

		public LuaCsClosureValue(CSharpFunctionDelegate f, int numUpvalues)
		{
			F = f;
			Upvals = new StkId[numUpvalues];
			for (int i = 0; i < numUpvalues; i++)
			{
				StkId stkId = new StkId();
				Upvals[i] = stkId;
				stkId.SetList(Upvals);
				stkId.SetIndex(i);
			}
		}
	}
}
