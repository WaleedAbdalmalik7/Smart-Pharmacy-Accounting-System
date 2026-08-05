using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

public class ThemeManager
{
    private static ThemeManager _instance;
    private static readonly object _lock = new object();

    public static ThemeManager Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new ThemeManager();
                }
            }
            return _instance;
        }
    }

    private ThemeManager() { }

    public Dictionary<string, Color> CurrentTheme { get; private set; }
    public event Action ThemeChanged;

    public void LoadTheme(string themeName)
    {
        var json = File.ReadAllText("theme.json");
        var themes = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, RgbColor>>>(json);

        if (themes != null && themes.ContainsKey(themeName))
        {
            CurrentTheme = new Dictionary<string, Color>();
            foreach (var kv in themes[themeName])
                CurrentTheme[kv.Key] = Color.FromArgb(kv.Value.R, kv.Value.G, kv.Value.B);

            // حفظ اسم الثيم في الإعدادات
            system_optemos.Properties.Settings.Default.SelectedTheme = themeName;
            system_optemos.Properties.Settings.Default.Save();

            ThemeChanged?.Invoke();
        }
    }
}

public class RgbColor
{
    public int R { get; set; }
    public int G { get; set; }
    public int B { get; set; }
}