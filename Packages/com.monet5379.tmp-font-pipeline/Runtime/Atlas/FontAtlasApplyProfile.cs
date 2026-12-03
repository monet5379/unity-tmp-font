using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace TmpFontPipeline
{
    [CreateAssetMenu(fileName = "FontAtlasApplyProfile", menuName = "TMP 폰트 파이프라인/폰트 아틀라스 Apply 프로필")]
    public sealed class FontAtlasApplyProfile : ScriptableObject
    {
        [SerializeField] private string _generatedFolder = string.Empty;
        [SerializeField] private FontAtlasApplyEntry[] _entries = Array.Empty<FontAtlasApplyEntry>();

        [Tooltip("숫자 역할 엔트리를 구울 고정 글자 세트. Generated txt 대신 이 값을 쓴다.")]
        [SerializeField] private string _numberCharacters = DefaultNumberCharacters;

        public const string DefaultNumberCharacters = "0123456789+-x,.%";

        public string GeneratedFolder => _generatedFolder;
        public IReadOnlyList<FontAtlasApplyEntry> Entries => _entries;
        public string NumberCharacters => _numberCharacters ?? string.Empty;

        /// <summary>숫자 역할은 JSON 추출 txt가 아니라 <see cref="NumberCharacters"/>로 굽는다.</summary>
        public static bool UsesFixedCharacters(FontAtlasApplyEntry entry)
        {
            return entry != null && entry.Role == FontUsageRole.Number;
        }

        public string GetResolvedPath(FontAtlasApplyEntry entry)
        {
            if (string.IsNullOrWhiteSpace(_generatedFolder))
            {
                return null;
            }

            string fileName = FontAtlasFileNames.ResolveFileName(entry.Bucket, entry.Role);
            return CombineAssetPath(_generatedFolder, fileName);
        }

        private static string CombineAssetPath(string folder, string fileName)
        {
            string normalized = folder.Replace('\\', '/').TrimEnd('/');
            if (string.IsNullOrEmpty(normalized))
            {
                return null;
            }

            return $"{normalized}/{fileName}";
        }
    }

    [Serializable]
    public sealed class FontAtlasApplyEntry
    {
        public FontAtlasBucket Bucket;
        public FontUsageRole Role;
        public TMP_FontAsset FontAsset;
        public bool Enabled = true;
    }
}
