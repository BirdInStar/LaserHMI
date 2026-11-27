using System;
using System.Linq;
using System.Windows;

namespace LaserHMI.Services
{
    public static class ThemeManager
    {
        private static bool _isDarkTheme = false;

        public static void ToggleTheme()
        {
            _isDarkTheme = !_isDarkTheme;
            string themeName = _isDarkTheme ? "DarkTheme" : "LightTheme";
            ApplyTheme(themeName);
        }

        public static void ApplyTheme(string themeName)
        {
            var app = Application.Current;
            var mergedDicts = app.Resources.MergedDictionaries;

            var currentTheme = mergedDicts.FirstOrDefault(d =>
                d.Source != null && d.Source.OriginalString.Contains("Themes/"));

            if (currentTheme != null)
            {
                mergedDicts.Remove(currentTheme);
            }

            var newTheme = new ResourceDictionary
            {
                Source = new Uri($"Themes/{themeName}.xaml", UriKind.Relative)
            };
            mergedDicts.Add(newTheme);
        }
    }
}
