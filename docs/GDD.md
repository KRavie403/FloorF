# 번호판 호텔 게임 기획서 (Unity Game Jam 2026)

Nov 6, 2026 · @jump

## 1. 개요

**Floor F(가제)는 건물은 그대로 두고 번호판만 바꿔, 모두가 피하던 4를 행운의 숫자로 만드는 호텔 퍼즐 게임입니다.** 플레이어는 7일 밤 동안 손님을 방에 배정하고, 제한된 횟수로 방 번호판의 숫자를 고칩니다.

| 항목 | 내용 |
| --- | --- |
| 장르 | 싱글 플레이 배치 퍼즐 |
| 플랫폼 | Unity Web 빌드, itch.io 브라우저 실행 |
| 시점 | 고정 카메라 3D 디오라마, 호텔 단면 |
| 조작 | 마우스 클릭과 드래그만 사용 |
| 플레이 시간 | 10\~15분, 7일 밤 |
| 게임 언어 | 영어 기본. 심사와 안내가 영어이기 때문입니다 |
| 제작 도구 | Unity, VARCO 3D, VARCO Sound, Claude |

### 테마 해석

테마의 첫 번째 정의는 "a person believes", 즉 사람이 믿는 숫자입니다. 그래서 이 게임의 명제는 **"숫자에는 죄가 없고, 믿음이 운을 만든다"** 입니다.

- **믿음:** 손님은 방이 아니라 번호판을 믿습니다. 같은 방이라도 번호가 바뀌면 손님의 밤이 달라집니다.
- **긴장:** 손님들의 눈을 피해 번호판을 몰래 바꾸는 긴장이 있습니다. 무작위 요소와 돈을 거는 요소는 없습니다.
- **긍정적 의미:** 불길한 4를 피하는 데서 시작해, 4가 누군가의 행운의 숫자가 되는 결말로 끝납니다.
- **숫자 고유 규칙:** 자릿수, 반복 숫자, 자릿수 합, 오름차순은 색이나 기호로 대체할 수 없습니다.

### 채점 목표

| 항목 | 목표 | 달성 수단 |
| --- | --- | --- |
| 테마 (10점 만점) | 원점수 5 | 숫자를 빼면 판정, 퍼즐, 결말이 모두 사라짐 |
| 디자인 (5점) | 5 | 첫 밤이 튜토리얼이고, 놓기 전에 결과가 미리 보임 |
| 아트·오디오 (5점) | 4\~5 | 카툰 호텔 한 가지 스타일, 숫자와 소리를 연결 |
| 콘셉트 (5점) | 5 | 메커닉 하나, 결말 하나, 불필요한 경영 요소 없음 |

### 확정 사항과 가정

- **확정:** 미신 호텔을 기반으로 번호판 교체를 핵심 메커닉으로 삼습니다. 에셋은 VARCO, 코드는 Claude로 만듭니다.
- **가정:** 시점은 앞서 추천한 3D 디오라마입니다. 3D 오브젝트 생성 계획을 근거로 판단했습니다.
- **확정:** 인원은 1명 기준으로 일정을 잡았습니다.
- **가정:** 제목 Floor F는 임시입니다. 한국 엘리베이터의 F층에서 따왔습니다.

## 2. 핵심 게임플레이

**한 밤은 손님 맞이, 몰래 교체, 소등의 세 단계이며 평균 1\~2분이 목표입니다.** 손님은 한 명씩 도착하고, 방에 넣는 순간 결과가 정해집니다. 손님은 잠들었다가 가끔 문을 열고 내다보며, 플레이어는 그 눈을 피해 번호판을 바꿉니다.

### 스토리

플레이어는 할머니의 오래된 호텔을 물려받습니다. 엘리베이터에는 4 대신 F가 적혀 있고, 그 층은 아무도 들어가지 않습니다. 엔딩에서 할머니의 답장이 그 층을 40년 동안 두려워했다고 고백하고, 마지막 문장 "No number is unlucky. Only unloved."로 이어집니다.

오프닝의 쪽지가 4의 두 얼굴을 함께 보여줍니다. "Here, 4 sounds like death, so we call that floor F. Yet my clover has four leaves. F isn't cursed. Just lonely." 미신을 모르는 심사위원도 설정을 바로 이해하고, 같은 4가 네잎클로버에서는 행운이라는 복선과 엔딩의 "unloved"로 이어지는 "lonely"가 처음부터 깔립니다.

### 오프닝: 4가 없는 카운트다운

**오프닝은 약 30초이며, 첫 5초에 빠진 숫자로 테마를 전달합니다.** 언제든 건너뛸 수 있고, 말이 달라도 숫자 하나가 없다는 것은 누구나 알아챕니다.

| 시간 | 장면 | 플레이어 |
| --- | --- | --- |
| 0\~6초 | 검은 화면에 옛날 영화 카운트다운 `5, 3, 2, 1`. 4의 자리는 숫자 대신 테두리 없는 원이 잠깐 나타나 네잎클로버 화분(M30)의 잎 일부를 아주 가까이 보여준 뒤 사라짐. 무엇인지 알아보기 어렵게 하고, 소리는 끊김 | 지켜봄 |
| 6\~12초 | 엘리베이터 버튼판만 보임. "Which floor?" | 1, 2, 3, F 중 선택 |
| 12\~22초 | 1, 2, 3은 평범한 층이 열림. F는 조명이 깜빡이고 문이 열리지 않음 | 직접 눌러봄 |
| 22\~30초 | 할머니의 편지 두 장이 겹쳐 떨어짐. 첫 장은 부탁과 배경 문장, 클릭하면 첫 장이 왼쪽으로 미끄러져 빠졌다가 지침서 뒤로 들어가고, 둘째 장 지침서가 나옴. 글자는 종이에 그어진 줄 위에 맞춰 씀 | 편지와 지침서 클릭 |
| 이후 | 카메라가 뒤로 빠지며 호텔 전체가 나타나고 1일차 시작 | 바로 플레이 |

할머니의 쪽지에는 "일주일만 호텔을 맡아 달라"는 부탁을 넣습니다. 밤이 7개라는 것을 화면의 진행 숫자 대신 이야기로 알려줍니다.

엔딩은 7일차 결과 뒤 호텔이 어두워지고, 1층부터 F층까지 층마다 방 불이 켜지며 손님들이 문 앞에서 환호하는 장면으로 시작합니다. F층에서는 리본 장식(M34)이 걸리고 잠시 머뭅니다. 카메라가 엘리베이터 F 버튼으로 다가가고, F판이 떨어지며 버튼이 금색 4로 바뀐 뒤 호텔 전체로 물러납니다. 이어서 다음 날 아침 책상 위 신문 컷신이 나옵니다. 책상에는 호출 벨(M16), 복주머니(M32), 열쇠(M18)가 놓여 있고, 책상만 스포트라이트로 비춘 채 카메라가 신문으로 다가가 "Floor 4 opens at last" 헤드라인을 보여줍니다. 마지막으로 같은 카운트다운을 `5, 4, 3, 2, 1`로 다시 보여주고, 4에서 오프닝과 같은 원이 열린 뒤 화면 전체로 넓어지며 카메라가 화분 아래에서 위로 물러나 네잎클로버 화분 전체가 드러나고 4가 온전한 화음으로 울립니다. 이어서 오프닝과 같은 쪽지에 쓴 할머니의 답장이 떨어져 5초 머뭅니다. 엔딩 대사와 기록이 검은 화면에 나온 뒤 크레딧이 서서히 나타납니다. 오프닝의 원은 이 장면의 떡밥입니다. 표현은 "세상에서 4가 사라졌다"가 아니라 "이 호텔이 4를 피한다"로 유지합니다. 104호처럼 4가 든 방은 그대로 있기 때문입니다.

### 한 밤의 흐름

1. **손님 도착:** 프런트에 손님이 한 명씩 서고, 다음 손님 한 명이 미리 보입니다.
2. **체크인:** 손님 카드를 빈 방으로 드래그합니다. 놓기 전에 별이 미리 보이고, 놓는 순간 손님이 반응하고, 엘리베이터에서 내려 방까지 걸어 들어가면 외벽과 문이 생깁니다.
3. **몰래 교체:** 맞는 방이 없거나 이미 들어간 손님을 더 기쁘게 하고 싶으면 번호판 칸을 클릭해 숫자를 고릅니다. 막 체크인한 방은 손님이 잠들 때까지 바꿀 수 없고, 나사를 푸는 데 1.2초가 걸립니다.
4. **내다보기:** 잠든 손님이 가끔 깨어 문을 열고 복도를 내다봅니다. 자기 방 번호판을 바꾸는 중에 내다보면 들키고, 그 교체는 취소됩니다. 다른 방 손님은 상관하지 않습니다.
5. **소등:** 모든 손님이 체크인하면 마감 버튼이 나타납니다. 마감을 누르면 불이 꺼지고 방마다 결과가 켜집니다.
6. **다음 날 아침:** 목표를 채우면 다음 밤으로 넘어가고, 아니면 같은 밤을 다시 합니다.

### 밤의 목표

- **별 목표:** 체크인한 손님들의 별 합계가 목표 이상이어야 합니다.
- **F층 목표:** 4일차부터 F층에서 Lucky 이상을 받은 손님이 목표 이상이어야 합니다.
- **불만 한도:** 손님에게 들킬 때마다 불만이 1건 쌓이고, 3건이면 영업 정지되어 그 밤을 다시 합니다.

### 전체 서사

일주일의 전반부는 F층을 빼고 쉬운 손님으로 규칙을 가르칩니다. 4일차에 손님이 늘어 F층을 열어야 하고, 플레이어는 숙박 후기로 4의 소문을 바꿉니다. 7일차에는 F판을 떼고 마침내 401\~404호를 달고 만실을 맞습니다. 마지막 장면은 온전한 카운트다운 뒤에 엘리베이터 F 버튼이 4로 바뀌는 것입니다.

층마다 엘리베이터 옆에 작은 협탁이 있고, 1~3층 협탁에는 꽃병이, F층 협탁에는 클로버 화분이 놓여 있습니다. F층 화분(M43)에는 처음엔 작은 싹(M44)만 있고, F층의 좋은 밤이 3번 쌓일 때마다 잎 두 장(M45), 잎 세 장(M46)으로 식물만 바뀌며 자랍니다. 9번째에는 화분째 온전한 네잎클로버(M30)로 바뀝니다. 단계가 오르는 밤에는 식물이 통통 튀며 자란 것을 보여줍니다. 클로버는 4라서 특별한 것이 아니라 아껴 준 만큼 자라는 물건이며, 손님마다 무서워하는 숫자가 다르듯 어떤 숫자든 의미는 사람이 붙인다는 주제를 보여줍니다. 오프닝 편지가 "Yet my clover has four leaves."로 이 클로버를 짚고, 2일차 시작 문구가 다시 떠올리게 하며, 엔딩에서 카메라가 이 클로버를 비춥니다.

### 첫 1분

| 시간 | 플레이어 경험 | 목적 |
| --- | --- | --- |
| 0\~10초 | 오프닝 뒤 호텔 전체와 프런트의 첫 손님을 봄 | 화면 파악 |
| 10\~25초 | 3을 좋아하는 손님을 103호로 끌어 금빛 숫자와 별 2개를 봄 | 자릿수 판정 학습 |
| 25\~35초 | 다음 손님을 104호에 대보고 빨간 4와 Scared를 봄 | 공포 숫자 학습 |
| 35\~55초 | 7을 좋아하는 손님에게 맞는 방이 없어, 손님들이 잠든 틈에 104를 107로 고침 | 핵심 메커닉 체험 |
| 55\~60초 | 마감을 누르자 불이 꺼지고 세 방에 행운이 켜짐 | 보상 |

## 3. 시스템 상세 규칙

**모든 판정은 번호판 세 글자로 계산되며, 무작위 요소는 없습니다.** 긴장은 잠들고 깨어나는 손님들에게서 나옵니다. 이 장의 규칙과 수치가 코드 구현의 기준입니다.

