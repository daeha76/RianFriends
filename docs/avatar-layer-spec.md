# Avatar Layer Spec — 2D 스프라이트 레이어 합성 스펙 (v0.1 초안)

> 작성일: 2026-04-06
> 상태: **초안 — 디자이너 리뷰 필요**
> 목적: 캐릭터 외형 렌더링을 위한 레이어 구조, 앵커, 상태 전이 정의. `Avatar` 도메인 및 MAUI UI 구현의 단일 출처.

---

## 1. 설계 원칙

1. **독립 레이어, 공통 앵커** — 각 부위 PNG는 독립 파일로 저장되며, 같은 기준점(앵커 포인트)을 공유해 자유롭게 조합 가능해야 한다
2. **런타임 합성** — 미리 합성된 이미지를 저장하지 않는다. 모든 조합은 앱에서 실시간 z-order 렌더링
3. **캐릭터 독립** — 한 캐릭터의 의상을 다른 캐릭터에 입힐 수 있도록 레이어 슬롯은 캐릭터 독립적
4. **표정과 몸체 분리** — 얼굴 표정(눈/입)은 Base에서 분리해 독립 교체 가능하게
5. **경량 우선** — 한 프레임 전체 크기 < 300KB (모바일 메모리 압박 방지)

---

## 2. 레이어 구조 (z-order, 낮은 값이 뒤)

| z | Layer | 필수 여부 | 설명 |
|---|---|---|---|
| 0 | `Background` | 선택 | 배경 장면 (정원, 침실 등) |
| 10 | `BackEffect` | 선택 | 뒤쪽 이펙트 (날개, 오라, 빛 입자) |
| 20 | `Body` | **필수** | 몸체 베이스 (옷 없는 상태) |
| 25 | `BackHair` | 선택 | 뒤통수 머리카락 |
| 30 | `Outfit` | **필수** | 의상 (기본 의상 1개 필수) |
| 40 | `Face` | **필수** | 얼굴 표정 (눈/입/볼) |
| 50 | `FrontHair` | **필수** | 앞머리 |
| 60 | `Headwear` | 선택 | 모자, 머리핀, 리본, 왕관 |
| 70 | `HandItem` | 선택 | 손에 든 물건 (풍선, 책, 별) |
| 80 | `FrontEffect` | 선택 | 앞쪽 이펙트 (반짝임, 하트) |
| 90 | `SpeechBubble` | 선택 | 말풍선 (대화 중에만) |

**필수 레이어 총 4개**: `Body`, `Outfit`, `Face`, `FrontHair`. 최소 4장 PNG로 캐릭터 렌더링 가능.

---

## 3. 캔버스 및 앵커 좌표

### 캔버스 규격
- 기준 캔버스: **1024 × 1024 px** (투명 배경 PNG-24)
- 앱 내 렌더 해상도: 512 × 512 (Retina 대응 시 1024)

### 앵커 포인트 (모든 레이어가 공유)
```
(0,0)                      (1024,0)
  +-------------------------+
  |                         |
  |     +-------+           |  CenterHead (512, 360)
  |     |       |           |  ← 머리 중심. Headwear 앵커
  |     +---+---+           |
  |         |               |  CenterFace (512, 450)
  |         |               |  ← 얼굴 중심. Face 앵커
  |     +---+---+           |
  |     |       |           |  CenterBody (512, 680)
  |     |       |           |  ← 몸통 중심. Outfit 앵커
  |     +---+---+           |
  |       / \               |
  |      /   \              |  AnchorFeet (512, 950)
  +-------------------------+
(0,1024)                  (1024,1024)
```

- **모든 PNG는 동일한 1024×1024 캔버스에 앵커 기준으로 배치** → 합성 시 단순 오버레이
- 중심선(x=512)을 기준으로 좌우 대칭 유지
- 캐릭터별 미세 앵커 차이는 `character_asset_manifest.json` 오프셋으로 조정

---

## 4. 표정 상태 (Face Layer State)

각 캐릭터는 **최소 6개의 표정 에셋**을 보유한다. 상태 이름은 공통:

