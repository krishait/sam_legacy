namespace UEEngine
{
	public class UEAttackActionMoveParam
	{
		protected UEMoveMode m_nMode;

		public UEMoveMode MoveMode
		{
			get
			{
				return m_nMode;
			}
		}

		public UEAttackActionMoveParam(UEMoveMode mode)
		{
			m_nMode = mode;
		}

		protected virtual void Clone(UEAttackActionMoveParam pParam)
		{
		}

		public static UEAttackActionMoveParam CreateCustomMoveParam(UEMoveMode nMode)
		{
			return null;
		}
	}
}