### 호텔 구조

- 호텔은 4개 층, 층마다 4개 방으로 총 16개 방입니다.
- 번호판은 세 칸입니다. 첫 칸은 층, 둘째와 셋째 칸은 문 번호입니다.
- 1\~3층 초기 번호판은 101\~104, 201\~204, 301\~304입니다.
- 4층 초기 번호판은 F01\~F04입니다. 7일차에는 401\~404로 시작합니다.
- 호텔 안에 같은 방 번호가 두 개 있을 수 없습니다. 이미 있는 번호를 만들려고 하면 교체가 막히고 그 순간 이 규칙을 안내합니다. 방 번호의 순서는 따지지 않습니다. 점수에서 F는 4가 아니므로, 4를 기피하는 손님도 F01에 문제없이 묵습니다. F 칸도 다른 숫자처럼 0\~9로 바꿀 수 있습니다.
- 번호판은 매일 밤 초기값으로 돌아갑니다. 손님이 떠나면 들키지 않게 되돌린다는 설정입니다.

### 손님 점수

손님은 체크인한 방의 번호판 세 칸을 읽고 점수를 냅니다. 체크인한 뒤에 번호판이 바뀌면 그 손님의 점수도 바로 바뀝니다.

| 조건 | 점수 | 비고 |
| --- | --- | --- |
| 행운 숫자 한 칸마다 | +2 | 777호에 7을 믿는 손님이면 +6 |
| 공포 숫자 한 칸마다 | -3 | 404호에 4를 피하는 손님이면 -6 |
| 수집가: 같은 숫자 2칸 | +4 | 3칸이면 +6. 101호처럼 원래 번호도 해당 |

F는 숫자가 아니므로 행운이나 공포로 세지 않고, 자릿수 합에서는 0으로 계산합니다.

| 점수 | 결과 | 별 | 방 연출 |
| --- | --- | --- | --- |
| 6 이상 | Jackpot | 3 | 금빛 폭죽 |
| 2\~5 | Lucky | 2 | 따뜻한 금빛 조명 |
| 0\~1 | Calm | 1 | 평범한 조명 |
| 음수 | Scared | 0 | 빨간 깜빡임 |

**예시:** 7을 믿고 4를 피하는 손님을 407호에 넣으면 +2와 -3으로 -1점, Scared입니다. 같은 방을 F07로 두면 +2점, Lucky입니다. 방은 같고 번호판만 달라졌습니다.

### 번호판 교체

- 칸 하나를 다른 글자로 바꿀 때마다 드라이버 1개를 씁니다.
- 같은 칸을 여러 번 고쳐도 초기값과 다른 칸 수만 셉니다. 원래 값으로 되돌리면 드라이버가 돌아옵니다.
- 교체 가능 값은 0\~9입니다. F는 초기 상태로만 존재합니다.
- 손님이 묵고 있는 방의 번호판도 바꿀 수 있지만, 체크인 직후 손님이 잠들기 전에는 안내가 나오며 바꿀 수 없습니다. 손님이 내다보는 중에는 막지 않으며, 바꾸려 하면 그대로 들킵니다. 바꾸면 그 손님의 점수가 바로 다시 계산됩니다.
- 숫자를 고른 뒤 그 번호판을 누르고 있는 동안만 나사가 풀리며, 모두 1.2초를 채우면 숫자가 바뀝니다. 손을 떼면 진행이 멈춘 채 남고, 다시 누르면 이어서 풉니다. 누르고 있는 동안 그 방 손님이 내다보면 들킵니다. 손을 뗀 동안에는 들키지 않습니다. 한 번에 한 번호판만 풀 수 있습니다. 푸는 동안 번호판 아래에 호두색 홈을 따라 황동 막대가 차오르고, 막대 끝의 나사 머리가 세 바퀴 돌아갑니다.
- 그 방 손님이 내다보기 직전 경고(불빛 깜빡임) 중에 교체를 마치면 "아슬아슬" 연출이 나옵니다. 점수에는 영향이 없습니다.
- 7일차의 4층 첫 칸은 잠겨 있어 4를 바꿀 수 없습니다.

### 불빛과 내다보기

체크인한 손님은 깨어 있어 방에 불이 켜져 있고, 잠시 뒤 잠들면 불이 꺼집니다. 잠든 손님은 가끔 깨어 문을 열고 복도를 내다봅니다. 한 층에서는 동시에 한 명만 내다봅니다.

| 상황 | 결과 |
| --- | --- |
| 막 체크인해 불이 켜진 방 | 번호판을 바꿀 수 없음, 안내 문구 표시 |
| 불이 꺼진 방(빈 방 또는 잠든 손님) | 나사 풀기 완료 후 번호판이 바뀌고 드라이버 1개 사용 |
| 나사를 푸는 동안 그 방 손님이 내다봄 | 들킴. 교체가 취소되고 드라이버는 그대로 |
| 3번 들킴 | 불만 3건, 영업 정지 컷신 뒤 그 밤을 다시 함 |

손님이 든 방은 외벽과 문이 생겨 안이 보이지 않습니다. 깨어 있으면 문 아래로 빛이 새고, 잠들면 빛이 꺼집니다. 내다보기 1.6초 전부터 방 불빛이 깜빡이고 문틈에 작은 네모 불빛이 먼저 켜지며, 이어서 문이 덜컹거리며 사각형 빛이 아래로 쭉 새어 나오며, 그 뒤 문이 열리면 빛이 부채꼴로 바닥에 퍼지고 손님이 잠시 나왔다 들어갑니다. 빛은 실시간 조명 대신 발광 재질로 표현합니다. 깨어 있는 시간, 내다보는 간격과 시간은 밤 데이터로 정하고, 뒤의 밤일수록 내다보는 간격이 짧아집니다.

### Jackpot 선물

Jackpot을 받은 손님은 감사의 뜻으로 행운의 드라이버를 하나 줍니다. 그 밤의 드라이버가 1개 늘어나므로 3별을 노릴 이유가 생깁니다. 선물은 체크인할 때 한 번만 받고, 돈이나 팁은 쓰지 않습니다.

### 겁먹은 손님 민원

밤 결과가 Scared인 손님은 다음 날 아침 한 명당 민원 1건을 넣습니다. 그래서 다음 밤은 그 수만큼 민원이 쌓인 상태로 시작하고, 시작할 때 "어젯밤 겁먹은 손님 N명이 민원을 넣었어요"를 안내합니다. 번호판을 바꾸다 들킨 민원은 그 밤에만 적용되고 다음 날로 넘어가지 않습니다. 같은 밤을 다시 할 때는 그 밤을 처음 시작한 민원으로 다시 시작합니다. 1일차에는 첫 손님이 Scared가 되는 순간 이 규칙을 안내합니다.

밤마다 민원 한도는 시작부터 꽉 차지 않도록 계산합니다. 전날 밤을 통과하는 해답 중 Scared 손님이 가장 많은 경우를 해답 검색기로 구해 maxScared라 하면, 다음 밤 민원 한도는 max(maxScared + 1, 2)입니다. 1일차 한도는 2입니다. 2026-11-14에 잰 maxScared는 1\~7일차 순서로 0, 1, 1, 1, 2, 2, 2이고, 그래서 민원 한도는 2, 2, 2, 2, 2, 3, 3입니다. 검색기가 놓친 경우를 대비해 넘어오는 민원은 한도보다 1 작은 값을 넘지 않게 자릅니다.

### 영업 정지

불만이 그 밤의 민원 한도만큼 쌓이면 영업 정지 컷신이 나옵니다. 프런트 전화가 울리고 불만 쪽지가 쌓인 뒤, 호텔 정면에 CLOSED 도장이 찍힙니다. 1일차부터가 아니라 그 밤만 다시 합니다. 엔딩을 보지 못하고 떠나는 플레이어를 줄이기 위해서입니다. 대신 다음 날 신문에 영업 정지 기사가 실리고, 엔딩에 영업 정지 횟수를 보여줍니다.

### 믿음 게이지

4에 대한 믿음은 F층 Lucky 손님 수의 누적값입니다. 4\~6일차 목표의 합이 9이므로 7일차 시작 값은 최소 9입니다. 이 값은 게임 상태 판정이 아니라 연출에 쓰입니다.

| 믿음 | 신문 헤드라인 | 변화 |
| --- | --- | --- |
| 0\~2 | "Nobody sleeps on F." | F층이 어둡고 먼지가 낌 |
| 3\~5 | "Guest sleeps well on F. Coincidence?" | 복도에 불이 들어옴 |
| 6\~8 | "Lucky F? Rumors spread." | 꽃과 카펫이 놓임 |
| 9 이상 | "Four. The new lucky number?" | F판을 떼고 4를 달 준비가 끝남 |

손님 구성은 밤별 데이터로 고정합니다. 4\~6일차의 F층 목표를 넘겨야만 다음 밤으로 넘어가므로, 플레이어가 믿음을 만든 결과로 손님이 바뀌는 흐름이 유지됩니다.

### 결과 판정 순서

1. 불만이 그 밤의 민원 한도만큼 쌓이면 그 자리에서 영업 정지되고 그 밤을 다시 합니다.
2. 모든 손님이 체크인한 뒤 마감 버튼을 누르면 소등합니다.
3. 소등 순간의 번호판으로 손님별 별을 합산합니다.
4. 예민한 손님은 바로 옆방(같은 층, 문 번호 1 차이) 손님이 Scared이면 그 수만큼 결과가 한 단계씩 내려갑니다. 한 층의 네 방이 모두 Lucky 이상이면 그 층마다 별 +2를 더합니다. 그다음 실제 4층의 Lucky와 Jackpot 손님 수를 셉니다.
5. 별 목표와 F층 목표를 모두 충족하면 성공입니다.

## 4. 콘텐츠

**손님은 4종, 밤은 7개이며 모든 밤은 번호판을 고치지 않으면 깰 수 없도록 맞췄습니다.** 아래 수치는 탐색 시뮬레이터로 확인했습니다. 시뮬레이터는 불빛과 내다보기를 다루지 않으므로, 내다보는 간격과 난이도는 사람의 플레이 테스트로 맞춥니다.

### 손님 유형

| 유형 | 최초 등장 | 규칙 | 플레이어의 고민 |
| --- | --- | --- | --- |
| 믿는 손님 (Believer) | 1일차 | 행운 숫자와 공포 숫자를 하나씩 가짐 | 어느 방의 어느 칸을 고칠까 |
| 수집가 (Collector) | 3일차 | 어떤 숫자든 2칸이 같으면 +4, 3칸이 같으면 +6 | 같은 숫자가 겹치는 방을 누구에게 줄까 |
| 회의론자 (Skeptic) | 5일차 | 기본 +1, 번호판의 4 한 칸마다 +2 (104는 3점 별 2개, 444는 7점 별 3개). 기피 숫자 없음 | 4가 많은 방에서 미신이 틀렸음을 증명 |
| 예민한 손님 (Light sleeper) | 3일차 | 믿는 손님과 같은 점수. 바로 옆방 손님이 Scared이면 결과가 한 단계 내려감 | 옆방에 누구를 넣고, 누구를 겁주지 말까 |

행운의 의미는 사람의 믿음으로만 표현합니다. 국적이나 인종을 손님 시각에 연결하지 않아 고정관념과 차별 표현을 피합니다.

### 손님 카드 텍스트

숫자별 한 줄은 카드에 표시합니다. 심사위원이 문화적 의미를 게임 안에서 배우게 하는 장치입니다. 문화 설명은 출시 전에 한 번 더 확인합니다.

| 숫자 | 카드 문구 |
| --- | --- |
| 1 | "One is a fresh start." |
| 2 | "Good things come in pairs." |
| 3 | "Third time lucky." |
| 5 | "Five fingers, a helping hand." |
| 6 | "Six means things go smoothly." |
| 7 | "Lucky seven, of course." |
| 8 | "Eight sounds like fortune." |
| 9 | "Nine sounds like lasting." |
| 4 | "Four? I had the best night of my life." |

