# TMP Font Pipeline

로컬라이즈 JSON에서 고유 글자를 추출하고, 런타임 TMP 폰트 워밍업으로 Dynamic atlas 성장·첫 draw 스파이크를 플레이 밖으로 옮기는 파이프라인이다.

아래 **불변조건**이 이 패키지의 계약이다.

**포함**

- **문자 추출** — `String*.json` → `unique_chars_*.txt` (언어 버킷, Ui/Dialogue 분리, sanitize)
- **Static atlas Apply** — Generated txt → Editor Window + `FontAtlasApplyProfile`로 TMP Static SDF bake
- **런타임 warmup** — `FontWarmupService` + `IFontWarmupTarget` (역할별 sample, font 1개당 1프레임)
- **Demo** (선택) — `Assets/Project` · `Assets/Scenes` 놀이터: `SampleScene`, 언어 전환, string key picker

설치 단위는 UPM **`Packages/com.monet5379.tmp-font-pipeline`**이다. Demo 쪽 `Assets/Project` · `Assets/Scenes`는 이 repo 놀이터(비설치)다.

![파이프라인](docs/images/pipeline.ko.png)

정본: [`docs/diagrams/pipeline.ko.mmd`](docs/diagrams/pipeline.ko.mmd)

![SampleScene — EN (Ui + Dialogue, 언어 버튼, key picker)](docs/images/scene-en.png)

## 요구 사항

- Unity **6000.3** 이상 (`com.monet5379.tmp-font-pipeline` `package.json`)
- **TMP Essentials** — Window → TextMeshPro → Import TMP Essential Resources (Unity 6 · `com.unity.ugui`)
- 패키지 의존: `com.unity.ugui` · `com.unity.nuget.newtonsoft-json` (Editor Newtonsoft 파서 모드)

## 설치

### Git URL (권장)

Package Manager → **Install package from git URL**:

```text
https://github.com/monet5379/unity-tmp-font.git?path=/Packages/com.monet5379.tmp-font-pipeline#v0.3.0
```

### 로컬 임베디드

`Packages/com.monet5379.tmp-font-pipeline`를 소비 프로젝트 `Packages/` 아래에 두거나, 이 repo처럼 `Packages/manifest.json`에 `file:com.monet5379.tmp-font-pipeline`로 참조한다.

패키지 README·CHANGELOG: [`Packages/com.monet5379.tmp-font-pipeline/README.md`](Packages/com.monet5379.tmp-font-pipeline/README.md).

