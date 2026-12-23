using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using System.Text;
using UEEngine;
using UnityEngine;
using UnityEngine.Networking;
using YunvaIM;

public class YunvaMan
{
#if UNITY_WEBGL && !UNITY_EDITOR
	[DllImport("__Internal")]
	private static extern void SamWebVoice_Init();

	[DllImport("__Internal")]
	private static extern int SamWebVoice_IsSupported();

	[DllImport("__Internal")]
	private static extern int SamWebVoice_StartRecord(int sessionId);

	[DllImport("__Internal")]
	private static extern int SamWebVoice_StopRecord(int sessionId);

	[DllImport("__Internal")]
	private static extern int SamWebVoice_GetRecordedDurationMs();

	[DllImport("__Internal")]
	private static extern int SamWebVoice_TakeRecordedWav(byte[] dst, int maxLen);

	[DllImport("__Internal")]
	private static extern void SamWebVoice_CancelRecord();

	[DllImport("__Internal")]
	private static extern int SamWebVoice_PollEvent();

	[DllImport("__Internal")]
	private static extern int SamWebVoice_PlayWav(byte[] data, int len, float volume);

	[DllImport("__Internal")]
	private static extern void SamWebVoice_SetVolume(float volume);

	[DllImport("__Internal")]
	private static extern void SamWebVoice_StopPlay();

	[DllImport("__Internal")]
	private static extern int SamWebVoice_GetPlayState();
#endif

	public class ResultData
	{
		public string filePath;

		public string url;

		public bool isSuccess;
	}

	public const int MAX_RECORD_TIME = 60;

	public static YunvaMan _instance;

	private bool isInitOver;

	private bool isLoginSuccess;

	private bool isLogining;

	private YvNet netState;

	private List<string> cleanList = new List<string>();

	private List<VoiceItem> playQueue = new List<VoiceItem>();

	private List<VoiceItem> downloadQueue = new List<VoiceItem>();

	private List<VoiceItem> uploadQueue = new List<VoiceItem>();

	private bool isRecording;

	private Dictionary<string, ResultData> downloadResultData = new Dictionary<string, ResultData>();

	private string tt = string.Empty;

	public float startRecrodTime;

	private Action<bool, uint, string> stopRecordCallBack;

	private string[] mUploadCandidates;

	private int mUploadCandidateOffset;

	private string[] mDownloadCandidates;

	private int mDownloadCandidateOffset;

	private string authToken = string.Empty;

	private UnityWebRequest currentUploadRequest;

	private UnityWebRequest currentDownloadRequest;

	private AudioClip recordingClip;

	private string microphoneDevice;

	private Dictionary<string, AudioClip> loadedClips = new Dictionary<string, AudioClip>();

	private AudioSource currentPlayingSource;

#if UNITY_WEBGL && !UNITY_EDITOR
	private const int MAX_WEB_VOICE_CACHE = 50;

	private Dictionary<string, byte[]> webVoiceBytes = new Dictionary<string, byte[]>();

	private Queue<string> webVoiceOrder = new Queue<string>();

	private int webRecordSessionId;
#endif

	public YunvaMan()
	{
		cleanList = new List<string>();
		playQueue = new List<VoiceItem>();
		downloadQueue = new List<VoiceItem>();
		uploadQueue = new List<VoiceItem>();
		downloadResultData = new Dictionary<string, ResultData>();
		loadedClips = new Dictionary<string, AudioClip>();
		tt = string.Empty;
	}

	public string getTT()
	{
		return tt;
	}

