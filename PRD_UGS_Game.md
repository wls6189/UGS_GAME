# PRD: UGS 기반 3D RPG 가챠 게임

> Status: ready-for-agent
> Created: 2026-05-31

---

## Problem Statement

현재 프로젝트는 Unity Gaming Services(UGS)를 활용한 3D RPG 가챠 게임의 초기 프로토타입 상태다. UGSManager, DeckCharacter, LevelData 등의 기반 코드가 존재하지만, 각 UGS 서비스(인증·이코노미·Cloud Code·Cloud Save·리더보드)가 서로 분리된 채 연결되지 않아 실제 플레이어가 경험할 수 있는 완전한 게임플레이 루프가 없다. SSAL 재화 획득 → 가챠 티켓 구매 → 가챠 뽑기 → 캐릭터 덱 편성 → 리더보드 등록으로 이어지는 핵심 루프가 구현되어 있지 않다.

---

## Solution

UGS의 각 서비스를 전용 매니저 모듈로 분리하여 책임을 명확히 하고, 이를 통해 아래의 완전한 게임플레이 루프를 구현한다:

1. 익명 로그인 → 플레이어 ID 발급
2. SSAL 재화 획득 및 관리
3. SSAL → 가챠 티켓 가상 구매 (Economy 서비스)
4. Cloud Code의 GetGacha 함수를 통한 가챠 뽑기
5. 획득 캐릭터를 덱에 편성하고 Cloud Save에 저장
6. 플레이어 레벨/경험치 진행 및 Cloud Save 동기화
7. 리더보드 점수 등록 및 순위 조회

---

## User Stories

### 인증 (Authentication)
1. 플레이어로서, 앱 실행 시 자동으로 익명 로그인이 되어, 별도의 회원가입 없이 즉시 게임을 시작할 수 있다.
2. 플레이어로서, 내 Player ID를 화면에서 확인할 수 있어, 내 계정 정보를 인지할 수 있다.
3. 플레이어로서, 플레이어 이름(닉네임)이 설정되어, 리더보드와 덱에서 내 이름이 표시된다.
4. 플레이어로서, 로그인 실패 시 오류 메시지를 볼 수 있어, 상황을 파악할 수 있다.
5. 개발자로서, 인증이 완료된 이후에만 다른 UGS 서비스를 호출하도록 초기화 순서가 보장되어, 런타임 오류가 방지된다.

### 이코노미 – SSAL 재화 (Economy: Currency)
6. 플레이어로서, 현재 SSAL 보유량을 메인 화면에서 항상 확인할 수 있어, 구매 가능 여부를 판단할 수 있다.
7. 플레이어로서, 버튼을 눌러 SSAL 100개를 획득할 수 있어, 게임 진행에 필요한 재화를 얻을 수 있다.
8. 플레이어로서, SSAL 잔액이 실시간으로 업데이트되어, 소비 후 즉시 변동 내역을 확인할 수 있다.
9. 플레이어로서, SSAL 잔액이 부족한 경우 구매 버튼이 비활성화되거나 경고 메시지가 표시되어, 실패 없이 의사결정을 할 수 있다.

### 이코노미 – 가챠 티켓 구매 (Economy: Virtual Purchase)
10. 플레이어로서, SSAL을 소모하여 가챠 티켓(GACHATICKET)을 구매할 수 있어, 가챠를 이용할 수 있다.
11. 플레이어로서, 현재 보유한 가챠 티켓 수량을 UI에서 확인할 수 있어, 가챠 이용 가능 여부를 알 수 있다.
12. 플레이어로서, 가챠 티켓 구매(SSALTOTHETICKET) 완료 후 SSAL과 티켓 수량이 즉시 업데이트되어, 결과를 바로 확인할 수 있다.
13. 플레이어로서, 가챠 티켓이 0개인 경우 가챠 뽑기 버튼이 비활성화되어, 혼선 없이 플레이할 수 있다.
14. 플레이어로서, 인벤토리 페이지네이션이 자동으로 처리되어, 보유 아이템이 20개를 초과해도 모든 티켓이 정확히 집계된다.

