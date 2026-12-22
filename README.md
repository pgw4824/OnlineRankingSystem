# Dodge Survival

하늘에서 떨어지는 운석을 피하며 오래 버티는 2D 생존 게임입니다.
닉네임을 입력하고 게임을 하면 점수가 랭킹에 등록됩니다.

- 엔진: Unity 6 (6000.0.49f1), URP 2D
- 언어: C#
- 랭킹 서버: Java Spring Boot + MySQL

## 다운로드 (Windows)

[최신 버전 다운로드 (Releases)](https://github.com/pgw4824/OnlineRankingSystem/releases/latest)

1. `DodgeSurvival-v1.0-Windows.zip`을 받아 압축을 풉니다.
2. `Dodge Survival.exe`를 실행합니다.

- 다운로드 버전은 서버 없이 바로 해볼 수 있도록 가짜 랭킹(Mock)으로 동작합니다.
- 실제 서버와 연동되는 모습은 아래 시연 영상에서 볼 수 있습니다.

## 시연 영상

https://github.com/user-attachments/assets/e9a7dcdc-ee08-4738-8005-8529e95ee29b

- 랭킹 서버 리포: https://github.com/pgw4824/dodge-ranking-server
- 실행 순서: MySQL 실행 확인 → IntelliJ에서 서버 실행 → Unity Play (Use Server 체크)

## 조작 방법

| 키 | 동작 |
|---|---|
| A / ← | 왼쪽 이동 |
| D / → | 오른쪽 이동 |
| Enter | 닉네임 입력 후 시작 |

## 게임 규칙

- 1초 버틸 때마다 10점을 얻습니다.
- 10초마다 레벨이 오르고 운석이 더 빠르고, 더 많이, 더 자주 떨어집니다.
- 레벨이 오르면 플레이어를 노리고 떨어지는 운석도 나옵니다.
- 운석에 맞으면 게임 오버. 다시 시작, 랭킹 보기, 메인 메뉴로 갈 수 있습니다.
- 닉네임: 2~12자, 한글·영문·숫자만 사용할 수 있습니다.

## 폴더 구조

```
Assets/Scripts
├─ Core       GameManager(게임 흐름), SoundManager(배경음·효과음)
├─ Gameplay   PlayerController, Obstacle, ObstacleSpawner, ScoreManager
├─ UI         UIManager(메뉴·HUD·게임오버·랭킹 화면 전환)
├─ Data       PlayerSession(닉네임 보관·검사), RankingEntry(랭킹 한 줄)
└─ Network    IRankingService(랭킹 기능의 틀)
              MockRankingService(가짜 데이터)
              ServerRankingService(실제 서버 통신)
```

## 랭킹 구조

게임 코드는 `IRankingService` 인터페이스만 사용합니다.
그래서 가짜 데이터(Mock)와 실제 서버를 바꿔도 게임 코드는 고칠 필요가 없습니다.

```
GameManager ──> IRankingService
                  ├─ MockRankingService    (Use Server 끔: 메모리에 저장)
                  └─ ServerRankingService  (Use Server 켬: 랭킹 서버와 HTTP 통신 → MySQL 저장)
```

- 서버 응답은 시간이 걸리므로 결과를 콜백(`Action`)으로 받습니다.
- 서버 전환: Hierarchy의 **GameManager** 선택 → Inspector에서 `Use Server` 체크, `Server Url` 입력 (예: `http://localhost:8080`)
- 주소가 비어 있으면 요청을 보내지 않고 실패로 처리합니다.
- 응답이 5초 안에 없거나 서버 오류이면 실패로 처리하고, 랭킹 화면에 `Failed to load`가 표시됩니다.

## 서버 API 명세

모든 요청·응답은 JSON입니다.
서버 구현과 실행 방법은 [랭킹 서버 리포 README](https://github.com/pgw4824/dodge-ranking-server)를 참고하세요.

### 닉네임 등록 `POST /api/users`

```json
{ "nickname": "player1" }
```

- 다시 시작할 때마다 호출되므로, 이미 있는 닉네임이어도 성공(200)으로 응답해야 합니다.

### 점수 등록 `POST /api/scores`

```json
{ "nickname": "player1", "score": 120 }
```

### 랭킹 조회 `GET /api/rankings?limit=10`

점수 높은 순으로 `limit`명을 돌려줍니다.

```json
{
  "rankings": [
    { "nickname": "player1", "score": 1250 },
    { "nickname": "player2", "score": 980 }
  ]
}
```

- Unity의 `JsonUtility`는 `[ ... ]` 배열로 시작하는 JSON을 바로 읽지 못해서 `rankings`로 감싼 형태를 사용합니다.

## 추후 과제

- 랭킹 서버 AWS 배포
- 서버 주소가 `http://`이면 Unity Player Settings의 `Allow downloads over HTTP` 설정 필요 (배포 시에는 `https://` 권장)
- 점수 등록이 끝난 뒤 랭킹을 조회하도록 순서 보장

## 에셋 출처

UI 이미지와 사운드는 AI 도구로 직접 생성했습니다. 폰트는 Noto Sans KR(OFL)을 사용했습니다.