	public void CleanUp()
	{
		try
		{
			DateTime dateTime = DateTime.Now.AddDays(-7.0);
			string[] files = Directory.GetFiles(Application.persistentDataPath, "*.wav");
			foreach (string path in files)
			{
				if (File.GetCreationTime(path) < dateTime)
				{
					File.Delete(path);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public bool Init()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebVoice_Init();
		UEPlatform.ServerChannelManager.ReloadFromConfig();
#else
		CleanUp();
#endif
		SetAuthToken("REMOVED");
#if UNITY_ANDROID && !UNITY_EDITOR
		if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
		{
			UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
		}
#endif
		isInitOver = true;
		isLoginSuccess = true;
		return true;
	}

	public bool CPLogin(string tt)
	{
		this.tt = tt;
		isLoginSuccess = true;
		return true;
	}

	private void CPLoginCallBack(ImThirdLoginResp response)
	{
	}

	private void OnNetStateNotify(object data)
	{
	}

	private bool IsValid()
	{
		return true;
	}

	private void HandleGameSound(bool turnOn)
	{
		if (UEEngineRoot.SoundMan != null)
		{
			UEEngineRoot.SoundMan.UnityMute(!turnOn);
		}
	}

	private void HandleBackgroundMusic(bool turnOn)
	{
		if (UEEngineRoot.SoundMan != null)
		{
			UEEngineRoot.SoundMan.MuteBackgroundMusic(!turnOn);
		}
	}

#if UNITY_WEBGL && !UNITY_EDITOR
	private void StoreWebVoiceBytes(string key, byte[] bytes)
	{
		if (string.IsNullOrEmpty(key) || bytes == null)
		{
			return;
		}
		if (!webVoiceBytes.ContainsKey(key))
		{
			webVoiceOrder.Enqueue(key);
		}
		webVoiceBytes[key] = bytes;
		while (webVoiceBytes.Count > MAX_WEB_VOICE_CACHE && webVoiceOrder.Count > 0)
		{
			string oldest = webVoiceOrder.Dequeue();
			if (!string.IsNullOrEmpty(oldest) && oldest != key)
			{
				webVoiceBytes.Remove(oldest);
			}
		}
	}

	private static string GetWebVoiceNotice(int kind)
	{
		LANGUAGE lang = (UELanguage.Get() != null) ? UELanguage.Get().GetCurLanguage() : LANGUAGE.def;
		bool isRu = (lang == LANGUAGE.ru);
		bool isUk = !isRu && (Application.systemLanguage == SystemLanguage.Ukrainian);
		switch (kind)
		{
		case 1:
			if (isUk) return "Мікрофон увімкнено! Утримуйте кнопку ще раз для запису.";
			if (isRu) return "Микрофон включён! Удерживайте кнопку ещё раз для записи.";
			return "Microphone enabled! Hold the button again to record.";
		case 2:
			if (isUk) return "Доступ до мікрофона заборонено в браузері.";
			if (isRu) return "Доступ к микрофону запрещён в браузере.";
			return "Microphone permission denied in browser.";
		case 3:
			if (isUk) return "Мікрофон не знайдено.";
			if (isRu) return "Микрофон не найден.";
			return "Microphone not found!";
		case 4:
			if (isUk) return "Помилка запису мікрофона.";
			if (isRu) return "Ошибка записи микрофона.";
			return "Microphone recording error.";
		case 5:
			if (isUk) return "Мікрофон не підтримується в цьому браузері.";
			if (isRu) return "Микрофон не поддерживается в этом браузере.";
			return "Microphone is not supported in this browser.";
		default:
			return string.Empty;
		}
	}
#endif

	private bool HasVoiceData(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return false;
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		return webVoiceBytes.ContainsKey(filePath);
#else
		return File.Exists(filePath);
#endif
	}

	private byte[] GetVoiceBytes(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return null;
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		byte[] bytes;
		return webVoiceBytes.TryGetValue(filePath, out bytes) ? bytes : null;
#else
		return File.Exists(filePath) ? File.ReadAllBytes(filePath) : null;
#endif
	}

	public bool StartAudioRecord(Action<bool, uint, string> callBack)
	{
		LogToFile("StartAudioRecord called.");
		if (isRecording)
		{
			LogToFile("Error: Already recording.");
			UEGlobal.ShowNotify(UEGlobal.GetString("VOICE_CANT_DO"));
			return false;
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebVoice_Init();
		if (SamWebVoice_IsSupported() == 0)
		{
			UEGlobal.ShowNotify(GetWebVoiceNotice(5));
			return false;
		}
		StopPlayVoice();
		HandleGameSound(false);
		webRecordSessionId++;
		if (SamWebVoice_StartRecord(webRecordSessionId) == 0)
		{
			HandleGameSound(true);
			UEGlobal.ShowNotify(GetWebVoiceNotice(5));
			return false;
		}
		isRecording = true;
		stopRecordCallBack = callBack;
		startRecrodTime = Time.realtimeSinceStartup;
		UEGlobal.GetUIMan().OpenDialog<DlgVoiceRecording>();
		return true;
#else
#if UNITY_ANDROID && !UNITY_EDITOR
		if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
		{
			LogToFile("Microphone permission not granted. Requesting permission now.");
			UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
			UEGlobal.ShowNotify(UEGlobal.GetString("VOICE_CANT_DO"));
			return false;
		}
#endif
		StopPlayVoice();
		HandleGameSound(false);
		microphoneDevice = ((Microphone.devices.Length != 0) ? Microphone.devices[0] : null);
		if (microphoneDevice == null)
		{
			LogToFile("Error: Microphone.devices is empty. No microphone found.");
			UEGlobal.ShowNotify("Microphone not found!");
			HandleGameSound(true);
			return false;
		}
		LogToFile("Using microphone: " + microphoneDevice);
		recordingClip = Microphone.Start(microphoneDevice, false, 60, 44100);
		isRecording = true;
		stopRecordCallBack = callBack;
		startRecrodTime = Time.realtimeSinceStartup;
		UEGlobal.GetUIMan().OpenDialog<DlgVoiceRecording>();
		LogToFile("Recording started successfully.");
		return true;
#endif
	}

	public bool StopAudioRecord(Action<bool, uint, string> callBack)
	{
		LogToFile("StopAudioRecord called.");
		if (!isRecording)
		{
			LogToFile("Warning: Stop called but not recording.");
			return false;
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		isRecording = false;
		HandleGameSound(true);
		DlgVoiceRecording dialog = UEGlobal.GetUIMan().GetDialog<DlgVoiceRecording>();
		if (dialog != null)
		{
			dialog.Close();
		}
		if (callBack == null)
		{
			SamWebVoice_CancelRecord();
			return true;
		}
		int wavLen = SamWebVoice_StopRecord(webRecordSessionId);
		if (wavLen == -2)
		{
			return false;
		}
		if (wavLen <= 0)
		{
			if (Time.realtimeSinceStartup - startRecrodTime < 1.0f)
			{
				callBack(true, 0u, null);
			}
			else
			{
				callBack(false, 0u, null);
			}
			return false;
		}
		byte[] wavBytes = new byte[wavLen];
		int copied = SamWebVoice_TakeRecordedWav(wavBytes, wavLen);
		uint durationMs = (uint)Mathf.Max(0, SamWebVoice_GetRecordedDurationMs());
		if (copied <= 44)
		{
			callBack(false, 0u, null);
			return false;
		}
		if (copied < wavLen)
		{
			byte[] trimmed = new byte[copied];
			Buffer.BlockCopy(wavBytes, 0, trimmed, 0, copied);
			wavBytes = trimmed;
		}
		string key = string.Format("webvoice_{0}.wav", DateTime.UtcNow.Ticks);
		StoreWebVoiceBytes(key, wavBytes);
		callBack(true, durationMs, key);
		return true;
#else
		int position = Microphone.GetPosition(microphoneDevice);
		Microphone.End(microphoneDevice);
		isRecording = false;
		HandleGameSound(true);
		DlgVoiceRecording dialog = UEGlobal.GetUIMan().GetDialog<DlgVoiceRecording>();
		if (dialog != null)
		{
			dialog.Close();
		}
		LogToFile("Microphone position at stop: " + position);
		if (recordingClip == null || position == 0)
		{
			if (callBack != null)
			{
				callBack(false, 0u, null);
			}
			return false;
		}
		float[] data = new float[position * recordingClip.channels];
		recordingClip.GetData(data, 0);
		AudioClip audioClip = AudioClip.Create("trimmedVoice", position, recordingClip.channels, recordingClip.frequency, false);
		audioClip.SetData(data, 0);
		string text = string.Format("{0}/{1}.wav", Application.persistentDataPath, DateTime.Now.ToFileTime());
		uint arg = (uint)Mathf.CeilToInt(audioClip.length * 1000f);
		loadedClips[text] = audioClip;
		byte[] array = ConvertAudioClipToWav(audioClip);
		if (array != null)
		{
			File.WriteAllBytes(text, array);
			cleanList.Add(text);
			if (callBack != null)
			{
				callBack(true, arg, text);
			}
		}
		else if (callBack != null)
		{
			callBack(false, 0u, null);
		}
		return true;
#endif
	}

	private void StopPlayAudioRecord()
	{
		HandleBackgroundMusic(true);
		HandleGameSound(true);
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebVoice_StopPlay();
#else
		if (currentPlayingSource != null && currentPlayingSource.isPlaying)
		{
			currentPlayingSource.Stop();
		}
#endif
	}

	public void DownloadVoice(VoiceItem voiceItem)
	{
		if (!downloadQueue.Contains(voiceItem) && voiceItem != null)
		{
			downloadQueue.Add(voiceItem);
		}
	}

	public void UploadVoice(VoiceItem voiceItem)
	{
		if (!uploadQueue.Contains(voiceItem) && voiceItem != null)
		{
			uploadQueue.Add(voiceItem);
		}
	}

	public void AddPlayQueue(VoiceItem voiceItem)
	{
		if (!playQueue.Contains(voiceItem))
		{
			playQueue.Add(voiceItem);
		}
	}

	public void Tick(uint delTime)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		int ev = SamWebVoice_PollEvent();
		if (ev == 1)
		{
			UEGlobal.ShowNotify(GetWebVoiceNotice(1));
		}
		else if (ev >= 2 && ev <= 4)
		{
			if (isRecording)
			{
				isRecording = false;
				HandleGameSound(true);
				DlgVoiceRecording recDlg = UEGlobal.GetUIMan().GetDialog<DlgVoiceRecording>();
				if (recDlg != null)
				{
					recDlg.Close();
				}
			}
			UEGlobal.StopRecordVoice();
			UEGlobal.ShowNotify(GetWebVoiceNotice(ev));
		}
#endif
		if (isRecording && Time.realtimeSinceStartup - startRecrodTime >= 59f)
		{
			StopAudioRecord(stopRecordCallBack);
		}
		if (currentUploadRequest == null && uploadQueue.Count > 0)
		{
			VoiceItem voiceItem = uploadQueue[0];
			if (voiceItem == null || !HasVoiceData(voiceItem.filePath))
			{
				uploadQueue.RemoveAt(0);
			}
			else
			{
				byte[] data = GetVoiceBytes(voiceItem.filePath);
				if (data == null || data.Length == 0)
				{
					uploadQueue.RemoveAt(0);
				}
				else
				{
					if (mUploadCandidates == null || mUploadCandidateOffset == 0)
					{
						mUploadCandidates = UEPlatform.ServerChannelManager.GetCandidates(UEPlatform.ServerChannelKind.Voice);
					}
					string baseUrl = (mUploadCandidates != null && mUploadCandidateOffset < mUploadCandidates.Length) ? mUploadCandidates[mUploadCandidateOffset] : UEPlatform.SecurityConfig.VoiceBaseUrl;
					currentUploadRequest = new UnityWebRequest(baseUrl + "/upload", "POST");
					currentUploadRequest.timeout = 15;
					currentUploadRequest.uploadHandler = new UploadHandlerRaw(data);
					currentUploadRequest.downloadHandler = new DownloadHandlerBuffer();
					currentUploadRequest.SetRequestHeader("Content-Type", "audio/wav");
					if (!string.IsNullOrEmpty(authToken))
					{
						currentUploadRequest.SetRequestHeader("Authorization", "Bearer " + authToken);
					}
					currentUploadRequest.SendWebRequest();
					voiceItem.state = VoiceItem.VoiceState.UPLOADING;
				}
			}
		}
		if (currentUploadRequest != null && currentUploadRequest.isDone)
		{
			VoiceItem voiceItem2 = uploadQueue[0];
			if (currentUploadRequest.result != UnityWebRequest.Result.Success)
			{
				LogToFile("Upload Error: " + currentUploadRequest.error);
				UELogMan.LogError("Voice upload error: " + currentUploadRequest.error);
				if (mUploadCandidates != null && mUploadCandidateOffset + 1 < mUploadCandidates.Length)
				{
					mUploadCandidateOffset++;
					currentUploadRequest.Dispose();
					currentUploadRequest = null;
					return;
				}
				ResultData failResult = new ResultData();
				failResult.filePath = voiceItem2.filePath;
				failResult.isSuccess = false;
				mUploadCandidateOffset = 0;
				mUploadCandidates = null;
				voiceItem2.UploadCallBack(failResult);
				uploadQueue.RemoveAt(0);
				currentUploadRequest.Dispose();
				currentUploadRequest = null;
			}
			else
			{
				if (mUploadCandidates != null && mUploadCandidateOffset < mUploadCandidates.Length)
				{
					UEPlatform.ServerChannelManager.MarkSuccess(UEPlatform.ServerChannelKind.Voice, mUploadCandidates[mUploadCandidateOffset]);
				}
				ResultData resultData = new ResultData();
				resultData.filePath = voiceItem2.filePath;
				resultData.isSuccess = true;
				resultData.url = currentUploadRequest.downloadHandler.text != null ? currentUploadRequest.downloadHandler.text.Trim() : string.Empty;
				LogToFile("Upload Success: url=" + resultData.url);
				UELogMan.LogMsg("Voice upload success, url=" + resultData.url);
				mUploadCandidateOffset = 0;
				mUploadCandidates = null;
				voiceItem2.UploadCallBack(resultData);
				uploadQueue.RemoveAt(0);
				currentUploadRequest.Dispose();
				currentUploadRequest = null;
			}
		}
		if (currentDownloadRequest == null && downloadQueue.Count > 0)
		{
			VoiceItem voiceItem3 = downloadQueue[0];
			if (voiceItem3 == null || string.IsNullOrEmpty(voiceItem3.url) || voiceItem3.url == "PENDING_UPLOAD")
			{
				downloadQueue.RemoveAt(0);
			}
			else
			{
				if (mDownloadCandidates == null || mDownloadCandidateOffset == 0)
				{
					mDownloadCandidates = UEPlatform.ServerChannelManager.GetCandidates(UEPlatform.ServerChannelKind.Voice);
				}
				string baseUrl = (mDownloadCandidates != null && mDownloadCandidateOffset < mDownloadCandidates.Length) ? mDownloadCandidates[mDownloadCandidateOffset] : UEPlatform.SecurityConfig.VoiceBaseUrl;
				string cleanUrl = voiceItem3.url.Trim();
				string uri = baseUrl + "/download/" + cleanUrl;
#if UNITY_WEBGL && !UNITY_EDITOR
				currentDownloadRequest = UnityWebRequest.Get(uri);
				currentDownloadRequest.timeout = 15;
#else
				currentDownloadRequest = UnityWebRequestMultimedia.GetAudioClip(uri, UnityEngine.AudioType.WAV);
				currentDownloadRequest.timeout = 10;
#endif
				if (!string.IsNullOrEmpty(authToken))
				{
					currentDownloadRequest.SetRequestHeader("Authorization", "Bearer " + authToken);
				}
				currentDownloadRequest.SendWebRequest();
				voiceItem3.state = VoiceItem.VoiceState.DOWNLOADING;
			}
		}
		if (currentDownloadRequest != null && currentDownloadRequest.isDone)
		{
			VoiceItem voiceItem4 = downloadQueue[0];
			ResultData resultData2 = new ResultData();
			resultData2.url = voiceItem4.url != null ? voiceItem4.url.Trim() : string.Empty;
			if (currentDownloadRequest.result != UnityWebRequest.Result.Success)
			{
				LogToFile("Download Error: " + currentDownloadRequest.error);
				UELogMan.LogError("Voice download error: " + currentDownloadRequest.error);
				if (mDownloadCandidates != null && mDownloadCandidateOffset + 1 < mDownloadCandidates.Length)
				{
					mDownloadCandidateOffset++;
					currentDownloadRequest.Dispose();
					currentDownloadRequest = null;
					return;
				}
				resultData2.isSuccess = false;
			}
			else
			{
				if (mDownloadCandidates != null && mDownloadCandidateOffset < mDownloadCandidates.Length)
				{
					UEPlatform.ServerChannelManager.MarkSuccess(UEPlatform.ServerChannelKind.Voice, mDownloadCandidates[mDownloadCandidateOffset]);
				}
#if UNITY_WEBGL && !UNITY_EDITOR
				byte[] rawBytes = (currentDownloadRequest.downloadHandler != null) ? currentDownloadRequest.downloadHandler.data : null;
				if (rawBytes != null && rawBytes.Length >= 44)
				{
					string key = "webvoice_dl_" + resultData2.url + ".wav";
					StoreWebVoiceBytes(key, rawBytes);
					resultData2.isSuccess = true;
					resultData2.filePath = key;
				}
				else
				{
					resultData2.isSuccess = false;
				}
#else
				AudioClip audioClip = ((DownloadHandlerAudioClip)currentDownloadRequest.downloadHandler).audioClip;
				if (audioClip != null && audioClip.loadState == AudioDataLoadState.Loaded)
				{
					string text = string.Format("{0}/{1}.wav", Application.persistentDataPath, resultData2.url);
					try
					{
						byte[] bytes = ConvertAudioClipToWav(audioClip);
						File.WriteAllBytes(text, bytes);
						LogToFile("File successfully saved to: " + text);
						resultData2.isSuccess = true;
						resultData2.filePath = text;
						loadedClips[text] = audioClip;
					}
					catch (Exception ex)
					{
						LogToFile("!!! CRITICAL ERROR SAVING FILE: " + ex.Message);
						resultData2.isSuccess = false;
					}
				}
				else
				{
					LogToFile("Download OK, but AudioClip failed to load. State: " + ((audioClip != null) ? audioClip.loadState.ToString() : "null"));
					resultData2.isSuccess = false;
				}
#endif
			}
			mDownloadCandidateOffset = 0;
			mDownloadCandidates = null;
			voiceItem4.DownloadCallBack(resultData2);
			downloadQueue.RemoveAt(0);
			currentDownloadRequest.Dispose();
			currentDownloadRequest = null;
		}
		if (playQueue.Count <= 0)
		{
			return;
		}
		VoiceItem voiceItem5 = playQueue[0];
		if (voiceItem5 == null || (voiceItem5.state != VoiceItem.VoiceState.NORMAL && voiceItem5.state != VoiceItem.VoiceState.PLAYING))
		{
			playQueue.RemoveAt(0);
		}
		else if (voiceItem5.state == VoiceItem.VoiceState.NORMAL)
		{
			if (InnerPlayVoice(voiceItem5))
			{
				voiceItem5.state = VoiceItem.VoiceState.PLAYING;
#if UNITY_WEBGL && !UNITY_EDITOR
				voiceItem5.playCnt.period = (voiceItem5.duration + 1u) * 1000u;
#else
				voiceItem5.playCnt.period = voiceItem5.duration * 1000;
#endif
				voiceItem5.playCnt.Reset();
			}
			else
			{
				voiceItem5.state = VoiceItem.VoiceState.NORMAL;
				playQueue.RemoveAt(0);
			}
		}
		else if (voiceItem5.state == VoiceItem.VoiceState.PLAYING)
		{
			bool isDone = voiceItem5.playCnt.IncCounter(delTime);
#if UNITY_WEBGL && !UNITY_EDITOR
			if (!isDone && voiceItem5.playCnt.counter > 300u && SamWebVoice_GetPlayState() == 0)
			{
				isDone = true;
			}
#else
			if (!isDone && voiceItem5.playCnt.counter > 300u && currentPlayingSource != null && !currentPlayingSource.isPlaying)
			{
				isDone = true;
			}
#endif
			if (isDone)
			{
				StopPlayAudioRecord();
				if (playQueue.Count > 0)
				{
					playQueue[0].state = VoiceItem.VoiceState.NORMAL;
					playQueue.RemoveAt(0);
				}
			}
		}
	}

	private bool InnerPlayVoice(VoiceItem voiceItem)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		byte[] wavBytes;
		if (voiceItem == null || string.IsNullOrEmpty(voiceItem.filePath) || !webVoiceBytes.TryGetValue(voiceItem.filePath, out wavBytes) || wavBytes == null || wavBytes.Length < 44)
		{
			return false;
		}
		HandleBackgroundMusic(false);
		return SamWebVoice_PlayWav(wavBytes, wavBytes.Length, SamClientSettings.VoiceVolume) != 0;
#else
		if (voiceItem == null || !loadedClips.ContainsKey(voiceItem.filePath))
		{
			return false;
		}
		if (currentPlayingSource == null)
		{
			GameObject gameObject = new GameObject("VoicePlayer_Runtime");
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			currentPlayingSource = gameObject.AddComponent<AudioSource>();
		}
		AudioClip audioClip = loadedClips[voiceItem.filePath];
		if (audioClip != null)
		{
			HandleBackgroundMusic(false);
			currentPlayingSource.volume = SamClientSettings.VoiceVolume;
			currentPlayingSource.clip = audioClip;
			currentPlayingSource.Play();
			return true;
		}
		return false;
#endif
	}

	public void ApplyVoiceVolume()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		SamWebVoice_SetVolume(SamClientSettings.VoiceVolume);
#else
		if (currentPlayingSource != null)
		{
			currentPlayingSource.volume = SamClientSettings.VoiceVolume;
		}
#endif
	}

	public void StopPlayVoice()
	{
		if (playQueue.Count > 0)
		{
			playQueue[0].state = VoiceItem.VoiceState.NORMAL;
			playQueue.Clear();
		}
		StopPlayAudioRecord();
	}

	public bool PlayVoice(VoiceItem voiceItem)
	{
		if (voiceItem == null || voiceItem.state != VoiceItem.VoiceState.NORMAL)
		{
			return false;
		}
		if (!HasVoiceData(voiceItem.filePath))
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (!string.IsNullOrEmpty(voiceItem.url) && voiceItem.url != "PENDING_UPLOAD")
			{
				DownloadVoice(voiceItem);
				return true;
			}
#endif
			return false;
		}
		StopPlayVoice();
		AddPlayQueue(voiceItem);
		return true;
	}

	private void PlayCallBack(string filePath, bool isSuccess)
	{
	}

	public static void RecordOverCallBack(bool isSuccess, uint duration, string filePath, bool isQuickVoice)
	{
		if (isSuccess)
		{
			if (duration < 1000)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("VOICE_RECORD_TIME_TOO_SHORT"));
				return;
			}
			duration = (uint)Mathf.CeilToInt((float)duration / 1000f);
			if (duration > 60)
			{
				duration = 60u;
			}
			UELinkVoice uELinkVoice = UEEditItemBase.CreateItem(UEEditItemType.Voice) as UELinkVoice;
			if (uELinkVoice == null)
			{
				return;
			}
			uELinkVoice.filePath = filePath;
			uELinkVoice.duration = duration;
			uELinkVoice.url = "PENDING_UPLOAD";
			uELinkVoice.CreateContent();
			string text = uELinkVoice.GetText();
			UEChatMan chatMan = UEGlobal.GetChatMan();
			DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
			if (dialog != null && dialog.IsFriendChat)
			{
				UEChatMan.AddFriendChatMessage(text, MsgOrientation.OUT, dialog.Friend.id, false, 0, null, -1L);
				if (chatMan != null)
				{
					chatMan.RebuildFriendChatContent(dialog.Friend.id);
				}
				return;
			}
			UENetDef.ChatChannel channel = UENetDef.ChatChannel.INVALID;
			if (UEGlobal.GetUIMan().GetDialog<DlgChatMain>() != null && chatMan != null)
			{
				channel = chatMan.GetCurSpeakChannel();
			}
			else
			{
				DlgMainSendVoice dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMainSendVoice>();
				if (dialog2 != null)
				{
					channel = dialog2.GetCurChannel();
				}
			}
			UEChatMan.AddChatMessage(text, channel, UEGlobal.GetHostPlayerID(), null, 0, 0, null, -1L);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("VOICE_RECORD_ERROR") + "0");
		}
	}

	public static void VoiceInputText(string filePath)
	{
		UEGlobal.ShowNotify("Speech recognition is not supported.");
	}

	public uint GetYunvaAppId()
	{
		return 0u;
	}

	public bool GetYunvaOversea()
	{
		return true;
	}

	static YunvaMan()
	{
		_instance = new YunvaMan();
	}

	private void LogToFile(string message)
	{
		try
		{
			File.AppendAllText(Path.Combine(Application.persistentDataPath, "voice_log.txt"), string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}\n", DateTime.Now, message));
		}
		catch (Exception)
		{
		}
	}

	public void SetAuthToken(string token)
	{
		authToken = token;
	}

	private byte[] ConvertAudioClipToWav(AudioClip clip)
	{
		if (clip == null)
		{
			return null;
		}
		using (MemoryStream memoryStream = new MemoryStream())
		{
			memoryStream.Write(Encoding.UTF8.GetBytes("RIFF"), 0, 4);
			memoryStream.Write(BitConverter.GetBytes(0), 0, 4);
			memoryStream.Write(Encoding.UTF8.GetBytes("WAVE"), 0, 4);
			memoryStream.Write(Encoding.UTF8.GetBytes("fmt "), 0, 4);
			memoryStream.Write(BitConverter.GetBytes(16), 0, 4);
			memoryStream.Write(BitConverter.GetBytes((ushort)1), 0, 2);
			ushort num = (ushort)clip.channels;
			memoryStream.Write(BitConverter.GetBytes(num), 0, 2);
			uint frequency = (uint)clip.frequency;
			memoryStream.Write(BitConverter.GetBytes(frequency), 0, 4);
			uint value = frequency * num * 2;
			memoryStream.Write(BitConverter.GetBytes(value), 0, 4);
			ushort value2 = (ushort)(num * 2);
			memoryStream.Write(BitConverter.GetBytes(value2), 0, 2);
			ushort value3 = 16;
			memoryStream.Write(BitConverter.GetBytes(value3), 0, 2);
			memoryStream.Write(Encoding.UTF8.GetBytes("data"), 0, 4);
			float[] array = new float[clip.samples * clip.channels];
			clip.GetData(array, 0);
			int value4 = array.Length * 2;
			memoryStream.Write(BitConverter.GetBytes(value4), 0, 4);
			float[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				short value5 = (short)(array2[i] * 32767f);
				memoryStream.Write(BitConverter.GetBytes(value5), 0, 2);
			}
			long length = memoryStream.Length;
			memoryStream.Seek(4L, SeekOrigin.Begin);
			memoryStream.Write(BitConverter.GetBytes((int)(length - 8)), 0, 4);
			return memoryStream.ToArray();
		}
	}
}
