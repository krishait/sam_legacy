namespace UEEngine
{
	public class UEUndoAction
	{
		public virtual void Release()
		{
		}

		public virtual bool Undo()
		{
			return true;
		}

		public virtual bool Redo()
		{
			return true;
		}
	}
}
