package fun.snmo.samwebview;

// In-game web page window for Sword and Magic (Android).
// Opened from C# (Assets/Scripts/Assembly-CSharp/SamWebView.cs) through AndroidJavaClass.
// The page is shown in a full screen Dialog over the game: top bar (back / reload / title / close),
// thin progress line, WebView. The Dialog window gets its own hardware acceleration, because the
// game activity has android:hardwareAccelerated="false" and a software WebView is very slow.
//
// Page -> game messages:
//   JavaScript: SamGame.postMessage("text"), SamGame.close()
//   or a link/redirect to samgame://anything?x=1 (whole URL is passed to the game)
// Events sent to the C# listener: opened, loaded <url>, error <text>, message <text>, closed.

import android.app.Activity;
import android.app.Dialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.graphics.Bitmap;
import android.graphics.Color;
import android.graphics.drawable.ColorDrawable;
import android.net.Uri;
import android.os.Build;
import android.text.TextUtils;
import android.util.TypedValue;
import android.view.Gravity;
import android.view.KeyEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.view.WindowManager;
import android.webkit.CookieManager;
import android.webkit.JavascriptInterface;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceError;
import android.webkit.WebResourceRequest;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.TextView;

public class SamWebView {

    public interface Listener {
        void onEvent(String type, String data);
    }

    private static Dialog dialog;
    private static WebView web;
    private static TextView titleView;
    private static ProgressBar progress;
    private static Listener listener;
    private static String userAgentSuffix = " SAMGame/1";

    private static void send(String type, String data) {
        Listener l = listener;
        if (l != null) {
            try { l.onEvent(type, data == null ? "" : data); } catch (Throwable ignored) { }
        }
    }

    public static boolean isOpen() {
        return dialog != null && dialog.isShowing();
    }

    public static void setUserAgentSuffix(String suffix) {
        userAgentSuffix = suffix == null ? "" : suffix;
    }

    public static void open(final Activity activity, final String url, final String title, final Listener l) {
        if (activity == null || TextUtils.isEmpty(url)) return;
        listener = l;
        activity.runOnUiThread(new Runnable() {
            @Override public void run() {
                try {
                    if (web != null && dialog != null && dialog.isShowing()) {
                        web.loadUrl(url);
                        return;
                    }
                    create(activity, title);
                    web.loadUrl(url);
                    dialog.show();
                    hideSystemBars(dialog.getWindow());
                    send("opened", url);
                } catch (Throwable e) {
                    send("error", "open: " + e);
                    destroy();
                    send("closed", "");
                }
            }
        });
    }

    public static void close() {
        Activity a = activityOf();
        if (a == null) { destroy(); return; }
        a.runOnUiThread(new Runnable() {
            @Override public void run() {
                if (dialog != null) dialog.dismiss(); else destroy();
            }
        });
    }

    public static void evaluateJavascript(final String js) {
        Activity a = activityOf();
        if (a == null || js == null) return;
        a.runOnUiThread(new Runnable() {
            @Override public void run() {
                if (web != null) web.evaluateJavascript(js, null);
            }
        });
    }

    public static void clearCookies() {
        Activity a = activityOf();
        if (a == null) return;
        a.runOnUiThread(new Runnable() {
            @Override public void run() {
                CookieManager cm = CookieManager.getInstance();
                cm.removeAllCookies(null);
                cm.flush();
            }
        });
    }

    private static Activity activityOf() {
        if (dialog == null) return null;
        android.content.Context c = dialog.getContext();
        while (c instanceof android.content.ContextWrapper) {
            if (c instanceof Activity) return (Activity) c;
            c = ((android.content.ContextWrapper) c).getBaseContext();
        }
        return null;
    }

    private static int dp(Activity a, float v) {
        return (int) TypedValue.applyDimension(TypedValue.COMPLEX_UNIT_DIP, v, a.getResources().getDisplayMetrics());
    }

