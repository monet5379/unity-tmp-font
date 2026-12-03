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

        [Tooltip("숫자 역할 엔트리를 구울 아틀라스 한 변 크기(px). 2의 거듭제곱으로 맞춘다. 나머지 역할은 2048로 굽는다.")]
        [SerializeField] private int _numberAtlasSize = DefaultNumberAtlasSize;

        public const string DefaultNumberCharacters = "0123456789+-x,.%";
        public const int DefaultAtlasSize = 2048;
        public const int DefaultNumberAtlasSize = 512;
        public const int MinAtlasSize = 64;
        public const int MaxAtlasSize = 4096;

        public string GeneratedFolder => _generatedFolder;
        public IReadOnlyList<FontAtlasApplyEntry> Entries => _entries;
        public string NumberCharacters => _numberCharacters ?? string.Empty;
        public int NumberAtlasSize => NormalizeAtlasSize(_numberAtlasSize);

        /// <summary>숫자 역할은 JSON 추출 txt가 아니라 <see cref="NumberCharacters"/>로 굽는다.</summary>
        public static bool UsesFixedCharacters(FontAtlasApplyEntry entry)
        {
            return entry != null && entry.Role == FontUsageRole.Number;
        }

        /// <summary>엔트리를 구울 아틀라스 한 변 크기. 숫자 역할은 <see cref="NumberAtlasSize"/>, 나머지는 <see cref="DefaultAtlasSize"/>.</summary>
        public int GetAtlasSize(FontAtlasApplyEntry entry)
        {
            return UsesFixedCharacters(entry) ? NumberAtlasSize : DefaultAtlasSize;
        }

        /// <summary>0 이하면 기본값, 그 밖에는 가까운 2의 거듭제곱을 <see cref="MinAtlasSize"/>~<see cref="MaxAtlasSize"/>로 자른다.</summary>
        public static int NormalizeAtlasSize(int size)
        {
            if (size <= 0)
            {
                return DefaultNumberAtlasSize;
            }

            return Mathf.Clamp(Mathf.ClosestPowerOfTwo(size), MinAtlasSize, MaxAtlasSize);
        }

        private void OnValidate()
        {
            _numberAtlasSize = NormalizeAtlasSize(_numberAtlasSize);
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
