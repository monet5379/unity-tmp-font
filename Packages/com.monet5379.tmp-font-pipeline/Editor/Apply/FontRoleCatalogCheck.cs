using System.Collections.Generic;
using TMPro;

namespace TmpFontPipeline.Editor
{
    /// <summary>카탈로그가 가리키는 SDF가 Apply 프로필에서 구워지는지 본다.</summary>
    public enum CatalogFontBakeState
    {
        /// <summary>켜진 엔트리(또는 그 엔트리의 Bold 웨이트)로 구워진다.</summary>
        Baked,

        /// <summary>엔트리는 있지만 모두 꺼져 있다.</summary>
        DisabledEntryOnly,

        /// <summary>프로필에 엔트리가 없다.</summary>
        NoEntry,

        /// <summary>Static이 아니어서 굽는 대상이 아니다.</summary>
        Dynamic,
    }

    public readonly struct CatalogEmptySlot
    {
        public CatalogEmptySlot(string languageId, FontUsageRole role)
        {
            LanguageId = languageId;
            Role = role;
        }

        public string LanguageId { get; }
        public FontUsageRole Role { get; }
    }

    public sealed class FontRoleCatalogReport
    {
        private readonly Dictionary<TMP_FontAsset, CatalogFontBakeState> _states;

        internal FontRoleCatalogReport(
            Dictionary<TMP_FontAsset, CatalogFontBakeState> states,
            List<TMP_FontAsset> notBakedFonts,
            List<TMP_FontAsset> unusedProfileFonts,
            List<CatalogEmptySlot> emptySlots)
        {
            _states = states;
            NotBakedFonts = notBakedFonts;
            UnusedProfileFonts = unusedProfileFonts;
            EmptySlots = emptySlots;
        }

        /// <summary>카탈로그에 있지만 구워지지 않는 Static SDF (꺼진 엔트리만 있거나 엔트리가 없음).</summary>
        public IReadOnlyList<TMP_FontAsset> NotBakedFonts { get; }

        /// <summary>프로필 엔트리에 있지만 카탈로그 어디에도 없는 SDF.</summary>
        public IReadOnlyList<TMP_FontAsset> UnusedProfileFonts { get; }

        /// <summary>카탈로그에서 폰트가 비어 있는 언어·역할 칸.</summary>
        public IReadOnlyList<CatalogEmptySlot> EmptySlots { get; }

        public bool HasIssues => NotBakedFonts.Count > 0 || UnusedProfileFonts.Count > 0 || EmptySlots.Count > 0;

        public bool TryGetState(TMP_FontAsset font, out CatalogFontBakeState state)
        {
            if (font == null)
            {
                state = default;
                return false;
            }

            return _states.TryGetValue(font, out state);
        }
    }

    public static class FontRoleCatalogCheck
    {
        public static readonly FontUsageRole[] Roles = { FontUsageRole.Ui, FontUsageRole.Dialogue, FontUsageRole.Number };

        public static TMP_FontAsset GetFont(LanguageFontRoleGroup group, FontUsageRole role)
        {
            if (group == null)
            {
                return null;
            }

            return role switch
            {
                FontUsageRole.Dialogue => group.DialogueFont,
                FontUsageRole.Number => group.NumberFont,
                _ => group.UiFont,
            };
        }

        /// <summary>
        /// 카탈로그와 프로필을 SDF 단위로 대조한다. 버킷↔언어 대응은 쓰지 않는다.
        /// <paramref name="profile"/>이 null이면 모든 Static SDF를 엔트리 없음으로 본다.
        /// </summary>
        public static FontRoleCatalogReport Check(FontRoleCatalog catalog, FontAtlasApplyProfile profile)
        {
            var enabledFonts = new HashSet<TMP_FontAsset>();
            var profileFonts = new HashSet<TMP_FontAsset>();
            var profileFontOrder = new List<TMP_FontAsset>();
            if (profile != null)
            {
                IReadOnlyList<FontAtlasApplyEntry> entries = profile.Entries;
                for (int i = 0; i < entries.Count; i++)
                {
                    FontAtlasApplyEntry entry = entries[i];
                    if (entry == null || entry.FontAsset == null)
                    {
                        continue;
                    }

                    if (profileFonts.Add(entry.FontAsset))
                    {
                        profileFontOrder.Add(entry.FontAsset);
                    }

                    if (!entry.Enabled)
                    {
                        continue;
                    }

                    enabledFonts.Add(entry.FontAsset);
                    TMP_FontAsset bold = FontAtlasApplier.GetBoldTypeface(entry.FontAsset);
                    if (bold != null)
                    {
                        enabledFonts.Add(bold);
                    }
                }
            }

            var states = new Dictionary<TMP_FontAsset, CatalogFontBakeState>();
            var notBaked = new List<TMP_FontAsset>();
            var emptySlots = new List<CatalogEmptySlot>();
            var catalogFonts = new HashSet<TMP_FontAsset>();

            IReadOnlyList<LanguageFontRoleGroup> groups = catalog != null
                ? catalog.Languages
                : System.Array.Empty<LanguageFontRoleGroup>();
            for (int i = 0; i < groups.Count; i++)
            {
                LanguageFontRoleGroup group = groups[i];
                if (group == null)
                {
                    continue;
                }

                for (int r = 0; r < Roles.Length; r++)
                {
                    TMP_FontAsset font = GetFont(group, Roles[r]);
                    if (font == null)
                    {
                        emptySlots.Add(new CatalogEmptySlot(group.LanguageId, Roles[r]));
                        continue;
                    }

                    if (!catalogFonts.Add(font))
                    {
                        continue;
                    }

                    CatalogFontBakeState state = ResolveState(font, enabledFonts, profileFonts);
                    states[font] = state;
                    if (state == CatalogFontBakeState.DisabledEntryOnly || state == CatalogFontBakeState.NoEntry)
                    {
                        notBaked.Add(font);
                    }
                }
            }

            var unused = new List<TMP_FontAsset>();
            for (int i = 0; i < profileFontOrder.Count; i++)
            {
                if (!catalogFonts.Contains(profileFontOrder[i]))
                {
                    unused.Add(profileFontOrder[i]);
                }
            }

            return new FontRoleCatalogReport(states, notBaked, unused, emptySlots);
        }

        private static CatalogFontBakeState ResolveState(
            TMP_FontAsset font,
            HashSet<TMP_FontAsset> enabledFonts,
            HashSet<TMP_FontAsset> profileFonts)
        {
            if (font.atlasPopulationMode != AtlasPopulationMode.Static)
            {
                return CatalogFontBakeState.Dynamic;
            }

            if (enabledFonts.Contains(font))
            {
                return CatalogFontBakeState.Baked;
            }

            return profileFonts.Contains(font) ? CatalogFontBakeState.DisabledEntryOnly : CatalogFontBakeState.NoEntry;
        }
    }
}
