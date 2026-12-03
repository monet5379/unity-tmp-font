using NUnit.Framework;
using TmpFontPipeline.Editor;

namespace TmpFontPipeline.Tests
{
    public class FontAtlasApplyBucketWarningsTests
    {
        [Test]
        public void Merged_WithLanguageBucket_Warns()
        {
            var entries = new[] { Entry(FontAtlasBucket.English, FontUsageRole.Ui) };

            Assert.That(
                FontAtlasApplyBucketWarnings.GetEuropeanModeMismatches(entries, EuropeanExtractMode.MergedEuropean).Count,
                Is.EqualTo(1));
        }

        [Test]
        public void PerLanguage_WithEuropeanBucket_Warns()
        {
            var entries = new[] { Entry(FontAtlasBucket.European, FontUsageRole.Dialogue) };

            Assert.That(
                FontAtlasApplyBucketWarnings.GetEuropeanModeMismatches(entries, EuropeanExtractMode.PerLanguage).Count,
                Is.EqualTo(1));
        }

        [Test]
        public void MatchingBuckets_DoNotWarn()
        {
            var merged = new[] { Entry(FontAtlasBucket.European, FontUsageRole.Ui), Entry(FontAtlasBucket.Korean, FontUsageRole.Ui) };
            var perLanguage = new[] { Entry(FontAtlasBucket.French, FontUsageRole.Ui), Entry(FontAtlasBucket.Korean, FontUsageRole.Ui) };

            Assert.That(
                FontAtlasApplyBucketWarnings.GetEuropeanModeMismatches(merged, EuropeanExtractMode.MergedEuropean),
                Is.Empty);
            Assert.That(
                FontAtlasApplyBucketWarnings.GetEuropeanModeMismatches(perLanguage, EuropeanExtractMode.PerLanguage),
                Is.Empty);
        }

        [Test]
        public void DisabledOrNumberEntries_DoNotWarn()
        {
            var entries = new[]
            {
                Entry(FontAtlasBucket.English, FontUsageRole.Ui, enabled: false),
                Entry(FontAtlasBucket.English, FontUsageRole.Number),
            };

            Assert.That(
                FontAtlasApplyBucketWarnings.GetEuropeanModeMismatches(entries, EuropeanExtractMode.MergedEuropean),
                Is.Empty);
        }

        private static FontAtlasApplyEntry Entry(FontAtlasBucket bucket, FontUsageRole role, bool enabled = true)
        {
            return new FontAtlasApplyEntry { Bucket = bucket, Role = role, Enabled = enabled };
        }
    }
}