### 7일 일정 표

| 밤 | 열린 층 | 손님 | 드라이버 | 별 목표 | F층 목표 | 내다보기 간격 | 새 요소 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1층 | 3 | 1 | 6 | - | 8초 | 체크인, 불빛, 몰래 교체 |
| 2 | 1\~2층 | 5 | 2 | 9 | - | 7초 | 내다보기 |
| 3 | 1\~3층 | 7 | 3 | 11 | - | 6.5초 | 수집가 |
| 4 | 전체 | 10 | 3 | 16 | 2 | 6초 | F층 |
| 5 | 전체 | 12 | 4 | 19 | 3 | 5.5초 | 회의론자 |
| 6 | 전체 | 14 | 5 | 23 | 4 | 5초 | 4를 믿는 손님 |
| 7 | 전체 | 16 | 5 | 27 | 4 | 4.5초 | F판 제거, 만실 |

### 밤별 손님 데이터

화면의 밤 표시는 Night 1\~7입니다. 4일차도 그대로 4일차로 표시합니다. 표기는 행운/공포입니다. 8/4는 8을 믿고 4를 피하는 손님입니다. C는 수집가, S는 회의론자, z가 붙은 손님은 예민한 손님입니다. 손님은 표의 순서대로 도착합니다.

| 밤 | 손님 목록 (도착 순서) |
| --- | --- |
| 1 | 3/4, 2/4, 7/4 |
| 2 | 8/4, 7/4, 2/9, 3/4, 1/3 |
| 3 | 8/4, 7/4z, 9/4, 5/4, 2/9, C, 6/4 |
| 4 | 8/4, 7/4z, 7/9, 9/4, 5/4, 6/4, 3/4, 1/4, C, 2/9 |
| 5 | 8/4, 8/9, 7/4z, 7/3, 9/4, 5/4, 6/4, 2/9, S, 1/4, C, 3/9 |
| 6 | 8/9, 8/3, 7/9, 7/4z, 9/3, 5/9, 6/4, 4/9, 3/4, 2/4, 1/9, S, C, 6/9 |
| 7 | 4/9, 4/3, 4/9, 4/0, 8/9, 8/3z, 7/9, 7/3, 9/3, 5/9, 6/3, 2/9, 3/9, 5/4, C, 2/3 |

### 밤별 밸런스 검증 결과

값은 시뮬레이터가 찾은 해답이므로 최댓값이 아니라 최소 보장값입니다. 드라이버 0개열은 번호판을 고치지 않았을 때 얻은 최고 별입니다. 2일차부터는 목표를 찾은 최고 별보다 1\~2 낮게 잡아, 한 번 들켜도 만회할 여유를 둡니다. Jackpot 선물은 계산에 넣지 않았습니다.

| 밤 | 별 목표 | 찾은 최고 별 | 보너스 포함 | 드라이버 0개 별 |
| --- | --- | --- | --- | --- |
| 1 | 6 | 6 | 6 | 5 |
| 2 | 9 | 10 | 10 | 8 |
| 3 | 11 | 12 | 12 | 9 |
| 4 | 16 | 17 | 17 | 14 |
| 5 | 19 | 21 | 23 | 17 |
| 6 | 23 | 25 | 27 | 20 |
| 7 | 27 | 29 | 33 | 22 |

2026-11-11에 예민한 손님과 층 전체 보너스를 넣은 뒤 다시 쟀습니다. 보너스 포함 열은 층 전체 보너스(+2)를 더한 별입니다. 5~7일차는 보너스를 챙기면 여유가 4~6개로 커지지만, 끝까지 플레이하기 쉽도록 목표는 그대로 둡니다.

### 대사

| 시점 | 대사 |
| --- | --- |
| 오프닝 쪽지 | "Please mind my hotel for seven nights." |
| 오프닝 | "Here, 4 sounds like death, so we call that floor F." / "Yet my clover has four leaves." / "F isn't cursed. Just lonely." |
| 지침서 제목 | "A few hotel secrets" |
| 지침서 | "Love and fear live in numbers." / "A plate is only a plate." / "Numbers climb the hall." / "Mind the lit rooms." / "Be kind to F." (규칙을 직접 설명하지 않고 힌트만 줌) |
| F층 목표 표기 | "Good nights on F" (F층의 Lucky와 Jackpot 손님 수. 할머니의 소원으로 연결) |
| 1일차 힌트 | "Guests don't read rooms. They read numbers." 보조 문장: "Drag the guest card onto a room." |
| 번호판 힌트 | "Same room. New number." 보조 문장: "Click a digit on an empty plate. (1 screwdriver each)" 맞는 빈 방이 없을 때 나옴 |
| 1일차 불빛 | "Sleeping guests still peek out." 보조 문장: "Lit rooms are awake. Wait for the light to go out." |
| 1일차 마감 | "Everyone is in." 보조 문장: "Check the stars, then ring the desk bell." |
| 2일차 시작 | "Nana's clover keeps watch from the desk. Four leaves, still green." |
| 3일차 시작 | "F is still boarded up. Nobody has slept there in forty years." |
| 4일차 시작 | "We are out of rooms. Nana's key opens F. If one guest sleeps well up there, people will start talking." |
| 5일차 시작 | "Word got around. Tonight they peek more often." |
| 6일차 시작 | "Someone asked for F. By name." |
| 7일차 시작 | "Tonight we take the F down." |
| 영업 정지 다음 신문 | "Hotel closed after complaints. Reopens tonight." |
| 실패 | "Bad night. The numbers go back at dawn. Try again." |
| 엔딩 할머니 답장 | "I hid that floor for forty years, afraid of a single number. You just loved it. Thank you." (forty에도 4가 들어 있음) |
| 엔딩 | "No number is unlucky. Only unloved." |
| 엔딩 신문 헤드라인 | "Floor 4 opens at last" / "The hotel that hid a number now has a fourth floor." |
| 타이틀 | "Floor F" / "A grand hotel with no fourth floor." / 안내 문구 "Click the hotel to open" |

## 5. UI/UX와 카메라

**화면은 호텔 단면 하나이고, 플레이어가 놓기 전에 결과를 알 수 있어야 합니다.** 미리보기가 있어야 긴 설명 없이도 규칙을 익히며, 디자인 5점 기준인 "별도 안내 없는 학습"이 가능합니다.

### 화면 배치 (1280×720 기준)

| 위치 | 요소 | 내용 |
| --- | --- | --- |
| 중앙 | 호텔 단면 | 화면의 약 70%. 4층 위에 지붕, 왼쪽에 엘리베이터 |
| 왼쪽 위 | 신문 | 밤 번호, 헤드라인 |
| 오른쪽 위 | 목표 표시 | 별 수치, F층 목표, 불만 건수 |
| 오른쪽 중앙 | 드라이버 | 드라이버 아이콘(I24)과 "Changes left"(남은 교체) 라벨, 남은 드라이버 수 |
| 하단 | 프런트 | 지금 손님 카드와 다음 손님 카드 |
| 왼쪽 아래 | 다시 하기 | 밤 초기화 |
| 오른쪽 아래 | 마감 | 모든 손님이 체크인하면 나타나는 버튼 |

### 조작

| 입력 | 동작 |
| --- | --- |
| 손님 카드를 빈 방으로 드래그 | 체크인. 방 위에 올리면 별 미리보기 |
| 번호판 칸 클릭 | 숫자 선택판 열기 |
| 선택판의 0\~9 클릭 | 나사 풀기 준비 |
| 그 번호판을 누르고 있기 | 누르는 동안 나사가 풀림. 합계 1.2초가 되면 숫자 변경, 떼면 멈춤 |
| 방 위에 마우스 올리기 | 번호판 확대 표시 |
| 마감 버튼 클릭 | 소등하고 결과 보기 |

### 번호판 가독성

숫자는 게임의 전부이므로 3D 위에 작게 두지 않습니다. 번호판은 각 방 앞쪽에 크게 붙이고, 글자는 TextMeshPro로 그립니다. 1280×720에서 숫자 높이 최소 22픽셀을 유지합니다. 손님이 든 방 문 옆 벽에는 객실 태그를 겁니다. 크림색 태그에 금색 동그라미로 좋아하는 숫자, 빨간 동그라미로 싫어하는 숫자를 보여 줍니다. 번호판의 행운(금색)과 공포(빨강) 색을 그대로 써서 글자 없이 읽히게 합니다. 예민한 손님은 남색 태그, 수집가는 금색 동그라미에 ==, 회의론자는 금색 동그라미에 4를 표시합니다. 회의론자는 4가 있어도 별 2개가 최대이므로, 회의론자 방의 별 칸은 2개만 보여 줍니다. 배정 중 손님의 지금 결과가 Scared이면 태그 테두리가 빨갛게 바뀌고 비스듬히 기울어, 겁먹은 방을 바로 알 수 있습니다.

### 피드백

| 상황 | 시각 | 소리 |
| --- | --- | --- |
| 행운 숫자 일치 | 해당 칸 금빛 강조 | 소리 없음 (체크인 소리와 겹쳐 S06은 쓰지 않음) |
| 공포 숫자 일치 | 해당 칸 빨간 강조 | 낮은 둥 소리 |
| 체크인 | 손님이 방 안에서 Idle 동작 | 톡 놓이는 소리 |
| 번호판 교체 | 번호판이 한 바퀴 돌고 드라이버가 빠짐. 손님이 든 방이면 별 줄이 튀고 옆에 +1, -1이 떠오름 | 나사 소리, 별이 오르면 밝은 차임, 내리면 낮은 둥 |
| 나사 풀기 대기 | 숫자를 고른 뒤 누르기 전까지 번호판 위에 "꾹 눌러서 풀기"가 깜빡이며 남음 | 없음 |
| 나사 풀기 중 | 누르고 있는 동안 번호판이 떨리고 나사 머리가 커지며 진행 막대가 참. 손을 떼면 멈춘 채 남음 | 누르는 동안 나사 소리 반복 |
| 아슬아슬 | 경고 중에 교체를 마치면 번호판이 튀고 그 위로 "휴!"가 떠오름 | 숨 돌리는 소리 |
| 들킴 | 문을 연 손님 머리 위에 @#$%! 말풍선, 교체 취소, 불만 1건 | 작은 헛기침 |
| 3번 들킴 | 영업 정지 컷신: 전화 벨, 불만 쪽지, CLOSED 도장 | 경고 벨 |
| 밤 결과 | Scared, Calm, Lucky, Jackpot 순으로 같은 결과의 방이 한 번에 켜지고 손님이 동작 | 결과 종류마다 한 번, 음계 상승 |

### 카메라

- 카메라는 정면에서 살짝 위로 놓인 원근 투영입니다. 시야각은 20\~25도입니다.
- 플레이어가 카메라를 조작하지 않습니다.
- 밤 결과에는 호텔 전체로 서서히 당긴 뒤 결과 종류별로 방을 한꺼번에 비춥니다.
- 엔딩에는 엘리베이터 버튼으로 클로즈업합니다.

### 화면 흐름

타이틀, 오프닝, 밤 플레이, 밤 결과, 엔딩, 크레딧 순서입니다. 모든 화면이 한 씬에서 이어지므로 로딩이 없습니다. 화면 맨 오른쪽 위, 목표 표시 오른쪽에 매달린 종 줄을 당기면 딸랑 소리와 함께 설정창이 열립니다. 종 줄은 오프닝과 엔딩 동안 숨깁니다. 종 줄은 평소에 천천히 흔들리고, 마우스를 올리면 살짝 당겨집니다. 설정창은 게임을 멈추고 전체, 음악, 효과음 음량과 계속하기(I14), 타이틀로 가기(I15) 아이콘을 제공합니다. 밤 다시 하기는 화면 왼쪽 아래 Restart night 버튼으로 둡니다. 손님이 모두 들어오면 오른쪽 아래에 데스크 벨(I21)이 흔들리며 나타나고, 누르면 벨 소리와 함께 밤으로 넘어갑니다. 방 결과에는 Lucky, Scared 같은 글자를 쓰지 않고 별, 불빛 색, 손님 동작으로만 보여줍니다. 7일차 결과창은 버튼 없이 3초 뒤 엔딩으로 넘어가고, 크레딧의 Play again은 타이틀로 돌아갑니다.

