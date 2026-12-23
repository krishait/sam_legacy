using System.Collections.Generic;

public struct WebViewMessage
{
	public string scheme;

	public string path;

	public Dictionary<string, string> args;
}