### 가챠 시스템 (Gacha System via Cloud Code)
15. 플레이어로서, 가챠 뽑기 버튼을 눌러 캐릭터를 획득할 수 있어, 덱을 강화할 수 있다.
16. 플레이어로서, 가챠 결과(획득 캐릭터 이름/등급)가 UI에 표시되어, 어떤 캐릭터를 얻었는지 즉시 알 수 있다.
17. 플레이어로서, 가챠 확률이 서버(Cloud Code)에서 계산되어, 클라이언트 조작이 불가능한 공정한 뽑기를 경험한다.
18. 플레이어로서, 가챠 뽑기 중 로딩 인디케이터가 표시되어, 서버 처리 중임을 인지할 수 있다.
19. 플레이어로서, 가챠 오류 발생 시 친절한 오류 메시지가 표시되고 티켓이 소비되지 않아, 피해 없이 재시도할 수 있다.
20. 플레이어로서, 가챠로 획득한 캐릭터가 Cloud Save에 자동 저장되어, 게임 재시작 후에도 보유 캐릭터가 유지된다.

### 덱 편성 시스템 (Deck Building)
21. 플레이어로서, 보유 캐릭터 목록에서 원하는 캐릭터를 덱에 추가할 수 있어, 나만의 전략 덱을 구성할 수 있다.
22. 플레이어로서, 덱에서 캐릭터를 제거할 수 있어, 덱을 자유롭게 수정할 수 있다.
23. 플레이어로서, 덱 편성 결과가 Cloud Save에 저장되어, 게임 재시작 후에도 덱이 유지된다.
24. 플레이어로서, 앱 시작 시 저장된 덱이 자동으로 로드되어, 매번 덱을 다시 편성할 필요가 없다.
25. 플레이어로서, 덱의 최대 슬롯 수가 명확히 표시되어, 몇 명을 더 추가할 수 있는지 알 수 있다.
26. 플레이어로서, 이미 덱에 있는 캐릭터를 중복 추가하려 하면 경고가 표시되어, 실수를 방지할 수 있다.

### 플레이어 진행 (Player Progression via Cloud Save)
27. 플레이어로서, 현재 플레이어 레벨과 경험치(EXP)를 UI에서 확인할 수 있어, 성장 진행도를 파악할 수 있다.
28. 플레이어로서, 게임 내 행동(가챠, 덱 편성 등)을 통해 경험치를 얻을 수 있어, 플레이어 레벨이 올라간다.
29. 플레이어로서, 레벨업 시 축하 효과(연출)가 표시되어, 성장의 성취감을 느낄 수 있다.
30. 플레이어로서, 레벨과 경험치 데이터가 Cloud Save에 저장되어, 어느 기기에서든 이어서 플레이할 수 있다.
31. 플레이어로서, 앱 시작 시 저장된 레벨 데이터가 자동으로 로드되어, 항상 최신 진행 상태에서 시작할 수 있다.

### 리더보드 (Leaderboards)
32. 플레이어로서, 게임 결과(점수)가 자동으로 리더보드에 등록되어, 다른 플레이어와 경쟁할 수 있다.
33. 플레이어로서, 전체 리더보드 순위를 확인할 수 있어, 내 위치를 파악할 수 있다.
34. 플레이어로서, 내 현재 순위가 강조 표시되어, 리더보드 내에서 나를 쉽게 찾을 수 있다.
35. 플레이어로서, 상위 플레이어들의 점수와 닉네임을 볼 수 있어, 목표를 설정할 수 있다.
36. 플레이어로서, 리더보드를 새로고침할 수 있어, 최신 순위를 확인할 수 있다.

---

## Implementation Decisions

### 모듈 구조

각 UGS 서비스를 전담하는 독립 매니저 클래스로 분리하며, UGSManager는 초기화 진입점 역할만 담당한다.

- **AuthManager**: UGS 초기화 및 익명 로그인 처리. 로그인 완료 이벤트를 발행하여 다른 매니저들이 로그인 완료 후 작동하도록 조율한다.
- **EconomyManager**: SSAL 잔액 조회/증가, GACHATICKET 인벤토리 카운팅(페이지네이션 포함), 가상 구매(SSALTOTHETICKET) 처리.
- **GachaManager**: Cloud Code `GetGacha` 엔드포인트 호출, 결과 파싱 및 캐릭터 데이터 반환.
- **DeckManager**: DeckCharacter 목록 관리(추가/삭제), Cloud Save를 통한 덱 데이터 직렬화/역직렬화 및 영속화.
- **PlayerProgressionManager**: LevelData(playerLevel, exp) Cloud Save 저장/로드, 레벨업 로직.
- **LeaderboardManager**: 점수 등록, 전체 순위 조회, 내 순위 조회.

