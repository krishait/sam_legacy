using System.Collections.Generic;

public class UEMessageManager
{
	protected UEGameRun gameRun;

	protected Queue<UEMsg> msgQueue;

	public UEMessageManager(UEGameRun gameRun)
	{
		this.gameRun = gameRun;
		msgQueue = new Queue<UEMsg>();
	}

	public bool Tick(uint dwDeltaTime)
	{
		while (msgQueue.Count != 0)
		{
			UEMsg msg = msgQueue.Dequeue();
			gameRun.ProcessMessage(msg);
		}
		return true;
	}

	public void AddMessage(UEMsg msg)
	{
		msgQueue.Enqueue(msg);
	}

	public void Release()
	{
		msgQueue.Clear();
	}
}
