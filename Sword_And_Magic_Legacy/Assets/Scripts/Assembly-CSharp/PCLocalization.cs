using System.Collections.Generic;
using UnityEngine;

public static class PCLocalization
{
	private static readonly Dictionary<string, string> s_dict = new Dictionary<string, string>()
	{
		// --- Tab Name ---
		{ "SETTING_PC_CONTROLS_ru", "Управление ПК" },
		{ "SETTING_PC_CONTROLS_en", "PC Controls" },
		{ "SETTING_PC_CONTROLS_th", "การควบคุม PC" },
		{ "SETTING_PC_CONTROLS_id", "Kontrol PC" },
		{ "SETTING_PC_CONTROLS_zhcn", "电脑操作" },
		{ "SETTING_PC_CONTROLS_zhtw", "電腦操作" },

		// --- Header Title ---
		{ "PC_SETTINGS_TITLE_ru", "НАСТРОЙКИ УПРАВЛЕНИЯ ПК" },
		{ "PC_SETTINGS_TITLE_en", "PC CONTROL SETTINGS" },
		{ "PC_SETTINGS_TITLE_th", "การตั้งค่าการควบคุม PC" },
		{ "PC_SETTINGS_TITLE_id", "PENGATURAN KONTROL PC" },
		{ "PC_SETTINGS_TITLE_zhcn", "电脑键位设置" },
		{ "PC_SETTINGS_TITLE_zhtw", "電腦鍵位設置" },

		// --- Camera Mode ---
		{ "PC_CAM_MODE_ru", "Режим обзора:" },
		{ "PC_CAM_MODE_en", "Camera Mode:" },
		{ "PC_CAM_MODE_th", "โหมดกล้อง:" },
		{ "PC_CAM_MODE_id", "Mode Kamera:" },
		{ "PC_CAM_MODE_zhcn", "镜头模式:" },
		{ "PC_CAM_MODE_zhtw", "鏡頭模式:" },

		{ "PC_MODE_MMO_ru", "Классический MMO (ПКМ)" },
		{ "PC_MODE_MMO_en", "Classic MMO (Hold RMB)" },
		{ "PC_MODE_MMO_th", "คลาสสิก MMO (คลิกขวา)" },
		{ "PC_MODE_MMO_id", "Klasik MMO (Tahan RMB)" },
		{ "PC_MODE_MMO_zhcn", "经典MMO (按住右键)" },
		{ "PC_MODE_MMO_zhtw", "經典MMO (按住右鍵)" },

		{ "PC_MODE_ACTION_ru", "Action (~ автообзор)" },
		{ "PC_MODE_ACTION_en", "Action (~ Auto Look)" },
		{ "PC_MODE_ACTION_th", "แอคชั่น (~ หมุนอิสระ)" },
		{ "PC_MODE_ACTION_id", "Aksi (~ Rotasi Bebas)" },
		{ "PC_MODE_ACTION_zhcn", "动作模式 (~ 自由视角)" },
		{ "PC_MODE_ACTION_zhtw", "動作模式 (~ 自由視角)" },

		// --- Sensitivity & Invert ---
		{ "PC_SENS_X_ru", "Чувствительность X:" },
		{ "PC_SENS_X_en", "Sensitivity X:" },
		{ "PC_SENS_X_th", "ความไวแกน X:" },
		{ "PC_SENS_X_id", "Sensitivitas X:" },
		{ "PC_SENS_X_zhcn", "X轴灵敏度:" },
		{ "PC_SENS_X_zhtw", "X軸靈敏度:" },

		{ "PC_SENS_Y_ru", "Чувствительность Y:" },
		{ "PC_SENS_Y_en", "Sensitivity Y:" },
		{ "PC_SENS_Y_th", "ความไวแกน Y:" },
		{ "PC_SENS_Y_id", "Sensitivitas Y:" },
		{ "PC_SENS_Y_zhcn", "Y轴灵敏度:" },
		{ "PC_SENS_Y_zhtw", "Y軸靈敏度:" },

		{ "PC_INVERT_Y_ru", "Инверсия Y:" },
		{ "PC_INVERT_Y_en", "Invert Y:" },
		{ "PC_INVERT_Y_th", "กลับแกน Y:" },
		{ "PC_INVERT_Y_id", "Inversi Y:" },
		{ "PC_INVERT_Y_zhcn", "反转Y轴:" },
		{ "PC_INVERT_Y_zhtw", "反轉Y軸:" },

		{ "PC_ON_ru", "Вкл" },
		{ "PC_ON_en", "On" },
		{ "PC_ON_th", "เปิด" },
		{ "PC_ON_id", "Aktif" },
		{ "PC_ON_zhcn", "开" },
		{ "PC_ON_zhtw", "開" },

		{ "PC_OFF_ru", "Выкл" },
		{ "PC_OFF_en", "Off" },
		{ "PC_OFF_th", "ปิด" },
		{ "PC_OFF_id", "Nonaktif" },
		{ "PC_OFF_zhcn", "关" },
		{ "PC_OFF_zhtw", "關" },

		// --- UI & Touch Controls ---
		{ "PC_SHOW_KEY_HINTS_ru", "Подсказки клавиш:" },
		{ "PC_SHOW_KEY_HINTS_en", "Key Hints:" },
		{ "PC_SHOW_KEY_HINTS_th", "คำแนะนำปุ่มกด:" },
		{ "PC_SHOW_KEY_HINTS_id", "Petunjuk Tombol:" },
		{ "PC_SHOW_KEY_HINTS_zhcn", "按键提示:" },
		{ "PC_SHOW_KEY_HINTS_zhtw", "按鍵提示:" },

		{ "PC_TOUCH_CONTROLS_ru", "Интерфейс боя:" },
		{ "PC_TOUCH_CONTROLS_en", "Combat HUD:" },
		{ "PC_TOUCH_CONTROLS_th", "อินเทอร์เฟซ:" },
		{ "PC_TOUCH_CONTROLS_id", "Antarmuka HUD:" },
		{ "PC_TOUCH_CONTROLS_zhcn", "操作界面:" },
		{ "PC_TOUCH_CONTROLS_zhtw", "操作介面:" },

		{ "PC_TOUCH_VISIBLE_ru", "Сенсорный (Моб)" },
		{ "PC_TOUCH_VISIBLE_en", "Mobile Touch" },
		{ "PC_TOUCH_VISIBLE_th", "สัมผัส (มือถือ)" },
		{ "PC_TOUCH_VISIBLE_id", "Sentuh (Mobile)" },
		{ "PC_TOUCH_VISIBLE_zhcn", "触屏按键" },
		{ "PC_TOUCH_VISIBLE_zhtw", "觸控按鍵" },

		{ "PC_TOUCH_HIDDEN_ru", "Панель ПК" },
		{ "PC_TOUCH_HIDDEN_en", "PC Action Bar" },
		{ "PC_TOUCH_HIDDEN_th", "แถบสกิล PC" },
		{ "PC_TOUCH_HIDDEN_id", "Bar Aksi PC" },
		{ "PC_TOUCH_HIDDEN_zhcn", "PC横排技能条" },
		{ "PC_TOUCH_HIDDEN_zhtw", "PC橫排技能條" },

		// --- Key Bindings Header ---
		{ "PC_KEYBINDINGS_HEADER_ru", "Назначение клавиш:" },
		{ "PC_KEYBINDINGS_HEADER_en", "Key Bindings:" },
		{ "PC_KEYBINDINGS_HEADER_th", "กำหนดปุ่มกด:" },
		{ "PC_KEYBINDINGS_HEADER_id", "Pengaturan Tombol:" },
		{ "PC_KEYBINDINGS_HEADER_zhcn", "按键配置:" },
		{ "PC_KEYBINDINGS_HEADER_zhtw", "按鍵配置:" },

		// --- Actions ---
		{ "PC_ACTION_ATTACK_ru", "Основная атака" },
		{ "PC_ACTION_ATTACK_en", "Normal Attack" },
		{ "PC_ACTION_ATTACK_th", "โจมตีปกติ" },
		{ "PC_ACTION_ATTACK_id", "Serangan Dasar" },
		{ "PC_ACTION_ATTACK_zhcn", "普通攻击" },
		{ "PC_ACTION_ATTACK_zhtw", "普通攻擊" },

		{ "PC_ACTION_SKILL1_ru", "Навык 1" },
		{ "PC_ACTION_SKILL1_en", "Skill 1" },
		{ "PC_ACTION_SKILL1_th", "สกิล 1" },
		{ "PC_ACTION_SKILL1_id", "Keahlian 1" },
		{ "PC_ACTION_SKILL1_zhcn", "技能 1" },
		{ "PC_ACTION_SKILL1_zhtw", "技能 1" },

		{ "PC_ACTION_SKILL2_ru", "Навык 2" },
		{ "PC_ACTION_SKILL2_en", "Skill 2" },
		{ "PC_ACTION_SKILL2_th", "สกิล 2" },
		{ "PC_ACTION_SKILL2_id", "Keahlian 2" },
		{ "PC_ACTION_SKILL2_zhcn", "技能 2" },
		{ "PC_ACTION_SKILL2_zhtw", "技能 2" },

		{ "PC_ACTION_SKILL3_ru", "Навык 3" },
		{ "PC_ACTION_SKILL3_en", "Skill 3" },
		{ "PC_ACTION_SKILL3_th", "สกิล 3" },
		{ "PC_ACTION_SKILL3_id", "Keahlian 3" },
		{ "PC_ACTION_SKILL3_zhcn", "技能 3" },
		{ "PC_ACTION_SKILL3_zhtw", "技能 3" },

		{ "PC_ACTION_SKILL4_ru", "Навык 4" },
		{ "PC_ACTION_SKILL4_en", "Skill 4" },
		{ "PC_ACTION_SKILL4_th", "สกิล 4" },
		{ "PC_ACTION_SKILL4_id", "Keahlian 4" },
		{ "PC_ACTION_SKILL4_zhcn", "技能 4" },
		{ "PC_ACTION_SKILL4_zhtw", "技能 4" },

		{ "PC_ACTION_SERVANT_ru", "Спутник / Питомец" },
		{ "PC_ACTION_SERVANT_en", "Servant / Pet" },
		{ "PC_ACTION_SERVANT_th", "ภูตรับใช้" },
		{ "PC_ACTION_SERVANT_id", "Pelayan / Pet" },
		{ "PC_ACTION_SERVANT_zhcn", "随从技能" },
		{ "PC_ACTION_SERVANT_zhtw", "隨從技能" },

		{ "PC_ACTION_MOUNT_ru", "Сесть на скакуна" },
		{ "PC_ACTION_MOUNT_en", "Mount / Dismount" },
		{ "PC_ACTION_MOUNT_th", "ขี่สัตว์พาหนะ" },
		{ "PC_ACTION_MOUNT_id", "Naik Tunggangan" },
		{ "PC_ACTION_MOUNT_zhcn", "上下坐骑" },
		{ "PC_ACTION_MOUNT_zhtw", "上下坐騎" },

		{ "PC_ACTION_TARGET_ru", "Смена цели" },
		{ "PC_ACTION_TARGET_en", "Switch Target" },
		{ "PC_ACTION_TARGET_th", "เปลี่ยนเป้าหมาย" },
		{ "PC_ACTION_TARGET_id", "Ganti Target" },
		{ "PC_ACTION_TARGET_zhcn", "切换目标" },
		{ "PC_ACTION_TARGET_zhtw", "切換目標" },

		{ "PC_ACTION_AUTOFIGHT_ru", "Автобой" },
		{ "PC_ACTION_AUTOFIGHT_en", "Auto Combat" },
		{ "PC_ACTION_AUTOFIGHT_th", "ต่อสู้อัตโนมัติ" },
		{ "PC_ACTION_AUTOFIGHT_id", "Pertarungan Auto" },
		{ "PC_ACTION_AUTOFIGHT_zhcn", "自动战斗" },
		{ "PC_ACTION_AUTOFIGHT_zhtw", "自動戰鬥" },

		{ "PC_ACTION_BAG_ru", "Инвентарь (Сумка)" },
		{ "PC_ACTION_BAG_en", "Inventory / Bag" },
		{ "PC_ACTION_BAG_th", "กระเป๋า" },
		{ "PC_ACTION_BAG_id", "Tas / Inventaris" },
		{ "PC_ACTION_BAG_zhcn", "背包" },
		{ "PC_ACTION_BAG_zhtw", "背包" },

		{ "PC_ACTION_MAP_ru", "Карта мира" },
		{ "PC_ACTION_MAP_en", "World Map" },
		{ "PC_ACTION_MAP_th", "แผนที่โลก" },
		{ "PC_ACTION_MAP_id", "Peta Dunia" },
		{ "PC_ACTION_MAP_zhcn", "世界地图" },
		{ "PC_ACTION_MAP_zhtw", "世界地圖" },

		{ "PC_ACTION_ACTIONTOGGLE_ru", "Перекл. Action Cam" },
		{ "PC_ACTION_ACTIONTOGGLE_en", "Toggle Action Cam" },
		{ "PC_ACTION_ACTIONTOGGLE_th", "สลับกล้อง Action" },
		{ "PC_ACTION_ACTIONTOGGLE_id", "Ganti Kamera Aksi" },
		{ "PC_ACTION_ACTIONTOGGLE_zhcn", "切换动作镜头" },
		{ "PC_ACTION_ACTIONTOGGLE_zhtw", "切換動作鏡頭" },

		{ "PC_ACTION_QUEST_ru", "Квест (автобег)" },
		{ "PC_ACTION_QUEST_en", "Quest (auto-run)" },
		{ "PC_ACTION_QUEST_th", "เควส (วิ่งอัตโนมัติ)" },
		{ "PC_ACTION_QUEST_id", "Misi (lari otomatis)" },
		{ "PC_ACTION_QUEST_zhcn", "任务（自动寻路）" },
		{ "PC_ACTION_QUEST_zhtw", "任務（自動尋路）" },

		{ "PC_ACTION_VOICE_ru", "Голос. сообщ. (удерж.)" },
		{ "PC_ACTION_VOICE_en", "Voice msg (hold)" },
		{ "PC_ACTION_VOICE_th", "ข้อความเสียง (กดค้าง)" },
		{ "PC_ACTION_VOICE_id", "Pesan suara (tahan)" },
		{ "PC_ACTION_VOICE_zhcn", "语音消息（按住）" },
		{ "PC_ACTION_VOICE_zhtw", "語音訊息（按住）" },

		// --- Tutorial (DlgGuidMoving), {0} = key names ---
		{ "PC_GUIDE_MOVE_ru", "Передвигайтесь клавишами {0}" },
		{ "PC_GUIDE_MOVE_en", "Move with the {0} keys" },
		{ "PC_GUIDE_MOVE_th", "เคลื่อนที่ด้วยปุ่ม {0}" },
		{ "PC_GUIDE_MOVE_id", "Bergerak dengan tombol {0}" },
		{ "PC_GUIDE_MOVE_zhcn", "使用 {0} 键移动" },
		{ "PC_GUIDE_MOVE_zhtw", "使用 {0} 鍵移動" },

		{ "PC_GUIDE_ATTACK_ru", "Нажмите {0}, чтобы атаковать" },
		{ "PC_GUIDE_ATTACK_en", "Press {0} to attack" },
		{ "PC_GUIDE_ATTACK_th", "กด {0} เพื่อโจมตี" },
		{ "PC_GUIDE_ATTACK_id", "Tekan {0} untuk menyerang" },
		{ "PC_GUIDE_ATTACK_zhcn", "按 {0} 进行攻击" },
		{ "PC_GUIDE_ATTACK_zhtw", "按 {0} 進行攻擊" },

		{ "SERVANT_SLOTS_EDIT_ru", "Изм." },
		{ "SERVANT_SLOTS_EDIT_en", "Edit" },
		{ "SERVANT_SLOTS_EDIT_th", "แก้ไข" },
		{ "SERVANT_SLOTS_EDIT_id", "Ubah" },
		{ "SERVANT_SLOTS_EDIT_zhcn", "编辑" },
		{ "SERVANT_SLOTS_EDIT_zhtw", "編輯" },

		{ "SERVANT_SLOTS_DONE_ru", "Готово" },
		{ "SERVANT_SLOTS_DONE_en", "Done" },
		{ "SERVANT_SLOTS_DONE_th", "เสร็จ" },
		{ "SERVANT_SLOTS_DONE_id", "Selesai" },
		{ "SERVANT_SLOTS_DONE_zhcn", "完成" },
		{ "SERVANT_SLOTS_DONE_zhtw", "完成" },

		{ "SERVANT_SLOTS_EDIT_HINT_ru", "Изменение: нажмите на слот" },
		{ "SERVANT_SLOTS_EDIT_HINT_en", "Editing: tap a slot" },
		{ "SERVANT_SLOTS_EDIT_HINT_th", "แก้ไข: แตะที่ช่อง" },
		{ "SERVANT_SLOTS_EDIT_HINT_id", "Mengubah: ketuk slot" },
		{ "SERVANT_SLOTS_EDIT_HINT_zhcn", "编辑中：点击槽位" },
		{ "SERVANT_SLOTS_EDIT_HINT_zhtw", "編輯中：點擊槽位" },

		{ "SERVANT_SLOTS_NONE_ru", "Нет открытых спутников" },
		{ "SERVANT_SLOTS_NONE_en", "No unlocked companions" },
		{ "SERVANT_SLOTS_NONE_th", "ยังไม่มีผู้ติดตามที่ปลดล็อก" },
		{ "SERVANT_SLOTS_NONE_id", "Belum ada pendamping" },
		{ "SERVANT_SLOTS_NONE_zhcn", "没有已解锁的伙伴" },
		{ "SERVANT_SLOTS_NONE_zhtw", "沒有已解鎖的夥伴" },

		// --- Target list (hold the target-switch button) ---
		{ "TARGET_LIST_TITLE_ru", "Цели рядом" },
		{ "TARGET_LIST_TITLE_en", "Nearby targets" },
		{ "TARGET_LIST_TITLE_th", "เป้าหมายใกล้เคียง" },
		{ "TARGET_LIST_TITLE_id", "Target di sekitar" },
		{ "TARGET_LIST_TITLE_zhcn", "附近目标" },
		{ "TARGET_LIST_TITLE_zhtw", "附近目標" },

		{ "TARGET_LIST_ALL_ru", "Все" },
		{ "TARGET_LIST_ALL_en", "All" },
		{ "TARGET_LIST_ALL_th", "ทั้งหมด" },
		{ "TARGET_LIST_ALL_id", "Semua" },
		{ "TARGET_LIST_ALL_zhcn", "全部" },
		{ "TARGET_LIST_ALL_zhtw", "全部" },

		{ "TARGET_LIST_PLAYERS_ru", "Игроки" },
		{ "TARGET_LIST_PLAYERS_en", "Players" },
		{ "TARGET_LIST_PLAYERS_th", "ผู้เล่น" },
		{ "TARGET_LIST_PLAYERS_id", "Pemain" },
		{ "TARGET_LIST_PLAYERS_zhcn", "玩家" },
		{ "TARGET_LIST_PLAYERS_zhtw", "玩家" },

		{ "TARGET_LIST_MONSTERS_ru", "Монстры" },
		{ "TARGET_LIST_MONSTERS_en", "Monsters" },
		{ "TARGET_LIST_MONSTERS_th", "มอนสเตอร์" },
		{ "TARGET_LIST_MONSTERS_id", "Monster" },
		{ "TARGET_LIST_MONSTERS_zhcn", "怪物" },
		{ "TARGET_LIST_MONSTERS_zhtw", "怪物" },

		{ "TARGET_LIST_EMPTY_ru", "Рядом нет целей" },
		{ "TARGET_LIST_EMPTY_en", "No targets nearby" },
		{ "TARGET_LIST_EMPTY_th", "ไม่มีเป้าหมายใกล้เคียง" },
		{ "TARGET_LIST_EMPTY_id", "Tidak ada target di sekitar" },
		{ "TARGET_LIST_EMPTY_zhcn", "附近没有目标" },
		{ "TARGET_LIST_EMPTY_zhtw", "附近沒有目標" },

		// --- Bottom Buttons ---
		{ "PC_BTN_RESET_ru", "По умолчанию" },
		{ "PC_BTN_RESET_en", "Reset Defaults" },
		{ "PC_BTN_RESET_th", "คืนค่าเริ่มต้น" },
		{ "PC_BTN_RESET_id", "Reset Default" },
		{ "PC_BTN_RESET_zhcn", "恢复默认" },
		{ "PC_BTN_RESET_zhtw", "恢復預設" },

		{ "PC_BTN_SAVE_ru", "Сохранить" },
		{ "PC_BTN_SAVE_en", "Save Settings" },
		{ "PC_BTN_SAVE_th", "บันทึกการตั้งค่า" },
		{ "PC_BTN_SAVE_id", "Simpan Pengaturan" },
		{ "PC_BTN_SAVE_zhcn", "保存设置" },
		{ "PC_BTN_SAVE_zhtw", "保存設定" },

		{ "PC_PRESS_KEY_ru", "Нажмите клавишу..." },
		{ "PC_PRESS_KEY_en", "Press a key..." },
		{ "PC_PRESS_KEY_th", "กดปุ่มใดๆ..." },
		{ "PC_PRESS_KEY_id", "Tekan tombol..." },
		{ "PC_PRESS_KEY_zhcn", "请按下按键..." },
		{ "PC_PRESS_KEY_zhtw", "請按下按鍵..." },

		{ "PC_SETTINGS_SAVED_ru", "Настройки ПК успешно сохранены!" },
		{ "PC_SETTINGS_SAVED_en", "PC settings saved successfully!" },
		{ "PC_SETTINGS_SAVED_th", "บันทึกการตั้งค่า PC สำเร็จ!" },
		{ "PC_SETTINGS_SAVED_id", "Pengaturan PC berhasil disimpan!" },
		{ "PC_SETTINGS_SAVED_zhcn", "电脑设置已保存！" },
		{ "PC_SETTINGS_SAVED_zhtw", "電腦設定已保存！" },

		// --- Extra settings tab (Sound & FPS) ---
		{ "SETTING_EXTRA_ru", "Звук и графика" },
		{ "SETTING_EXTRA_en", "Sound & Graphics" },
		{ "SETTING_EXTRA_th", "เสียงและ FPS" },
		{ "SETTING_EXTRA_id", "Suara & FPS" },
		{ "SETTING_EXTRA_zhcn", "声音与帧率" },
		{ "SETTING_EXTRA_zhtw", "聲音與幀率" },

		{ "EXTRA_SETTINGS_TITLE_ru", "НАСТРОЙКИ ЗВУКА И ЧАСТОТЫ КАДРОВ" },
		{ "EXTRA_SETTINGS_TITLE_en", "SOUND & FRAME RATE SETTINGS" },
		{ "EXTRA_SETTINGS_TITLE_th", "ตั้งค่าเสียงและอัตราเฟรม" },
		{ "EXTRA_SETTINGS_TITLE_id", "PENGATURAN SUARA & FRAME RATE" },
		{ "EXTRA_SETTINGS_TITLE_zhcn", "声音与帧率设置" },
		{ "EXTRA_SETTINGS_TITLE_zhtw", "聲音與幀率設置" },

		{ "EXTRA_FPS_ru", "Частота кадров:" },
		{ "EXTRA_FPS_en", "Frame rate:" },
		{ "EXTRA_FPS_th", "อัตราเฟรม:" },
		{ "EXTRA_FPS_id", "Frame rate:" },
		{ "EXTRA_FPS_zhcn", "帧率:" },
		{ "EXTRA_FPS_zhtw", "幀率:" },

		{ "EXTRA_FPS_UNLIMITED_ru", "Без ограничений" },
		{ "EXTRA_FPS_UNLIMITED_en", "Unlimited" },
		{ "EXTRA_FPS_UNLIMITED_th", "ไม่จำกัด" },
		{ "EXTRA_FPS_UNLIMITED_id", "Tanpa batas" },
		{ "EXTRA_FPS_UNLIMITED_zhcn", "不限制" },
		{ "EXTRA_FPS_UNLIMITED_zhtw", "不限制" },

		{ "EXTRA_MUSIC_VOLUME_ru", "Музыка:" },
		{ "EXTRA_MUSIC_VOLUME_en", "Music:" },
		{ "EXTRA_MUSIC_VOLUME_th", "เพลง:" },
		{ "EXTRA_MUSIC_VOLUME_id", "Musik:" },
		{ "EXTRA_MUSIC_VOLUME_zhcn", "音乐:" },
		{ "EXTRA_MUSIC_VOLUME_zhtw", "音樂:" },

		{ "EXTRA_VOICE_VOLUME_ru", "Голосовой чат:" },
		{ "EXTRA_VOICE_VOLUME_en", "Voice chat:" },
		{ "EXTRA_VOICE_VOLUME_th", "แชทเสียง:" },
		{ "EXTRA_VOICE_VOLUME_id", "Obrolan suara:" },
		{ "EXTRA_VOICE_VOLUME_zhcn", "语音聊天:" },
		{ "EXTRA_VOICE_VOLUME_zhtw", "語音聊天:" },

		{ "EXTRA_SOUND_VOLUME_ru", "Звуки:" },
		{ "EXTRA_SOUND_VOLUME_en", "Sound effects:" },
		{ "EXTRA_SOUND_VOLUME_th", "เสียงเอฟเฟกต์:" },
		{ "EXTRA_SOUND_VOLUME_id", "Efek suara:" },
		{ "EXTRA_SOUND_VOLUME_zhcn", "音效:" },
		{ "EXTRA_SOUND_VOLUME_zhtw", "音效:" },

		{ "EXTRA_ROSES_ru", "Эффект падающих роз при получении цветов:" },
		{ "EXTRA_ROSES_en", "Falling roses effect when receiving flowers:" },
		{ "EXTRA_ROSES_th", "เอฟเฟกต์กุหลาบร่วงเมื่อได้รับดอกไม้:" },
		{ "EXTRA_ROSES_id", "Efek mawar jatuh saat menerima bunga:" },
		{ "EXTRA_ROSES_zhcn", "收到鲜花时的玫瑰飘落特效:" },
		{ "EXTRA_ROSES_zhtw", "收到鮮花時的玫瑰飄落特效:" },

		{ "EXTRA_ROSES_ON_ru", "Включен" },
		{ "EXTRA_ROSES_ON_en", "Enabled" },
		{ "EXTRA_ROSES_ON_th", "เปิด" },
		{ "EXTRA_ROSES_ON_id", "Aktif" },
		{ "EXTRA_ROSES_ON_zhcn", "开启" },
		{ "EXTRA_ROSES_ON_zhtw", "開啟" },

		{ "EXTRA_ROSES_OFF_ru", "Выключен" },
		{ "EXTRA_ROSES_OFF_en", "Disabled" },
		{ "EXTRA_ROSES_OFF_th", "ปิด" },
		{ "EXTRA_ROSES_OFF_id", "Nonaktif" },
		{ "EXTRA_ROSES_OFF_zhcn", "关闭" },
		{ "EXTRA_ROSES_OFF_zhtw", "關閉" },

		{ "EXTRA_PAGE_SOUND_ru", "Звук и FPS" },
		{ "EXTRA_PAGE_SOUND_en", "Sound & FPS" },
		{ "EXTRA_PAGE_SOUND_th", "เสียงและ FPS" },
		{ "EXTRA_PAGE_SOUND_id", "Suara & FPS" },
		{ "EXTRA_PAGE_SOUND_zhcn", "声音与帧率" },
		{ "EXTRA_PAGE_SOUND_zhtw", "聲音與幀率" },

		{ "EXTRA_PAGE_GRAPHICS_ru", "Графика и интерфейс" },
		{ "EXTRA_PAGE_GRAPHICS_en", "Graphics & UI" },
		{ "EXTRA_PAGE_GRAPHICS_th", "กราฟิกและ UI" },
		{ "EXTRA_PAGE_GRAPHICS_id", "Grafis & UI" },
		{ "EXTRA_PAGE_GRAPHICS_zhcn", "画面与界面" },
		{ "EXTRA_PAGE_GRAPHICS_zhtw", "畫面與介面" },

		{ "EXTRA_ROSES_SHORT_ru", "Падающие розы:" },
		{ "EXTRA_ROSES_SHORT_en", "Falling roses:" },
		{ "EXTRA_ROSES_SHORT_th", "กุหลาบร่วง:" },
		{ "EXTRA_ROSES_SHORT_id", "Mawar jatuh:" },
		{ "EXTRA_ROSES_SHORT_zhcn", "玫瑰飘落:" },
		{ "EXTRA_ROSES_SHORT_zhtw", "玫瑰飄落:" },

		{ "EXTRA_BG_SOUND_ru", "Звук в фоне:" },
		{ "EXTRA_BG_SOUND_en", "Sound in background:" },
		{ "EXTRA_BG_SOUND_th", "เสียงเมื่อย่อเกม:" },
		{ "EXTRA_BG_SOUND_id", "Suara di latar:" },
		{ "EXTRA_BG_SOUND_zhcn", "后台声音:" },
		{ "EXTRA_BG_SOUND_zhtw", "背景聲音:" },

		{ "EXTRA_BG_FPS_ru", "FPS в фоне:" },
		{ "EXTRA_BG_FPS_en", "Background FPS:" },
		{ "EXTRA_BG_FPS_th", "FPS เมื่อย่อเกม:" },
		{ "EXTRA_BG_FPS_id", "FPS di latar:" },
		{ "EXTRA_BG_FPS_zhcn", "后台帧率:" },
		{ "EXTRA_BG_FPS_zhtw", "背景幀率:" },

		{ "EXTRA_NO_LIMIT_ru", "Нет" },
		{ "EXTRA_NO_LIMIT_en", "Off" },
		{ "EXTRA_NO_LIMIT_th", "ปิด" },
		{ "EXTRA_NO_LIMIT_id", "Mati" },
		{ "EXTRA_NO_LIMIT_zhcn", "不限" },
		{ "EXTRA_NO_LIMIT_zhtw", "不限" },

		{ "EXTRA_SCREEN_MODE_ru", "Режим экрана:" },
		{ "EXTRA_SCREEN_MODE_en", "Screen mode:" },
		{ "EXTRA_SCREEN_MODE_th", "โหมดหน้าจอ:" },
		{ "EXTRA_SCREEN_MODE_id", "Mode layar:" },
		{ "EXTRA_SCREEN_MODE_zhcn", "屏幕模式:" },
		{ "EXTRA_SCREEN_MODE_zhtw", "螢幕模式:" },

		{ "EXTRA_SCREEN_WINDOW_ru", "Окно" },
		{ "EXTRA_SCREEN_WINDOW_en", "Windowed" },
		{ "EXTRA_SCREEN_WINDOW_th", "หน้าต่าง" },
		{ "EXTRA_SCREEN_WINDOW_id", "Jendela" },
		{ "EXTRA_SCREEN_WINDOW_zhcn", "窗口" },
		{ "EXTRA_SCREEN_WINDOW_zhtw", "視窗" },

		{ "EXTRA_SCREEN_BORDERLESS_ru", "Без рамки" },
		{ "EXTRA_SCREEN_BORDERLESS_en", "Borderless" },
		{ "EXTRA_SCREEN_BORDERLESS_th", "ไร้ขอบ" },
		{ "EXTRA_SCREEN_BORDERLESS_id", "Tanpa bingkai" },
		{ "EXTRA_SCREEN_BORDERLESS_zhcn", "无边框" },
		{ "EXTRA_SCREEN_BORDERLESS_zhtw", "無邊框" },

		{ "EXTRA_SCREEN_FULL_ru", "Полный экран" },
		{ "EXTRA_SCREEN_FULL_en", "Fullscreen" },
		{ "EXTRA_SCREEN_FULL_th", "เต็มจอ" },
		{ "EXTRA_SCREEN_FULL_id", "Layar penuh" },
		{ "EXTRA_SCREEN_FULL_zhcn", "全屏" },
		{ "EXTRA_SCREEN_FULL_zhtw", "全螢幕" },

		{ "EXTRA_RESOLUTION_ru", "Разрешение:" },
		{ "EXTRA_RESOLUTION_en", "Resolution:" },
		{ "EXTRA_RESOLUTION_th", "ความละเอียด:" },
		{ "EXTRA_RESOLUTION_id", "Resolusi:" },
		{ "EXTRA_RESOLUTION_zhcn", "分辨率:" },
		{ "EXTRA_RESOLUTION_zhtw", "解析度:" },

		{ "EXTRA_UI_SCALE_ru", "Масштаб интерфейса:" },
		{ "EXTRA_UI_SCALE_en", "UI scale:" },
		{ "EXTRA_UI_SCALE_th", "ขนาด UI:" },
		{ "EXTRA_UI_SCALE_id", "Skala UI:" },
		{ "EXTRA_UI_SCALE_zhcn", "界面缩放:" },
		{ "EXTRA_UI_SCALE_zhtw", "介面縮放:" },

		{ "EXTRA_RESTART_HINT_ru", "Масштаб интерфейса применится после перезапуска игры" },
		{ "EXTRA_RESTART_HINT_en", "UI scale will apply after restarting the game" },
		{ "EXTRA_RESTART_HINT_th", "ขนาด UI จะมีผลหลังรีสตาร์ทเกม" },
		{ "EXTRA_RESTART_HINT_id", "Skala UI berlaku setelah game dimulai ulang" },
		{ "EXTRA_RESTART_HINT_zhcn", "界面缩放将在重启游戏后生效" },
		{ "EXTRA_RESTART_HINT_zhtw", "介面縮放將在重啟遊戲後生效" },

		{ "EXTRA_SHOW_STATS_ru", "Показ FPS и пинга:" },
		{ "EXTRA_SHOW_STATS_en", "Show FPS & ping:" },
		{ "EXTRA_SHOW_STATS_th", "แสดง FPS และปิง:" },
		{ "EXTRA_SHOW_STATS_id", "Tampilkan FPS & ping:" },
		{ "EXTRA_SHOW_STATS_zhcn", "显示帧率和延迟:" },
		{ "EXTRA_SHOW_STATS_zhtw", "顯示幀率和延遲:" },

		{ "EXTRA_AUTO_ru", "Авто" },
		{ "EXTRA_AUTO_en", "Auto" },
		{ "EXTRA_AUTO_th", "อัตโนมัติ" },
		{ "EXTRA_AUTO_id", "Auto" },
		{ "EXTRA_AUTO_zhcn", "自动" },
		{ "EXTRA_AUTO_zhtw", "自動" },

		{ "EXTRA_PLAYERS_SHOWN_ru", "Игроков рядом:" },
		{ "EXTRA_PLAYERS_SHOWN_en", "Players shown:" },
		{ "EXTRA_PLAYERS_SHOWN_th", "ผู้เล่นที่แสดง:" },
		{ "EXTRA_PLAYERS_SHOWN_id", "Pemain tampil:" },
		{ "EXTRA_PLAYERS_SHOWN_zhcn", "显示玩家数:" },
		{ "EXTRA_PLAYERS_SHOWN_zhtw", "顯示玩家數:" },

		{ "EXTRA_OTHER_EFFECTS_ru", "Эффекты других:" },
		{ "EXTRA_OTHER_EFFECTS_en", "Others' effects:" },
		{ "EXTRA_OTHER_EFFECTS_th", "เอฟเฟกต์ผู้อื่น:" },
		{ "EXTRA_OTHER_EFFECTS_id", "Efek pemain lain:" },
		{ "EXTRA_OTHER_EFFECTS_zhcn", "他人技能特效:" },
		{ "EXTRA_OTHER_EFFECTS_zhtw", "他人技能特效:" },

		{ "EXTRA_OTHER_NAMES_ru", "Имена других:" },
		{ "EXTRA_OTHER_NAMES_en", "Others' names:" },
		{ "EXTRA_OTHER_NAMES_th", "ชื่อผู้อื่น:" },
		{ "EXTRA_OTHER_NAMES_id", "Nama pemain lain:" },
		{ "EXTRA_OTHER_NAMES_zhcn", "他人名字称号:" },
		{ "EXTRA_OTHER_NAMES_zhtw", "他人名字稱號:" },

		{ "EXTRA_OWN_NAMES_ru", "Своё имя и титул:" },
		{ "EXTRA_OWN_NAMES_en", "Own name & title:" },
		{ "EXTRA_OWN_NAMES_th", "ชื่อของตัวเอง:" },
		{ "EXTRA_OWN_NAMES_id", "Nama sendiri:" },
		{ "EXTRA_OWN_NAMES_zhcn", "自己名字称号:" },
		{ "EXTRA_OWN_NAMES_zhtw", "自己名字稱號:" },

		{ "EXTRA_ANTI_ALIASING_ru", "Сглаживание:" },
		{ "EXTRA_ANTI_ALIASING_en", "Anti-aliasing:" },
		{ "EXTRA_ANTI_ALIASING_th", "ลดรอยหยัก:" },
		{ "EXTRA_ANTI_ALIASING_id", "Anti-aliasing:" },
		{ "EXTRA_ANTI_ALIASING_zhcn", "抗锯齿:" },
		{ "EXTRA_ANTI_ALIASING_zhtw", "抗鋸齒:" },

		{ "EXTRA_NOTCH_ru", "Отступ под вырез:" },
		{ "EXTRA_NOTCH_en", "Notch offset:" },
		{ "EXTRA_NOTCH_th", "ระยะขอบรอยบาก:" },
		{ "EXTRA_NOTCH_id", "Jarak poni layar:" },
		{ "EXTRA_NOTCH_zhcn", "刘海屏边距:" },
		{ "EXTRA_NOTCH_zhtw", "瀏海屏邊距:" },

		{ "EXTRA_NOTCH_SIDE_ru", "Со стороны выреза" },
		{ "EXTRA_NOTCH_SIDE_en", "Notch side" },
		{ "EXTRA_NOTCH_SIDE_th", "ฝั่งรอยบาก" },
		{ "EXTRA_NOTCH_SIDE_id", "Sisi poni" },
		{ "EXTRA_NOTCH_SIDE_zhcn", "仅刘海一侧" },
		{ "EXTRA_NOTCH_SIDE_zhtw", "僅瀏海一側" },

		{ "EXTRA_NOTCH_BOTH_ru", "С двух сторон" },
		{ "EXTRA_NOTCH_BOTH_en", "Both sides" },
		{ "EXTRA_NOTCH_BOTH_th", "ทั้งสองฝั่ง" },
		{ "EXTRA_NOTCH_BOTH_id", "Kedua sisi" },
		{ "EXTRA_NOTCH_BOTH_zhcn", "两侧对称" },
		{ "EXTRA_NOTCH_BOTH_zhtw", "兩側對稱" },

		{ "EXTRA_CAMERA_SHAKE_ru", "Тряска камеры:" },
		{ "EXTRA_CAMERA_SHAKE_en", "Camera shake:" },
		{ "EXTRA_CAMERA_SHAKE_th", "กล้องสั่น:" },
		{ "EXTRA_CAMERA_SHAKE_id", "Guncangan kamera:" },
		{ "EXTRA_CAMERA_SHAKE_zhcn", "镜头震动:" },
		{ "EXTRA_CAMERA_SHAKE_zhtw", "鏡頭震動:" },

		{ "EXTRA_ON_ru", "Вкл" },
		{ "EXTRA_ON_en", "On" },
		{ "EXTRA_ON_th", "เปิด" },
		{ "EXTRA_ON_id", "Aktif" },
		{ "EXTRA_ON_zhcn", "开" },
		{ "EXTRA_ON_zhtw", "開" },

		{ "EXTRA_OFF_ru", "Выкл" },
		{ "EXTRA_OFF_en", "Off" },
		{ "EXTRA_OFF_th", "ปิด" },
		{ "EXTRA_OFF_id", "Mati" },
		{ "EXTRA_OFF_zhcn", "关" },
		{ "EXTRA_OFF_zhtw", "關" },
	};

	public static string GetString(string key)
	{
		LANGUAGE cur = UELanguage.Get() != null ? UELanguage.Get().GetCurLanguage() : LANGUAGE.ru;
		if (cur == LANGUAGE.def)
		{
			cur = LANGUAGE.ru;
		}

		string langCode = cur.ToString();
		string lookupKey = key + "_" + langCode;

		string val;
		if (s_dict.TryGetValue(lookupKey, out val))
		{
			return val;
		}

		// Fallback to English
		if (s_dict.TryGetValue(key + "_en", out val))
		{
			return val;
		}

		// Fallback to Russian
		if (s_dict.TryGetValue(key + "_ru", out val))
		{
			return val;
		}

		return UEGlobal.GetString(key);
	}
}
