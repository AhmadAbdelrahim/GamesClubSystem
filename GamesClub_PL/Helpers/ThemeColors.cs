using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClub_PL.Helpers
{
    /// <summary>
    /// ألوان الثيم الداكن — مصدر واحد لكل الألوان في التطبيق.
    /// غيّر اللون هنا يتغير في كل مكان.
    /// </summary>
    public static class ThemeColors
    {
        // ── خلفيات ──────────────────────────────────────────
        public static readonly Color Background = ColorTranslator.FromHtml("#0d1117");
        public static readonly Color Surface = ColorTranslator.FromHtml("#161b22");
        public static readonly Color Surface2 = ColorTranslator.FromHtml("#21262d");
        public static readonly Color Border = ColorTranslator.FromHtml("#30363d");

        // ── نصوص ────────────────────────────────────────────
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#e6edf3");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#8b949e");
        public static readonly Color TextDisabled = ColorTranslator.FromHtml("#484f58");

        // ── ألوان رئيسية ────────────────────────────────────
        public static readonly Color Primary = ColorTranslator.FromHtml("#1d4ed8");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#2563eb");
        public static readonly Color PrimaryLight = ColorTranslator.FromHtml("#388bfd");
        public static readonly Color PrimaryText = ColorTranslator.FromHtml("#79c0ff");

        // ── ألوان الحالات ───────────────────────────────────
        public static readonly Color Success = ColorTranslator.FromHtml("#3fb950");
        public static readonly Color SuccessDark = ColorTranslator.FromHtml("#166534");
        public static readonly Color Danger = ColorTranslator.FromHtml("#b91c1c");
        public static readonly Color DangerLight = ColorTranslator.FromHtml("#f87171");
        public static readonly Color Warning = ColorTranslator.FromHtml("#f59e0b");

        // ── Sidebar Active ──────────────────────────────────
        public static readonly Color NavActive = ColorTranslator.FromHtml("#1c2d40");
        public static readonly Color NavIndicator = ColorTranslator.FromHtml("#388bfd");

        // ── خطوط ────────────────────────────────────────────
        public static readonly Font FontDefault = new("Segoe UI", 9f);
        public static readonly Font FontBold = new("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font FontLarge = new("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font FontMono = new("Courier New", 11f, FontStyle.Bold);
    }
}