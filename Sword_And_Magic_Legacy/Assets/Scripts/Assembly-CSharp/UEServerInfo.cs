using System;
using UEEngine;

public class UEServerInfo
{
	public UEServerZoneInfo Parent { get; private set; }

	public string ServerName { get; set; }

	public string ServerAddress { get; set; }

	public int[] ServerPorts { get; set; }

	public int ServerClusterId { get; set; }

	public int OrigClusterId { get; set; }

	public SERVER_STATE SevState { get; set; }

	public bool IsNew { get; set; }

	public bool Recommand { get; set; }

	public bool IsResentServer { get; set; }

	public bool IsHide { get; set; }

	public bool IsInterService { get; set; }

	// SHA-256 (hex) of the server access code from jymf.txt column 14, empty = no code.
	public string AccessHash { get; set; }

	// The player entered this server's access code: hidden server is shown and maintenance does not block it.
	public bool AccessUnlocked { get; set; }

	public UEServerInfo(UEServerZoneInfo parent)
	{
		Parent = parent;
	}

	public ushort RadomPort()
	{
		if (ServerPorts == null)
		{
			return 0;
		}
		Random random = new Random();
		int num = random.Next(0, ServerPorts.Length);
		return (ushort)ServerPorts[num];
	}

	public bool SetPorts(string port)
	{
		if (string.IsNullOrEmpty(port))
		{
			return false;
		}
		string[] array = port.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length == 0)
		{
			return false;
		}
		try
		{
			ServerPorts = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int result = 0;
				int.TryParse(array[i], out result);
				ServerPorts[i] = result;
			}
		}
		catch (Exception ex)
		{
			UELogMan.LogException(ex);
			return false;
		}
		return true;
	}
}
