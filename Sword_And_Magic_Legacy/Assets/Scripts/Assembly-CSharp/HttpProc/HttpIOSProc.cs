using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace HttpProc
{
	public class HttpIOSProc
	{
		private static bool AcceptAllCertificates(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors errors)
		{
			return true;
		}

		private WebHeaderCollection requestHeaders;

		private WebHeaderCollection responseHeaders;

		private TcpClient clientSocket;

		private MemoryStream postStream;

		private Encoding encoding = Encoding.UTF8;

		private const string BOUNDARY = "--HEDAODE--";

		private const int SEND_BUFFER_SIZE = 10245;

		private const int RECEIVE_BUFFER_SIZE = 10245;

		private string cookie = string.Empty;

		private string respHtml = string.Empty;

		private string strRequestHeaders = string.Empty;

		private string strResponseHeaders = string.Empty;

		private int statusCode;

		private bool isCanceled;

		private int downloadMaxSpeed;

		private int uploadMaxSpeed;

		public int StatusCode
		{
			get
			{
				return statusCode;
			}
		}

		public int MaxDownloadSpeed
		{
			get
			{
				return downloadMaxSpeed;
			}
			set
			{
				downloadMaxSpeed = value;
			}
		}

		public int MaxUploadSpeed
		{
			get
			{
				return MaxUploadSpeed;
			}
			set
			{
				MaxUploadSpeed = value;
			}
		}

		public HttpIOSProc()
		{
			responseHeaders = new WebHeaderCollection();
			requestHeaders = new WebHeaderCollection();
		}

		public string OpenRead(string URL)
		{
			requestHeaders.Add("Connection", "Keep-Alive");
			SendRequestData(URL, "GET");
			return GetHtml();
		}

		public string OpenReadWithHttps(string URL, string strPostdata)
		{
			ServicePointManager.ServerCertificateValidationCallback = AcceptAllCertificates;
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(URL);
			httpWebRequest.CookieContainer = new CookieContainer();
			httpWebRequest.Method = "POST";
			httpWebRequest.Accept = "*/*";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			byte[] bytes = encoding.GetBytes(strPostdata);
			httpWebRequest.ContentLength = bytes.Length;
			httpWebRequest.GetRequestStream().Write(bytes, 0, bytes.Length);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), encoding);
			respHtml = streamReader.ReadToEnd();
			foreach (Cookie cookie in httpWebResponse.Cookies)
			{
				string text = this.cookie;
				this.cookie = text + cookie.Name + "=" + cookie.Value + ";";
			}
			streamReader.Close();
			return respHtml;
		}

		public string OpenRead(string URL, string postData)
		{
			byte[] bytes = encoding.GetBytes(postData);
			postStream = new MemoryStream();
			postStream.Write(bytes, 0, bytes.Length);
			requestHeaders.Add("Content-Length", postStream.Length.ToString());
			requestHeaders.Add("Content-Type", "application/x-www-form-urlencoded");
			requestHeaders.Add("Connection", "close");
			SendRequestData(URL, "POST");
			return GetHtml();
		}

		public Stream GetStream(string URL, string postData)
		{
			byte[] bytes = encoding.GetBytes(postData);
			postStream = new MemoryStream();
			postStream.Write(bytes, 0, bytes.Length);
			requestHeaders.Add("Content-Length", postStream.Length.ToString());
			requestHeaders.Add("Content-Type", "application/x-www-form-urlencoded");
			requestHeaders.Add("Connection", "close");
			SendRequestData(URL, "POST");
			MemoryStream memoryStream = new MemoryStream();
			SaveNetworkStream(memoryStream);
			return memoryStream;
		}

		public bool DownloadFile(string URL, string fileName, DownloadCallBack callback = null)
		{
			requestHeaders.Add("Connection", "close");
			if (!SendRequestData(URL, "GET"))
			{
				return false;
			}
			FileStream fileStream = new FileStream(fileName, FileMode.Create);
			bool result = SaveNetworkStream(fileStream, callback);
			fileStream.Close();
			fileStream = null;
			return result;
		}

		private int CalcSleepTime(int maxspeed, int oncebytes)
		{
			if (maxspeed <= 0 || oncebytes <= 0)
			{
				return 0;
			}
			float num = maxspeed / oncebytes;
			if (num < 1f)
			{
				num = 1f;
			}
			return (int)(1010f / num + 0.5f);
		}

		private bool SendRequestData(string URL, string method, UploadCallback callback = null)
		{
			bool result = true;
			try
			{
				clientSocket = new TcpClient();
				Uri uri = new Uri(URL);
				clientSocket.Connect(uri.Host, uri.Port);
				requestHeaders.Add("Host", uri.Host);
				byte[] buf = GetRequestHeaders(method + " " + uri.PathAndQuery + " HTTP/1.1");
				clientSocket.Client.Send(buf);
				if (postStream != null)
				{
					byte[] array = new byte[10245];
					int num = 0;
					Stream stream = clientSocket.GetStream();
					postStream.Position = 0L;
					if (callback != null)
					{
						callback(new UploadArgs
						{
							state = WORK_STATE.START
						});
					}
					long length = postStream.Length;
					long num2 = 0L;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					long num3 = 0L;
					long num4 = 0L;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					do
					{
						if (isCanceled)
						{
							result = false;
							if (callback != null)
							{
								callback(new UploadArgs
								{
									state = WORK_STATE.CANCELED
								});
							}
							break;
						}
						num3 = stopwatch.ElapsedMilliseconds;
						num5 = (int)(num3 - num4);
						num4 = num3;
						if (num7 < num6)
						{
							num7 += num5;
							continue;
						}
						num = postStream.Read(array, 0, array.Length);
						stream.Write(array, 0, num);
						num2 += num;
						if (callback != null)
						{
							UploadArgs e = default(UploadArgs);
							e.state = WORK_STATE.WORKING;
							e.totalBytes = length;
							e.sentBytes = num2;
							e.sendProgress = (double)e.sentBytes / (double)e.totalBytes;
							double num8 = stopwatch.ElapsedMilliseconds / 1000;
							num8 = ((!(num8 <= 0.0)) ? num8 : 1.0);
							e.sendSpeed = (double)e.sentBytes / num8;
							callback(e);
						}
						num7 = 0;
						num6 = CalcSleepTime(uploadMaxSpeed, num);
					}
					while (num > 0);
					stopwatch.Stop();
					postStream.Close();
					postStream = null;
					if (callback != null && !isCanceled)
					{
						callback(new UploadArgs
						{
							state = WORK_STATE.DONE
						});
					}
				}
			}
			catch (SocketException)
			{
				result = false;
				if (callback != null)
				{
					callback(new UploadArgs
					{
						state = WORK_STATE.NET_ERROR,
						error = ERROR_CODE.ERR_CONNECTION
					});
				}
			}
			catch (Exception)
			{
				result = false;
				if (callback != null)
				{
					callback(new UploadArgs
					{
						state = WORK_STATE.NET_ERROR,
						error = ERROR_CODE.ERR_UNKNOWN
					});
				}
			}
			return result;
		}

		private byte[] GetRequestHeaders(string request)
		{
			requestHeaders.Add("Accept", "*/*");
			requestHeaders.Add("Accept-Language", "zh-cn");
			requestHeaders.Add("User-Agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; SV1; .NET CLR 1.1.4322; .NET CLR 2.0.50727)");
			string text = request + "\r\n";
			foreach (string requestHeader in requestHeaders)
			{
				string text3 = text;
				text = text3 + requestHeader + ":" + requestHeaders[requestHeader] + "\r\n";
			}
			if (cookie != string.Empty)
			{
				text = text + "Cookie:" + cookie + "\r\n";
			}
			text = (strRequestHeaders = text + "\r\n");
			requestHeaders.Clear();
			return encoding.GetBytes(text);
		}

		private string GetHtml()
		{
			MemoryStream memoryStream = new MemoryStream();
			SaveNetworkStream(memoryStream);
			StreamReader streamReader = new StreamReader(memoryStream, encoding);
			respHtml = streamReader.ReadToEnd();
			streamReader.Close();
			memoryStream.Close();
			return respHtml;
		}

		private bool SaveNetworkStream(Stream toStream, DownloadCallBack callback = null)
		{
			bool result = true;
			try
			{
				NetworkStream stream = clientSocket.GetStream();
				byte[] buffer = new byte[10245];
				int num = 0;
				int startIndex = 0;
				MemoryStream memoryStream = new MemoryStream();
				for (int i = 0; i < 3; i++)
				{
					num = stream.Read(buffer, 0, 500);
					memoryStream.Write(buffer, 0, num);
				}
				if (memoryStream.Length == 0)
				{
					stream.Close();
					if (callback != null)
					{
						callback(new DownloadArgs
						{
							state = WORK_STATE.NET_ERROR,
							error = ERROR_CODE.ERR_REQ_DENIED
						});
					}
				}
				buffer = memoryStream.GetBuffer();
				num = (int)memoryStream.Length;
				GetResponseHeader(buffer, out startIndex);
				if (StatusCode < 200 || StatusCode > 299)
				{
					return false;
				}
				num -= startIndex;
				toStream.Write(buffer, startIndex, num);
				long totalBytes = -1L;
				long num2 = 0L;
				if (responseHeaders["Content-Length"] != null)
				{
					totalBytes = long.Parse(responseHeaders["Content-Length"]);
				}
				if (callback != null)
				{
					callback(new DownloadArgs
					{
						state = WORK_STATE.START
					});
				}
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				long num3 = 0L;
				long num4 = 0L;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				do
				{
					if (isCanceled)
					{
						result = false;
						if (callback != null)
						{
							callback(new DownloadArgs
							{
								state = WORK_STATE.CANCELED
							});
						}
						break;
					}
					num3 = stopwatch.ElapsedMilliseconds;
					num5 = (int)(num3 - num4);
					num4 = num3;
					if (num7 < num6)
					{
						num7 += num5;
						continue;
					}
					num2 += num;
					if (callback != null)
					{
						DownloadArgs e = default(DownloadArgs);
						e.state = WORK_STATE.WORKING;
						e.totalBytes = totalBytes;
						e.receivedBytes = num2;
						e.ReceiveProgress = (double)e.receivedBytes / (double)e.totalBytes;
						double num8 = ((double)stopwatch.ElapsedMilliseconds + 0.1) / 1000.0;
						num8 = ((!(num8 < 0.0)) ? num8 : 1.0);
						e.receiveSpeed = (double)e.receivedBytes / num8;
						e.curReceivedBytes = num;
						callback(e);
					}
					num7 = 0;
					num6 = CalcSleepTime(downloadMaxSpeed, num);
					num = stream.Read(buffer, 0, buffer.Length);
					toStream.Write(buffer, 0, num);
				}
				while (num > 0);
				stopwatch.Stop();
				if (responseHeaders["Content-Length"] != null)
				{
					toStream.SetLength(long.Parse(responseHeaders["Content-Length"]));
				}
				toStream.Position = 0L;
				stream.Close();
				clientSocket.Close();
				if (callback != null && !isCanceled)
				{
					callback(new DownloadArgs
					{
						state = WORK_STATE.DONE
					});
				}
			}
			catch (SocketException)
			{
				result = false;
				if (callback != null)
				{
					callback(new DownloadArgs
					{
						state = WORK_STATE.NET_ERROR,
						error = ERROR_CODE.ERR_CONNECTION
					});
				}
			}
			catch (Exception)
			{
				result = false;
				if (callback != null)
				{
					callback(new DownloadArgs
					{
						state = WORK_STATE.NET_ERROR,
						error = ERROR_CODE.ERR_UNKNOWN
					});
				}
			}
			return result;
		}

		private void GetResponseHeader(byte[] buffer, out int startIndex)
		{
			responseHeaders.Clear();
			string text = encoding.GetString(buffer);
			StringReader stringReader = new StringReader(text);
			int length = text.IndexOf("\r\n\r\n") + 4;
			strResponseHeaders = text.Substring(0, length);
			if (stringReader.Peek() > -1)
			{
				string input = stringReader.ReadLine();
				Match match = Regex.Match(input, "\\d\\d\\d");
				if (match.Success)
				{
					statusCode = int.Parse(match.Value);
				}
			}
			while (stringReader.Peek() > -1)
			{
				string text2 = stringReader.ReadLine();
				if (text2 != string.Empty)
				{
					Match match2 = Regex.Match(text2, "([^:]+):(.+)");
					if (match2.Success)
					{
						try
						{
							responseHeaders.Add(match2.Groups[1].Value.Trim(), match2.Groups[2].Value.Trim());
						}
						catch
						{
						}
						if (match2.Groups[1].Value == "Set-Cookie")
						{
							match2 = Regex.Match(match2.Groups[2].Value, "[^=]+=[^;]+");
							cookie = cookie + match2.Value.Trim() + ";";
						}
					}
					continue;
				}
				if (responseHeaders["Content-Length"] == null && stringReader.Peek() > -1)
				{
					text2 = stringReader.ReadLine();
					Match match3 = Regex.Match(text2, "~[0-9a-fA-F]{1,15}");
					if (match3.Success)
					{
						int num = int.Parse(match3.Value, NumberStyles.AllowHexSpecifier);
						responseHeaders.Add("Content-Length", num.ToString());
						strResponseHeaders = strResponseHeaders + match3.Value + "\r\n";
					}
				}
				break;
			}
			stringReader.Close();
			startIndex = encoding.GetBytes(strResponseHeaders).Length;
		}

		public void Cancel()
		{
			isCanceled = true;
		}

		public void Start()
		{
			isCanceled = false;
		}
	}
}
