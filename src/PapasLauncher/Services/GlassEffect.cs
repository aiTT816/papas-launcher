using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace PapasLauncher.Services;

/// <summary>
/// Acrylic "glass" backdrop.
/// Windows 11: DWM system backdrop (DWMWA_SYSTEMBACKDROP_TYPE = acrylic).
/// Windows 10: SetWindowCompositionAttribute with ACCENT_ENABLE_ACRYLICBLURBEHIND.
/// Any failure returns false so the caller can fall back to opaque brushes.
/// The window itself must have a transparent background for the effect to show.
/// </summary>
public static class GlassEffect
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaSystemBackdropType = 38;

    private const int DwmsbtNone = 1;
    private const int DwmsbtTransientWindow = 3; // acrylic

    private const int AccentDisabled = 0;
    private const int AccentEnableAcrylicBlurBehind = 4;
    private const int WcaAccentPolicy = 19;

    /// <returns>
    /// True when the requested state was applied. False means glass was
    /// requested but is unavailable (caller should use opaque brushes).
    /// </returns>
    public static bool Apply(Window window, bool enabled, bool dark)
    {
        IntPtr hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero)
        {
            return false;
        }

        try
        {
            int darkValue = dark ? 1 : 0;
            DwmSetWindowAttribute(hwnd, DwmwaUseImmersiveDarkMode, ref darkValue, sizeof(int));

            int build = Environment.OSVersion.Version.Build;

            if (!enabled)
            {
                if (build >= 22000)
                {
                    int none = DwmsbtNone;
                    DwmSetWindowAttribute(hwnd, DwmwaSystemBackdropType, ref none, sizeof(int));
                }
                else
                {
                    SetAccent(hwnd, AccentDisabled, 0);
                }

                var noMargins = new Margins { Left = 0, Right = 0, Top = 0, Bottom = 0 };
                DwmExtendFrameIntoClientArea(hwnd, ref noMargins);
                return true;
            }

            // Extend the frame over the whole client area so the backdrop
            // covers the window content, not just the title bar.
            var fullMargins = new Margins { Left = -1, Right = -1, Top = -1, Bottom = -1 };
            DwmExtendFrameIntoClientArea(hwnd, ref fullMargins);

            if (build >= 22000)
            {
                int acrylic = DwmsbtTransientWindow;
                int hr = DwmSetWindowAttribute(hwnd, DwmwaSystemBackdropType, ref acrylic, sizeof(int));
                return hr == 0;
            }

            if (build >= 17763) // Windows 10 1809+, first with acrylic accent policy
            {
                // Gradient color is AABBGGRR. Alpha must be neither 0 nor 255
                // for the acrylic blur to be visible.
                uint gradient = dark ? 0x991D1714u : 0x99F9F5F3u;
                return SetAccent(hwnd, AccentEnableAcrylicBlurBehind, gradient);
            }

            return false;
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }

    private static bool SetAccent(IntPtr hwnd, int accentState, uint gradientColor)
    {
        var policy = new AccentPolicy
        {
            AccentState = accentState,
            AccentFlags = 2,
            GradientColor = gradientColor,
            AnimationId = 0,
        };

        int size = Marshal.SizeOf<AccentPolicy>();
        IntPtr data = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(policy, data, fDeleteOld: false);
            var attribute = new WindowCompositionAttributeData
            {
                Attribute = WcaAccentPolicy,
                Data = data,
                SizeOfData = size,
            };
            return SetWindowCompositionAttribute(hwnd, ref attribute);
        }
        finally
        {
            Marshal.FreeHGlobal(data);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Margins
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public int AccentState;
        public int AccentFlags;
        public uint GradientColor;
        public int AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref Margins margins);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowCompositionAttribute(
        IntPtr hwnd, ref WindowCompositionAttributeData data);
}