## 6. 아트 디렉션과 VARCO 3D 에셋

**스타일은 과장된 카툰 호텔 하나로 고정합니다.** 둥글고 과장된 형태와 단색 위주의 재질은 미신과 소문 이야기에 어울리고, 손님의 감정은 3D 몸짓으로 보여줍니다.

### 생성 원칙

- **글자는 생성하지 않습니다.** 숫자와 로고 문자는 모두 Unity 텍스트로 그립니다. AI가 만든 글자는 깨지기 쉽습니다.
- **방 구조는 생성하지 않습니다.** 벽과 바닥은 Unity에서 단순한 상자로 만들고, 생성 에셋은 소품에만 씁니다.
- **손님은 유형마다 따로 만듭니다.** 실루엣이 다른 T자세 캐릭터 5종을 각각 리깅합니다. 한 밤에 많이 나오는 믿는 손님은 색 변형 3종을 더합니다.
- **같은 스타일 문구를 모든 프롬프트 앞에 붙입니다.** 에셋 간 통일감이 아트 채점의 핵심입니다.
- **한 종류당 3회 이내로 생성합니다.** 그 뒤에도 안 나오면 Unity 기본 도형으로 대체합니다.
- **모든 생성물을 기록합니다.** 파일명, 도구, 프롬프트를 남겨야 AI 공개문을 정확히 쓸 수 있습니다.

### 색과 조명

| 용도 | 색 | HEX |
| --- | --- | --- |
| 호텔 벽 | 크림색 | #E8D9B8 |
| 바닥과 가구 | 호두 갈색 | #6B4A32 |
| 번호판 | 낡은 놋쇠 | #B98A3E |
| 행운 | 따뜻한 금색 | #FFC94D |
| 공포 | 주홍 빨강 | #D8452E |
| 밤 | 깊은 남색 | #1E2A4A |
| F층 | 차가운 회청 | #5D6B7A |

낮에는 따뜻한 방향광 하나, 밤에는 남색 환경광과 방별 포인트 조명 대신 발광 재질을 씁니다. 방의 뒷벽과 옆벽은 배정 중에 은은하게 발광해 밤에도 호텔 안이 어둡지 않게 보이고, 밤 공개 때만 어두워집니다. 실시간 조명은 세 개만 더합니다. 호텔 정면 위에서 건물 전체를 비추는 스포트라이트 하나(밤 공개 때 35%로 약해짐)와 가로등 두 개의 점광원이며, 모두 그림자를 끕니다. 손님이 체크인해 엘리베이터에서 내릴 때는 그 층 엘리베이터 위에서 스포트라이트가 1초쯤 켜졌다 꺼집니다(평소에는 꺼져 있음). 이 스포트라이트는 엔딩에서 F판이 떨어지는 순간 F층 천장 조명으로 다시 쓰고, 엔딩 신문 컷신의 책상 스포트라이트 하나는 컷신 동안에만 켭니다. 화면 가장자리는 비네트로 어둡게 해 호텔에 시선을 모읍니다.

### 스타일 문구

모든 3D 프롬프트 앞에 아래 문장을 붙입니다.

```text
Stylized cartoon 3D prop, chunky exaggerated shapes, soft rounded edges, flat bold colors, simple clean surfaces, playful luxurious grand hotel style, polished brass and velvet accents, matte finish, single isolated object, no text, no numbers, no logo
```

### 3D 에셋 목록

| ID | 에셋 | 파일명 | 프롬프트 본문 | 우선순위 |
| --- | --- | --- | --- | --- |
| M01 | 믿는 손님 | Model\_M01\_Guest.fbx | 완료. 올리브 트위드 스리피스 정장을 입은 통통한 카툰 신사. 다른 손님 생성 때 스타일 참조로 사용 | P0 |
| M02 | 수집가 | Model\_M02\_Collector.fbx | cute chubby cartoon woman collector, bright patterned coat, short hair, small round glasses, full body, T-pose, arms straight out, legs apart | P0 |
| M03 | 믿는 손님 변형 (구 수비학자) | Model\_M03\_Numerologist.fbx | chubby cartoon old scholar, long plain robe, round glasses, white beard, full body, T-pose, arms straight out | P0 |
| M04 | 믿는 손님 변형 (구 감사관) | Model\_M04\_Auditor.fbx | tall thin cartoon auditor, gray suit, square glasses, full body, T-pose, arms straight out, legs apart | P0 |
| M05 | 회의론자 | Model\_M05\_Skeptic.fbx | cartoon young skeptic, plain hoodie, sneakers, messy hair, full body, T-pose, arms straight out, legs apart | P0 |
| M06 | 믿는 손님 색 변형 | Model\_M06\_GuestNavy.fbx, Model\_M06\_GuestBrown.fbx, Model\_M06\_GuestBlack.fbx (텍스처 Texture\_M06\_Guest\_Navy, Black, Brown) | M01 신사의 옷과 머리 색 변형 3종. 텍스처의 UV가 M01과 달라 각각 별도 모델로 쓰고 Mixamo로 리깅. 믿는 손님과 예민한 손님은 도착 순서대로 M01, M03, M04, M06 남색, M06 갈색, M06 검정의 6가지 외형을 돌아가며 쓰고, 손님 카드 초상화도 같은 순서로 맞춤 | P1 |
| M07 | 침대 | Model\_M07\_Bed.fbx | small luxury hotel bed with velvet headboard and silk pillows | P0 |
| M08 | 협탁 | Model\_M08\_Nightstand.fbx | small polished bedside table with brass drawer handle | P1 |
| M09 | 스탠드 램프 | Model\_M09\_Lamp.fbx | small brass table lamp with silk shade | P0 |
| M10 | 안락의자 | Model\_M10\_Armchair.fbx | small velvet armchair with gold legs | P2 |
| M11 | 문 | Model\_M11\_DoorFrame.fbx, Model\_M11\_DoorPanel.fbx | 문틀과 문 패널을 따로 만듦. 패널: small polished wooden hotel room door panel, ornate brass handle | P0 |
| M12 | 빈 번호판 | Model\_M12\_Plate.fbx | blank polished brass rectangular door plate with screws, empty surface | P0 |
| M13 | 엘리베이터 문 | Model\_M13\_ElevatorDoor.fbx | elegant art deco elevator doors with gold frame | P1 |
| M14 | 엘리베이터 버튼판 | Model\_M14\_ElevatorPanel.fbx | art deco elevator button panel with gold trim, blank round buttons | P0 |
| M15 | 프런트 데스크 | Model\_M15\_FrontDesk.fbx | grand marble hotel reception desk with gold trim | P1 |
| M16 | 호출 벨 | Model\_M16\_Bell.fbx | small polished brass reception bell | P2 |
| M17 | 드라이버 | Model\_M17\_Screwdriver.fbx | small cartoon screwdriver, wooden handle | P0 |
| M18 | 열쇠 | Model\_M18\_Key.fbx | ornate brass hotel key with round tag, blank tag | P2 |
| M19 | 화분 | Model\_M19\_FlowerVase.fbx | elegant porcelain vase with fresh flowers | P1 |
| M20 | 지붕 | Model\_M20\_Roof.fbx | grand hotel pitched roof with gold trim | P1 |
| M22 | 책상 표면 | Model\_M22\_DeskSurface.fbx | dark wood desk surface slab | P2 |

P0는 없으면 게임을 출시할 수 없는 에셋입니다. P2는 일정이 밀리면 빼는 에셋입니다.

### 손님 리깅과 애니메이션

손님은 화면에 작게 보이므로 표정보다 몸짓으로 감정을 전달합니다. 손님 5종을 Mixamo에서 자동 리깅하고, Unity에서 Humanoid로 설정해 아래 동작을 공유합니다.

| 상황 | 동작 |
| --- | --- |
| 기본 | Idle |
| Lucky | Cheer |
| Jackpot | Victory |
| Scared | Terrified |
| 엘리베이터에서 방으로 이동 | Walking |
| 내다보기 | Looking Around |
| 들킴 | Angry |

| 동작 | 파일명 |
| --- | --- |
| Idle | Anim\_Guest\_Idle.fbx |
| Cheer | Anim\_Guest\_Cheer.fbx |
| Victory | Anim\_Guest\_Victory.fbx |
| Terrified | Anim\_Guest\_Terrified.fbx |
| Walking | Anim\_Guest\_Walk.fbx |
| Looking Around | Anim\_Guest\_Peek.fbx |
| Angry | Anim\_Guest\_Angry.fbx |

동작 파일은 Mixamo에서 Without Skin으로 받아 `Assets/04. Art/04-01. Models/`에 넣습니다.

M01의 리깅과 Humanoid 설정은 성공했습니다. 다른 모델의 자동 리깅이 실패하면 2D 카툰 손님으로 대체하고, 표정 이미지 3종과 DOTween 동작을 씁니다. Mixamo를 쓰면 이용 조건을 확인하고 크레딧에 넣습니다.

### 글꼴

글꼴은 Google Fonts의 SIL Open Font License 글꼴을 씁니다. 상업 사용과 게임 포함이 허용되고, 크레딧에 이름과 라이선스를 적습니다.

| 용도 | 글꼴 | 이유 |
| --- | --- | --- |
| 제목, 밤 신문 헤드라인 | Limelight | 1920년대 아르데코 호텔 간판 느낌 |
| 엔딩 신문 헤드라인 | Playfair Display SC (Black) | 대비가 강한 대문자 세리프로 신문 1면 제목 느낌 |
| 번호판 숫자 | Oswald (Bold) | 좁고 굵어 세 자리 숫자가 작은 화면에서도 잘 읽힘 |
| 손님 카드, 안내, 설정 | Lora | 손글씨에 가까운 세리프로 편지와 신문 분위기에 맞음 |

Lora를 TMP 기본 글꼴로 지정하고(굵게는 Lora Bold), Limelight, Oswald, Playfair Display SC는 필요한 글자에만 지정합니다. 글꼴 에셋은 동적 SDF로 만들어 ASCII를 미리 넣었습니다.

한국어 글꼴은 각 영문 글꼴의 대체 글꼴(fallback)로 연결해, 같은 글자 상자에서 영문은 원래 글꼴로, 한글은 짝이 되는 한국어 글꼴로 나옵니다.

| 영문 글꼴 | 한국어 글꼴 | 이유 |
| --- | --- | --- |
| Lora, Oswald | 고운바탕 (Regular, Bold) | 따뜻하고 읽기 편한 바탕체로 편지와 안내에 맞음 |
| Limelight | 송명 | 제목에 어울리는 장식적인 명조 |
| Playfair Display SC | 나눔명조 ExtraBold | 신문 1면 제목 같은 굵은 명조 |

한국어 글꼴은 `strings_ko.json`에 쓰인 글자만 정적 SDF 아틀라스로 구워 빌드 크기를 줄입니다. 한국어 문구를 바꾸면 에디터 메뉴 FloorF/Build Korean Fonts를 다시 실행합니다.

### 다국어

영어와 한국어를 지원합니다. 화면 문구는 `Assets/03. Data/strings_en.json`, `strings_ko.json`에 같은 키로 두고 코드에는 키만 씁니다. 처음 실행하면 브라우저 언어가 한국어일 때 한국어로 시작하고, 설정창의 언어 버튼으로 바꾸면 선택을 저장합니다. 번호판, 행운과 공포 숫자, 게임 이름 Floor F와 로고는 번역하지 않습니다. 한국어에서도 F는 Four의 F이고, 엔딩 답장의 "사십 년"에 4(사)가 들어가는 장치를 살립니다.