    private static TextView barButton(Activity a, String text, View.OnClickListener click) {
        TextView b = new TextView(a);
        b.setText(text);
        b.setTextColor(Color.WHITE);
        b.setTextSize(TypedValue.COMPLEX_UNIT_SP, 22);
        b.setGravity(Gravity.CENTER);
        b.setMinWidth(dp(a, 52));
        b.setPadding(dp(a, 10), 0, dp(a, 10), 0);
        b.setOnClickListener(click);
        b.setBackgroundColor(Color.TRANSPARENT);
        return b;
    }

    private static void hideSystemBars(Window w) {
        if (w == null) return;
        w.getDecorView().setSystemUiVisibility(
                View.SYSTEM_UI_FLAG_LAYOUT_STABLE
                | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION
                | View.SYSTEM_UI_FLAG_FULLSCREEN
                | View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY);
    }

    private static void create(final Activity a, String title) {
        destroy();

        dialog = new Dialog(a, android.R.style.Theme_Black_NoTitleBar_Fullscreen);
        Window w = dialog.getWindow();
        if (w != null) {
            w.setFlags(WindowManager.LayoutParams.FLAG_HARDWARE_ACCELERATED,
                    WindowManager.LayoutParams.FLAG_HARDWARE_ACCELERATED);
            w.setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN,
                    WindowManager.LayoutParams.FLAG_FULLSCREEN);
            w.setBackgroundDrawable(new ColorDrawable(Color.BLACK));
            w.setSoftInputMode(WindowManager.LayoutParams.SOFT_INPUT_ADJUST_RESIZE);
        }

        LinearLayout root = new LinearLayout(a);
        root.setOrientation(LinearLayout.VERTICAL);
        root.setBackgroundColor(Color.rgb(20, 18, 28));

        LinearLayout bar = new LinearLayout(a);
        bar.setOrientation(LinearLayout.HORIZONTAL);
        bar.setGravity(Gravity.CENTER_VERTICAL);
        bar.setBackgroundColor(Color.rgb(38, 32, 52));

