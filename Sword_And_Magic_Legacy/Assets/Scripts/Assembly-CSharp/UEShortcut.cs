public class UEShortcut
{
	public virtual void Tick()
	{
	}

	public virtual bool Execute(bool showHint = false, bool byHost = true)
	{
		return true;
	}

	public virtual bool ExecuteRelease()
	{
		return true;
	}
}
