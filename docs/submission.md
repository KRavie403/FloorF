# itch.io 제출 페이지 초안

제출 페이지에 그대로 붙여 넣을 문구다. 영어를 먼저 두고 한국어를 아래에 둔다. 게시 전에 `docs/ai-log.md`, `docs/asset-log.csv`, `docs/credits.md`와 다시 대조한다.

## 기본 정보

| 항목 | 값 |
| --- | --- |
| Title | Floor F |
| Short description | A grand hotel with no fourth floor. Swap the room numbers, not the rooms. |
| Genre | Puzzle |
| Kind of project | HTML (This file will be played in the browser) |
| Viewport | 1280 × 720, Fullscreen button 켜기 |
| Tags | puzzle, hotel, numbers, cozy, short, singleplayer |
| Languages | English, Korean |
| Input | Mouse |
| Average session | 10–15 minutes |

## 본문 (English)

```text
FLOOR F
A grand hotel with no fourth floor.

Grandma left you her hotel for seven nights. Here, 4 sounds like death, so the fourth floor is called F and nobody sleeps there.

Guests don't read rooms. They read numbers. Each guest loves one number and fears another. Unscrew the brass plates, change the digits, and give every guest a room number they believe in. Just don't let them catch you: a lit room is an awake room.

Fill Floor F with good nights, watch the rumors spread, and see what happens to the number everyone was afraid of.

HOW TO PLAY
1. Drag the guest card onto a room.
2. Click a digit on a plate, then hold the plate to unscrew it. Each change costs a screwdriver.
3. Change plates only when the room's light is out. Guests peek at their door.
4. No two rooms can share the same number.
5. Ring the desk bell to close for the night when the stars look right.
6. Pull the bell rope in the top right for settings and language.

FEATURES
- 7 nights, about 10–15 minutes
- Mouse only
- English and Korean

Made solo by RimCore for Unity Game Jam 2026.
```

## 본문 (한국어)

```text
FLOOR F
4층이 없는 그랜드 호텔.

할머니가 일곱 밤 동안 호텔을 맡겼습니다. 이곳에서 4는 '죽을 사'로 들려서, 4층은 F층이라 부르고 아무도 그곳에서 자지 않습니다.

손님은 방을 보지 않아요. 숫자를 보죠. 손님마다 좋아하는 숫자와 무서워하는 숫자가 있습니다. 놋쇠 번호판의 나사를 풀고 숫자를 바꿔서, 모든 손님에게 믿고 잠들 수 있는 방 번호를 주세요. 단, 들키면 안 됩니다. 불 켜진 방은 깨어 있는 방입니다.

F층을 좋은 밤으로 채우고, 소문이 퍼지는 것을 지켜보세요. 모두가 두려워하던 숫자에게 무슨 일이 일어날까요.

플레이 방법
- 손님 카드를 방으로 끌어다 놓으세요.
- 빈 방 번호판의 숫자를 클릭해 바꾸세요. 바꿀 때마다 드라이버를 하나 씁니다.
- 불이 꺼진 방에서만 번호판을 바꾸세요. 손님이 문을 열고 내다봅니다.
- 호텔 안에 같은 방 번호가 두 개 있을 수 없습니다.
- 별이 괜찮아 보이면 데스크 벨을 눌러 오늘 밤 문을 닫으세요.
- 오른쪽 위 종 줄을 당기면 설정과 언어 선택이 열립니다.

특징
- 7일 밤, 약 10~15분
- 마우스만 사용
- 영어, 한국어 지원

Unity Game Jam 2026 출품작. RimCore 1인 개발.
```

## 크레딧 (Credits)

```text
CREDITS
Design, programming and direction: RimCore

Fonts (SIL Open Font License 1.1, via Google Fonts)
- Limelight by Eben Sorkin
- Oswald by Vernon Adams, Kalapi Gajjar, Cyreal
- Lora by Cyreal
- Playfair Display SC by Claus Eggers Sørensen
- Gowun Batang by Yanghee Ryu
- Song Myung by JIKJI SOFT
- Nanum Myeongjo by NAVER
- Liberation Sans (TextMesh Pro Essential Resources)

Tools and libraries
- DOTween by Demigiant
- UniTask by Cysharp
- Mixamo by Adobe (character rigging and animation)
```

## 생성형 AI 공개문 (Generative AI disclosure)

```text
GENERATIVE AI DISCLOSURE
This game used generative AI tools.
- VARCO 3D: 3D models (furniture, props, guests, hotel exterior, clover) and 2D images (UI frames, icons, newspaper, letter, title art).
- VARCO Sound: sound effects, background music and ambience.
- Claude (Anthropic): game design support, C# code, documentation, story text drafts and the Korean translation draft.
- ChatGPT (OpenAI): in-game mouse cursors and some guest portraits, and the itch.io page art (banner, embed background and page background).
All generated assets were selected, edited and integrated by the developer. Gameplay rules, story direction and final text were decided by the developer.
```

생성 에셋 수는 `docs/asset-log.csv` 기준 VARCO 37건, VARCO Sound 30건, ChatGPT 11건(커서 3종, 손님 초상 5종, itch.io 페이지 그림 3종)이다(2026-11-14). 게시 전에 다시 센다.

## 상표 고지 (Trademark notice)

페이지 맨 아래에 둔다.

```text
Made with Unity.
Floor F is not sponsored by or affiliated with Unity Technologies or its affiliates.
Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere.
```

## 스크린샷 후보

1. 타이틀: 밤의 호텔과 로고
2. 할머니의 편지와 네잎클로버
3. 밤 화면: 손님 카드를 끌어다 놓는 순간
4. 번호판 숫자 고르기와 드라이버
5. 밤 공개: 방마다 별과 불빛
6. 엔딩 신문 "Floor 4 opens at last"
7. 엔딩 네잎클로버
8. 한국어 화면 1장

## 게시 전 확인

- 제출 프로젝트에서 "This file will be played in the browser"를 켰는지
- 페이지 문구의 조작법이 실제 게임과 같은지
- AI 공개문과 크레딧이 마지막 빌드와 같은지
- 제목, 팀명, 계정명에 Unity 이름이 없는지
