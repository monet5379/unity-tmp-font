using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace TmpFontPipeline
{
    [CreateAssetMenu(fileName = "FontRoleCatalog", menuName = "TMP 폰트 파이프라인/폰트 역할 카탈로그")]
    public sealed class FontRoleCatalog : ScriptableObject
    {
        [SerializeField] private LanguageFontRoleGroup[] _languages = Array.Empty<LanguageFontRoleGroup>();

        public IReadOnlyList<LanguageFontRoleGroup> Languages => _languages;

        public TMP_FontAsset GetFont(string languageId, FontUsageRole role)
        {
            if (string.IsNullOrEmpty(languageId))
            {
                return null;
            }

            for (int i = 0; i < _languages.Length; i++)
            {
                LanguageFontRoleGroup group = _languages[i];
                if (group == null || !string.Equals(group.LanguageId, languageId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                return role switch
                {
                    FontUsageRole.Dialogue => group.DialogueFont,
                    FontUsageRole.Number => group.NumberFont,
                    _ => group.UiFont,
                };
            }

            return null;
        }

        public IReadOnlyList<TMP_FontAsset> GetFontsForWarmup(string languageId)
        {
            var fonts = new List<TMP_FontAsset>(3);
            AddUniqueFont(fonts, GetFont(languageId, FontUsageRole.Ui));
            AddUniqueFont(fonts, GetFont(languageId, FontUsageRole.Dialogue));
            AddUniqueFont(fonts, GetFont(languageId, FontUsageRole.Number));
            return fonts;
        }

        private static void AddUniqueFont(List<TMP_FontAsset> fonts, TMP_FontAsset font)
        {
            if (font == null || fonts.Contains(font))
            {
                return;
            }

            fonts.Add(font);
        }
    }

    [Serializable]
    public sealed class LanguageFontRoleGroup
    {
        public string LanguageId;
        public TMP_FontAsset UiFont;
        public TMP_FontAsset DialogueFont;

        /// <summary>숫자 전용 SDF. 여러 언어가 같은 에셋을 가리켜도 된다.</summary>
        public TMP_FontAsset NumberFont;
    }
}
