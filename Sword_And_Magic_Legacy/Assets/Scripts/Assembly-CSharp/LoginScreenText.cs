using System.Collections.Generic;
using UEEngine;

// Texts of the login screen side bar. Kept in code (like UELanguage) so no data bundle rebuild is needed.
// Order of values: en, ru, id, th, zhcn, zhtw. Missing languages fall back to English.
public static class LoginScreenText
{
	public const string NOTICE = "notice";

	public const string ACCOUNT = "account";

	public const string LOGOUT = "logout";

	public const string ACCOUNT_TITLE = "account_title";

	public const string ACCOUNT_NAME = "account_name";

	public const string ACCOUNT_ID = "account_id";

	public const string ACCOUNT_SERVER = "account_server";

	public const string ACCOUNT_STATUS = "account_status";

	public const string STATUS_ONLINE = "status_online";

	public const string STATUS_SAVED = "status_saved";

	public const string AUTO_LOGIN = "auto_login";

	public const string ON = "on";

	public const string OFF = "off";

	public const string NO_ACCOUNT = "no_account";

	public const string LOGOUT_CONFIRM = "logout_confirm";

	public const string LOGOUT_DONE = "logout_done";

	public const string AUTO_LOGIN_RUNNING = "auto_login_running";

	public const string GOOGLE = "google";

	public const string TELEGRAM = "telegram";

	public const string LOGIN_WITH = "login_with";

	public const string GOOGLE_OPENED = "google_opened";

	public const string GOOGLE_WAIT = "google_wait";

	public const string GOOGLE_CANCELLED = "google_cancelled";

	public const string GOOGLE_FAILED = "google_failed";

	public const string GOOGLE_EXPIRED = "google_expired";

	public const string GOOGLE_EMAIL_EXISTS = "google_email_exists";

	public const string GOOGLE_BLOCKED = "google_blocked";

	public const string GOOGLE_DISABLED = "google_disabled";

	public const string GOOGLE_NETWORK = "google_network";

	public const string LOGIN_VIA = "login_via";

	public const string METHOD_PASSWORD = "method_password";

	public const string SITE_BONUS = "site_bonus";

	public const string UPDATE = "update";

	public const string UPDATE_NEW = "update_new";

	public const string UPDATE_CHECKING = "update_checking";

	public const string UPDATE_AVAILABLE = "update_available";

	public const string UPDATE_LATEST = "update_latest";

	public const string UPDATE_FAILED = "update_failed";

	public const string UPDATE_NO_FILE = "update_no_file";

	public const string SERVER_MAINTAIN = "server_maintain";

	public const string SERVER_MAINTAIN_TAG = "server_maintain_tag";

	public const string ACCESS_CODE_HINT = "access_code_hint";

	public const string ACCESS_CODE_OK = "access_code_ok";

	public const string ACCESS_CODE_WRONG = "access_code_wrong";

