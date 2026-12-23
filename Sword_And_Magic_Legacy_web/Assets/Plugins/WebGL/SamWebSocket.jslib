mergeInto(LibraryManager.library, {
  SamWS_Create: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    if (!window._samWsMap) {
      window._samWsMap = {};
      window._samWsNextId = 1;
    }
    var id = window._samWsNextId++;
    var entry = {
      ws: null,
      state: 0, // 0=connecting, 1=open, 2=closed, 3=error
      queue: [],
      offset: 0
    };
    window._samWsMap[id] = entry;
    try {
      var ws = new WebSocket(url);
      ws.binaryType = "arraybuffer";
      entry.ws = ws;
      ws.onopen = function () {
        entry.state = 1;
      };
      ws.onmessage = function (ev) {
        if (ev.data instanceof ArrayBuffer) {
          entry.queue.push(new Uint8Array(ev.data));
        } else if (typeof ev.data === "string") {
          var enc = new TextEncoder();
          entry.queue.push(enc.encode(ev.data));
        }
      };
      ws.onerror = function (ev) {
        console.error("[SamWS] error id=" + id + " url=" + url, ev);
        if (entry.state !== 2) {
          entry.state = 3;
        }
      };
      ws.onclose = function (ev) {
        console.warn("[SamWS] close id=" + id + " code=" + (ev ? ev.code : "?") + " reason=" + (ev ? ev.reason : "") + " clean=" + (ev ? ev.wasClean : "?"));
        entry.state = 2;
      };
    } catch (e) {
      console.error("[SamWS] Failed to open WebSocket " + url, e);
      entry.state = 3;
    }
    return id;
  },

  SamWS_GetState: function (id) {
    if (!window._samWsMap || !window._samWsMap[id]) return 2;
    return window._samWsMap[id].state;
  },

  SamWS_Send: function (id, ptr, len) {
    if (!window._samWsMap || !window._samWsMap[id]) return -1;
    var entry = window._samWsMap[id];
    if (!entry.ws || entry.ws.readyState !== 1) {
      return entry.state === 0 ? 0 : -1;
    }
    try {
      var view = new Uint8Array(HEAPU8.buffer, ptr, len);
      var copy = new Uint8Array(len);
      copy.set(view);
      entry.ws.send(copy);
      return len;
    } catch (e) {
      console.error("[SamWS] Send failed", e);
      entry.state = 3;
      return -1;
    }
  },

  SamWS_PeekMessageLength: function (id) {
    if (!window._samWsMap || !window._samWsMap[id]) return 0;
    var entry = window._samWsMap[id];
    if (entry.queue.length === 0) return 0;
    return entry.queue[0].length - entry.offset;
  },

  SamWS_Recv: function (id, ptr, maxLen) {
    if (!window._samWsMap || !window._samWsMap[id]) return 0;
    var entry = window._samWsMap[id];
    var totalRead = 0;
    while (entry.queue.length > 0 && totalRead < maxLen) {
      var chunk = entry.queue[0];
      var avail = chunk.length - entry.offset;
      var toCopy = Math.min(avail, maxLen - totalRead);
      HEAPU8.set(chunk.subarray(entry.offset, entry.offset + toCopy), ptr + totalRead);
      totalRead += toCopy;
      entry.offset += toCopy;
      if (entry.offset >= chunk.length) {
        entry.queue.shift();
        entry.offset = 0;
      }
    }
    return totalRead;
  },

  SamWS_Close: function (id) {
    if (!window._samWsMap || !window._samWsMap[id]) return;
    var entry = window._samWsMap[id];
    try {
      if (entry.ws && (entry.ws.readyState === 0 || entry.ws.readyState === 1)) {
        entry.ws.close();
      }
    } catch (e) {}
    entry.state = 2;
    delete window._samWsMap[id];
  },

  SamWeb_OpenUrl: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    try {
      window.open(url, "_blank", "noopener,noreferrer");
    } catch (e) {}
  }
});
