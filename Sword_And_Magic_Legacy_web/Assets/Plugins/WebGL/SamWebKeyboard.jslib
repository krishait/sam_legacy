mergeInto(LibraryManager.library, {
  SamWebKB_IsTouchDevice: function () {
    if (window._samWebKb && typeof window._samWebKb.isTouch === "function") {
      return window._samWebKb.isTouch() ? 1 : 0;
    }
    var coarse = window.matchMedia && window.matchMedia("(any-pointer: coarse)").matches;
    return ("ontouchstart" in window || navigator.maxTouchPoints > 0 || coarse) ? 1 : 0;
  },

  SamWebKB_SyncField: function (id, x, y, w, h, valuePtr, placeholderPtr, isPassword, maxLen, multiline) {
    if (window._samWebKb && typeof window._samWebKb.syncField === "function") {
      window._samWebKb.syncField(
        id,
        x,
        y,
        w,
        h,
        UTF8ToString(valuePtr),
        UTF8ToString(placeholderPtr),
        !!isPassword,
        maxLen,
        !!multiline
      );
    }
  },

  SamWebKB_RemoveField: function (id) {
    if (window._samWebKb && typeof window._samWebKb.removeField === "function") {
      window._samWebKb.removeField(id);
    }
  },

  SamWebKB_Open: function (id, valuePtr, placeholderPtr, isPassword, maxLen, multiline) {
    if (window._samWebKb && typeof window._samWebKb.open === "function") {
      window._samWebKb.open(
        id,
        UTF8ToString(valuePtr),
        UTF8ToString(placeholderPtr),
        !!isPassword,
        maxLen,
        !!multiline
      );
    }
  },

  SamWebKB_Close: function (id) {
    if (window._samWebKb && typeof window._samWebKb.close === "function") {
      window._samWebKb.close(id);
    }
  },

  SamWeb_SetLanguage: function (langPtr) {
    try {
      window.localStorage.setItem("sam_language_select", UTF8ToString(langPtr));
    } catch (e) {}
  },

  SamWeb_GetLanguage: function () {
    var val = "";
    try {
      val = window.localStorage.getItem("sam_language_select") || "";
    } catch (e) {
      val = "";
    }
    var len = lengthBytesUTF8(val) + 1;
    var ptr = _malloc(len);
    stringToUTF8(val, ptr, len);
    return ptr;
  },

  SamWeb_ReloadPage: function () {
    try {
      setTimeout(function () {
        window.location.reload();
      }, 150);
    } catch (e) {}
  }
});
