using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using TMPro;
using TmpFontPipeline.Editor;
using UnityEditor;
using UnityEngine;

namespace TmpFontPipeline.Tests
{
    /// <summary>
    /// 개발 프로젝트의 Noto 한국어 SDF 사본으로 실제 Apply를 돌린다. Medium SDF를 Bold 자리에 대신 연결한다.
    /// </summary>
    public class FontAtlasApplyBakeTests
    {
        private const string TempFolder = "Assets/__TmpFontPipelineBakeTests";
        private const string RegularSource = "Assets/Addressables/Font/KO/NotoSansKR-Regular SDF.asset";
        private const string BoldSource = "Assets/Addressables/Font/KO/NotoSansKR-Medium SDF.asset";
        private const string GeneratedChars = "가나다ABC123";

        private TMP_FontAsset _regular;
        private TMP_FontAsset _bold;
        private FontAtlasApplyProfile _profile;

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.DeleteAsset(TempFolder);
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(TempFolder));

            _regular = CopyFontAsset(RegularSource, "Regular SDF.asset");
            _bold = CopyFontAsset(BoldSource, "Bold SDF.asset");

            string generatedPath = Path.Combine(
                Application.dataPath,
                TempFolder.Substring("Assets/".Length),
                FontAtlasFileNames.ResolveFileName(FontAtlasBucket.Korean, FontUsageRole.Ui));
            File.WriteAllText(generatedPath, GeneratedChars);

            _profile = ScriptableObject.CreateInstance<FontAtlasApplyProfile>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_profile);
            AssetDatabase.DeleteAsset(TempFolder);
        }

        [Test]
        public void Apply_WithBoldLinked_BakesBoldWithSameCharacters()
        {
            SetBoldTypeface(_regular, _bold);
            ConfigureProfile(FontUsageRole.Ui, numberCharacters: null);

            bool applied = FontAtlasApplier.Apply(_profile);

            Assert.That(applied, Is.True);
            HashSet<int> regularChars = CharacterSet(_regular);
            Assert.That(regularChars, Is.SupersetOf(CodePoints(GeneratedChars)));
            Assert.That(CharacterSet(_bold), Is.EquivalentTo(regularChars));
        }

        [Test]
        public void Apply_WithoutBoldLinked_LeavesOtherAssetUntouched()
        {
            HashSet<int> boldBefore = CharacterSet(_bold);
            ConfigureProfile(FontUsageRole.Ui, numberCharacters: null);

            bool applied = FontAtlasApplier.Apply(_profile);

            Assert.That(applied, Is.True);
            Assert.That(CharacterSet(_regular), Is.SupersetOf(CodePoints(GeneratedChars)));
            Assert.That(CharacterSet(_bold), Is.EquivalentTo(boldBefore));
        }

        [Test]
        public void Apply_ForNumberRole_BakesOnlyFixedSet()
        {
            const string numberChars = "0123456789+-x,.";
            SetBoldTypeface(_regular, _bold);
            ConfigureProfile(FontUsageRole.Number, numberChars);

            bool applied = FontAtlasApplier.Apply(_profile);

            Assert.That(applied, Is.True);
            Assert.That(CharacterSet(_regular), Is.EquivalentTo(CodePoints(numberChars)));
            Assert.That(CharacterSet(_bold), Is.EquivalentTo(CodePoints(numberChars)));
        }

        private void ConfigureProfile(FontUsageRole role, string numberCharacters)
        {
            var serialized = new SerializedObject(_profile);
            serialized.FindProperty("_generatedFolder").stringValue = TempFolder;
            if (numberCharacters != null)
            {
                serialized.FindProperty("_numberCharacters").stringValue = numberCharacters;
            }

            SerializedProperty entries = serialized.FindProperty("_entries");
            entries.arraySize = 1;
            SerializedProperty entry = entries.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.Bucket)).enumValueIndex = (int)FontAtlasBucket.Korean;
            entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.Role)).enumValueIndex = (int)role;
            entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.FontAsset)).objectReferenceValue = _regular;
            entry.FindPropertyRelative(nameof(FontAtlasApplyEntry.Enabled)).boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static TMP_FontAsset CopyFontAsset(string sourcePath, string fileName)
        {
            string destination = $"{TempFolder}/{fileName}";
            Assert.That(AssetDatabase.CopyAsset(sourcePath, destination), Is.True, sourcePath);
            var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(destination);
            Assert.That(fontAsset.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static), destination);
            return fontAsset;
        }

        private static void SetBoldTypeface(TMP_FontAsset fontAsset, TMP_FontAsset bold)
        {
            var serialized = new SerializedObject(fontAsset);
            SerializedProperty weights = serialized.FindProperty("m_FontWeightTable");
            weights.GetArrayElementAtIndex(7).FindPropertyRelative("regularTypeface").objectReferenceValue = bold;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static HashSet<int> CharacterSet(TMP_FontAsset fontAsset)
        {
            var set = new HashSet<int>();
            foreach (TMP_Character character in fontAsset.characterTable)
            {
                set.Add((int)character.unicode);
            }

            return set;
        }

        private static HashSet<int> CodePoints(string text)
        {
            var set = new HashSet<int>();
            for (int i = 0; i < text.Length; i++)
            {
                set.Add(char.ConvertToUtf32(text, i));
                if (char.IsHighSurrogate(text[i]))
                {
                    i++;
                }
            }

            return set;
        }
    }
}