타이틀에는 시작 버튼이 없습니다. 배경 그림의 호텔이 버튼이며, 마우스를 올리면 창문 불빛이 밝아지고 누르면 문 소리와 함께 정문에 불이 켜진 뒤 오프닝으로 넘어갑니다. 화면 아래 가운데에 "— Click the hotel to open —" 안내가 어두운 그림자 위에서 천천히 깜빡입니다. 열쇠패(I18)는 쓰지 않습니다. 아래 접수대 구역은 I19를 화면 전체 폭으로 늘려 깔고, 그 위에 Restart night, 손님 카드, 대기 인원 놋쇠판, 데스크 벨(I21)을 올립니다. 오프닝 Skip 글자 옆에는 I17 화살표를 붙입니다. 2D UI 이미지는 버튼(I12)과 패널(I13)을 9분할로 늘려 씁니다. 버튼은 높이에 맞춰 테두리 크기를 자동으로 맞춥니다. 작은 숫자 버튼과 엘리베이터 버튼은 I11, 설정창 아이콘은 I14·I15, 첫 밤 안내 띠는 I16, 설정 종 줄은 I09입니다. 숫자 고르기 판, Stars·Complaints 목표 판, 밤 결과창은 I20 나무판에 크림색 글자를 씁니다.

### 렌더링

카툰 느낌은 VARCO 모델 텍스처에 그려진 음영으로 냅니다. 별도의 툰 셰이더와 외곽선은 쓰지 않고 URP 기본 Lit 재질만 사용합니다. Toon Pro를 시험했으나 손님과 소품이 화면에서 작게 보여 차이가 거의 없었고, 내장 그래픽 성능과 관리 부담을 고려해 쓰지 않기로 했습니다.

### 테마와 변화를 보여주는 추가 에셋

아래 12종은 방의 반복을 줄이고, 믿음의 변화와 행운 소재를 화면에 보여줍니다. 모두 P0가 게임에 들어간 뒤에 작업합니다.

| ID | 에셋 | 파일명 | 프롬프트 본문 | 배치와 역할 | 우선순위 |
| --- | --- | --- | --- | --- | --- |
| M23 | 두 번째 침대 | Model\_M23\_Bed2.fbx | small luxury twin bed with satin blanket | 층마다 다른 침대로 반복 감소 | P1 |
| M24 | 작은 책상 | Model\_M24\_Desk.fbx | small polished writing desk with brass trim | 일부 방에 배치 | P2 |
| M25 | 원형 러그 | Model\_M25\_Rug.fbx | small round ornate rug | 층별로 색을 달리해 구분 | P1 |
| M26 | 빈 액자 | Model\_M26\_Frame.fbx | small gold picture frame, blank canvas | 복도와 방 벽 장식 | P2 |
| M27 | 판자 댄 문 | Model\_M27\_BoardedDoor.fbx | small wooden door covered with nailed planks | 믿음 0\~2의 F층 | P1 |
| M28 | 먼지 덮개 | Model\_M28\_DustSheet.fbx | old white dust sheet draped over a small bed | 믿음 0\~2의 F층 | P1 |
| M29 | 새 카펫 | Model\_M29\_Carpet.fbx | small plush red hallway carpet runner with gold border | 믿음 6 이상의 F층 복도 | P1 |
| M30 | 네잎클로버 | Model\_M30\_Clover.fbx | small four-leaf clover in a tiny pot | F층 협탁 화분 4단계, 엔딩 클로즈업 | P1 |
| M31 | 말굽 | Model\_M31\_Horseshoe.fbx | small brass horseshoe wall decoration | 로비 벽의 행운 소재 | P2 |
| M32 | 복주머니 | Model\_M32\_LuckyPouch.fbx | small Korean silk lucky pouch with gold embroidery and knotted drawstring | 프런트 데스크의 행운 소재 | P2 |
| M33 | 호텔 간판 틀 | Model\_M33\_HotelSign.fbx | blank grand hotel sign board with gold frame, empty surface | 지붕 위, 글자는 Unity 텍스트 | P1 |
| M34 | 리본과 꽃 장식 | Model\_M34\_Garland.fbx | small ribbon and flower garland | 엔딩의 4층 복도 | P1 |

방 안에는 침대(M07, M23), 협탁(M08), 스탠드(M09), 안락의자(M10), 액자(M26)를 방마다 조합을 바꿔 둡니다. 닫힌 방은 먼지 덮개(M28)를 씌운 침대만 보입니다. F층은 믿음 6 이상이면 화분(M19)을 두고, 엔딩에는 리본 장식(M34)을 겁니다. 방 조합에는 작은 책상(M24)과 원형 러그(M25)를 섞고, 일부 방에는 꽃병(M19)을 장식으로 둡니다. F층은 믿음 0~2이면 빈 방에 판자 댄 문(M27)이 서 있고, 믿음 6 이상이면 꽃병과 새 카펫(M29)이 놓입니다. 엘리베이터 각 층에는 엘리베이터 문(M13)을 달고 층 버튼은 문 위에 둡니다. 지붕은 지붕 모델(M20) 하나를 호텔 폭에 맞춰 사다리꼴 옆면이 정면을 보게 세워 올립니다. 호텔 양 끝에는 벽면을 세우고 그 앞에 기둥(M42)을 층마다 하나씩 4단으로 쌓습니다. 방과 방 사이는 두꺼운 벽 한 장으로 나눕니다. 호텔 간판(M33)과 말굽(M31)은 쓰지 않습니다.

### 밤 배경 에셋

호텔 뒤 하늘(그라데이션, 별, 달)과 바닥은 코드로 만듭니다. 아래 소품만 모델로 만들어 호텔 양옆과 앞에 배치합니다. 밤 장면이므로 색은 어둡고 채도를 낮추고, 가로등 유리만 밝게 둡니다.

| ID | 에셋 | 파일명 | 프롬프트 본문 | 배치와 역할 | 우선순위 |
| --- | --- | --- | --- | --- | --- |
| M35 | 둥근 정원수 | Model\_M35\_Tree.fbx | large round deciduous garden tree, thick curved brown trunk, big puffy cloud-like clusters of dark green leaves, slightly asymmetric silhouette, full tree visible from roots to top, no ground, no pot | 호텔 양옆 뒤쪽에 크기를 달리해 3\~4그루 | P0 |
| M36 | 측백나무 | Model\_M36\_Cypress.fbx | tall narrow cypress tree, dense dark green rounded flame-shaped foliage, short trunk, full tree visible, no ground, no pot | 호텔 바로 옆과 정면 모서리, 세로 실루엣 | P1 |
| M38 | 가로등 | Model\_M38\_StreetLamp.fbx | ornate grand hotel street lamp, black cast-iron post with curled scrollwork, a polished brass four-leaf clover ornament on top, one round lantern with warm golden glass glowing softly, small brass horseshoe decoration on the post, round stone base | 보도에 2\~3개, 유리는 발광 재질로 밝게 | P0 |
| M39 | 돌 난간 | Model\_M39\_Balustrade.fbx | short stone garden balustrade fence section, cream stone balusters between a flat top rail and base, two square end posts with ball caps | 호텔 앞 보도 바깥선, 이어 붙여 사용 | P1 |
| M40 | 돌 화분 | Model\_M40\_StoneUrn.fbx | classic cream stone garden urn planter on a short pedestal, filled with a round trimmed dark green shrub | 정문 쪽 난간 끝 장식 | P2 |
| M41 | 공원 벤치 | Model\_M41\_Bench.fbx | small park bench with dark green wooden slats and black curled cast-iron legs and armrests | 나무 아래 장식 | P2 |
| M42 | 정면 기둥 | Model\_M42\_Pillar.fbx | tall slender cream stone hotel column with a gold corinthian capital and a square gold base, smooth fluted shaft, full column visible, no ground | 호텔 양 끝, 층마다 하나씩 4단으로 쌓음 | P1 |
| M43 | 클로버 화분 | Model\_M43\_CloverPot.fbx | small round polished gold flower pot with swirling vine relief, a dark green enamel band around the rim and the base, three tiny gold lion-head feet, filled with dark soil, empty, no plant | F층 협탁 화분 1~3단계. 식물만 위에 바꿔 끼움 | P1 |
| M44 | 클로버 1단계 (싹) | Model\_M44\_CloverSprout.fbx | one tiny pale green clover sprout with a single small round leaf on a short thin stem, no pot, no soil | F층 화분 1단계 | P1 |
| M45 | 클로버 2단계 (잎 두 장) | Model\_M45\_CloverTwoLeaves.fbx | a short thin green stem with two small heart-shaped clover leaves, no pot, no soil | F층 화분 2단계 | P1 |
| M46 | 클로버 3단계 (잎 세 장) | Model\_M46\_CloverThreeLeaves.fbx | a green stem with an ordinary three-leaf clover, three heart-shaped leaves, no pot, no soil | F층 화분 3단계. 4단계는 화분째 M30으로 바뀜 | P1 |

배경 모델은 삼각형 5천 개 이하로 줄여서 내보냅니다. 지면이나 받침판은 넣지 않습니다. Unity에서 높이를 맞추므로 크기는 상관없습니다.

### 2D 이미지 목록