	private static readonly Dictionary<string, string[]> sTexts = new Dictionary<string, string[]>
	{
		{ SERVER_MAINTAIN, new string[6] { "Server {0} is under maintenance. Please try again later.", "Сервер {0} на техническом обслуживании. Попробуйте позже.", "Server {0} sedang dalam pemeliharaan. Silakan coba lagi nanti.", "เซิร์ฟเวอร์ {0} กำลังปิดปรับปรุง โปรดลองใหม่ภายหลัง", "服务器 {0} 正在维护中，请稍后再试。", "伺服器 {0} 正在維護中，請稍後再試。" } },
		{ SERVER_MAINTAIN_TAG, new string[6] { "maintenance", "техобслуживание", "pemeliharaan", "ปิดปรับปรุง", "维护中", "維護中" } },
		{ ACCESS_CODE_HINT, new string[6] { "Access code", "Код доступа", "Kode akses", "รหัสเข้าถึง", "访问码", "存取碼" } },
		{ ACCESS_CODE_OK, new string[6] { "Code accepted. Servers unlocked: {0}.", "Код принят. Открыто серверов: {0}.", "Kode diterima. Server terbuka: {0}.", "รหัสถูกต้อง ปลดล็อกเซิร์ฟเวอร์: {0}", "访问码正确，已解锁服务器：{0}。", "存取碼正確，已解鎖伺服器：{0}。" } },
		{ ACCESS_CODE_WRONG, new string[6] { "Wrong access code.", "Неверный код доступа.", "Kode akses salah.", "รหัสเข้าถึงไม่ถูกต้อง", "访问码错误。", "存取碼錯誤。" } },
		{ SITE_BONUS, new string[6] { "Bonuses", "Бонусы", "Bonus", "โบนัส", "福利", "福利" } },
		{ UPDATE, new string[6] { "Update", "Обновление", "Pembaruan", "อัปเดต", "更新", "更新" } },
		{ UPDATE_NEW, new string[6] { "New version!", "Новая версия!", "Versi baru!", "เวอร์ชันใหม่!", "新版本!", "新版本!" } },
		{ UPDATE_CHECKING, new string[6] { "Checking...", "Проверка...", "Memeriksa...", "กำลังตรวจสอบ...", "检查中...", "檢查中..." } },
		{ UPDATE_AVAILABLE, new string[6] { "New version {0} is available (yours: {1}).\nDownload it now?", "Доступна новая версия {0} (у вас {1}).\nСкачать сейчас?", "Versi baru {0} tersedia (milik Anda: {1}).\nUnduh sekarang?", "มีเวอร์ชันใหม่ {0} (ของคุณ: {1})\nดาวน์โหลดตอนนี้หรือไม่?", "新版本 {0} 已发布（当前：{1}）。\n现在下载吗？", "新版本 {0} 已發布（目前：{1}）。\n現在下載嗎？" } },
		{ UPDATE_LATEST, new string[6] { "You have the latest version ({0}).", "У вас последняя версия ({0}).", "Anda memakai versi terbaru ({0}).", "คุณใช้เวอร์ชันล่าสุดแล้ว ({0})", "已是最新版本（{0}）。", "已是最新版本（{0}）。" } },
		{ UPDATE_FAILED, new string[6] { "Could not check for updates. Check your internet connection.", "Не удалось проверить обновления. Проверьте подключение к интернету.", "Gagal memeriksa pembaruan. Periksa koneksi internet Anda.", "ตรวจสอบการอัปเดตไม่สำเร็จ โปรดตรวจสอบการเชื่อมต่ออินเทอร์เน็ต", "无法检查更新，请检查网络连接。", "無法檢查更新，請檢查網路連線。" } },
		{ UPDATE_NO_FILE, new string[6] { "Version {0} is out, but there is no download for your device yet.", "Вышла версия {0}, но для вашего устройства файла пока нет.", "Versi {0} sudah rilis, tetapi belum ada unduhan untuk perangkat Anda.", "เวอร์ชัน {0} ออกแล้ว แต่ยังไม่มีไฟล์สำหรับอุปกรณ์ของคุณ", "版本 {0} 已发布，但暂无适用于您设备的下载。", "版本 {0} 已發布，但暫無適用於您裝置的下載。" } },
		{ NOTICE, new string[6] { "Notice", "Объявления", "Pengumuman", "ประกาศ", "公告", "公告" } },
		{ ACCOUNT, new string[6] { "Account", "Аккаунт", "Akun", "บัญชี", "账号", "帳號" } },
		{ LOGOUT, new string[6] { "Log out", "Выход", "Keluar", "ออกจากระบบ", "退出登录", "登出" } },
		{ ACCOUNT_TITLE, new string[6] { "Account", "Аккаунт", "Akun", "บัญชี", "账号信息", "帳號資訊" } },
		{ ACCOUNT_NAME, new string[6] { "Login: {0}", "Логин: {0}", "Akun: {0}", "บัญชี: {0}", "账号：{0}", "帳號：{0}" } },
		{ ACCOUNT_ID, new string[6] { "Account ID: {0}", "ID аккаунта: {0}", "ID akun: {0}", "ID บัญชี: {0}", "账号ID：{0}", "帳號ID：{0}" } },
		{ ACCOUNT_SERVER, new string[6] { "Server: {0}", "Сервер: {0}", "Server: {0}", "เซิร์ฟเวอร์: {0}", "服务器：{0}", "伺服器：{0}" } },
		{ ACCOUNT_STATUS, new string[6] { "Status: {0}", "Статус: {0}", "Status: {0}", "สถานะ: {0}", "状态：{0}", "狀態：{0}" } },
		{ STATUS_ONLINE, new string[6] { "logged in", "вход выполнен", "sudah masuk", "เข้าสู่ระบบแล้ว", "已登录", "已登入" } },
		{ STATUS_SAVED, new string[6] { "saved, not logged in yet", "сохранён, вход не выполнен", "tersimpan, belum masuk", "บันทึกไว้ ยังไม่ได้เข้าสู่ระบบ", "已保存，未登录", "已儲存，未登入" } },
		{ AUTO_LOGIN, new string[6] { "Auto login: {0}", "Автовход: {0}", "Masuk otomatis: {0}", "เข้าสู่ระบบอัตโนมัติ: {0}", "自动登录：{0}", "自動登入：{0}" } },
		{ ON, new string[6] { "on", "включён", "aktif", "เปิด", "开启", "開啟" } },
		{ OFF, new string[6] { "off", "выключен", "nonaktif", "ปิด", "关闭", "關閉" } },
		{ NO_ACCOUNT, new string[6] { "You are not logged in. Enter your login and password.", "Вы не вошли в аккаунт. Введите логин и пароль.", "Anda belum masuk. Masukkan akun dan kata sandi.", "คุณยังไม่ได้เข้าสู่ระบบ กรุณากรอกบัญชีและรหัสผ่าน", "尚未登录，请输入账号和密码。", "尚未登入，請輸入帳號和密碼。" } },
		{ LOGOUT_CONFIRM, new string[6] { "Log out of account {0}? The saved password will be removed from this device.", "Выйти из аккаунта {0}? Сохранённый пароль будет удалён с этого устройства.", "Keluar dari akun {0}? Kata sandi yang tersimpan akan dihapus dari perangkat ini.", "ออกจากบัญชี {0}? รหัสผ่านที่บันทึกไว้จะถูกลบออกจากอุปกรณ์นี้", "退出账号 {0}？本设备上保存的密码将被清除。", "登出帳號 {0}？本裝置上儲存的密碼將被清除。" } },
		{ LOGOUT_DONE, new string[6] { "You have logged out.", "Вы вышли из аккаунта.", "Anda telah keluar.", "ออกจากระบบแล้ว", "已退出登录。", "已登出。" } },
		{ LOGIN_WITH, new string[6] { "Log in with {0}", "Вход через {0}", "Masuk via {0}", "เข้าด้วย {0}", "{0} 登录", "{0} 登入" } },
		{ TELEGRAM, new string[6] { "Telegram", "Telegram", "Telegram", "Telegram", "Telegram", "Telegram" } },
		{ GOOGLE, new string[6] { "Google", "Google", "Google", "Google", "Google", "Google" } },
		{ GOOGLE_OPENED, new string[6] { "The login page is open in your browser. Check that it shows code {0}, sign in and come back to the game.", "Страница входа открыта в браузере. Проверьте, что там код {0}, войдите и вернитесь в игру.", "Halaman masuk dibuka di browser. Pastikan kodenya {0}, masuk, lalu kembali ke game.", "เปิดหน้าเข้าสู่ระบบในเบราว์เซอร์แล้ว ตรวจสอบว่ารหัสคือ {0} เข้าสู่ระบบแล้วกลับมาที่เกม", "已在浏览器中打开登录页面。请确认代码为 {0}，登录后返回游戏。", "已在瀏覽器中開啟登入頁面。請確認代碼為 {0}，登入後返回遊戲。" } },
		{ GOOGLE_WAIT, new string[6] { "Code {0}", "Код {0}", "Kode {0}", "รหัส {0}", "代码 {0}", "代碼 {0}" } },
		{ GOOGLE_CANCELLED, new string[6] { "{0} login cancelled.", "Вход через {0} отменён.", "Masuk dengan {0} dibatalkan.", "ยกเลิกการเข้าสู่ระบบด้วย {0} แล้ว", "已取消 {0} 登录。", "已取消 {0} 登入。" } },
		{ GOOGLE_FAILED, new string[6] { "Could not log in with {0}. Please try again.", "Не удалось войти через {0}. Попробуйте ещё раз.", "Gagal masuk dengan {0}. Silakan coba lagi.", "เข้าสู่ระบบด้วย {0} ไม่สำเร็จ โปรดลองอีกครั้ง", "{0} 登录失败，请重试。", "{0} 登入失敗，請重試。" } },
		{ GOOGLE_EXPIRED, new string[6] { "The login request has expired. Press the button again.", "Запрос на вход устарел. Нажмите кнопку ещё раз.", "Permintaan masuk kedaluwarsa. Tekan tombolnya lagi.", "คำขอเข้าสู่ระบบหมดอายุแล้ว กดปุ่มอีกครั้ง", "登录请求已过期，请再次点击按钮。", "登入請求已過期，請再次點擊按鈕。" } },
		{ GOOGLE_EMAIL_EXISTS, new string[6] { "An account with this Google email already exists. Log in with your password, then connect Google in the site settings.", "Аккаунт с этой почтой Google уже есть. Войдите по паролю и подключите Google в настройках сайта.", "Akun dengan email Google ini sudah ada. Masuk dengan kata sandi, lalu hubungkan Google di pengaturan situs.", "มีบัญชีที่ใช้อีเมล Google นี้อยู่แล้ว เข้าสู่ระบบด้วยรหัสผ่าน แล้วเชื่อมต่อ Google ในการตั้งค่าของเว็บไซต์", "已存在使用此 Google 邮箱的账号。请用密码登录，然后在网站设置中绑定 Google。", "已存在使用此 Google 信箱的帳號。請用密碼登入，然後在網站設定中綁定 Google。" } },
		{ GOOGLE_BLOCKED, new string[6] { "This account is banned.", "Аккаунт заблокирован.", "Akun ini diblokir.", "บัญชีนี้ถูกระงับ", "该账号已被封禁。", "該帳號已被封鎖。" } },
		{ GOOGLE_DISABLED, new string[6] { "{0} login is turned off right now.", "Вход через {0} сейчас отключён.", "Masuk dengan {0} sedang dinonaktifkan.", "ปิดการเข้าสู่ระบบด้วย {0} ชั่วคราว", "{0} 登录暂时关闭。", "{0} 登入暫時關閉。" } },
		{ GOOGLE_NETWORK, new string[6] { "No connection to the login server. Check the internet and try again.", "Нет связи с сервером входа. Проверьте интернет и попробуйте ещё раз.", "Tidak ada koneksi ke server masuk. Periksa internet dan coba lagi.", "เชื่อมต่อเซิร์ฟเวอร์เข้าสู่ระบบไม่ได้ ตรวจสอบอินเทอร์เน็ตแล้วลองอีกครั้ง", "无法连接登录服务器，请检查网络后重试。", "無法連線登入伺服器，請檢查網路後重試。" } },
		{ LOGIN_VIA, new string[6] { "Login via: {0}", "Способ входа: {0}", "Masuk melalui: {0}", "เข้าสู่ระบบด้วย: {0}", "登录方式：{0}", "登入方式：{0}" } },
		{ METHOD_PASSWORD, new string[6] { "password", "пароль", "kata sandi", "รหัสผ่าน", "密码", "密碼" } },
		{ AUTO_LOGIN_RUNNING, new string[6] { "Auto login...", "Автовход...", "Masuk otomatis...", "กำลังเข้าสู่ระบบอัตโนมัติ...", "自动登录中...", "自動登入中..." } },
	};

