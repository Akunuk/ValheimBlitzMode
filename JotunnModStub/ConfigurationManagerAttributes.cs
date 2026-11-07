using System;
using BepInEx.Configuration;

namespace XBlitz
{
    /// <summary>
    /// Read by Configuration Manager. Not referenced in code on purpose.
    /// Set IsAdvanced / Browsable to hide Restart Class after testing.
    /// </summary>
    internal sealed class ConfigurationManagerAttributes
    {
        public bool? Browsable;
        public bool? IsAdvanced;
        public bool? HideDefaultButton;
        public bool? HideSettingName;
        public int? Order;
        public Action<ConfigEntryBase> CustomDrawer;
    }
}
