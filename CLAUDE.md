# Ghost Feedback

Windows PC용 1인칭 심리 공포 게임. Unity 6.7 LTS (6000.7.1f1), URP, Input System.
사용자는 Unity가 처음이므로 한국어로, 한 번에 한 단계씩 쉽게 설명한다.

## 게임 규칙
- 루프 3회. 루프가 끝날 때마다 피드백 하나를 고르고 해당 수준이 영구 상승한다.
  1. 너무 밝다: 어두워짐  2. 귀신이 안 무섭다: 추격 귀신이 빨라짐  3. 점프 스케어 부족: 더 자주, 벽에서 얼굴
- 목표: 마지막 루프를 비명 없이 완료. 마이크를 끄면 "미인증".
- 마이크 소리는 로컬에서 분석만 한다. 녹음, 저장, 전송 금지.
- 처음에는 귀엽고 밝게, 루프가 갈수록 기괴하게. 무대는 키즈카페.

## 작업 규칙
- 수정 전에 실제 파일을 먼저 읽는다. 작동하던 기능과 사용자가 옮긴 물건을 보존한다.
- 기존 귀신 3종(ChaserGhost, WallHand, ScareGhost)과 게임 시스템을 임의로 바꾸지 않는다.
- 맵을 크게 바꿀 때는 계획을 먼저 보여주고 승인을 받는다.
- 모듈형 C#, ScriptableObject 데이터, 영어 오브젝트 이름, 재사용 물건은 Prefab으로 만든다.
- 수정 후에는 Console 컴파일 오류를 확인하고, 확인하지 못한 것은 못 했다고 말한다.
- 새 유령 기믹은 마지막 단계에서 만든다.

## 구조 (Assets/_GhostFeedback)
- Scripts/Core: GameManager, LoopManager, LoopExit / Player / Feedback / Audio (비명 감지)
- Scripts/Ghost: ChaserGhost(격자 길 찾기), WallHand, GhostManager
- Scripts/Horror: HorrorEventManager, HorrorEvents, KidsCafeMood
- Scripts/Editor: 상단 "Ghost Feedback" 메뉴의 맵 생성 도구
- Interaction(Door, InteractionManager)은 Scripts가 아니라 Scenes/Interaction에 있을 수 있다. 중복 생성 금지.
- 이름이 정확히 "Wall"인 BoxCollider: 벽 얼굴 기믹의 대상. "Wall"로 시작하면 추격 귀신이 피하는 벽.

## 현재 상태 (2027-01-02)
- 씬은 Assets/Scenes에 있다. 작업 씬은 KidsCafe02, 루트 오브젝트는 KidsCafeLarge (KidsCafeLargeBuilder로 생성, Rebuild하면 수동 배치가 초기화됨).
- 디스크의 KidsCafe02에는 아직 KidsCafeLarge가 저장되어 있지 않았다. Play를 끄고 Rebuild 후 저장해야 한다.
- Play 중에 맵 생성 메뉴를 누르거나 스크립트를 바꾸지 않는다. 결과가 저장되지 않고 오류가 난다.
- 컴파일과 실행 오류는 프로젝트의 Logs/Editor.log에서 볼 수 있다.
- 사실적인 그래픽으로 가기로 했으므로 카툰풍 Kenney 모델(art/ThirdParty, CafeAssetMap)은 보류.

## 다음 할 일
1. KidsCafeLarge가 저장됐는지, Logs/Editor.log에 새 오류가 없는지 확인한다.
2. 파티룸 A를 사실적으로 완성한다 (본보기 방).
   - 질감: art/PartyRoomTextures의 Floor(2m), Wall(2m), Vinyl(0.5m), Cloth(0.5m), Ceiling(0.6m), Plastic(0.6m). 괄호는 한 장의 실제 크기.
   - _Normal은 Normal Map으로, _Mask는 sRGB 해제 (R 금속, G 차폐, A 매끄러움).
   - 낮은 천장(약 3m), 벽 아래 비닐 쿠션, 모서리 둥근 식탁과 의자, 케이크, 풍선, Reflection Probe.
   - 식탁은 방 가운데로 옮기고 문 앞 1.5m는 비운다.
3. 승인받으면 같은 방식을 다른 방에 적용한다.
