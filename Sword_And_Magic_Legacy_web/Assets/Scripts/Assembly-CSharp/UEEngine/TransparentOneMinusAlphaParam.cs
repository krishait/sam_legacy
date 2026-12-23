namespace UEEngine
{
	public class TransparentOneMinusAlphaParam : MaterialParam
	{
		public float AlphaFactor = 1f;

		public bool OneMinusAlpha;

		public TransparentOneMinusAlphaParam(UEEntity entity)
			: base(entity)
		{
		}
	}
}
