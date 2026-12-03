using TmpFontPipeline;
using UnityEditor;

namespace TmpFontPipeline.Editor
{
    public static class FontAtlasApplySettings
    {
        public const string PrefsKey = "TmpFontPipeline.FontAtlasApplyProfile";
        public const string CatalogPrefsKey = "TmpFontPipeline.FontRoleCatalog";

        public static string ActiveProfilePath
        {
            get => EditorPrefs.GetString(PrefsKey, string.Empty);
            set => EditorPrefs.SetString(PrefsKey, value ?? string.Empty);
        }

        public static FontAtlasApplyProfile LoadActiveProfile()
        {
            string path = ActiveProfilePath;

            if (!string.IsNullOrEmpty(path))
            {
                var profile = AssetDatabase.LoadAssetAtPath<FontAtlasApplyProfile>(path);
                if (profile != null)
                {
                    return profile;
                }
            }

            return null;
        }

        public static string ActiveCatalogPath
        {
            get => EditorPrefs.GetString(CatalogPrefsKey, string.Empty);
            set => EditorPrefs.SetString(CatalogPrefsKey, value ?? string.Empty);
        }

        /// <summary>저장된 경로의 카탈로그. 없으면 프로젝트에 카탈로그가 하나뿐일 때 그것을 쓴다.</summary>
        public static FontRoleCatalog LoadActiveCatalog()
        {
            string path = ActiveCatalogPath;
            if (!string.IsNullOrEmpty(path))
            {
                var catalog = AssetDatabase.LoadAssetAtPath<FontRoleCatalog>(path);
                if (catalog != null)
                {
                    return catalog;
                }
            }

            string[] guids = AssetDatabase.FindAssets($"t:{nameof(FontRoleCatalog)}");
            if (guids.Length != 1)
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<FontRoleCatalog>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
    }
}
