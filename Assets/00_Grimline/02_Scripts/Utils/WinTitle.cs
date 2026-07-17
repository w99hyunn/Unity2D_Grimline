using System.Runtime.InteropServices;
using UnityEngine;

namespace Grimline.Utils
{
    public static class WinTitle
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        private const int DwmwaCaptionColor = 35;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(nint hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        private static extern nint GetActiveWindow();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern nint FindWindow(string lpClassName, string lpWindowName);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplyWindowsBlackTitleBarAfterLoad()
        {
            TryApplyWindowsTitleBarColor(Color.black);
        }

        public static void TryApplyWindowsTitleBarColor(Color color)
        {
            if (!TryGetTitleBarTargetHwnd(out nint hwnd))
                return;

            int colorRef = ToColorRef(color);
            DwmSetWindowAttribute(hwnd, DwmwaCaptionColor, ref colorRef, sizeof(int));
        }

        private static bool TryGetTitleBarTargetHwnd(out nint hwnd)
        {
            hwnd = GetActiveWindow();
            if (hwnd == 0)
                hwnd = FindWindow(null, Application.productName);
            return hwnd != 0;
        }

        private static int ToColorRef(Color color)
        {
            int r = Mathf.RoundToInt(Mathf.Clamp01(color.r) * 255f);
            int g = Mathf.RoundToInt(Mathf.Clamp01(color.g) * 255f);
            int b = Mathf.RoundToInt(Mathf.Clamp01(color.b) * 255f);
            return r | (g << 8) | (b << 16);
        }
#endif
    }
}