| ID | 이미지 | 파일명 | 방식 | 생성 비율 → 최종 크기 | 프롬프트 본문 | 우선순위 |
| --- | --- | --- | --- | --- | --- | --- |
| I01 | itch.io 커버 | Sprite\_I01\_Cover.png | 3D 렌더 느낌 | 4:3 → 630×500 | High quality stylized cartoon 3D render, dollhouse cross-section view of a cozy luxurious four-story grand hotel at night, cream walls, walnut brown floors, polished brass details, red pitched roof with gold trim, rooms on the first three floors glowing warm amber with tiny cartoon guests inside, the fourth floor dark and dusty except one room whose door is opening and spilling warm orange light onto the hallway floor, small blank brass number plates above each door, deep navy night sky with soft stars, soft cinematic rim light, chunky exaggerated rounded shapes, bold clean colors, matte finish, empty space at the top for a title, no text, no numbers, no logo | P0 |
| I02 | 신문 | Sprite\_I02\_Newspaper.png | 2D 손그림 | 1:1 → 512×512 | Detailed hand-drawn 2D cartoon illustration of a folded vintage broadsheet newspaper lying flat, front page facing the viewer, warm cream paper with sepia aged edges, subtle paper fibers and a faint coffee stain, slightly torn and curled corners, ink outlines with varied line weight, soft painterly shading, bold dark brown empty masthead band at the top, empty wide headline area below the masthead, three columns of thin gray placeholder lines like printed text, one empty photo box with a thin border, soft fold crease across the middle, playful luxurious grand hotel style, isolated on a plain solid dark navy background, the whole newspaper fully visible with margin around it, no readable text, no letters, no numbers, no logo | P1 |
| I03 | 손님 카드 배경 | Sprite\_I03\_GuestCard.png | 2D UI | 3:4 → 256×384 | High quality 2D cartoon game UI card, vintage hotel guest registration card, warm cream paper with subtle grain, thin polished brass frame with rounded corners and small art deco corner ornaments, soft inner border line, wide empty center area, clean soft shading, crisp edges, front view, centered, isolated on a plain solid dark navy background, the whole card fully visible with margin around it, no text, no letters, no numbers, no logo | P0 |
| I04 | 유형 아이콘 3종 | Sprite\_I04\_Believer.png, Sprite\_I04\_Collector.png, Sprite\_I04\_Skeptic.png | 2D 아이콘 | 1:1 → 128×128 | 공통: High quality 2D cartoon game icon, bold dark brown outline, soft gradient shading, small glossy white highlight, chunky rounded shape, centered, isolated on a plain solid dark navy background, no text. 믿는 손님: a glowing red heart with a tiny golden four-leaf clover charm. 수집가: two matching sparkling purple gems side by side. 회의론자: a brass magnifying glass over a curious question mark | P1 |
| I04 | 믿는 손님 초상 추가 5종 | Sprite\_I04\_Numerologist.png, Sprite\_I04\_Auditor.png, Sprite\_I04\_BelieverNavy.png, Sprite\_I04\_BelieverBrown.png, Sprite\_I04\_BelieverBlack.png | 2D 초상, ChatGPT로 생성 | 투명 배경 740×857 | 기존 믿는 손님 초상을 스타일 참고로, M03, M04 모델과 M06 색 변형에 맞춘 얼굴과 옷 색 | P1 |
| I05 | 별 아이콘 | Sprite\_I05\_Star.png | 2D 아이콘 | 1:1 → 128×128 | High quality 2D cartoon game icon of a plump golden star with soft rounded points, warm yellow to orange gradient, bold dark brown outline, small white glossy highlight, tiny sparkle, centered, isolated on a plain solid dark navy background, no text | P0 |
| I06 | 할머니의 쪽지 | Sprite\_I06\_Note.png | 2D 손그림 | 16:9 → 512×256 | Detailed hand-drawn 2D cartoon illustration of an old folded letter from a grandmother, landscape orientation, warm cream paper with sepia aged edges, soft fold creases, a small pressed four-leaf clover tucked in one corner, empty lined writing area, ink outlines with varied line weight, soft painterly shading, isolated on a plain solid dark navy background, the whole note fully visible with margin around it, no readable text, no letters, no numbers, no logo | P2 |
| I07 | 타이틀 배경 | Sprite\_I07\_Title.png | 선택. 권장은 그림 없이 게임 속 3D 호텔 사용 | 16:9 → 1280×720 | 만들 경우: High quality stylized cartoon 3D render of a grand four-story luxury hotel at dusk, cream walls, walnut brown trim, red pitched roof with gold trim, warm glowing windows on the first three floors, fourth floor windows dark and dusty, deep navy evening sky fading to warm orange at the horizon, soft cinematic rim light, chunky exaggerated rounded shapes, bold clean colors, matte finish, hotel on the right two thirds, empty sky on the upper left for a title, no people, no text, no numbers, no logo | P1 |
| I08 | 타이틀 로고 | Sprite\_I08\_TitleLogo.png | 2D 타이포그래피 | 16:9 → 1024×576 | Elegant vintage grand hotel logo lettering that reads "Floor F", hand-lettered gold serif letters with a soft warm glow, art deco ornaments and thin brass flourishes, a small four-leaf clover tucked into the letter F, subtle dark brown outline, centered, isolated on a plain solid dark navy background, the whole logo fully visible with margin, no other text | P0 |
| I09 | 설정용 종 줄 | Sprite\_I09\_BellPull.png | 2D 아이콘 | 9:16 → 256×455 | High quality 2D cartoon game UI icon of an old grand hotel servant bell pull, a long thick red velvet rope hanging straight down from a small brass ceiling bracket, ending in a gold tassel and a small polished brass bell, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole object fully visible with margin, no text | P1 |
| I10 | 엘리베이터 버튼판 | Sprite\_I10\_ElevatorPanel.png | 2D UI | 9:16 → 256×455 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, tall art deco elevator button plate, brass frame with engraved corners, four empty round sockets stacked vertically | P1 |
| I11 | 엘리베이터 버튼 | Sprite\_I11\_ElevatorButton.png | 2D UI | 1:1 → 128×128 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, single round polished brass elevator call button with a cream glass center, blank face | P1 |
| I12 | UI 버튼 | Sprite\_I12\_Button.png | 2D UI | 16:9 → 512×288 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, wide rounded brass plaque button with a dark walnut center panel, empty surface | P1 |
| I13 | HUD 패널 | Sprite\_I13\_Panel.png | 2D UI | 4:3 → 512×384 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, dark walnut wood panel with a thin brass frame and small corner screws, empty surface | P1 |
| I14 | 계속하기 아이콘 | Sprite\_I14\_IconResume.png | 2D 아이콘 | 1:1 → 128×128 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, round brass button with a cream play triangle symbol | P1 |
| I15 | 타이틀로 아이콘 | Sprite\_I15\_IconTitle.png | 2D 아이콘 | 1:1 → 128×128 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, round brass button with a small cream hotel building symbol | P1 |
| I16 | 안내 띠 | Sprite\_I16\_Banner.png | 2D UI | 16:9 → 1024×256 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, long cream paper ribbon banner with folded ends and a thin brass edge, empty center | P2 |
| I17 | 건너뛰기 화살표 | Sprite\_I17\_SkipArrow.png | 2D 아이콘 | 1:1 → 128×128 | High quality 2D cartoon game UI icon, playful luxurious grand hotel style, a single polished brass double chevron arrow pointing right, soft shading, bold dark brown outline, no button, no circle, no background shape, centered, isolated on a plain solid dark navy background, fully visible with margin, no text | P2 |
| I18 | 시작 버튼 열쇠패 | Sprite\_I18\_KeyTag.png | 2D UI | 16:9 → 512×288 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, antique hotel room key with a large oval brass key tag attached by a short chain, the tag lying horizontal with an empty cream enamel center, the key hanging slightly to the left | P2 |
| I19 | 프런트 데스크 띠 | Sprite\_I19\_DeskCounter.png | 2D UI | 4:1 → 1024×256 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass and warm cream paper, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, long polished walnut hotel reception counter top seen from the front, thin brass trim along the top edge and small brass corner caps, empty surface, seamless horizontal middle | P2 |
| I20 | 숫자 고르기 나무판 | Sprite\_I20\_Board.png | 2D UI | 4:3 → 512×384 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, polished brass, soft shading, bold dark brown outline, front view, centered, isolated on a plain solid dark navy background, the whole element fully visible with margin, no text, no letters, no numbers, same style as the walnut panel with a thin brass frame and four small corner screws, but the inside is one clean smooth dark walnut wood board with soft grain, no paper, no ornaments, empty surface | P1 |
| I21 | 마감 데스크 벨 | Sprite\_I21\_DeskBell.png | 2D UI | 1:1 → 256×256 | High quality 2D cartoon game UI element, playful luxurious grand hotel style, a classic polished brass hotel reception service bell with a round dome and a small plunger button on top, sitting on a small dark walnut wooden base, soft shading, bold dark brown outline, front three-quarter view, centered, isolated on a plain solid dark navy background, fully visible with margin, no text | P1 |
| I22 | 기본 커서 | Sprite\_I22\_CursorArrow.png | 2D 커서, ChatGPT로 생성 | 3:2 → 64×64, 배경 제거 | High quality 2D cartoon game cursor icon, playful luxurious grand hotel style, a classic mouse pointer arrow tilted to the upper left, polished brass with a cream enamel inlay, small art deco filigree curl at the tail, sharp tip at the top left, bold dark brown outline, soft shading, small glossy white highlight, isolated on a plain solid dark navy background, fully visible with margin, no text, no letters, no numbers, no logo | P2 |
| I23 | 손님 카드 위, 끄는 동안 커서 | Sprite\_I23\_CursorPoint.png | 2D 커서, ChatGPT로 생성 | 3:2 → 64×64, 배경 제거 | High quality 2D cartoon game cursor icon, playful luxurious grand hotel style, a cartoon hand in a white bellhop glove with a polished brass cuff, exactly four fingers including the thumb, the index finger pointing to the upper left, the other fingers curled, bold dark brown outline, soft shading, small glossy white highlight, isolated on a plain solid dark navy background, fully visible with margin, no text, no letters, no numbers, no logo | P2 |
| I24 | 번호판 칸 위 커서 | Sprite\_I24\_CursorScrewdriver.png | 2D 커서, ChatGPT로 생성 | 3:2 → 64×64, 배경 제거 | High quality 2D cartoon game cursor icon, playful luxurious grand hotel style, a small vintage screwdriver with a polished brass shaft and a rounded dark walnut handle, the flat tip pointing to the upper left corner, bold dark brown outline, soft shading, small glossy white highlight, isolated on a plain solid dark navy background, fully visible with margin, no text, no letters, no numbers, no logo | P2 |

### 제작 규격

| 항목 | 기준 |
| --- | --- |
| 내보내기 형식 | FBX 우선. GLB를 쓰려면 glTFast 패키지 필요 |
| 에셋당 삼각형 | 소품 5,000개 이하 목표 |
| 화면 전체 삼각형 | 15만 개 이하 목표 |
| 텍스처 | 512 또는 1024, 압축 사용 |
| 폴더 | Assets/04. Art/04-01. Models/Model\_M01\_Guest.fbx 형식 |
| 파일명 | Model\_M01\_Guest.fbx 형식, 위 ID 사용 |
| 폰트 | 상업 사용이 허용된 오픈 폰트, 크레딧에 표기 |

### 확인이 필요한 사항

- [x] **VARCO 3D 요금제:** Creator 플랜을 사용합니다. 상업적 사용이 가능함을 작성자가 확인했습니다.
- [x] **사용권:** 규정 10조는 상업적 홍보를 포함한 사용권을 Unity에 주므로, 상업 사용 가능한 플랜으로 생성해야 합니다.
- [x] **형식:** 외부 목록 기준으로 OBJ, FBX, GLB를 지원합니다. 실제 계정에서 한 개를 내보내 Unity로 확인합니다.
- [x] **크레딧 문구:** VARCO 약관에 요구하는 표기가 있는지 확인합니다.

## 7. 사운드 디렉션과 VARCO Sound 목록

**핵심은 숫자마다 음을 주는 것입니다.** 0\~9는 각각 종소리의 음계이고, 4만 살짝 어긋난 음으로 시작합니다. 믿음이 오르면 4의 음이 제자리를 찾고, 엔딩에는 완벽한 화음으로 들립니다. 듣기만 해도 테마가 전달되는 장치입니다.

### 숫자 음계

종소리 샘플 하나(S01)를 AudioSource.pitch로 바꿔 씁니다. 생성 횟수가 1회로 줄고, 코드로 음정을 정확히 제어합니다.

| 믿음 | 4의 음정 | 느낌 |
| --- | --- | --- |
| 0\~2 | 기준음보다 반음 낮게 | 불안한 불협화 |
| 3\~5 | 기준음보다 4분의 1음 낮게 | 아직 어색함 |
| 6\~8 | 기준음보다 조금 낮게 | 거의 맞음 |
| 9 이상 | 기준음 | 완전한 화음 |

### 효과음 목록