| State | 트리거 | 사용 예 |
|---|---|---|
| `Idle` | 기본 | 대기 화면 |
| `Happy` | Mood = Happy 또는 사용자가 긍정 반응 | 간식 준 직후 |
| `Sad` | Mood = Sad 또는 사용자가 부정 반응 | HungerLevel 높음 |
| `Sleepy` | 밤 시간대 또는 비활성 30분 | 기상 알람 설정 시 |
| `Excited` | Mood = Excited, 새 기능 해금 | 친구 해금 연출 |
| `Hungry` | HungerLevel >= 80 | 간식 알림 |

파일명: `{catalogId}_face_{state}.png`
- 예: `nabi_face_idle.png`, `nabi_face_hungry.png`

---

## 5. 의상 슬롯 (Outfit System)

### 기본 의상 (Default)
모든 캐릭터는 **기본 의상 1벌 필수** — 해금 즉시 착용.
- 파일명: `{catalogId}_outfit_default.png`

### 교체 의상 (향후 확장)
플랜에 따라 추가 의상 해금 가능. 이번 v0.1에서는 **기본 의상만** 구현하고 시스템은 확장 가능하게 설계.

```csharp
// Domain/Avatar/OutfitItem.cs
public sealed class OutfitItem
{
    public string ItemId { get; private set; }           // "nabi_outfit_default"
    public string CatalogId { get; private set; }        // 어느 캐릭터의 의상인가
    public OutfitSlot Slot { get; private set; }         // Outfit / Headwear / HandItem
    public string AssetPath { get; private set; }        // wwwroot/assets/.../nabi_outfit_default.png
    public bool IsDefault { get; private set; }
}

public enum OutfitSlot { Outfit, Headwear, HandItem, Background, Effect }
```

### 공유 의상 제약
- v0.1에서는 **의상은 캐릭터 전용** (다른 캐릭터에 못 입힘) — 디자인 비용 절감
- 향후 "유니버설 아이템" 슬롯 도입 시 확장 (v0.2+)

---

## 6. 에셋 매니페스트 (JSON 스키마)

각 캐릭터의 에셋 목록은 런타임에 매니페스트 파일로 로드:

```json
// src/RianFriends.App/wwwroot/assets/characters/nabi/manifest.json
{
  "catalogId": "nabi",
  "version": "1.0.0",
  "canvas": { "width": 1024, "height": 1024 },
  "anchors": {
    "centerHead": [512, 360],
    "centerFace": [512, 450],
    "centerBody": [512, 680],
    "anchorFeet": [512, 950]
  },
  "layers": {
    "body":      { "path": "nabi_body.png", "zOrder": 20 },
    "backHair":  { "path": "nabi_backhair.png", "zOrder": 25 },
    "outfit":    {
      "default": { "path": "nabi_outfit_default.png", "zOrder": 30 }
    },
    "face": {
      "idle":    { "path": "nabi_face_idle.png", "zOrder": 40 },
      "happy":   { "path": "nabi_face_happy.png", "zOrder": 40 },
      "sad":     { "path": "nabi_face_sad.png", "zOrder": 40 },
      "sleepy":  { "path": "nabi_face_sleepy.png", "zOrder": 40 },
      "excited": { "path": "nabi_face_excited.png", "zOrder": 40 },
      "hungry":  { "path": "nabi_face_hungry.png", "zOrder": 40 }
    },
    "frontHair": { "path": "nabi_fronthair.png", "zOrder": 50 },
    "headwear": {
      "default": { "path": "nabi_headwear_dandelion.png", "zOrder": 60 }
    },
    "backEffect": {
      "wings": { "path": "nabi_wings.png", "zOrder": 10 }
    }
  }
}
```

### 매니페스트 검증 규칙
- 필수 키 누락 시 에셋 로드 거부 + 로그 Error
- `zOrder` 충돌(같은 레이어 중복) 시 경고
- 파일 존재 확인은 앱 시작 시 1회만

---

## 7. 렌더링 흐름 (MAUI Blazor)

```razor
@* Components/Avatar/AvatarCanvas.razor *@
<div class="avatar-canvas" style="width:@(Size)px; height:@(Size)px;">
    @foreach (var layer in _orderedLayers)
    {
        <img class="avatar-layer"
             src="@layer.AssetPath"
             style="z-index:@layer.ZOrder;"
             alt="@layer.Name" />
    }
</div>

@code {
    [Parameter] public string CatalogId { get; set; } = "";
    [Parameter] public FaceState Face { get; set; } = FaceState.Idle;
    [Parameter] public string OutfitId { get; set; } = "default";
    [Parameter] public int Size { get; set; } = 512;

    private List<LayerInstance> _orderedLayers = new();

    protected override async Task OnParametersSetAsync()
    {
        var manifest = await ManifestLoader.LoadAsync(CatalogId);
        _orderedLayers = AvatarComposer.Compose(manifest, Face, OutfitId);
    }
}
```

