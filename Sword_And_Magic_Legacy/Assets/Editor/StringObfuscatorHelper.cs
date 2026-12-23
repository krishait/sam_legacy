using System;
using System.Text;
using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class StringObfuscatorHelper
{
    static StringObfuscatorHelper()
    {
        EditorApplication.update += CheckTrigger;
    }

    private static void CheckTrigger()
    {
        string trigger = "Temp/generate_obfuscated.trigger";
        if (System.IO.File.Exists(trigger))
        {
            try { System.IO.File.Delete(trigger); } catch {}
            Debug.Log($"[SecurityConfig Test] ApiDomain: '{UEPlatform.SecurityConfig.ApiDomain}'");
            Debug.Log($"[SecurityConfig Test] CdnDomain: '{UEPlatform.SecurityConfig.CdnDomain}'");
            Debug.Log($"[SecurityConfig Test] Cdn2Domain: '{UEPlatform.SecurityConfig.Cdn2Domain}'");
            Debug.Log($"[SecurityConfig Test] RegistUrl: '{UEPlatform.SecurityConfig.RegistUrl}'");
            Debug.Log($"[SecurityConfig Test] LoginUrl: '{UEPlatform.SecurityConfig.LoginUrl}'");
            Debug.Log($"[SecurityConfig Test] GetCodeUrl: '{UEPlatform.SecurityConfig.GetCodeUrl}'");
            Debug.Log($"[SecurityConfig Test] BuyBinUrl: '{UEPlatform.SecurityConfig.BuyBinUrl}'");
            Debug.Log($"[SecurityConfig Test] ServerInfo297Url: '{UEPlatform.SecurityConfig.ServerInfo297Url}'");
            Debug.Log($"[SecurityConfig Test] VoiceBaseUrl: '{UEPlatform.SecurityConfig.VoiceBaseUrl}'");
            Debug.Log($"[SecurityConfig Test] TranslateKeyUrl: '{UEPlatform.SecurityConfig.TranslateKeyUrl}'");
            Debug.Log($"[SecurityConfig Test] WebLoginUrl: '{UEPlatform.SecurityConfig.WebLoginUrl}'");
        }
    }

    private const byte DEFAULT_KEY = 0x5D;

    public static byte[] Encrypt(string input, byte key = DEFAULT_KEY)
    {
        if (string.IsNullOrEmpty(input)) return new byte[0];
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        byte[] result = new byte[bytes.Length];
        for (int i = 0; i < bytes.Length; i++)
        {
            result[i] = (byte)(bytes[i] ^ (byte)(key + (i * 17)));
        }
        return result;
    }

    public static string Decrypt(byte[] input, byte key = DEFAULT_KEY)
    {
        if (input == null || input.Length == 0) return string.Empty;
        byte[] result = new byte[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            result[i] = (byte)(input[i] ^ (byte)(key + (i * 17)));
        }
        return Encoding.UTF8.GetString(result);
    }

    [MenuItem("Tools/Security/Generate Obfuscated Server Strings")]
    public static void GenerateServerStrings()
    {
        string[] targets = new string[]
        {
            "api.snmo.fun",
            "cdn.snmo.fun",
            "cdn2.snmo.fun",
            "http://api.snmo.fun/samapi/regist",
            "http://api.snmo.fun/samapi/Login",
            "http://api.snmo.fun/samapi/Getcode",
            "http://api.snmo.fun/samapi/Buybin",
            "http://api.snmo.fun/samapi/serverinfo297",
            "http://api.snmo.fun:8080",
            "http://snmo.fun/get_api_key.php",
            "https://snmo.fun/login"
        };

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("// === AUTO-GENERATED OBFUSCATED STRINGS ===");
        sb.AppendLine("private static readonly byte ObfuscationKey = 0x5D;");
        sb.AppendLine();

        foreach (var s in targets)
        {
            byte[] enc = Encrypt(s);
            string hexStr = string.Join(", ", Array.ConvertAll(enc, b => "0x" + b.ToString("X2")));
            sb.AppendLine($"// Decodes to: {s}");
            sb.AppendLine($"new byte[] {{ {hexStr} }}");
            sb.AppendLine();

            // Verification
            string dec = Decrypt(enc);
            if (dec != s)
            {
                Debug.LogError($"Verification FAILED for '{s}' != '{dec}'");
            }
        }

        string result = sb.ToString();
        System.IO.File.WriteAllText("Temp/obfuscated_strings.txt", result);
        Debug.Log("[StringObfuscatorHelper] Successfully generated and verified obfuscated strings to Temp/obfuscated_strings.txt");
    }
}
