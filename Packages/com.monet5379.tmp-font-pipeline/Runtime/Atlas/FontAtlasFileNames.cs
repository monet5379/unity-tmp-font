using System;

namespace TmpFontPipeline
{
    public static class FontAtlasFileNames
    {
        public const string OutputPrefix = "unique_chars_";
        public const string DialogueOutputSuffix = "_StringDialogue";
        public const string NumberOutputSuffix = "_Number";

        public static readonly string[] CjkLanguageFieldNames =
        {
            nameof(FontAtlasBucket.Korean),
            nameof(FontAtlasBucket.SimplifiedChinese),
            nameof(FontAtlasBucket.TraditionalChinese),
            nameof(FontAtlasBucket.Japanese),
        };

        public static readonly string[] EuropeanLanguageFieldNames =
        {
            nameof(FontAtlasBucket.English),
            nameof(FontAtlasBucket.French),
            nameof(FontAtlasBucket.German),
            nameof(FontAtlasBucket.Italian),
            nameof(FontAtlasBucket.Spanish),
        };

        public static readonly string[] AllLanguageFieldNames =
        {
            nameof(FontAtlasBucket.Korean),
            nameof(FontAtlasBucket.SimplifiedChinese),
            nameof(FontAtlasBucket.TraditionalChinese),
            nameof(FontAtlasBucket.Japanese),
            nameof(FontAtlasBucket.English),
            nameof(FontAtlasBucket.French),
            nameof(FontAtlasBucket.German),
            nameof(FontAtlasBucket.Italian),
            nameof(FontAtlasBucket.Spanish),
        };

        public static string ResolveFileName(FontAtlasBucket bucket, FontUsageRole role)
        {
            string suffix = role switch
            {
                FontUsageRole.Dialogue => DialogueOutputSuffix,
                FontUsageRole.Number => NumberOutputSuffix,
                _ => string.Empty,
            };
            return $"{OutputPrefix}{bucket}{suffix}.txt";
        }

        public static string ToCjkFieldName(FontAtlasBucket bucket)
        {
            if (bucket != FontAtlasBucket.Korean
                && bucket != FontAtlasBucket.SimplifiedChinese
                && bucket != FontAtlasBucket.TraditionalChinese
                && bucket != FontAtlasBucket.Japanese)
            {
                throw new ArgumentException($"{bucket} is not a CJK field name.", nameof(bucket));
            }

            return bucket.ToString();
        }

        public static bool IsDialogueFileNameSuffix(string fileNameSuffix)
        {
            return string.Equals(fileNameSuffix, DialogueOutputSuffix, StringComparison.Ordinal);
        }

        public static bool IsEuropeanLanguageFieldName(string fieldName)
        {
            for (int i = 0; i < EuropeanLanguageFieldNames.Length; i++)
            {
                if (string.Equals(fieldName, EuropeanLanguageFieldNames[i], StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
