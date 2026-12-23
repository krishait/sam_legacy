using System.Collections;
using System.IO;
using System.Net;
using System.Text;
using UnityEngine;
using YunvaDirFlow;

public class DirFlowTest : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(20f, 200f, 200f, 100f), "初始化"))
		{
			YvMonoSingleton<DirFlowAPI>.Instance.YvDirFlowInitWithAppId("10002");
		}
		if (GUI.Button(new Rect(230f, 200f, 200f, 100f), "订购流量"))
		{
			YvMonoSingleton<DirFlowAPI>.Instance.YvDirFlowPresentOrderPage();
		}
		if (GUI.Button(new Rect(440f, 200f, 200f, 100f), "流量查询"))
		{
			YvMonoSingleton<DirFlowAPI>.Instance.YvDirFlowQueryNotification();
		}
		if (GUI.Button(new Rect(20f, 310f, 200f, 100f), "http请求"))
		{
			string url = "http://www.baidu.com";
			string httpResponse = GetHttpResponse(url, 10000);
			Debug.Log("http respbaidu:" + httpResponse);
		}
	}

	private void Awake()
	{
		YvEventListenerManager.AddListener(YvListenerEven.onYvFlowStatusWarningResp, (object obj) =>
		{
			string text = "流量到期警告：" + obj.ToString();
		});
		YvEventListenerManager.AddListener(YvListenerEven.onYvTimeFlowBalanceResp, (object obj) =>
		{
			string text = "实时剩余流量回调：" + obj.ToString();
		});
		YvEventListenerManager.AddListener(YvListenerEven.onYvDirFlowStatus, (object obj) =>
		{
			string text = "流量状态：" + obj.ToString();
		});
	}

	private IEnumerator SendHttp()
	{
		WWW www = new WWW("http://www.baidu.com");
		yield return www;
		if (www.error != null)
		{
			Debug.Log("http respbaidu error:" + www.error);
		}
		else
		{
			Debug.Log("http respbaidu text" + www.text);
		}
	}

	public static string GetHttpResponse(string url, int Timeout)
	{
		WebProxy proxy = new WebProxy(DirFlowData.AgentIP, DirFlowData.AGENT_HTTP_PORT);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.ContentType = "text/html;charset=UTF-8";
		httpWebRequest.Timeout = Timeout;
		httpWebRequest.UserAgent = "Mozilla/4.0 (compatible; MSIE 8.0; Windows NT 6.1; Trident/4.0; QQWubi 133; SLCC2; .NET CLR 2.0.50727; .NET CLR 3.5.30729; .NET CLR 3.0.30729; Media Center PC 6.0; CIBA; InfoPath.2)";
		httpWebRequest.Proxy = proxy;
		httpWebRequest.Method = "GET";
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		Stream responseStream = httpWebResponse.GetResponseStream();
		StreamReader streamReader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8"));
		string result = streamReader.ReadToEnd();
		streamReader.Close();
		responseStream.Close();
		return result;
	}
}
