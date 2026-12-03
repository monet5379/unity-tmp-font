# TMP Font Pipeline — Agent Guide

```text
profile: personal
```

공개 패키지·실험용이다. Cursor는 **이 repo + unity-studio-kit** 멀티 루트로 연다.

| Kit | 경로 |
|-----|------|
| 공통 | `unity-studio-kit/docs/common/` · `.cursor/rules/common/` |
| 글쓰기 | `unity-studio-kit/docs/common/WritingGuide.md` |
| 프로필 | `unity-studio-kit/docs/personal/` · `.cursor/rules/personal/` |

## 프로젝트 개요

- **목적:** 로컬라이즈 JSON → 고유 글자 추출 → Static TMP atlas Apply → 런타임 `FontWarmupService` 워밍업
- **Git 루트:** 이 저장소 최상단 (= Unity 프로젝트)
- **Unity:** `./` (에셋은 repo 루트 `Assets/`)

## 레이아웃

```text
unity-tmp-font/
├── AGENTS.md
├── README.md
├── docs/images · docs/diagrams/              ← README 그림과 Mermaid 원본
├── Packages/manifest.json                    ← file: 로컬 패키지
├── Packages/com.monet5379.tmp-font-pipeline/ ← UPM (Runtime · Editor · Tests/Editor · Samples~/Demo · Samples~/DemoWithFonts)
├── Assets/Project/                           ← Demo 스크립트·Apply 프로필·Generated·EditorPrefs 시드·Tests/Editor(Apply 통합) (비설치)
├── Assets/Scenes/                              ← SampleScene
├── Assets/Addressables/                        ← JSON·Static 폰트
└── Assets/TextMesh Pro/                      ← 개발 프로젝트 TMP Essentials (패키지 아님)
```

## 에이전트가 지킬 것

- Kit **common** + **personal**.
- **문서는 README와 AGENTS.md만** 둔다 (패키지 · Samples README · CHANGELOG 포함). Architecture·Overview 문서는 만들지 않는다 (Kit personal 대비 override). 용어집·ADR은 사용자가 요청할 때만.
- 외부 사이트 링크와 회사·타이틀 이름을 문서에 쓰지 않는다.
- `.meta` 생성·수정·삭제 금지.
- 커밋은 사용자 **명시 요청** 시에만. Kit CommitMessages — `type(scope): 한글 제목` + **본문(why) 필수**
- Demo 놀이터(`Assets/Project` · `Assets/Scenes`)를 출시 스키마·필수 설치 경로로 취급하지 않음. **이 repo**에서는 Demo만 쓰고 UPM **Samples Import는 하지 않는다** (루트 README NOTE).
- 계약·흐름이 바뀌면 README «불변조건»과 해당 Editor/Runtime 절을 먼저 고친다.
- Shell에서 Unity `-batchmode` · 프로젝트 `scripts/` 래퍼 실행 금지 — [`unity-cli-agent.mdc`](https://github.com/monet5379/unity-studio-kit/blob/main/.cursor/rules/common/unity-cli-agent.mdc).

## 이 repo만의 메모

- 네임스페이스: `TmpFontPipeline` · Demo `TmpFontPipeline.Demo` (놀이터 스크립트)
- asmdef: `TmpFontPipeline.Runtime` / `TmpFontPipeline.Editor` (패키지) · `TmpFontPipeline.Sample.Demo` / `TmpFontPipeline.Sample.DemoWithFonts` (+ `.Editor`) · `TmpFontPipeline.Demo` · `TmpFontPipeline.Project.Editor` · 테스트 `TmpFontPipeline.Editor.Tests`(패키지) · `TmpFontPipeline.Project.Tests`(개발 repo)
- 의존: `com.unity.ugui` (Unity 6 TMP) · Editor Newtonsoft (`com.unity.nuget.newtonsoft-json`)
- 패키지 코드는 Demo 전용 `Assets/...` 경로를 가정하지 않음. Extract JSON/출력 폴더는 EditorPrefs · Apply Active Profile은 사용자 지정 경로만.
- Editor `[MenuItem]` 정본: **Tools → TMP Font Pipeline → …**. ScriptableObject `[CreateAssetMenu]`: **Assets → Create → TMP 폰트 파이프라인 → …**.

## 변경 시 볼 경로

| 변경 | 경로 |
| --- | --- |
| Extract 버킷 · sanitize · mandatory glyph · European mode | `Editor/Extract/` · `Editor/Extract/Json/` · README 출력 표 |
| Apply bake 규칙 · Apply SO · 파일명 계약 | `Runtime/Atlas/` · `Editor/Apply/` · `Editor/UI/` Apply 탭 |
| Warmup 스케줄 | `Runtime/Warmup/` · `FontWarmupService` · `IFontWarmupTarget` |
| Demo (이 repo) | `Assets/Project/Content/Font/FontAtlasApplyProfile` · `Assets/Addressables/Scriptable/FontRoleCatalog` · `Assets/Project/Editor/ProjectExtractPathDefaults` |
| Samples | `Samples~/Demo` · `Samples~/DemoWithFonts` · 시드 `Samples~/DemoWithFonts/Editor/SampleDemoWithFontsBootstrap` |

- Mandatory glyph(`FontAtlasMandatoryCharacters`, `_`만)는 Ui Extract txt와 Apply bake에 넣고, Dialogue Extract txt에는 넣지 않는다.
- Apply 중복 경고(`FontAtlasApplyDuplicateWarnings`)는 같은 `TMP_FontAsset` 경로가 반복될 때만. Bucket · Role 중복만으로는 경고하지 않는다.
- `FontWarmupSampleText`는 Demo JSON에 맞춘 편의 기본값이다. 게임 SSOT로 다루지 않는다.

### 커밋 (이 repo)

| 항목 | 값 |
|------|-----|
| 언어 | 한글 |
| scope (정본) | `package`, `demo`, `docs` |
