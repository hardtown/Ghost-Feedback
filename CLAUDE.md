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
- 작업 씬: Assets/Scenes/KidsCafe02, 루트 오브젝트 KidsCafeLarge. MCP for Unity로 에디터를 직접 조작할 수 있다.
- 겉모습은 생성 도구로 만든다. 맵을 Rebuild하면 아래 메뉴를 차례로 다시 눌러야 한다.
  1. Ghost Feedback > Make Party Room A Realistic (PartyRoomRealism.cs)
  2. Ghost Feedback > Dress Whole Cafe (항상 마지막): 모든 구역의 겉면, 조명, 물건, 봉제 인형
     CafeDressing.cs 겉면과 조명 / Lobby 로비, 앞 복도 / Food 카페, 주방, 파티룸 B, 화장실 / Play 볼풀, 놀이 홀, 마을, 미로 / Show 공연장, 오락실, 창고, 통로
     공용 부품은 CafeKit.cs, CafeShapes.cs
- 도구를 다시 실행하면 CafeDressing 아래에서 손으로 옮긴 물건은 사라진다. 실행 전에 확인한다.
- 생성한 모양은 씬이 아니라 Data/KidsCafe02_Meshes.asset에 저장한다 (CafeMeshLibrary.cs). GitHub 100MB 제한 때문이며, 이 파일도 꼭 커밋한다.
- 거울과 금속 반사를 위해 Quality의 Realtime Reflection Probes를 켜 두었다.
- 전등은 기존 Lamp를 재사용하고 LampGlow가 발광판과 반사광을 맞춘다. 기존 상자 모형은 보이지 않는 충돌체로 남긴다.
- 루프 1은 밝고 귀엽게. 어두워지는 것은 피드백이 맡는다.
- Play 중에는 맵 도구를 쓰지 않는다. Unity 창이 뒤에 있으면 게임 시간이 멈춘다.
- 사실적인 그래픽으로 가기로 했으므로 카툰풍 Kenney 모델(art/ThirdParty, CafeAssetMap)은 쓰지 않는다.

## 다음 할 일
모든 구역의 물건과 봉제 인형까지 완료. 사용자가 걸어 보고 주는 의견을 반영한 뒤 UI, 저장, 사운드, 새 유령 기믹, 밸런스, Windows 빌드 순으로 진행한다.