> [!NOTE]
> **이 repo에서 확인 (선택)**
>
> - **개발용 repo:** `Assets/Project` · `Assets/Scenes` 놀이터 + `Assets/Addressables/JSON` · `Assets/Project/Content/Font/Generated` · 버전 관리된 `FontAtlasApplyProfile` · `FontRoleCatalog`. Package Manager UPM 샘플 **Import는 하지 않는다** (Addressables JSON과 겹치면 Extract 입력이 헷갈린다). 소비 프로젝트는 [패키지 README — Samples](Packages/com.monet5379.tmp-font-pipeline/README.md#samples) — **Demo (JSON + Warmup)** 또는 **Demo (Noto + Baked Atlas)**.
> - Unity로 **repo 루트**를 연다 → `Assets/Scenes/SampleScene` Play → 국기 버튼·key picker로 warmup·라벨을 확인한다.
> - Demo 스크립트·씬·프로필 에셋은 **패키지·설치 대상이 아니다.** Extract·Apply Active 경로는 `Assets/Project/Editor/ProjectExtractPathDefaults`가 EditorPrefs에 시드한다. 런타임 Demo asmdef(`Assets/Project/Scripts/TmpFontPipeline.Demo.asmdef`)는 **`TmpFontPipeline.Runtime`** (`Packages/.../Runtime/TmpFontPipeline.Runtime.asmdef`)을 참조한다.
> - Extract JSON/출력 폴더·Apply Active Profile은 창·`EditorPrefs`·프로필 에셋으로 **직접 지정**한다. 패키지에 Demo 기본 경로는 없다.

기본 Extract 파서는 Unity `JsonUtility`다. 불규칙 JSON은 창에서 **Newtonsoft** 모드를 쓴다.

## 불변조건

- 문자셋 SSOT = 추출된 Static atlas (`unique_chars_*.txt` → TMP Character Table). 워밍업 sample text가 아니다.
- Warmup은 **언제** 처음 그리는지를 담당한다. 전 glyph 보장은 하지 않는다.
- Warmup **sample text는 역할별**이다 — Ui는 UI 버킷 문자열(예: `Confirm`), Dialogue는 dialogue 버킷(예: `dlg_intro`). sample은 대상 Static atlas와 **같은 추출 버킷**에서 고른다.
- 추출 전 sanitize로 TMP 태그·placeholder·토큰을 제거한다 — JSON 원문을 그대로 아틀라스에 넣지 않는다. **런타임 표시**(Demo `DemoStringTable`)는 JSON 필드를 그대로 읽는다 — 화면용 문장은 JSON에 완성형으로 둔다(런타임 `[token]` 치환 없음).
- UI·Dialogue 버킷을 분리해, 대화 전용 CJK가 UI 폰트 atlas를 불필요하게 키우지 않는다.
- **Font usage role:** `Ui` = 인게임 공용(Demo Medium), `Dialogue` = 대화(Regular), `Number` = 숫자 전용. weight enum이 아니라 어떤 Static asset에 어떤 글자 세트를 넣을지 구분한다. int 직렬화(`Ui=0`·`Dialogue=1`·`Number=2`)라 값을 바꾸지 않는다.
- **숫자 역할은 고정 세트로 굽는다.** JSON 추출 txt가 아니라 Apply 프로필의 **숫자 고정 세트**(기본 `0123456789+-x,.%`)를 쓴다. 단위 접미사 등은 소비 프로젝트가 프로필에서 늘린다. 숫자 SDF는 언어별로 지정하되 여러 언어가 같은 SDF를 써도 된다. 이때 Apply 엔트리는 SDF당 하나만 둔다. 아틀라스 크기도 프로필의 **숫자 아틀라스**(기본 512)로 정한다. 다른 역할은 2048이다.
- **Bold는 Font Weights 700으로 굽는다.** Apply 대상 에셋의 Font Weights Bold(700) 칸에 Static 에셋이 연결돼 있으면, 같은 글자 세트로 그 에셋도 굽는다. 연결이 없거나 Static이 아니면 기존처럼 대상만 굽는다.
- **패키지 기본:** 유럽어 Extract는 **언어별** (`unique_chars_English.txt` 등). **이 repo:** Extract **유럽어 통합(MergedEuropean)** + EN~ES는 `Assets/Addressables/Font/EN` 공용 SDF · Apply `FontAtlasBucket.European` (Ui/Dialogue 역할별 txt 2개).
- **선택(소비 프로젝트):** PerLanguage 모드면 Ui/Dialogue마다 언어별 txt · Apply는 `English` … `Spanish` bucket.
- 간체 중국어 필드명은 **`SimplifiedChinese`** (정식 철자)다.

Sanitize 제거 대상: TMP style/color/bold/italic/size 태그, `<sprite…>`, `{0}` placeholder, `[token]`, 제어·레이아웃 코드포인트.

Ui 버킷(`unique_chars_<Language>.txt`, Dialogue 접미사 없음) 추출 txt와 Apply bake 시 JSON에 없어도 **`_`** 를 charset에 포함한다. Dialogue 버킷 txt에는 Extract 단계에서 넣지 않고, Apply 시에만 merge한다.

`Assets/Addressables/Font/Dynamic/`은 이 추출의 대상이 **아니다**. 예측 불가 문자열(리더보드 닉네임 등)에만 Dynamic을 쓴다.

## 이 패키지가 아닌 것

- 출시용 로컬라이즈·Font Asset 전체 템플릿 (Demo 놀이터 `Assets/Project` 등은 비설치)
- Dynamic atlas를 Static 추출 파이프라인으로 다루는 것
- 런타임 `[token]` 치환·문자열 테이블 시스템 (표시용 문장은 JSON에 완성본으로)

## Editor — 문자 추출

![Extract 탭 — JSON 폴더, 버킷 preview, Extract Unique Characters](docs/images/editor-window-extract.png)

**Tools → TMP Font Pipeline → 창 열기** → **추출** 탭.

1. **JSON 폴더** · **출력 폴더** 지정 (값은 `EditorPrefs`에 저장. 이 repo는 최초 실행 시 `Assets/Project/Editor/ProjectExtractPathDefaults`가 JSON `Assets/Addressables/JSON`, 출력 `Assets/Project/Content/Font/Generated`로 시드).
2. 파서(`JsonUtility` 기본, 불규칙 JSON은 `Newtonsoft`) · **유럽어 추출** — **이 repo 기본 `유럽어 통합`** (`ProjectExtractPathDefaults`).
3. **고유 문자 추출**. `String*.json` 수정 후에는 **추출을 다시** 실행해 Generated txt와 맞춘다.
   - **이 repo 예:** JSON `Assets/Addressables/JSON`, 출력 `Assets/Project/Content/Font/Generated` (`unique_chars_*.txt`)

| 출력 | 소스 |
|------|------|
| `unique_chars_Korean.txt` 등 | UI / non-dialogue `String*.json` (CJK 4개 필드) |
| `unique_chars_*_StringDialogue.txt` | `StringDialogue*` (CJK 4개 필드) |
| `unique_chars_European.txt` | **MergedEuropean** — `English`+`French`+`German`+`Italian`+`Spanish` (Ui 버킷) |
| `unique_chars_European_StringDialogue.txt` | **MergedEuropean** — 동일 5필드 (Dialogue 버킷) |
| `unique_chars_English.txt` 등 | **PerLanguage** 모드일 때만 (언어별) |

## Editor — Static atlas Apply

![Apply 탭 — Font Atlas Apply Profile, Enabled 엔트리](docs/images/editor-window-apply.png)

같은 창 → **적용** 탭.

1. **Apply 프로필** 지정 (이 repo: `ProjectExtractPathDefaults`가 Active Profile을 `Assets/Project/Content/Font/FontAtlasApplyProfile`로 시드), 엔트리 **켜** 토글(또는 **전체 켜기** / **전체 끄기**).
2. **Generated 문자 적용**.
   - 추출 탭의 **유럽어 모드**와 켜진 엔트리 버킷이 어긋나면(통합 모드에 `English`~`Spanish`, 언어별 모드에 `European`) 적용 탭·Console에 경고한다. 추출은 다른 모드의 txt를 지우지 않으므로, 그대로 두면 Apply가 실패하거나 남은 옛 txt로 굽는다.
   - Enabled 항목 중 **동일 `TMP_FontAsset`이 두 번 이상**이면 Console·Apply 탭에 경고한다 (실수 방지). `MergedEuropean`처럼 **서로 다른 폰트**에 같은 txt를 bake하는 구성은 Bucket만 같고 폰트가 다르면 경고하지 않는다.
   - **Ping**은 Project 창에서 프로필 에셋을 하이라이트한다.
   - Apply 시 대상 atlas 크기를 `2048x2048`로 맞춘 뒤 bake한다. **숫자** 역할은 프로필의 **숫자 아틀라스** 크기(기본 `512`, 2의 거듭제곱 64~4096)로 맞춘다.
   - **숫자** 역할 엔트리는 Generated txt 대신 프로필의 숫자 고정 세트로 굽는다(표의 Txt 칸 `고정`).
   - 대상의 Font Weights 700에 연결된 Bold 에셋도 같은 글자 세트로 이어서 굽는다.
3. 대상 Font Asset의 Atlas Population Mode = **Static** 확인.

**카탈로그** 탭은 `FontRoleCatalog`를 Apply 프로필과 SDF 단위로 대조한다(읽기 전용). 카탈로그는 저장한 경로를 쓰고, 없으면 프로젝트에 하나뿐인 카탈로그를 쓴다.

- 언어 × 역할(UI·대화·숫자) 표 — 칸마다 ✓ 구움 · ○ 꺼진 엔트리만 · ✗ 엔트리 없음 · D Dynamic. 칸을 누르면 에셋을 ping한다. 고칠 때는 인스펙터에서 고친다.
- **굽지 않는 SDF** — 카탈로그에 있는데 켜진 엔트리(또는 그 엔트리의 Bold 웨이트)가 없다. 런타임에 글자가 빠질 수 있다.
- **카탈로그에 없는 SDF** — 프로필 엔트리에 있는데 카탈로그 어디에도 없다.
- **비어 있는 칸** — 그 언어·역할은 `GetFont`가 null을 돌려준다.

**도움말** 탭은 추출 → 적용 단계 요약만 보여 준다. UPM **Demo (Noto + Baked Atlas)** Import 후에는 **Tools → TMP Font Pipeline → 샘플 → Noto 데모 경로 연결**을 쓴다.

**이 repo — Apply·Catalog (버전 관리)** — `Assets/Project/Content/Font/FontAtlasApplyProfile` · `Assets/Addressables/Scriptable/FontRoleCatalog`. Active Profile·Extract 폴더는 `ProjectExtractPathDefaults`가 첫 Editor 로드 시 EditorPrefs에 넣는다.

Demo 매핑 (유럽어 통합 `Font_European` 패턴):

| Bucket | Role | Static asset |
|--------|------|----------------|
| Korean / JP / SC / TC | Ui | `Addressables/Font/<locale>/NotoSans*-Medium SDF` |
| Korean / JP / SC / TC | Dialogue | `…/NotoSans*-Regular SDF` |
| **European** (EN~ES 공통) | Ui | `Addressables/Font/EN/NotoSans-Medium SDF` |
| **European** | Dialogue | `Addressables/Font/EN/NotoSans-Regular SDF` |
| Korean (켜짐) · 나머지 (꺼짐) | Number | `Addressables/Font/NotoSans-Bold SDF` (언어 공통, 512) |

`FontRoleCatalog` — EN·FR·DE·IT·ES languageId는 **동일** Ui/Dialogue SDF 참조 (런타임 언어 전환만 바뀜).

## Runtime — 폰트 조회

**Font Role Catalog** (`Assets → Create → TMP 폰트 파이프라인 → 폰트 역할 카탈로그`) — `LanguageId` + `Ui` / `Dialogue` / `Number` → `TMP_FontAsset`. `NumberFont`가 비어 있으면 숫자 역할은 null이다.

이 repo에는 `Assets/Addressables/Scriptable/FontRoleCatalog`가 포함된다. 소비 프로젝트는 Catalog를 직접 만들거나, **Demo (Noto + Baked Atlas)** 샘플 Import 후 **Tools → TMP Font Pipeline → 샘플 → Noto 데모 경로 연결**로 `Settings/FontRoleCatalog`를 쓸 수 있다 ([패키지 README — Samples](Packages/com.monet5379.tmp-font-pipeline/README.md#samples)).

## Runtime — 폰트 warmup

`IFontWarmupTarget`을 **게임·Demo 코드**에서 구현한다. 부팅·언어 변경 시 `FontWarmupService.RequestWarmup`을 호출한다.

Ui·Dialogue Static atlas는 **서로 다른 추출 버킷**(`unique_chars_*.txt` vs `unique_chars_*_StringDialogue.txt`)이다. 숨김 warmup 텍스트가 atlas에 없는 글자를 참조하지 않도록 **역할별** sample을 넘긴다.

| Role | Demo sample 출처 | 예 (KO) |
|------|------------------|---------|
| `Ui` | `StringUI` → `Confirm` | `확인` |
| `Dialogue` | `StringDialogue` → `dlg_intro` | `어서 오세요, 모험가.` |
| `Number` | 언어 공통 고정 문자열 | `1,234.5+67-8x` |

`FontWarmupSampleText.GetForLanguage(languageId, role)`는 Demo JSON 키와 맞춘 **편의 기본값**이다. 게임 문자열이 다르면 `GetSampleText`를 override하되, 각 sample은 해당 role의 추출 charset 안에 둔다.

```csharp
using TmpFontPipeline;

public sealed class MyFontWarmupTarget : IFontWarmupTarget
{
    public IReadOnlyList<TMP_FontAsset> GetFontsForWarmup(string languageId) { /* ... */ }
    public TMP_FontAsset GetFontForWarmup(string languageId, FontUsageRole role) { /* ... */ }
    public string GetSampleText(string languageId, FontUsageRole role) =>
        FontWarmupSampleText.GetForLanguage(languageId, role);
    public void PreloadSpriteAssets(string languageId) { }
}
```

`FontWarmupService`는 **Ui → Dialogue → Number** 순, font 1개당 1프레임이다. supersede 시 `onSuperseded`가 호출된다. warmup 중 input block은 호출 측 책임이다(Demo 참고).

## Demo (선택)

놀이터 전용이다. 출시용 로컬라이즈·Font Asset 템플릿이 아니다.

1. **Extract** 후 **Apply** — Static SDF가 `Assets/Project/Content/Font/Generated/`와 일치하는지 확인 (프로필·Catalog는 repo에 있음).
2. **`Assets/Scenes/SampleScene.unity`** 열고 Play.

| 오브젝트 | 스크립트 | 역할 |
|----------|----------|------|
| `FontWarmup` | `DemoFontWarmupBootstrap` | `IFontWarmupTarget` + `FontWarmupService` 보장 |
| `FontWarmup` | `DemoLanguageSwitcher` | 부팅 `EN` → input block → `RequestWarmup` → 라벨 갱신 → unblock |
| `UiLabel` / `DialogueLabel` | `DemoLocalizedLabel` | role + string key → warmup 후 font·text |

국기 버튼 9개: `EN`, `KO`, `JP`, `SC`, `TC`, `FR`, `DE`, `IT`, `ES`. 라벨은 `Confirm`(Ui / Medium), `dlg_intro`(Dialogue / Regular). 대화 샘플 키: `dlg_intro`(예: KO `어서 오세요, 모험가.`), `dlg_boss`(예: KO `드래곤이 모험가를 부르고 있다!`) — 데이터 토큰 없이 완성 문장만.

**String key picker** (`DemoStringKeyPicker`, `_enableKeyPicker` 켜면 자동 추가): **UI ◀ ▶** / **Dlg ◀ ▶**로 extract된 키만 순환한다. 키 목록은 `DemoStringKeyPicker._uiKeys` / `_dialogueKeys`. 키 변경은 `SetLabelKey` + `RefreshAllLabels`만(warmup 없음).

국기 버튼으로 언어를 바꿔 CJK 예시를 확인할 수 있다.

![SampleScene — KO](docs/images/scene-kr.png)

![SampleScene — JP](docs/images/scene-jp.png)

Static·Dynamic Noto 폰트 에셋: `Assets/Addressables/Font/` (OFL, 각 TTF `.meta` 참고).

## 라이선스

[MIT](LICENSE)

---

README 본문은 AI-assisted로 작성·갱신했으며, 계약·코드와 충돌하면 **코드**가 우선이다.
