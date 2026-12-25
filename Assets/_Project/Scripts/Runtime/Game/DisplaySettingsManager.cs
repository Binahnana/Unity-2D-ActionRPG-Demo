using System;
using System.Collections.Generic;
using Demo.Core;
using UnityEngine;

namespace Demo
{
    // 分辨率与显示模式全局管理器（采集去重 + PlayerPrefs 持久化）
    public static class DisplaySettingsManager
    {
        public readonly struct ResolutionOption
        {
            public readonly int Width;
            public readonly int Height;
            public string Label => $"{Width} × {Height}";

            public ResolutionOption(int width, int height)
            {
                Width = width;
                Height = height;
            }
        }

        public const string PrefWidth = "Demo_Display_Width";
        public const string PrefHeight = "Demo_Display_Height";
        public const string PrefMode = "Demo_Display_FullScreenMode";

        private static bool _initialized;
        private static readonly List<ResolutionOption> _availableResolutions = new();

        public static int CurrentWidth { get; private set; }
        public static int CurrentHeight { get; private set; }
        public static FullScreenMode CurrentMode { get; private set; } = FullScreenMode.FullScreenWindow;
        public static IReadOnlyList<ResolutionOption> AvailableResolutions
        {
            get
            {
                EnsureInitialized();
                return _availableResolutions;
            }
        }

        public static event Action<int, int, FullScreenMode> OnSettingsChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            _initialized = false;
            _availableResolutions.Clear();
            CurrentWidth = 0;
            CurrentHeight = 0;
            CurrentMode = FullScreenMode.FullScreenWindow;
            OnSettingsChanged = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitOnLoad() => EnsureInitialized();

        public static void EnsureInitialized()
        {
            if (_initialized) return;
            _initialized = true;

            BuildAvailableResolutions();

            if (PlayerPrefs.HasKey(PrefWidth) && PlayerPrefs.HasKey(PrefHeight))
            {
                int savedW = PlayerPrefs.GetInt(PrefWidth, Screen.width);
                int savedH = PlayerPrefs.GetInt(PrefHeight, Screen.height);
                FullScreenMode savedMode = NormalizeMode((FullScreenMode)PlayerPrefs.GetInt(PrefMode, (int)FullScreenMode.FullScreenWindow));

                bool clamped = false;
                if (_availableResolutions.Count > 0)
                {
                    int maxW = 0;
                    int maxH = 0;
                    for (int i = 0; i < _availableResolutions.Count; i++)
                    {
                        if (_availableResolutions[i].Width > maxW) maxW = _availableResolutions[i].Width;
                        if (_availableResolutions[i].Height > maxH) maxH = _availableResolutions[i].Height;
                    }
                    if (savedW <= 0 || savedH <= 0 || savedW > maxW || savedH > maxH)
                    {
                        savedW = _availableResolutions[0].Width;
                        savedH = _availableResolutions[0].Height;
                        clamped = true;
                    }
                }

                ApplyInternal(savedW, savedH, savedMode, savePrefs: clamped, notify: false);
            }
            else
            {
                CurrentWidth = Screen.width > 0 ? Screen.width : (_availableResolutions.Count > 0 ? _availableResolutions[0].Width : 1920);
                CurrentHeight = Screen.height > 0 ? Screen.height : (_availableResolutions.Count > 0 ? _availableResolutions[0].Height : 1080);
                CurrentMode = NormalizeMode(Screen.fullScreenMode);
            }
        }

        public static void SetResolution(int width, int height)
        {
            EnsureInitialized();
            Apply(width, height, CurrentMode);
        }

        public static void SetFullScreenMode(FullScreenMode mode)
        {
            EnsureInitialized();
            Apply(CurrentWidth, CurrentHeight, mode);
        }

        public static void Apply(int width, int height, FullScreenMode mode)
        {
            EnsureInitialized();
            if (width <= 0 || height <= 0) return;
            ApplyInternal(width, height, NormalizeMode(mode), savePrefs: true, notify: true);
        }

        public static string GetModeDisplayName(FullScreenMode mode)
        {
            return mode switch
            {
                FullScreenMode.FullScreenWindow => "无边框全屏",
                FullScreenMode.ExclusiveFullScreen => "独占全屏",
                FullScreenMode.Windowed => "窗口模式",
                _ => "全屏"
            };
        }

        public static int GetCurrentResolutionIndex()
        {
            EnsureInitialized();
            for (int i = 0; i < _availableResolutions.Count; i++)
            {
                if (_availableResolutions[i].Width == CurrentWidth && _availableResolutions[i].Height == CurrentHeight)
                    return i;
            }
            return -1;
        }

        private static void ApplyInternal(int width, int height, FullScreenMode mode, bool savePrefs, bool notify)
        {
            CurrentWidth = width;
            CurrentHeight = height;
            CurrentMode = mode;

            if (savePrefs)
            {
                PlayerPrefs.SetInt(PrefWidth, width);
                PlayerPrefs.SetInt(PrefHeight, height);
                PlayerPrefs.SetInt(PrefMode, (int)mode);
                PlayerPrefs.Save();
            }

            Screen.SetResolution(width, height, mode);

            if (notify)
            {
                OnSettingsChanged?.Invoke(width, height, mode);
                EventCenter.Publish(new DisplaySettingsChangedEvent(width, height, mode));
            }
        }

        private static FullScreenMode NormalizeMode(FullScreenMode mode)
        {
            return mode == FullScreenMode.FullScreenWindow ||
                   mode == FullScreenMode.ExclusiveFullScreen ||
                   mode == FullScreenMode.Windowed
                ? mode
                : FullScreenMode.FullScreenWindow;
        }

        private static void BuildAvailableResolutions()
        {
            _availableResolutions.Clear();
            var seen = new HashSet<(int w, int h)>();
            Resolution[] systemResolutions = Screen.resolutions;
            if (systemResolutions != null)
            {
                for (int i = 0; i < systemResolutions.Length; i++)
                {
                    int w = systemResolutions[i].width;
                    int h = systemResolutions[i].height;
                    if (w < 1024 || h < 600) continue;
                    if (seen.Add((w, h)))
                        _availableResolutions.Add(new ResolutionOption(w, h));
                }
            }

            if (_availableResolutions.Count == 0)
            {
                _availableResolutions.Add(new ResolutionOption(3840, 2160));
                _availableResolutions.Add(new ResolutionOption(2560, 1440));
                _availableResolutions.Add(new ResolutionOption(1920, 1080));
                _availableResolutions.Add(new ResolutionOption(1600, 900));
                _availableResolutions.Add(new ResolutionOption(1280, 720));
            }

            _availableResolutions.Sort((a, b) =>
            {
                long areaA = (long)a.Width * a.Height;
                long areaB = (long)b.Width * b.Height;
                int cmp = areaB.CompareTo(areaA);
                return cmp != 0 ? cmp : b.Width.CompareTo(a.Width);
            });
        }
    }
}
