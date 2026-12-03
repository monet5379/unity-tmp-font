using System.Reflection;
using NUnit.Framework;
using TMPro;
using TmpFontPipeline.Editor;
using UnityEditor;
using UnityEngine;

namespace TmpFontPipeline.Tests
{
    public class NumberRoleTests
    {
        private TMP_FontAsset _uiFont;
        private TMP_FontAsset _dialogueFont;
        private TMP_FontAsset _numberFont;
        private FontRoleCatalog _catalog;
        private FontAtlasApplyProfile _profile;

        [SetUp]
        public void SetUp()
        {
            _uiFont = ScriptableObject.CreateInstance<TMP_FontAsset>();
            _dialogueFont = ScriptableObject.CreateInstance<TMP_FontAsset>();
            _numberFont = ScriptableObject.CreateInstance<TMP_FontAsset>();
            _catalog = ScriptableObject.CreateInstance<FontRoleCatalog>();
            _profile = ScriptableObject.CreateInstance<FontAtlasApplyProfile>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_uiFont);
            Object.DestroyImmediate(_dialogueFont);
            Object.DestroyImmediate(_numberFont);
            Object.DestroyImmediate(_catalog);
            Object.DestroyImmediate(_profile);
        }

        [Test]
        public void RoleValues_AreStableForSerialization()
        {
            Assert.That((int)FontUsageRole.Ui, Is.EqualTo(0));
            Assert.That((int)FontUsageRole.Dialogue, Is.EqualTo(1));
            Assert.That((int)FontUsageRole.Number, Is.EqualTo(2));
        }

        [Test]
        public void GetFont_ByRole_ReturnsGroupFont()
        {
            SetSingleLanguageGroup("KO", _uiFont, _dialogueFont, _numberFont);

            Assert.That(_catalog.GetFont("KO", FontUsageRole.Ui), Is.SameAs(_uiFont));
            Assert.That(_catalog.GetFont("KO", FontUsageRole.Dialogue), Is.SameAs(_dialogueFont));
            Assert.That(_catalog.GetFont("KO", FontUsageRole.Number), Is.SameAs(_numberFont));
        }

        [Test]
        public void GetFontsForWarmup_IncludesNumberFont()
        {
            SetSingleLanguageGroup("KO", _uiFont, _dialogueFont, _numberFont);

            Assert.That(_catalog.GetFontsForWarmup("KO"), Is.EqualTo(new[] { _uiFont, _dialogueFont, _numberFont }));
        }

        [Test]
        public void GetFontsForWarmup_WithoutNumberFont_KeepsPreviousFonts()
        {
            SetSingleLanguageGroup("KO", _uiFont, _dialogueFont, null);

            Assert.That(_catalog.GetFontsForWarmup("KO"), Is.EqualTo(new[] { _uiFont, _dialogueFont }));
        }

        [Test]
        public void WarmupSampleText_ForNumber_IsLanguageIndependent()
        {
            Assert.That(
                FontWarmupSampleText.GetForLanguage("KO", FontUsageRole.Number),
                Is.EqualTo(FontWarmupSampleText.GetForLanguage("EN", FontUsageRole.Number)));
        }

        [Test]
        public void TryResolveCharacters_ForNumber_UsesFixedSetWithoutGeneratedTxt()
        {
            SetNumberCharacters("0123456789+-");
            var entry = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Number };

            bool resolved = FontAtlasApplier.TryResolveCharacters(
                _profile, entry, out string chars, out _, out string failDetail);

