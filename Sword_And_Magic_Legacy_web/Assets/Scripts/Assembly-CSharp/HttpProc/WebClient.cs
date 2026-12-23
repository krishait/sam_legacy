using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using GNET;

namespace HttpProc
{
	public class WebClient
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

		public int ConnectTimeoutMs { get; set; } = 5000;

		private int downloadMaxSpeed;

		private int uploadMaxSpeed;

		private static bool _UseProxyServer;

		public WebHeaderCollection RequestHeaders
		{
			get
			{
				return requestHeaders;
			}
			set
			{
				requestHeaders = value;
			}
		}

		public WebHeaderCollection ResponseHeaders
		{
			get
			{
				return responseHeaders;
			}
		}

		public string StrRequestHeaders
		{
			get
			{
				return strRequestHeaders;
			}
		}

		public string StrResponseHeaders
		{
			get
			{
				return strResponseHeaders;
			}
		}

		public string Cookie
		{
			get
			{
				return cookie;
			}
			set
			{
				cookie = value;
			}
		}

		public Encoding Encoding
		{
			get
			{
				return encoding;
			}
			set
			{
				encoding = value;
			}
		}

		public string RespHtml
		{
			get
			{
				return respHtml;
			}
		}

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

		public WebClient()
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

		public string OpenReadJson(string URL, string postData)
		{
			byte[] bytes = encoding.GetBytes(postData);
			postStream = new MemoryStream();
			postStream.Write(bytes, 0, bytes.Length);
			requestHeaders.Add("Content-Length", postStream.Length.ToString());
			requestHeaders.Add("Content-Type", "application/json;charset=UTF-8");
			requestHeaders.Add("Connection", "close");
			SendRequestData(URL, "POST");
			return GetJsonContent();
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

		public string UploadFile(string URL, string fileField)
		{
			return UploadFile(URL, string.Empty, fileField);
		}

		public string UploadFile(string URL, string textField, string fileField, UploadCallback callback = null)
		{
			postStream = new MemoryStream();
			if (textField != string.Empty && fileField != string.Empty)
			{
				WriteTextField(textField);
				WriteFileField(fileField);
			}
			else if (fileField != string.Empty)
			{
				WriteFileField(fileField);
			}
			else
			{
				if (!(textField != string.Empty))
				{
					throw new Exception("文本域和文件域不能同时为空。");
				}
				WriteTextField(textField);
			}
			byte[] bytes = encoding.GetBytes("----HEDAODE----\r\n");
			postStream.Write(bytes, 0, bytes.Length);
			requestHeaders.Add("Content-Length", postStream.Length.ToString());
			requestHeaders.Add("Content-Type", "multipart/form-data; boundary=--HEDAODE--");
			requestHeaders.Add("Connection", "Keep-Alive");
			SendRequestData(URL, "POST", callback);
			return GetHtml();
		}

		private void WriteTextField(string textField)
		{
			string[] array = Regex.Split(textField, "&");
			textField = string.Empty;
			string[] array2 = array;
			foreach (string input in array2)
			{
				Match match = Regex.Match(input, "([^=]+)=(.+)");
				textField += "----HEDAODE--\r\n";
				string text = textField;
				textField = text + "Content-Disposition: form-data; name=\"" + match.Groups[1].Value + "\"\r\n\r\n" + match.Groups[2].Value + "\r\n";
			}
			byte[] bytes = encoding.GetBytes(textField);
			postStream.Write(bytes, 0, bytes.Length);
		}

		private void WriteFileField(string fileField)
		{
			string empty = string.Empty;
			int num = 0;
			string[] array = Regex.Split(fileField, "&");
			string[] array2 = array;
			foreach (string input in array2)
			{
				Match match = Regex.Match(input, "([^=]+)=(.+)");
				empty = match.Groups[2].Value;
				fileField = "----HEDAODE--\r\n";
				string text = fileField;
				fileField = text + "Content-Disposition: form-data; name=\"" + match.Groups[1].Value + "\"; filename=\"" + Path.GetFileName(empty) + "\"\r\n";
				fileField += "Content-Type: image/jpeg\r\n\r\n";
				byte[] bytes = encoding.GetBytes(fileField);
				postStream.Write(bytes, 0, bytes.Length);
				FileStream fileStream = new FileStream(empty, FileMode.Open, FileAccess.Read);
				bytes = new byte[50000];
				do
				{
					num = fileStream.Read(bytes, 0, bytes.Length);
					postStream.Write(bytes, 0, num);
				}
				while (num > 0);
				fileStream.Close();
				fileStream.Dispose();
				fileStream = null;
				bytes = encoding.GetBytes("\r\n");
				postStream.Write(bytes, 0, bytes.Length);
			}
		}

		public Stream DownloadData(string URL, DownloadCallBack callback = null)
		{
			requestHeaders.Add("Connection", "close");
			if (!SendRequestData(URL, "GET"))
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			if (!SaveNetworkStream(memoryStream, callback))
			{
				return null;
			}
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
			statusCode = 0;
			respHtml = string.Empty;
			try
			{
				Uri uri = new Uri(URL);
				if (_UseProxyServer)
				{
					if (!UEProxyServer.TryProxyConnect(uri.Host, uri.Port, out clientSocket))
					{
						return false;
					}
				}
				else
				{
					clientSocket = new TcpClient();
					clientSocket.ReceiveTimeout = 15000;
					clientSocket.SendTimeout = 15000;
					int connectMs = ConnectTimeoutMs > 0 ? ConnectTimeoutMs : 5000;
					IAsyncResult ar = clientSocket.BeginConnect(uri.Host, uri.Port, null, null);
					bool connected = ar.AsyncWaitHandle.WaitOne(connectMs, false);
					try { ar.AsyncWaitHandle.Close(); } catch {}
					if (!connected)
					{
						CloseSocket();
						requestHeaders.Clear();
						return false;
					}
					clientSocket.EndConnect(ar);
				}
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
				CloseSocket();
				requestHeaders.Clear();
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
				CloseSocket();
				requestHeaders.Clear();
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

		private string GetJsonContent()
		{
			MemoryStream memoryStream = new MemoryStream();
			SaveNetworkStream(memoryStream);
			StreamReader streamReader = new StreamReader(memoryStream, encoding);
			respHtml = streamReader.ReadToEnd();
			streamReader.Close();
			memoryStream.Close();
			int num = respHtml.IndexOf('{');
			int num2 = respHtml.LastIndexOf('}');
			if (num >= 0 && num2 >= 0)
			{
				return respHtml.Substring(num, num2 - num + 1);
			}
			return string.Empty;
		}

		private bool SaveNetworkStream(Stream toStream, DownloadCallBack callback = null)
		{
			bool result = true;
			try
			{
				if (clientSocket != null)
				{
					clientSocket.ReceiveTimeout = 15000;
					clientSocket.SendTimeout = 15000;
				}
				NetworkStream stream = clientSocket.GetStream();
#if UNITY_EDITOR
				if (ClaudeFaultInjection.DownloadShouldStall())
				{
					UEEngine.UELogMan.LogError("[ClaudeFault] simulated stalled connection (no data): " + clientSocket.Client.RemoteEndPoint);
					while (!isCanceled && ClaudeFaultInjection.DownloadShouldStall())
					{
						System.Threading.Thread.Sleep(200);
					}
				}
#endif
				byte[] buffer = new byte[10245];
				MemoryStream memoryStream = new MemoryStream();
				int startIndex = 0;
				int headerEnd = -1;

				// Read HTTP response headers until \r\n\r\n is found
				while (headerEnd == -1)
				{
					if (isCanceled)
					{
						if (callback != null) callback(new DownloadArgs { state = WORK_STATE.CANCELED });
						CloseSocket();
						return false;
					}
					int n = stream.Read(buffer, 0, buffer.Length);
					if (n <= 0)
					{
						break;
					}
					memoryStream.Write(buffer, 0, n);
					byte[] memBuf = memoryStream.GetBuffer();
					int memLen = (int)memoryStream.Length;
					for (int i = 0; i <= memLen - 4; i++)
					{
						if (memBuf[i] == 13 && memBuf[i + 1] == 10 && memBuf[i + 2] == 13 && memBuf[i + 3] == 10)
						{
							headerEnd = i + 4;
							break;
						}
					}
				}

				if (memoryStream.Length == 0 || headerEnd == -1)
				{
					stream.Close();
					clientSocket.Close();
					if (callback != null)
					{
						callback(new DownloadArgs
						{
							state = WORK_STATE.NET_ERROR,
							error = ERROR_CODE.ERR_REQ_DENIED
						});
					}
					return false;
				}

				byte[] headerBytes = memoryStream.GetBuffer();
				GetResponseHeader(headerBytes, out startIndex);
				if (StatusCode < 200 || StatusCode > 299)
				{
					stream.Close();
					clientSocket.Close();
					return false;
				}

				long totalBytes = -1L;
				if (responseHeaders["Content-Length"] != null)
				{
					long.TryParse(responseHeaders["Content-Length"], out totalBytes);
				}

				// Write any initial body bytes that were read together with the headers
				int initialBodyBytes = (int)memoryStream.Length - startIndex;
				if (initialBodyBytes > 0)
				{
					toStream.Write(headerBytes, startIndex, initialBodyBytes);
				}
				long num2 = initialBodyBytes;

				if (callback != null)
				{
					callback(new DownloadArgs
					{
						state = WORK_STATE.START,
						totalBytes = totalBytes,
						receivedBytes = num2
					});
				}

				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				long num3 = 0L;
				long num4 = 0L;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;

				// Read remaining body until Content-Length is satisfied or EOF
				while (totalBytes < 0 || num2 < totalBytes)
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

					int toRead = buffer.Length;
					if (totalBytes > 0 && (totalBytes - num2) < toRead)
					{
						toRead = (int)(totalBytes - num2);
					}

					int n = stream.Read(buffer, 0, toRead);
					if (n <= 0)
					{
						break;
					}

					toStream.Write(buffer, 0, n);
					num2 += n;

					num3 = stopwatch.ElapsedMilliseconds;
					num5 = (int)(num3 - num4);
					num4 = num3;
					if (num7 < num6)
					{
						num7 += num5;
					}
					else
					{
						num7 = 0;
						num6 = CalcSleepTime(downloadMaxSpeed, n);
					}

					if (callback != null)
					{
						DownloadArgs e = default(DownloadArgs);
						e.state = WORK_STATE.WORKING;
						e.totalBytes = totalBytes;
						e.receivedBytes = num2;
						e.ReceiveProgress = (totalBytes > 0) ? (double)e.receivedBytes / (double)e.totalBytes : 0;
						double num8 = ((double)stopwatch.ElapsedMilliseconds + 0.1) / 1000.0;
						num8 = ((!(num8 < 0.0)) ? num8 : 1.0);
						e.receiveSpeed = (double)e.receivedBytes / num8;
						e.curReceivedBytes = n;
						callback(e);
					}
				}
				stopwatch.Stop();

				if (totalBytes > 0 && num2 < totalBytes)
				{
					result = false;
				}
				else
				{
					if (totalBytes > 0)
					{
						toStream.SetLength(totalBytes);
					}
					toStream.Position = 0L;
					result = true;
				}

				stream.Close();
				clientSocket.Close();
				if (callback != null && !isCanceled && result)
				{
					callback(new DownloadArgs
					{
						state = WORK_STATE.DONE,
						totalBytes = totalBytes,
						receivedBytes = num2
					});
				}
			}
			catch (SocketException)
			{
				result = false;
				CloseSocket();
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
				CloseSocket();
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

		// Claude: cancel AND close the socket so a blocked Connect/Read returns immediately.
		public void Abort()
		{
			isCanceled = true;
			CloseSocket();
		}

		private void CloseSocket()
		{
			TcpClient tcpClient = clientSocket;
			if (tcpClient != null)
			{
				try
				{
					tcpClient.Close();
				}
				catch (Exception)
				{
				}
			}
		}

		public void Start()
		{
			isCanceled = false;
		}
	}
}
