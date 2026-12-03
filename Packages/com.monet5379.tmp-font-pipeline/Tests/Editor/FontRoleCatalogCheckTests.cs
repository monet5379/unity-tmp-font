using System.Reflection;
using NUnit.Framework;
using TMPro;
using TmpFontPipeline.Editor;
using UnityEditor;
using UnityEngine;

namespace TmpFontPipeline.Tests
{
    public class FontRoleCatalogCheckTests
    {
        private TMP_FontAsset _ui;
        private TMP_FontAsset _dialogue;
        private TMP_FontAsset _number;
        private TMP_FontAsset _unused;
        private FontRoleCatalog _catalog;
        private FontAtlasApplyProfile _profile;

        [SetUp]
        public void SetUp()
        {
            _ui = CreateFont("UI");
            _dialogue = CreateFont("Dialogue");
            _number = CreateFont("Number");
            _unused = CreateFont("Unused");
            _catalog = ScriptableObject.CreateInstance<FontRoleCatalog>();
            _profile = ScriptableObject.CreateInstance<FontAtlasApplyProfile>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_ui);
            Object.DestroyImmediate(_dialogue);
            Object.DestroyImmediate(_number);
            Object.DestroyImmediate(_unused);
            Object.DestroyImmediate(_catalog);
            Object.DestroyImmediate(_profile);
        }

        [Test]
        public void Check_AllCatalogFontsBaked_HasNoIssues()
        {
            SetLanguages(("KO", _ui, _dialogue, _number), ("EN", _ui, _dialogue, _number));
            SetEntries(
                (FontUsageRole.Ui, _ui, true),
                (FontUsageRole.Dialogue, _dialogue, true),
                (FontUsageRole.Number, _number, true));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, _profile);

            Assert.That(report.HasIssues, Is.False);
            Assert.That(report.TryGetState(_number, out CatalogFontBakeState state), Is.True);
            Assert.That(state, Is.EqualTo(CatalogFontBakeState.Baked));
        }

        [Test]
        public void Check_SameFontWithOneEnabledEntry_IsBaked()
        {
            SetLanguages(("KO", _ui, _dialogue, _number));
            SetEntries(
                (FontUsageRole.Ui, _ui, true),
                (FontUsageRole.Dialogue, _dialogue, true),
                (FontUsageRole.Number, _number, true),
                (FontUsageRole.Number, _number, false));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, _profile);

            Assert.That(report.NotBakedFonts, Is.Empty);
        }

        [Test]
        public void Check_CatalogFontWithDisabledOrMissingEntry_IsNotBaked()
        {
            SetLanguages(("KO", _ui, _dialogue, _number));
            SetEntries((FontUsageRole.Ui, _ui, true), (FontUsageRole.Dialogue, _dialogue, false));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, _profile);

            Assert.That(report.NotBakedFonts, Is.EqualTo(new[] { _dialogue, _number }));
            report.TryGetState(_dialogue, out CatalogFontBakeState dialogueState);
            report.TryGetState(_number, out CatalogFontBakeState numberState);
            Assert.That(dialogueState, Is.EqualTo(CatalogFontBakeState.DisabledEntryOnly));
            Assert.That(numberState, Is.EqualTo(CatalogFontBakeState.NoEntry));
        }

        [Test]
        public void Check_BoldWeightOfEnabledEntry_CountsAsBaked()
        {
            SetBoldTypeface(_ui, _number);
            SetLanguages(("KO", _ui, null, _number));
            SetEntries((FontUsageRole.Ui, _ui, true));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, _profile);

            Assert.That(report.NotBakedFonts, Is.Empty);
        }

        [Test]
        public void Check_ProfileFontMissingFromCatalog_IsUnused()
        {
            SetLanguages(("KO", _ui, _dialogue, _number));
            SetEntries(
                (FontUsageRole.Ui, _ui, true),
                (FontUsageRole.Dialogue, _dialogue, true),
                (FontUsageRole.Number, _number, true),
                (FontUsageRole.Ui, _unused, false));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, _profile);

            Assert.That(report.UnusedProfileFonts, Is.EqualTo(new[] { _unused }));
        }

        [Test]
        public void Check_EmptyCatalogSlot_IsReported()
        {
            SetLanguages(("KO", _ui, _dialogue, null));
            SetEntries((FontUsageRole.Ui, _ui, true), (FontUsageRole.Dialogue, _dialogue, true));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, _profile);

            Assert.That(report.EmptySlots.Count, Is.EqualTo(1));
            Assert.That(report.EmptySlots[0].LanguageId, Is.EqualTo("KO"));
            Assert.That(report.EmptySlots[0].Role, Is.EqualTo(FontUsageRole.Number));
        }

        [Test]
        public void Check_WithoutProfile_TreatsStaticFontsAsNoEntry()
        {
            SetLanguages(("KO", _ui, _dialogue, _number));

            FontRoleCatalogReport report = FontRoleCatalogCheck.Check(_catalog, null);

            Assert.That(report.NotBakedFonts, Is.EqualTo(new[] { _ui, _dialogue, _number }));
            Assert.That(report.UnusedProfileFonts, Is.Empty);
        }

        private static TMP_FontAsset CreateFont(string name)
        {
            TMP_FontAsset font = ScriptableObject.CreateInstance<TMP_FontAsset>();
            font.name = name;
            return font;
        }

        private void SetLanguages(params (string id, TMP_FontAsset ui, TMP_FontAsset dialogue, TMP_FontAsset number)[] groups)
        {
            var serialized = new SerializedObject(_catalog);
            SerializedProperty languages = serialized.FindProperty("_languages");
            languages.arraySize = groups.Length;
            for (int i = 0; i < groups.Length; i++)
            {
                SerializedProperty group = languages.GetArrayElementAtIndex(i);
                group.FindPropertyRelative(nameof(LanguageFontRoleGroup.LanguageId)).stringValue = groups[i].id;
                group.FindPropertyRelative(nameof(LanguageFontRoleGroup.UiFont)).objectReferenceValue = groups[i].ui;
                group.FindPropertyRelative(nameof(LanguageFontRoleGroup.DialogueFont)).objectReferenceValue = groups[i].dialogue;
                group.FindPropertyRelative(nameof(LanguageFontRoleGroup.NumberFont)).objectReferenceValue = groups[i].number;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private void SetEntries(params (FontUsageRole role, TMP_FontAsset font, bool enabled)[] entries)
        {
            var serialized = new SerializedObject(_profile);
            SerializedProperty array = serialized.FindProperty("_entries");
            array.arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
            {
                SerializedProperty entry = array.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.Bucket)).enumValueIndex = 0;
                entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.Role)).enumValueIndex = (int)entries[i].role;
                entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.FontAsset)).objectReferenceValue = entries[i].font;
                entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.Enabled)).boolValue = entries[i].enabled;
            }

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
