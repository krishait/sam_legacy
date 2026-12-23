mergeInto(LibraryManager.library, {
  SamWebVoice_Init: function () {
    var v = window._samVoice;
    if (!v) {
      v = {
        inited: false,
        state: "idle",
        sessionId: 0,
        cancelRequested: false,
        chunks: [],
        totalSamples: 0,
        inputSampleRate: 48000,
        stream: null,
        sourceNode: null,
        processorNode: null,
        muteGainNode: null,
        audioCtx: null,
        recordedWav: null,
        recordedDurationMs: 0,
        playToken: 0,
        playState: 0,
        playSource: null,
        playGain: null,
        pendingEvent: 0,
        ensureAudioCtx: function () {
          var Ctx = window.AudioContext || window.webkitAudioContext;
          if (!Ctx) return null;
          if (!v.audioCtx) {
            try {
              v.audioCtx = new Ctx();
            } catch (e) {
              return null;
            }
          }
          if (v.audioCtx && v.audioCtx.state === "suspended") {
            try {
              var p = v.audioCtx.resume();
              if (p && typeof p.catch === "function") p.catch(function () {});
            } catch (e) {}
          }
          return v.audioCtx;
        },
        cleanupRecord: function () {
          if (v.processorNode) {
            try { v.processorNode.onaudioprocess = null; } catch (e) {}
            try { v.processorNode.disconnect(); } catch (e) {}
            v.processorNode = null;
          }
          if (v.sourceNode) {
            try { v.sourceNode.disconnect(); } catch (e) {}
            v.sourceNode = null;
          }
          if (v.muteGainNode) {
            try { v.muteGainNode.disconnect(); } catch (e) {}
            v.muteGainNode = null;
          }
          if (v.stream) {
            try {
              var tracks = v.stream.getTracks();
              for (var i = 0; i < tracks.length; i++) {
                try { tracks[i].stop(); } catch (e) {}
              }
            } catch (e) {}
            v.stream = null;
          }
        },
        stopPlay: function () {
          v.playToken++;
          if (v.playSource) {
            try { v.playSource.onended = null; } catch (e) {}
            try { v.playSource.stop(0); } catch (e) {}
            try { v.playSource.disconnect(); } catch (e) {}
            v.playSource = null;
          }
          if (v.playGain) {
            try { v.playGain.disconnect(); } catch (e) {}
            v.playGain = null;
          }
          v.playState = 0;
        },
        encodeMono16kWav: function (chunks, totalSamples, inRate) {
          var merged = new Float32Array(totalSamples);
          var offset = 0;
          for (var i = 0; i < chunks.length; i++) {
            merged.set(chunks[i], offset);
            offset += chunks[i].length;
          }

          var outRate = 16000;
          var rate = (inRate && inRate > 0) ? inRate : outRate;
          var mono;
          if (rate === outRate) {
            mono = merged;
          } else {
            var ratio = rate / outRate;
            var outLen = Math.max(1, Math.floor((totalSamples * outRate) / rate));
            mono = new Float32Array(outLen);
            if (rate > outRate) {
              for (var j = 0; j < outLen; j++) {
                var start = Math.floor(j * ratio);
                var end = Math.min(totalSamples, Math.floor((j + 1) * ratio));
                if (end <= start) {
                  mono[j] = merged[Math.min(totalSamples - 1, start)];
                } else {
                  var sum = 0;
                  for (var k = start; k < end; k++) {
                    sum += merged[k];
                  }
                  mono[j] = sum / (end - start);
                }
              }
            } else {
              for (var m = 0; m < outLen; m++) {
                var idx = m * ratio;
                var i0 = Math.floor(idx);
                var i1 = Math.min(totalSamples - 1, i0 + 1);
                var frac = idx - i0;
                mono[m] = merged[i0] + (merged[i1] - merged[i0]) * frac;
              }
            }
          }

          var dataBytes = mono.length * 2;
          var buf = new ArrayBuffer(44 + dataBytes);
          var view = new DataView(buf);
          var writeStr = function (pos, s) {
            for (var n = 0; n < s.length; n++) {
              view.setUint8(pos + n, s.charCodeAt(n));
            }
          };

          writeStr(0, "RIFF");
          view.setUint32(4, 36 + dataBytes, true);
          writeStr(8, "WAVE");
          writeStr(12, "fmt ");
          view.setUint32(16, 16, true);
          view.setUint16(20, 1, true);
          view.setUint16(22, 1, true);
          view.setUint32(24, outRate, true);
          view.setUint32(28, outRate * 2, true);
          view.setUint16(32, 2, true);
          view.setUint16(34, 16, true);
          writeStr(36, "data");
          view.setUint32(40, dataBytes, true);

          var p = 44;
          for (var x = 0; x < mono.length; x++) {
            var sample = mono[x];
            if (sample > 1) sample = 1;
            else if (sample < -1) sample = -1;
            var pcm = sample < 0 ? Math.max(-32768, Math.round(sample * 32768)) : Math.min(32767, Math.round(sample * 32767));
            view.setInt16(p, pcm, true);
            p += 2;
          }

          return {
            bytes: new Uint8Array(buf),
            durationMs: Math.round((mono.length * 1000) / outRate)
          };
        }
      };
      window._samVoice = v;
    }

    if (!v.inited) {
      v.inited = true;
      var unlock = function () {
        if (window._samVoice) window._samVoice.ensureAudioCtx();
      };
      ["pointerdown", "touchstart", "mousedown", "keydown"].forEach(function (evtName) {
        try {
          window.addEventListener(evtName, unlock, { capture: true, passive: true });
        } catch (e) {}
      });
    }
  },

  SamWebVoice_IsSupported: function () {
    var hasMedia = !!(navigator.mediaDevices && typeof navigator.mediaDevices.getUserMedia === "function");
    var hasAudio = !!(window.AudioContext || window.webkitAudioContext);
    return (hasMedia && hasAudio) ? 1 : 0;
  },

  SamWebVoice_StartRecord: function (sessionId) {
    if (!window._samVoice) return 0;
    var v = window._samVoice;
    var hasMedia = !!(navigator.mediaDevices && typeof navigator.mediaDevices.getUserMedia === "function");
    var hasAudio = !!(window.AudioContext || window.webkitAudioContext);
    if (!hasMedia || !hasAudio) return 0;

    v.cleanupRecord();
    v.ensureAudioCtx();
    v.sessionId = sessionId;
    v.state = "requesting";
    v.cancelRequested = false;
    v.chunks = [];
    v.totalSamples = 0;
    v.recordedWav = null;
    v.recordedDurationMs = 0;

    var startWithStream = function (stream) {
      if (v.sessionId !== sessionId || v.cancelRequested || v.state !== "requesting") {
        try {
          var tracks = stream.getTracks();
          for (var i = 0; i < tracks.length; i++) {
            try { tracks[i].stop(); } catch (e) {}
          }
        } catch (e) {}
        if (v.sessionId === sessionId && v.cancelRequested) {
          v.pendingEvent = 1;
        }
        return;
      }

      var ctx = v.ensureAudioCtx();
      if (!ctx) {
        try {
          var ts = stream.getTracks();
          for (var j = 0; j < ts.length; j++) {
            try { ts[j].stop(); } catch (e) {}
          }
        } catch (e) {}
        v.state = "idle";
        v.pendingEvent = 4;
        return;
      }

      try {
        v.stream = stream;
        v.inputSampleRate = ctx.sampleRate || 48000;
        v.state = "recording";

        var src = ctx.createMediaStreamSource(stream);
        var proc = ctx.createScriptProcessor(2048, 1, 1);
        var mute = ctx.createGain();
        mute.gain.value = 0;

        var maxSamples = v.inputSampleRate * 61;
        proc.onaudioprocess = function (ev) {
          if (v.state !== "recording" || v.sessionId !== sessionId) return;
          if (v.totalSamples >= maxSamples) return;
          var input = ev.inputBuffer.getChannelData(0);
          var copy = new Float32Array(input.length);
          copy.set(input);
          v.chunks.push(copy);
          v.totalSamples += copy.length;
        };

        src.connect(proc);
        proc.connect(mute);
        mute.connect(ctx.destination);

        v.sourceNode = src;
        v.processorNode = proc;
        v.muteGainNode = mute;
      } catch (e) {
        console.error("[SamWebVoice] Record graph error:", e);
        v.state = "idle";
        v.cleanupRecord();
        v.pendingEvent = 4;
      }
    };

    var handleError = function (err) {
      if (v.sessionId !== sessionId) return;
      v.state = "idle";
      v.cleanupRecord();
      var name = (err && err.name) ? err.name : "";
      if (name === "NotAllowedError" || name === "PermissionDeniedError" || name === "SecurityError") {
        v.pendingEvent = 2;
      } else if (name === "NotFoundError" || name === "DevicesNotFoundError") {
        v.pendingEvent = 3;
      } else {
        console.error("[SamWebVoice] getUserMedia error:", err);
        v.pendingEvent = 4;
      }
    };

    var constraints = {
      audio: {
        echoCancellation: true,
        noiseSuppression: true,
        autoGainControl: true
      }
    };

    navigator.mediaDevices.getUserMedia(constraints).then(startWithStream).catch(function (err) {
      if (err && err.name === "OverconstrainedError") {
        return navigator.mediaDevices.getUserMedia({ audio: true }).then(startWithStream).catch(handleError);
      }
      handleError(err);
    });

    return 1;
  },

  SamWebVoice_StopRecord: function (sessionId) {
    var v = window._samVoice;
    if (!v) return 0;
    if (v.state === "requesting") {
      v.cancelRequested = true;
      v.state = "idle";
      return -2;
    }
    if (v.state !== "recording" || v.sessionId !== sessionId) {
      v.cleanupRecord();
      return 0;
    }

    v.cleanupRecord();
    v.state = "idle";

    if (v.totalSamples <= 0 || v.chunks.length === 0) {
      v.chunks = [];
      v.totalSamples = 0;
      return 0;
    }

    var res = v.encodeMono16kWav(v.chunks, v.totalSamples, v.inputSampleRate);
    v.recordedWav = res.bytes;
    v.recordedDurationMs = res.durationMs;
    v.chunks = [];
    v.totalSamples = 0;
    return res.bytes.length;
  },

  SamWebVoice_GetRecordedDurationMs: function () {
    var v = window._samVoice;
    return v ? (v.recordedDurationMs | 0) : 0;
  },

  SamWebVoice_TakeRecordedWav: function (dstPtr, maxLen) {
    var v = window._samVoice;
    if (!v || !v.recordedWav || maxLen <= 0) return 0;
    var n = Math.min(maxLen, v.recordedWav.length);
    HEAPU8.set(v.recordedWav.subarray(0, n), dstPtr);
    v.recordedWav = null;
    return n;
  },

  SamWebVoice_CancelRecord: function () {
    var v = window._samVoice;
    if (!v) return;
    v.cancelRequested = true;
    v.state = "idle";
    v.cleanupRecord();
    v.chunks = [];
    v.totalSamples = 0;
    v.recordedWav = null;
    v.recordedDurationMs = 0;
  },

  SamWebVoice_PollEvent: function () {
    var v = window._samVoice;
    if (!v) return 0;
    var ev = v.pendingEvent | 0;
    v.pendingEvent = 0;
    return ev;
  },

  SamWebVoice_PlayWav: function (ptr, len, volume) {
    var v = window._samVoice;
    if (!v || len <= 0) return 0;
    v.stopPlay();
    var ctx = v.ensureAudioCtx();
    if (!ctx) return 0;

    var srcView = HEAPU8.subarray(ptr, ptr + len);
    var copy = new Uint8Array(len);
    copy.set(srcView);

    v.playToken++;
    var myToken = v.playToken;
    v.playState = 2;

    var onDecoded = function (audioBuffer) {
      if (v.playToken !== myToken) return;
      try {
        var src = ctx.createBufferSource();
        var gain = ctx.createGain();
        src.buffer = audioBuffer;
        gain.gain.value = Math.max(0, Math.min(1, volume));
        src.connect(gain);
        gain.connect(ctx.destination);
        src.onended = function () {
          if (v.playToken === myToken) {
            v.playState = 0;
            v.playSource = null;
            v.playGain = null;
          }
        };
        v.playSource = src;
        v.playGain = gain;
        v.playState = 1;
        src.start(0);
      } catch (e) {
        console.error("[SamWebVoice] Playback start failed:", e);
        if (v.playToken === myToken) v.playState = 0;
      }
    };

    var onError = function (err) {
      console.error("[SamWebVoice] decodeAudioData failed:", err);
      if (v.playToken === myToken) v.playState = 0;
    };

    try {
      ctx.decodeAudioData(copy.buffer, onDecoded, onError);
    } catch (e) {
      console.error("[SamWebVoice] decodeAudioData threw:", e);
      if (v.playToken === myToken) v.playState = 0;
      return 0;
    }
    return 1;
  },

  SamWebVoice_SetVolume: function (volume) {
    var v = window._samVoice;
    if (v && v.playGain) {
      v.playGain.gain.value = Math.max(0, Math.min(1, volume));
    }
  },

  SamWebVoice_StopPlay: function () {
    var v = window._samVoice;
    if (v) v.stopPlay();
  },

  SamWebVoice_GetPlayState: function () {
    var v = window._samVoice;
    return v ? (v.playState | 0) : 0;
  }
});
