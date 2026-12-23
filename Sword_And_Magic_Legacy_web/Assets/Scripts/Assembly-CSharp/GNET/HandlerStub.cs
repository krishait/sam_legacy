namespace GNET
{
	public class HandlerStub
	{
		public PrtclHandler Handler { get; set; }

		public int LogicState { get; set; }

		public HandlerStub(PrtclHandler h, int state)
		{
			Handler = h;
			LogicState = state;
		}
	}
}
