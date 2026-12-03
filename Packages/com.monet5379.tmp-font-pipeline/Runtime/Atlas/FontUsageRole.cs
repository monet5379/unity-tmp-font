using UnityEngine;

namespace TmpFontPipeline
{
    /// <summary>폰트 파일 역할. int로 직렬화되므로 값을 바꾸거나 재사용하지 않는다.</summary>
    public enum FontUsageRole
    {
        [InspectorName("UI")]
        Ui = 0,

        [InspectorName("대화")]
        Dialogue = 1,

        [InspectorName("숫자")]
        Number = 2,
    }
}