	public static string Get(string key)
	{
		string[] values;
		if (!sTexts.TryGetValue(key, out values))
		{
			return key;
		}
		int index = GetLanguageIndex();
		string text = values[index];
		if (string.IsNullOrEmpty(text))
		{
			text = values[0];
		}
		return text;
	}

	public static string Format(string key, object arg)
	{
		return string.Format(Get(key), arg);
	}

	public static string Format(string key, object arg0, object arg1)
	{
		return string.Format(Get(key), arg0, arg1);
	}

	// Short language name for the label under the "switch" icon (full names like "Bahasa Indonesia" don't fit).
	public static string GetShortLanguageName(LANGUAGE lan)
	{
		switch (lan)
		{
		case LANGUAGE.en:
			return "English";
		case LANGUAGE.ru:
			return "Русский";
		case LANGUAGE.id:
			return "Indonesia";
		case LANGUAGE.th:
			return "ภาษาไทย";
		case LANGUAGE.zhcn:
			return "简体中文";
		case LANGUAGE.zhtw:
			return "繁體中文";
		default:
			return UELanguage.Get().GetLanguageName(lan);
		}
	}

	private static int GetLanguageIndex()
	{
		switch (UELanguage.Get().GetCurLanguage())
		{
		case LANGUAGE.ru:
			return 1;
		case LANGUAGE.id:
			return 2;
		case LANGUAGE.th:
			return 3;
		case LANGUAGE.zhcn:
			return 4;
		case LANGUAGE.zhtw:
			return 5;
		default:
			return 0;
		}
	}
}