| ID | 효과음 | 파일명 | 프롬프트 | 길이 | 우선순위 |
| --- | --- | --- | --- | --- | --- |
| S01 | 숫자 종소리 | AudioClip\_S01\_BellTone.wav | single clear soft brass hotel bell tone, short decay, one note | 1초 | P0 |
| S02 | 손님 놓기 | AudioClip\_S02\_GuestPlace.wav | small cartoon character set down, one soft tap | 0.3초 | P0 |
| S03 | 손님 집기 | AudioClip\_S03\_GuestPick.wav | soft cartoon pop when picking up a small character | 0.3초 | P1 |
| S04 | 나사 돌리기 | AudioClip\_S04\_Screw.wav | tiny metal screw being turned with a screwdriver, two short clicks | 0.5초 | P0 |
| S05 | 번호판 뒤집기 | AudioClip\_S05\_PlateFlip.wav | small brass plate flipping over, metallic flick | 0.4초 | P1 |
| S06 | 행운 일치 | AudioClip\_S06\_LuckyMatch.wav | short bright wooden marimba tick | 0.3초 | P0 |
| S07 | 공포 일치 | AudioClip\_S07\_FearMatch.wav | low soft wooden thud, slightly hollow | 0.4초 | P0 |
| S08 | 들킴 | AudioClip\_S08\_Suspicion.wav | small polite human throat clearing, no words | 0.5초 | P1 |
| S09 | 경고 | AudioClip\_S09\_Warning.wav | small front desk bell rung twice quickly | 0.6초 | P1 |
| S10 | Lights Out | AudioClip\_S10\_LightsOut.wav | old light switch click, then room tone drops | 0.8초 | P0 |
| S11 | Calm 결과 | AudioClip\_S11\_Calm.wav | Soft sigh of relief with a gentle "Phew..." | 1초 | P1 |
| S12 | Lucky 결과 | AudioClip\_S12\_Lucky.wav | warm glowing chime, two rising notes | 0.8초 | P0 |
| S13 | Jackpot 결과 | AudioClip\_S13\_Jackpot.wav | sparkling music box flourish, joyful, no coins | 1.2초 | P1 |
| S14 | Scared 결과 | AudioClip\_S14\_Scared.wav | light bulb flickering with a nervous buzz | 0.8초 | P0 |
| S15 | 밤 성공 | AudioClip\_S15\_NightSuccess.wav | small music box phrase, hopeful, resolved ending | 2초 | P0 |
| S16 | 밤 실패 | AudioClip\_S16\_NightFail.wav | music box winding down and stopping | 2초 | P1 |
| S17 | 엘리베이터 도착 | AudioClip\_S17\_ElevatorDing.wav | vintage elevator arrival ding, single clear tone | 1초 | P1 |
| S18 | F판 떼기 | AudioClip\_S18\_PlateRemove.wav | old metal plate unscrewed and dropped on wood | 1.5초 | P1 |
| S19 | UI 클릭 | AudioClip\_S19\_UIClick.wav | soft paper click | 0.2초 | P2 |
| S20 | 영사기 잡음 | AudioClip\_S20\_Projector.wav | old film projector rattle, short loop | 2초 | P1 |
| S21 | 문 덜컹 | AudioClip\_S21\_DoorRattle.wav | old hotel room door knob rattling twice, muffled | 0.6초 | P0 |
| S22 | 문 열림 | AudioClip\_S22\_DoorCreak.wav | short wooden door creak opening, cartoon | 0.6초 | P1 |
| S23 | 전화 벨 | AudioClip\_S23\_PhoneRing.wav | vintage front desk telephone ringing twice | 1.5초 | P1 |
| S24 | CLOSED 도장 | AudioClip\_S24\_Stamp.wav | heavy rubber stamp hitting paper on a desk, one thump | 0.4초 | P1 |
| S25 | 편지 넘기기 | AudioClip\_S25\_PaperFlip.wav | a single sheet of old dry letter paper being lifted and turned over on a wooden desk, soft papery swish, no voice | 0.5초 | P1 |

S13에는 동전 소리를 넣지 않습니다. 도박처럼 들리는 표현을 피하기 위해서입니다.

오프닝의 Skip은 버튼 배경 없이 크림색 글자 옆에 I17 화살표를 붙입니다.

오프닝 카운트다운은 십자선 대신 클로버 원보다 조금 큰 회색 원 테두리를 쓰고, 숫자마다 원 안을 시계 방향으로 채우는 회색 부채꼴이 1초 동안 돕니다. 4에서는 부채꼴과 숫자를 숨기고 원 안에 네잎클로버가 보입니다. 엔딩 카운트다운도 같은 원을 씁니다.

오프닝 카운트다운은 S01 종소리의 숫자 음계를 그대로 씁니다. 4의 자리는 소리를 끊고, 엔딩에서는 4의 음을 넣어 화음으로 마무리합니다. 영사기 잡음은 S20으로 추가했습니다.

### 음악과 환경음

| ID | 용도 | 파일명 | 프롬프트 | 길이 | 우선순위 |
| --- | --- | --- | --- | --- | --- |
| B01 | 낮 배정 BGM | AudioClip\_B01\_Day.mp3 | gentle music box and soft upright piano, elegant grand hotel lobby, slow waltz, seamless loop, instrumental | 60\~90초 | P0 |
| B02 | 밤 결과 BGM | AudioClip\_B02\_Night.mp3 | quiet music box with soft strings, sleepy, mysterious, slow, instrumental | 30\~45초 | P1 |
| B03 | 엔딩 BGM | AudioClip\_B03\_Ending.mp3 | same music box melody, warm full harmony, hopeful, instrumental | 45\~60초 | P1 |
| A01 | 낮 환경음 | AudioClip\_A01\_DayAmbience.wav | quiet grand hotel lobby room tone, distant clock ticking, no voices | 30초 루프 | P2 |
| A02 | 밤 환경음 | AudioClip\_A02\_NightAmbience.wav | soft night crickets outside a window, quiet building creaks | 30초 루프 | P2 |

배경음은 mp3로 받아도 됩니다. Unity가 Web 빌드에서 Vorbis로 다시 압축하므로 wav로 바꿀 필요가 없습니다. 환경음(A01, A02)은 배경음 아래에 깔리며 설정창의 Music 음량을 따릅니다. 타이틀과 배정 중에는 B01과 A01, 밤 공개와 결과에는 B02와 A02, 엔딩에는 B03만 재생합니다.

B03은 B01과 같은 선율로 들려야 엔딩이 살아납니다. 생성 시 B01을 참조 입력으로 쓸 수 있는지 확인하고, 안 되면 B01에 저음과 리버브를 더해 대체합니다.

### 제작 규격

| 항목 | 기준 |
| --- | --- |
| 저장 형식 | 원본은 WAV, 파일명은 AudioClip\_S01\_BellTone.wav 형식 |
| 효과음 임포트 | 모노, Decompress On Load |
| 음악 임포트 | Vorbis, 품질 60\~70%, Compressed In Memory |
| 음량 구분 | AudioMixer 없이 전체(AudioListener), 음악(BGM과 환경음), 효과음 세 가지로 조절 |
| 음성 | 대사는 녹음하지 않고 텍스트만 사용 |

### VARCO Sound 이용 노트

