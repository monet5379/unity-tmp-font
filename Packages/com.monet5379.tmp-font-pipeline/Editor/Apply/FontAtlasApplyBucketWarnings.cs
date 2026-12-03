using System.Collections.Generic;
using UnityEngine;

namespace TmpFontPipeline.Editor
{
    /// <summary>
    /// 추출의 유럽어 모드와 켜진 Apply 엔트리 버킷이 어긋나면 경고한다.
    /// 추출은 다른 모드의 txt를 지우지 않으므로, 어긋나면 Apply가 실패하거나 옛 txt로 굽는다.
    /// </summary>
    public static class FontAtlasApplyBucketWarnings
    {
        public static void LogEuropeanModeMismatches(IReadOnlyList<FontAtlasApplyEntry> entries, EuropeanExtractMode mode)
        {
            IReadOnlyList<string> warnings = GetEuropeanModeMismatches(entries, mode);
            for (int i = 0; i < warnings.Count; i++)
            {
                Debug.LogWarning($"{EditorKoDisplayNames.LogPrefix}: 유럽어 추출 모드와 버킷 불일치: {warnings[i]}");
            }
        }

        /// <summary>숫자 역할은 txt를 읽지 않으므로 검사하지 않는다.</summary>
        public static IReadOnlyList<string> GetEuropeanModeMismatches(
            IReadOnlyList<FontAtlasApplyEntry> entries,
            EuropeanExtractMode mode)
        {
            var warnings = new List<string>();
            if (entries == null)
            {
                return warnings;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                FontAtlasApplyEntry entry = entries[i];
                if (entry == null || !entry.Enabled || FontAtlasApplyProfile.UsesFixedCharacters(entry))
                {
                    continue;
                }

                if (mode == EuropeanExtractMode.MergedEuropean
                    && FontAtlasFileNames.IsEuropeanLanguageFieldName(entry.Bucket.ToString()))
                {
                    warnings.Add(
                        $"{EditorKoDisplayNames.EntryContext(entry)} — 유럽어 통합 추출은 " +
                        $"{FontAtlasFileNames.ResolveFileName(entry.Bucket, entry.Role)}를 만들지 않습니다. " +
                        "European 버킷을 쓰거나 추출을 언어별로 바꾸세요");
                }
                else if (mode == EuropeanExtractMode.PerLanguage && entry.Bucket == FontAtlasBucket.European)
                {
                    warnings.Add(
                        $"{EditorKoDisplayNames.EntryContext(entry)} — 언어별 추출은 " +
                        $"{FontAtlasFileNames.ResolveFileName(entry.Bucket, entry.Role)}를 만들지 않습니다. " +
                        "언어별 버킷을 쓰거나 추출을 유럽어 통합으로 바꾸세요");
                }
            }

            return warnings;
        }
    }
}