            Assert.That(resolved, Is.True, failDetail);
            Assert.That(chars, Is.EqualTo("0123456789+-"));
        }

        [Test]
        public void TryResolveCharacters_ForNumberWithEmptySet_Fails()
        {
            SetNumberCharacters(string.Empty);
            var entry = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Number };

            bool resolved = FontAtlasApplier.TryResolveCharacters(_profile, entry, out _, out _, out _);

            Assert.That(resolved, Is.False);
        }

        [Test]
        public void TryResolveCharacters_ForUi_StillNeedsGeneratedTxt()
        {
            var entry = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Ui };

            bool resolved = FontAtlasApplier.TryResolveCharacters(_profile, entry, out _, out _, out _);

            Assert.That(resolved, Is.False);
        }

        [Test]
        public void GetAtlasSize_ByRole_UsesNumberAtlasSizeOnlyForNumber()
        {
            var number = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Number };
            var ui = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Ui };
            var dialogue = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Dialogue };

            Assert.That(_profile.GetAtlasSize(number), Is.EqualTo(FontAtlasApplyProfile.DefaultNumberAtlasSize));
            Assert.That(_profile.GetAtlasSize(ui), Is.EqualTo(FontAtlasApplyProfile.DefaultAtlasSize));
            Assert.That(_profile.GetAtlasSize(dialogue), Is.EqualTo(FontAtlasApplyProfile.DefaultAtlasSize));
        }

        [Test]
        public void GetAtlasSize_ForNumber_FollowsProfileValue()
        {
            SetNumberAtlasSize(1024);
            var entry = new FontAtlasApplyEntry { Bucket = FontAtlasBucket.Korean, Role = FontUsageRole.Number };

            Assert.That(_profile.GetAtlasSize(entry), Is.EqualTo(1024));
        }

        [TestCase(0, 512)]
        [TestCase(-1, 512)]
        [TestCase(500, 512)]
        [TestCase(1000, 1024)]
        [TestCase(3, 64)]
        [TestCase(10000, 4096)]
        public void NormalizeAtlasSize_SnapsToClampedPowerOfTwo(int size, int expected)
        {
            Assert.That(FontAtlasApplyProfile.NormalizeAtlasSize(size), Is.EqualTo(expected));
        }

        [Test]
        public void GetBoldTypeface_ReturnsWeight700Asset()
        {
            SetBoldTypeface(_uiFont, _numberFont);

            Assert.That(FontAtlasApplier.GetBoldTypeface(_uiFont), Is.SameAs(_numberFont));
        }

        [Test]
        public void GetBoldTypeface_WithoutLinkOrSelfLink_ReturnsNull()
        {
            Assert.That(FontAtlasApplier.GetBoldTypeface(_uiFont), Is.Null);

            SetBoldTypeface(_dialogueFont, _dialogueFont);
            Assert.That(FontAtlasApplier.GetBoldTypeface(_dialogueFont), Is.Null);
        }

        private void SetSingleLanguageGroup(
            string languageId, TMP_FontAsset ui, TMP_FontAsset dialogue, TMP_FontAsset number)
        {
            var serialized = new SerializedObject(_catalog);
            SerializedProperty languages = serialized.FindProperty("_languages");
            languages.arraySize = 1;
            SerializedProperty group = languages.GetArrayElementAtIndex(0);
            group.FindPropertyRelative(nameof(LanguageFontRoleGroup.LanguageId)).stringValue = languageId;
            group.FindPropertyRelative(nameof(LanguageFontRoleGroup.UiFont)).objectReferenceValue = ui;
            group.FindPropertyRelative(nameof(LanguageFontRoleGroup.DialogueFont)).objectReferenceValue = dialogue;
            group.FindPropertyRelative(nameof(LanguageFontRoleGroup.NumberFont)).objectReferenceValue = number;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private void SetNumberCharacters(string chars)
        {
            var serialized = new SerializedObject(_profile);
            serialized.FindProperty("_numberCharacters").stringValue = chars;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private void SetNumberAtlasSize(int size)
        {
            var serialized = new SerializedObject(_profile);
            serialized.FindProperty("_numberAtlasSize").intValue = size;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // 머티리얼 없는 CreateInstance 에셋은 SerializedObject 적용 시 TMP OnValidate가 예외를 낸다. 배열에 직접 쓴다.
        private static void SetBoldTypeface(TMP_FontAsset fontAsset, TMP_FontAsset bold)
        {
            TMP_FontWeightPair[] weights = fontAsset.fontWeightTable;
            if (weights == null || weights.Length < 10)
            {
                weights = new TMP_FontWeightPair[10];
                typeof(TMP_FontAsset)
                    .GetField("m_FontWeightTable", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(fontAsset, weights);
            }

            weights[7].regularTypeface = bold;
        }
    }
}
