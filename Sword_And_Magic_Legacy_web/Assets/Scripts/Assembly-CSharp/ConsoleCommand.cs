public class ConsoleCommand
{
	public string cmdName;

	public string description;

	public int idCmd;

	public int argNum;

	public UEDebugCmd.ConsoleCmdHandler handler;

	public ConsoleCommand(string cmd, string desc, UEDebugCmd.ConsoleCmdHandler hand)
	{
		cmdName = cmd;
		description = desc;
		handler = hand;
	}

	public ConsoleCommand(string cmd, string desc, int id, int argnum)
	{
		cmdName = cmd;
		description = desc;
		idCmd = id;
		argNum = argnum;
	}
}
