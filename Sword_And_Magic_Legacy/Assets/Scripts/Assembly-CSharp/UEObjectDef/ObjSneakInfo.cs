namespace UEObjectDef
{
	public class ObjSneakInfo
	{
		public bool Sneak;

		public float CurTrans;

		public float DestTrans;

		public UECounter CntSneak;

		public ObjSneakInfo()
		{
			CntSneak = new UECounter();
			CntSneak.period = 2000u;
			CntSneak.Reset();
		}
	}
}