### 아키텍처 결정사항

- **초기화 순서 보장**: AuthManager가 완전히 로그인된 이후에만 Economy, CloudSave 등 서비스를 호출한다. `async/await` 체인으로 순서를 보장하며, 완료 이벤트(Action 또는 UnityEvent)로 UI에 알린다.
- **인벤토리 페이지네이션**: `FetchAllInventoryItems`의 `while (invenResult.HasNext)` 패턴을 EconomyManager 내부로 캡슐화하여 호출부가 페이지네이션을 신경 쓰지 않아도 된다.
- **가챠 결과 형식**: Cloud Code `GetGacha`가 반환하는 JSON 문자열을 GachaResult 모델(캐릭터 이름, 등급 등 포함)로 역직렬화한다.
- **Cloud Save 키 명명**: 덱 데이터는 `"player_deck"`, 레벨 데이터는 `"player_level"` 키로 저장한다.
- **오류 처리**: CloudCodeException, RequestFailedException을 각 매니저에서 캐치하고, 사용자에게 보여줄 메시지를 이벤트로 전달한다.

### UI 바인딩

씬별 역할:
- **MainScene**: AuthManager 초기화, SSAL 표시, 플레이어 ID/레벨 표시
- **GachaScene**: EconomyManager(티켓 표시·구매), GachaManager(뽑기 실행·결과 표시)
- **DeckSScene**: DeckManager(덱 편성·저장·로드)

---

## Testing Decisions

### 좋은 테스트의 기준

- 내부 구현(private 메서드, 직접 서비스 호출 방식)이 아닌 **외부 행동(메서드 반환값, 이벤트 발행 여부, UI 상태 변화)**을 테스트한다.
- UGS 서비스(Economy, CloudSave 등)는 인터페이스 기반 Mock으로 교체하여 네트워크 없이 테스트 가능하게 한다.

### 테스트 대상 모듈

| 모듈 | 테스트 내용 |
|---|---|
| EconomyManager | SSAL 잔액 반환, 인벤토리 페이지네이션 합산, 잔액 부족 시 구매 거부 |
| GachaManager | Cloud Code 결과 파싱, 오류 발생 시 null 반환 |
| DeckManager | 캐릭터 추가/삭제 로직, Cloud Save 직렬화 형식 |
| PlayerProgressionManager | 레벨업 임계값 계산, Cloud Save 저장·로드 라운드트립 |

### Prior Art

현재 `Assets/Samples/` 하위에 Economy, Cloud Save, Leaderboards 공식 샘플 스크립트가 포함되어 있어 인터페이스 사용 패턴 참조에 활용할 수 있다.

---

## Out of Scope

- SNS/소셜 로그인 (Facebook, Apple, Google) — 현재 익명 로그인만 범위에 포함
- 실시간 멀티플레이어 전투 — Netcode/Relay 미포함
- 인앱 결제(IAP) 연동 — 현재 Economy 가상 화폐만 사용
- 푸시 알림
- 어드민/운영자 도구 (UGS Dashboard 직접 조작 외 별도 관리 UI)
- 캐릭터 3D 모델 애니메이션 완성
- 사운드 및 이펙트 시스템

---

## Further Notes

- Cloud Code 모듈(`CloudCodeReference`)의 `GetGacha` 함수 서버 코드는 UGS Dashboard에서 별도로 배포·관리된다. 클라이언트 바인딩(`CloudCodeReferenceBindings.cs`)은 자동 생성 파일이므로 직접 수정하지 않는다.
- SSAL("쌀")은 게임 내 기본 재화 ID이며, UGS Economy 대시보드에서 정의된다.
- GACHATICKET은 Economy 인벤토리 아이템이고, SSALTOTHETICKET은 가상 구매 ID다.
- `LevelData`는 현재 `[Serializable]` 클래스로 정의되어 Cloud Save JSON 직렬화에 바로 활용 가능하다.
- 이 프로젝트는 UGS 학습/튜토리얼 목적으로 시작되었으며, 샘플 씬(`Assets/Samples/`)은 참조용으로 유지한다.