```css
/* wwwroot/css/avatar.css */
.avatar-canvas {
    position: relative;
    display: inline-block;
}
.avatar-layer {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    pointer-events: none;
}
```

**성능 주의**:
- 각 레이어는 별도 `<img>` 요소. 6~8장 동시 렌더 기준 < 30ms
- 스프라이트 시트 아틀라스(atlas.png + atlas.json)는 v0.2에서 고려 (일러스트 수급 후)
- 렌더링 중 레이어 교체 시 **CSS transition 200ms** 적용해 깜빡임 방지

---

## 8. 도메인 모델 확장

```csharp
// Domain/Avatar/Avatar.cs (기존 엔티티 확장)
public class Avatar
{
    // 기존 필드 유지 ...
    public string CatalogId { get; private set; }          // "nabi"
    public FaceState CurrentFace { get; private set; }
    public string EquippedOutfitId { get; private set; }   // 기본 "default"
    public string? EquippedHeadwearId { get; private set; }
    public string? EquippedHandItemId { get; private set; }
    public string? EquippedBackgroundId { get; private set; }

    public Result EquipOutfit(string slotType, string itemId)
    {
        // 사용자가 해당 아이템 소유 확인 → 장착
    }

    public Result SetFace(FaceState state)
    {
        CurrentFace = state;
        AddDomainEvent(new AvatarFaceChangedEvent(Id, state));
        return Result.Success();
    }
}

public enum FaceState { Idle, Happy, Sad, Sleepy, Excited, Hungry }
```

**자동 표정 전이 규칙** (Application 레이어 핸들러):
- `HungerLevel >= 80` → `FaceState.Hungry`
- `HungerLevel < 30` AND 최근 간식 수령 < 5분 → `FaceState.Happy`
- 밤 22시~06시 (사용자 타임존) → `FaceState.Sleepy`
- 친구 해금 직후 30초 → `FaceState.Excited`
- 기본 → `FaceState.Idle`

---

## 9. 에셋 디렉토리 구조

```
src/RianFriends.App/wwwroot/assets/
├── characters/
│   ├── nabi/
│   │   ├── manifest.json
│   │   ├── nabi_body.png
│   │   ├── nabi_backhair.png
│   │   ├── nabi_fronthair.png
│   │   ├── nabi_outfit_default.png
│   │   ├── nabi_headwear_dandelion.png
│   │   ├── nabi_wings.png
│   │   ├── nabi_face_idle.png
│   │   ├── nabi_face_happy.png
│   │   ├── nabi_face_sad.png
│   │   ├── nabi_face_sleepy.png
│   │   ├── nabi_face_excited.png
│   │   └── nabi_face_hungry.png
│   ├── dodam/
│   │   └── ...
│   └── ... (8종)
├── backgrounds/
│   ├── garden_day.png
│   ├── garden_night.png
│   └── bedroom.png
└── effects/
    ├── sparkle_loop.png
    └── heart_float.png
```

---

## 10. v0.1 구현 범위 (MVP)

**포함**:
- [ ] `Avatar` 도메인 확장 (CatalogId, FaceState, Equipped*)
- [ ] `AvatarComposer` — 매니페스트 기반 레이어 순서 계산
- [ ] `ManifestLoader` — JSON 로드 + 캐싱
- [ ] `AvatarCanvas.razor` 컴포넌트
- [ ] `Nabi` 1종 플레이스홀더 에셋 (실제 일러스트는 디자이너 작업 전까지 단색 실루엣)

**제외 (v0.2+)**:
- 다중 의상 슬롯, 아이템 상점
- 스프라이트 아틀라스 최적화
- 애니메이션 (Lottie/Rive)
- 공유 의상 시스템

---

## 11. 변경 이력

| 버전 | 날짜 | 변경 |
|---|---|---|
| v0.1 | 2026-04-06 | 초안: 레이어 구조, 앵커, 매니페스트 스키마, 렌더링 흐름, 도메인 확장 |