        bar.addView(barButton(a, "←", new View.OnClickListener() {
            @Override public void onClick(View v) {
                if (web != null && web.canGoBack()) web.goBack(); else close();
            }
        }), new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.MATCH_PARENT));
        bar.addView(barButton(a, "↻", new View.OnClickListener() {
            @Override public void onClick(View v) { if (web != null) web.reload(); }
        }), new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.MATCH_PARENT));

        titleView = new TextView(a);
        titleView.setTextColor(Color.rgb(230, 220, 200));
        titleView.setTextSize(TypedValue.COMPLEX_UNIT_SP, 16);
        titleView.setSingleLine(true);
        titleView.setEllipsize(TextUtils.TruncateAt.END);
        titleView.setGravity(Gravity.CENTER);
        titleView.setText(title == null ? "" : title);
        bar.addView(titleView, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.MATCH_PARENT, 1f));

        bar.addView(barButton(a, "✕", new View.OnClickListener() {
            @Override public void onClick(View v) { close(); }
        }), new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.MATCH_PARENT));

        root.addView(bar, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, dp(a, 44)));

        progress = new ProgressBar(a, null, android.R.attr.progressBarStyleHorizontal);
        progress.setMax(100);
        progress.setIndeterminate(false);
        root.addView(progress, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, dp(a, 3)));

        web = new WebView(a);
        web.setBackgroundColor(Color.WHITE);
        WebSettings s = web.getSettings();
        s.setJavaScriptEnabled(true);
        s.setDomStorageEnabled(true);
        s.setDatabaseEnabled(true);
        s.setLoadWithOverviewMode(true);
        s.setUseWideViewPort(true);
        s.setSupportZoom(false);
        s.setBuiltInZoomControls(false);
        s.setMediaPlaybackRequiresUserGesture(false);
        s.setMixedContentMode(WebSettings.MIXED_CONTENT_COMPATIBILITY_MODE);
        s.setUserAgentString(s.getUserAgentString() + userAgentSuffix);

        CookieManager cm = CookieManager.getInstance();
        cm.setAcceptCookie(true);
        cm.setAcceptThirdPartyCookies(web, true);

        web.addJavascriptInterface(new Bridge(), "SamGame");
        web.setWebViewClient(new Client(a));
        web.setWebChromeClient(new WebChromeClient() {
            @Override public void onProgressChanged(WebView view, int p) {
                if (progress != null) {
                    progress.setProgress(p);
                    progress.setVisibility(p >= 100 ? View.INVISIBLE : View.VISIBLE);
                }
            }
            @Override public void onReceivedTitle(WebView view, String t) {
                if (titleView != null && !TextUtils.isEmpty(t) && !t.startsWith("http")) titleView.setText(t);
            }
        });

        FrameLayout holder = new FrameLayout(a);
        holder.addView(web, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.MATCH_PARENT));
        root.addView(holder, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, 0, 1f));

        dialog.setContentView(root);
        dialog.setCancelable(true);
        dialog.setOnKeyListener(new DialogInterface.OnKeyListener() {
            @Override public boolean onKey(DialogInterface d, int keyCode, KeyEvent e) {
                if (keyCode == KeyEvent.KEYCODE_BACK && e.getAction() == KeyEvent.ACTION_UP) {
                    if (web != null && web.canGoBack()) web.goBack(); else d.dismiss();
                    return true;
                }
                return keyCode == KeyEvent.KEYCODE_BACK;
            }
        });
        dialog.setOnDismissListener(new DialogInterface.OnDismissListener() {
            @Override public void onDismiss(DialogInterface d) {
                destroy();
                send("closed", "");
            }
        });
    }

    private static void destroy() {
        try { CookieManager.getInstance().flush(); } catch (Throwable ignored) { }
        if (web != null) {
            try {
                web.stopLoading();
                ViewGroup p = (ViewGroup) web.getParent();
                if (p != null) p.removeView(web);
                web.removeJavascriptInterface("SamGame");
                web.destroy();
            } catch (Throwable ignored) { }
            web = null;
        }
        titleView = null;
        progress = null;
        dialog = null;
    }

    private static class Bridge {
        @JavascriptInterface public void postMessage(String text) { send("message", text); }
        @JavascriptInterface public void close() { SamWebView.close(); }
    }

    private static class Client extends WebViewClient {
        private final Activity activity;
        Client(Activity a) { activity = a; }

        private boolean handle(String url) {
            if (url == null) return false;
            Uri uri = Uri.parse(url);
            String scheme = uri.getScheme() == null ? "" : uri.getScheme().toLowerCase();
            if (scheme.equals("http") || scheme.equals("https") || scheme.equals("about") || scheme.equals("data")) {
                return false;
            }
            if (scheme.equals("samgame")) {
                send("message", url);
                return true;
            }
            // tg:, mailto:, market:, intent: and other apps
            try {
                Intent i;
                if (scheme.equals("intent")) {
                    i = Intent.parseUri(url, Intent.URI_INTENT_SCHEME);
                } else {
                    i = new Intent(Intent.ACTION_VIEW, uri);
                }
                i.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                activity.startActivity(i);
            } catch (Throwable e) {
                send("error", "no app for " + scheme);
            }
            return true;
        }

        @Override public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
            return handle(request.getUrl().toString());
        }

        @SuppressWarnings("deprecation")
        @Override public boolean shouldOverrideUrlLoading(WebView view, String url) {
            return handle(url);
        }

        @Override public void onPageStarted(WebView view, String url, Bitmap favicon) {
            if (progress != null) progress.setVisibility(View.VISIBLE);
        }

        @Override public void onPageFinished(WebView view, String url) {
            if (progress != null) progress.setVisibility(View.INVISIBLE);
            send("loaded", url);
        }

        @Override public void onReceivedError(WebView view, WebResourceRequest request, WebResourceError error) {
            if (Build.VERSION.SDK_INT >= 23 && request.isForMainFrame()) {
                send("error", error.getErrorCode() + " " + error.getDescription());
            }
        }
    }
}