[Unity Asset Store의 VARCO Sound 페이지](https://assetstore.unity.com/packages/tools/varco-sound-generate-sound-effects-music-and-voice-with-ai-3515231) 기준 내용입니다.

- 플러그인은 무료이고 생성에는 VARCO API 크레딧과 API 키가 필요합니다.
- 효과음과 음악을 생성해 .wav로 프로젝트에 저장할 수 있습니다. 이 플러그인을 쓰면 내보내기 과정이 줄어듭니다.
- 상업과 비상업 프로젝트 모두에 사용할 수 있습니다.
- 생성물을 단독 음원팩으로 판매하거나 재배포할 수 없습니다. 게임에 넣는 것과 다르므로 소스 공개 시 주의합니다.
- 세부 조건은 해당 제품의 EULA를 따릅니다. 사용 전에 직접 확인합니다.

## 8. 기술 설계

**게임 규칙은 Unity에 의존하지 않는 순수 C#으로 만들고, 화면은 그 결과를 그리기만 합니다.** 이렇게 나누면 Claude가 규칙을 테스트로 검증할 수 있고, 에셋이 없어도 회색 상자로 먼저 플레이할 수 있습니다.

### 개발 환경

| 항목 | 선택 | 이유 |
| --- | --- | --- |
| Unity 버전 | Unity 6 LTS 안정 버전 | 베타는 규정상 자기 책임이고 지원이 없음 |
| 렌더링 | URP | 가벼운 3D와 Web 빌드에 적합 |
| 빌드 대상 | Web, WebGL2 | 수상 자격 필수 조건 |
| UI | uGUI와 TextMeshPro | 번호판을 3D 공간에 표시하기 쉬움 |
| 입력 | Input System, 마우스 | 키보드가 필요 없음 |
| 데이터 | JSON TextAsset | Claude가 에디터 없이 수정 가능 |
| 형상 관리 | Git, 대용량 파일은 Git LFS | 작업 단위별 되돌리기 가능 |
| 테스트 | Unity Test Framework, EditMode | 규칙 회귀 방지 |

### 폴더 구조

```text
Assets/
  01. Scenes/             Main.unity
  02. Scripts/
    02-01. Common/        Singleton/
    02-02. Core/          FloorF.Core.asmdef (엔진 참조 없음), Guest/ Hotel/ Night/
    02-03. View/          FloorF.View.asmdef, Guest/ Hotel/ Night/ Audio/ Localization/ Shared/
  03. Data/               nights.json, strings_en.json, strings_ko.json
  04. Art/
    04-01. Models/        Model_M01_Guest.fbx ...
    04-02. Images/        Sprite_I01_Cover.png ...
  05. Audio/              AudioClip_S01_BellTone.wav ...
  06. Tests/
    06-01. EditMode/      FloorF.Tests.asmdef
  20. External Assets/    외부 에셋
CLAUDE.md                 Claude 작업 지침
Convention.md             코드와 Git 규칙
docs/
  GDD.md                  이 기획서 사본
  ai-log.md               AI 사용 기록
  asset-log.csv           생성 에셋 기록
```

폴더와 파일 이름은 Convention.md를 따릅니다. 상위 폴더는 `번호. 이름`, 하위 폴더는 `상위번호-번호. 이름` 형식입니다. Unity가 이름으로 인식하는 Resources, Editor, Plugins, StreamingAssets에는 번호를 붙이지 않습니다.

컨벤션에 따라 UniTask와 DOTween을 사용합니다. 설치하면 크레딧에 출처를 넣습니다.

### 데이터 형식

```json
{
  "Nights": [
    {
      "Id": 4,
      "Floors": [1, 2, 3, 4],
      "Screws": 3,
      "StarGoal": 16,
      "FloorGoal": 2,
      "IsFloor4Locked": false,
      "AwakeSeconds": 3.5,
      "PeekIntervalSeconds": 6,
      "PeekSeconds": 2,
      "PeekWarningSeconds": 1.6,
      "UnscrewSeconds": 1.2,
      "StrikeLimit": 3,
      "Guests": [
        { "Type": "believer", "Lucky": 8, "Fear": 4 },
        { "Type": "collector" },
        { "Type": "skeptic" }
      ]
    }
  ]
}
```

JSON 키는 Convention의 public 필드 규칙에 맞춰 PascalCase로 씁니다.

### 핵심 클래스

| 클래스 | 위치 | 책임 |
| --- | --- | --- |
| Plate | Core | 번호판 세 칸, 숫자 포함 수, 자릿수 합 |
| Room | Core | 실제 층, 문 위치, 현재 번호판, 초기 번호판 |
| GuestDef | Core | 유형과 숫자 조건 |
| NightDef | Core | 3장과 4장의 밤 데이터 |
| HotelState | Core | 방, 체크인, 남은 드라이버, Jackpot 선물, 들킨 횟수 |
| GuestScorer | Core | 손님 점수와 결과 등급 |
| GuestWatch | Core | 방별 불빛, 층별 내다보기, 들킴 판정 |
| NightResolver | Core | 판정 순서 실행, NightResult 반환 |
| NightSolver | Tests | 밤 데이터의 해답 존재 검증 |
| GameFlow | View | 화면 상태 전환 |
| HotelView, RoomView, PlateView | View | 호텔 표시, 칸 강조 |
| UI\_GuestCard, DragController | View | 드래그와 미리보기 |
| UI\_Hud, UI\_DigitPicker | View | 목표, 드라이버, 숫자 선택 |
| NightSequence | View | 밤 결과 연출 |
| AudioDirector | View | 믿음에 따른 음정, 음악과 효과음 음량 제어 |

```csharp
public int GuestScorer.Score(GuestDef guest, Plate plate);
public ECellMark GuestScorer.GetCellMark(GuestDef guest, Plate plate, int position);
public bool HotelState.TryCheckIn(int roomIndex);
public bool HotelState.TrySetDigit(int roomIndex, int position, char digit);
public void HotelState.AddStrike();
public void GuestWatch.Tick(float seconds);
public bool GuestWatch.IsAwake(int roomIndex);
public bool GuestWatch.IsFloorWatched(int floor);
public NightResult NightResolver.Evaluate(HotelState state);
```

### 화면 상태

Title, Opening, Planning, NightReveal, NightResult, Ending의 6개 상태입니다. 크레딧은 별도 상태가 아니라 Ending 상태 안에서 엔딩 연출 끝에 나옵니다. NightResult가 실패면 Planning으로, 성공이면 다음 밤의 Planning으로 돌아갑니다. 7일차 성공 뒤에는 Ending으로 넘어갑니다. 테스트용으로 Unity 에디터 플레이 중에만 상단 메뉴 FloorF > Debug에서 원하는 밤(1, 4, 5, 6, 7일차)이나 엔딩으로 바로 갈 수 있습니다. 이 코드는 빌드에 들어가지 않습니다.

### Web 빌드 설정

| 항목 | 값 |
| --- | --- |
| 해상도 | 1280×720, itch.io 임베드도 같은 크기, 전체 화면 버튼 사용 |
| 압축 | Gzip, Decompression Fallback 켜기. 첫날 itch.io에서 실제 로딩 확인 |
| 색 공간 | Linear |
| 코드 제거 | Managed Stripping Level Medium |
| 품질 | 그림자 1단계 또는 끔, MSAA 2x, 후처리 최소 |
| 외부 통신 | 없음. 원격 데이터는 규정 위반 위험이 있어 사용 금지 |
| 저장 | 언어와 음량 설정만 PlayerPrefs에 저장. 진행 상황은 저장하지 않음 |
| 성능 목표 | 내장 그래픽 노트북 60fps, 압축 빌드 50MB 이하 |
| 확인 브라우저 | Chrome, Edge, Firefox |

### Claude 바이브 코딩 원칙

- 작업 하나를 끝내면 Convention.md 형식으로 커밋합니다. 망가지면 직전 커밋으로 돌아갑니다.
- 규칙은 먼저 테스트로 쓰고 구현합니다. 이 기획서의 표가 기준입니다.
- 기획서와 코드가 다르면 임의로 판단하지 않고 기획서를 먼저 고칩니다.
- Claude가 쓴 범위를 docs/ai-log.md에 남깁니다. 제출 공개문의 근거입니다.
- Web 빌드는 매일 itch.io에 비공개로 올려 확인합니다.

### 작업 단위

| ID | 작업 | 완료 기준 |
| --- | --- | --- |
| T01 | Unity 프로젝트, Git, 폴더, asmdef, 패키지, 싱글톤 베이스 구성 | 빈 씬이 itch.io 비공개 페이지에서 실행됨 |
| T02 | Plate, Room, GuestDef, nights.json 읽기 | 7개 밤이 오류 없이 읽힘 |
| T03 | GuestScorer, 등급 판정 | 3장의 점수 표와 407/F07 예시가 테스트 통과 |
| T04 | GuestWatch | 불빛과 층별 내다보기 규칙이 테스트 통과 |
| T05 | HotelState, 드라이버 환급, 체크인, Jackpot 선물 | 번호판 교체 규칙이 테스트 통과 |
| T06 | NightResolver, NightSolver | 7개 밤이 드라이버 개수 안에서 풀리고, 번호판을 고치지 않으면 풀리지 않음 |
| T07 | 회색 상자 호텔, 번호판 표시 | 16개 방과 번호판이 720p에서 읽힘 |
| T08 | 프런트 손님 도착, 드래그 체크인, 별 미리보기 | 마우스로 1일차를 끝낼 수 있음 |
| T09 | 숫자 선택판, 나사 풀기, 불빛과 내다보기 | 불 꺼진 방의 번호판을 바꾸고, 그 방 손님이 내다보면 들킴 |
| T10 | 마감, 결과, 재도전, 다음 밤 | 1일차부터 7일차까지 이어서 플레이 가능 |
| T11 | 오프닝 카운트다운, 엘리베이터 버튼, 대사, 신문, 튜토리얼 강조 | 처음 보는 사람이 안내 없이 1일차 통과 |
| T12 | VARCO 모델과 이미지 교체, 손님 리깅과 동작 (툰 셰이딩은 텍스처 음영으로 대체) | P0 에셋이 들어가고 60fps 유지 |
| T13 | AudioDirector, 숫자 음계, 음량 조절 | 믿음에 따라 4의 음정이 바뀜 |
| T14 | 엔딩 카운트다운, F 버튼 변경, 크레딧, 상표 고지, 음량 설정 | 끝까지 플레이 후 크레딧 도달 |
| T15 | Web 최적화, 브라우저 3종 점검 | 8장의 성능 목표 달성 |

## 9. 일정

**11월 8일까지 회색 상자로 재미를 확인하고, 마감(11월 14일 21:00, 한국 시간) 전에 Web 빌드를 itch.io에서 확인할 시간을 남깁니다.**

&#91;embedded content: 개발 일정 · 2026년 11월 6일\~14일\]

### 단계별 완료 기준

| 단계 | 작업 ID | 완료 기준 |
| --- | --- | --- |
| 프로젝트, 규칙 코드 | T01\~T06 | 빈 빌드가 itch.io에서 실행되고 규칙 테스트 통과 |
| 회색 상자 플레이 | T07\~T10 | 1\~3일차를 처음부터 끝까지 플레이 가능 |
| 재미 확인 게이트 | 없음 | 아래 세 질문을 모두 통과 |
| 7일 밤 전체 구현 | T10\~T11 | 회색 상자로 엔딩까지 도달 |
| VARCO 에셋 생성 | T12 | P0 전부와 P1 대부분이 게임에 들어감 |
| UI, 연출, 엔딩 | T11, T13, T14 | 피드백 표의 항목이 모두 동작 |
| 외부 플레이 테스트 | 없음 | 처음 보는 사람 3명 이상 관찰 |
| 개발 완료 | T15 | 8장의 성능 목표 달성, Web 빌드가 itch.io에서 실행됨 |
| 제출 페이지, 조기 제출 | 없음 | 10장의 체크리스트 완료 |

### 재미 확인 게이트

1. 번호판을 고칠 때 "이렇게 하면 되겠다"는 순간이 있는가?
2. 손님의 눈을 피해 번호판을 바꾸는 순간이 긴장되는가?
3. 처음 보는 사람이 설명 없이 1일차를 끝내는가?

하나라도 실패하면 에셋 작업을 늘리기 전에 규칙부터 고칩니다. 먼저 내다보는 간격을 늘리고, 그래도 어려우면 수집가를 뺍니다.

### 일정이 밀릴 때 빼는 순서

1. P2 에셋과 환경음
2. 안락의자 같은 장식
3. 수집가
4. 회의론자
5. 밤 수를 7개에서 5개로 축소. 이때도 7일이라는 설정은 유지하고 일부 밤을 건너뜁니다.

번호판 교체, 믿음의 변화, F판을 떼는 엔딩은 끝까지 빼지 않습니다. 이 셋이 게임의 테마이기 때문입니다.

### 일정 위험

| 위험 | 영향 | 대응 |
| --- | --- | --- |
| VARCO 모델이 스타일에 안 맞음 | 아트 점수 하락 | 시험 생성 3종과 M01 시험 리깅을 먼저 진행 |
| 모델이 무거움 | WebGL 성능 저하 | 삼각형 수 확인, 소품 수 축소 |
| 규칙이 어렵게 느껴짐 | 디자인 점수 하락 | 미리보기 강화, 손님 유형 축소 |
| 빌드가 itch.io에서 안 돌아감 | 수상 자격 상실 | 첫날부터 매일 업로드 |
| VARCO 라이선스 조건 불일치 | 규정 위반 위험 | 에셋 생성 전에 약관 확인 |

## 10. 제출 체크리스트

**제출 항목 중 WebGL 빌드와 생성형 AI 공개는 빠뜨리면 수상 자격을 잃습니다.** 공식 마감은 UTC 11월 14일 12:00, 한국 시간 21:00입니다.

### 참가 자격과 등록

- [x] 만 18세 이상이고 거주지 성년 기준을 충족합니다.
- [x] 최근 12개월 내 Unity 또는 계열사 상품을 받은 적이 없습니다.
- [x] itch.io 계정으로 Join Jam을 눌렀습니다.
- [x] 잼 페이지의 세부 규칙을 다시 확인했습니다.

### 빌드

- [x] Web 빌드가 itch.io 브라우저에서 실행됩니다.
- [ ] 제출 프로젝트에서 브라우저 플레이 설정을 켰습니다.
- [ ] 업로드 크기가 1GB 이하이고 필요한 파일이 모두 들어 있습니다.
- [ ] 외부 서버 통신과 외부 다운로드가 없습니다.
- [ ] 처음부터 엔딩까지 끊기지 않고 플레이됩니다.

### 제출 페이지

- [ ] 제목, 짧은 설명, 스크린샷이 있습니다.
- [ ] 조작법이 있습니다.
- [ ] 모든 외부 에셋과 폰트의 출처가 있습니다.
- [ ] 팀원 이름이 있습니다.
- [ ] 생성형 AI 공개문이 있습니다.
- [ ] 상표 고지문이 제출 페이지 하단에 있습니다. (공식 규칙상 필수는 아니고, AI 공개와 외부 에셋 출처는 규칙 7장에 따라 제출 페이지에 둡니다. 게임 안 크레딧은 제목, 제작자 RimCore, 감사 문구만 둡니다.)

### 생성형 AI 공개문 초안

```text
Generative AI disclosure
This game used generative AI tools.
- VARCO 3D: 3D props, 2D textures and images.
- VARCO Sound: sound effects, music and ambience.
- Claude (Anthropic): game design support, C# code and documentation.
- ChatGPT (OpenAI): in-game mouse cursors and some guest portraits, and the itch.io page art (banner, embed background and page background).
All generated work was selected, edited and integrated by the team.
```

마지막 문장은 실제 작업과 맞을 때만 씁니다. 제출 전에 docs/ai-log.md와 대조해 실제로 쓴 범위로 고칩니다.

### 크레딧과 상표 고지 초안

```text
Made with Unity.
Floor F is not sponsored by or affiliated with Unity Technologies or its affiliates.
Unity is a trademark or registered trademark of Unity Technologies or its affiliates in the U.S. and elsewhere.
```

### 브랜딩 점검

- [ ] 제목, 팀명, 계정명에 Unity 또는 유사한 이름이 없습니다.
- [ ] Made with Unity 로고는 공식 파일을 수정 없이 썼습니다.
- [ ] 큐브 로고는 쓰지 않았습니다.
- [ ] Unity의 후원이나 제휴를 암시하는 표현이 없습니다.

### 채점표 자가 점검

| 항목 | 질문 | 확인 방법 |
| --- | --- | --- |
| 테마 5 | 숫자를 빼면 게임이 무너지는가 | 번호판 없이 규칙 설명을 시도 |
| 테마 5 | 설명 없이 의도가 전달되는가 | 테스터에게 게임의 메시지를 물음 |
| 디자인 4 | 첫 1분 안에 할 일을 아는가 | 처음 보는 사람 3명 관찰 |
| 디자인 5 | 안내 없이 플레이 방법을 익히는가 | 1일차를 말없이 지켜봄 |
| 아트 4 | 에셋이 한 게임처럼 보이는가 | 스크린샷에서 튀는 물체 찾기 |
| 아트 5 | UI, 오디오도 같은 세계인가 | 소리를 켜고 끄며 비교 |
| 콘셉트 4 | 기간에 맞는 규모인가 | P2 없이도 완성됐는지 확인 |
| 콘셉트 5 | 불필요한 요소가 없는가 | 기능마다 빼도 되는지 질문 |

### 제출 후 금지 사항

- 마감 후에는 게임 파일을 수정하지 않습니다. 원격 변경도 금지입니다.
- 평가 기간에는 설명과 스크린샷만 고칩니다.
- itch.io 외부 빌드 링크를 공유하지 않습니다.
- 평가 기간에 프로젝트를 삭제하지 않습니다.

### 참고 자료

- [Official Unity Game Jam 2026 페이지](https://itch.io/jam/official-unity-game-jam-2026)
- [Unity 상표 가이드라인](https://unity.com/kr/legal/branding-trademarks)
- [VARCO Sound, Unity Asset Store](https://assetstore.unity.com/packages/tools/varco-sound-generate-sound-effects-music-and-voice-with-ai-3515231)
- Unity Game Jam Official Rules 2026 PDF
- 사용자가 제공한 잼 채점 기준
