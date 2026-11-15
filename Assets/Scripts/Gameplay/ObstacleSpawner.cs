using UnityEngine; // MonoBehaviour, Instantiate, Random, Camera, Mathf 등

// [역할] 일정 시간마다 화면 위쪽에 운석을 만들고, 시간이 지날수록 레벨을 올려 난이도를 높인다.
//
// - 레벨은 levelDuration초마다 1씩 오른다. 레벨이 오를수록:
//   1) 운석이 더 자주 생기고  2) 더 빨리 떨어지고  3) 한 번에 여러 개가 생기고  4) 플레이어를 노리는 운석이 섞인다.
// - 레벨이 오르면 UI(LEVEL UP 글자)와 SoundManager(효과음, BGM 빨라짐)에 알린다.
// - 게임 시작 전에는 GameManager가 이 컴포넌트를 꺼둔다(enabled = false) → Update가 멈춰 생성되지 않는다.
// - InvokeRepeating 대신 타이머를 직접 쓰는 이유: 컴포넌트를 끄면(enabled = false) 생성도 같이 멈추기 때문.
public class ObstacleSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Obstacle obstaclePrefab;   // 복사해서 찍어낼 운석 프리팹(설계도)
    [SerializeField] private Transform player;          // 조준 운석이 노릴 플레이어 위치
    [SerializeField] private UIManager uiManager;       // 레벨 표시 요청
    // 프리팹은 Scene 오브젝트를 연결할 수 없어서, Scene에 있는 Spawner가 대신 소리를 요청한다.
    [SerializeField] private SoundManager soundManager;

    [Header("Difficulty")]
    [SerializeField] private float levelDuration = 10f;      // 몇 초마다 레벨업할지
    [SerializeField] private float startInterval = 0.8f;     // 레벨 1의 생성 간격(초)
    [SerializeField] private float intervalPerLevel = 0.08f; // 레벨마다 줄어드는 간격
    [SerializeField] private float minInterval = 0.3f;       // 간격의 최소값
    [SerializeField] private float startFallSpeed = 5f;      // 레벨 1의 낙하 속도
    [SerializeField] private float fallSpeedPerLevel = 1.2f; // 레벨마다 늘어나는 낙하 속도
    [SerializeField] private int maxSpawnCount = 3;          // 한 번에 생기는 운석 최대 개수
    [SerializeField] private float aimChancePerLevel = 0.1f; // 레벨마다 늘어나는 조준 운석 확률 (최대 50%)

    private float timer;    // 마지막 생성 이후 흐른 시간
    private float playTime; // 게임 시작 후 흐른 시간 (레벨 계산용)
    private int level = 1;  // 현재 레벨

    // 게임 오버 화면에 최종 레벨을 보여주기 위한 읽기 전용 속성
    public int Level => level;

    private void Update()
    {
        // 1) 레벨 계산: 10초 미만 → 1, 10~20초 → 2 ... (int)는 소수점을 버린다.
        playTime += Time.deltaTime;
        int newLevel = 1 + (int)(playTime / levelDuration);
        if (newLevel != level)
        {
            level = newLevel;
            uiManager.ShowLevelUp(level);
            soundManager.PlayLevelUp();
        }

        // 2) 생성 타이머: 레벨이 오를수록 간격이 짧아진다. Mathf.Max로 최소값 아래로는 안 내려가게 한다.
        float interval = Mathf.Max(minInterval, startInterval - (level - 1) * intervalPerLevel);
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;

        // 3) 이번에 만들 개수와 조준 확률. 레벨 1~2: 1개, 3~4: 2개, 5 이상: 3개
        int count = Mathf.Min(maxSpawnCount, 1 + (level - 1) / 2);
        float aimChance = Mathf.Min(0.5f, (level - 1) * aimChancePerLevel);
        float fallSpeed = startFallSpeed + (level - 1) * fallSpeedPerLevel;

        // 화면 가로 절반(PlayerController와 같은 계산)과 세로 절반.
        float halfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        float halfHeight = Camera.main.orthographicSize;

        for (int i = 0; i < count; i++)
        {
            // Random.Range(최소, 최대): 그 사이의 랜덤한 실수.
            float x = Random.Range(-halfWidth, halfWidth);

            // Random.value: 0~1 사이 랜덤 값. aimChance보다 작으면 그 확률로 당첨 → 첫 운석은 플레이어 머리 위로.
            if (i == 0 && Random.value < aimChance) x = player.position.x;

            // 화면 위쪽(halfHeight + 1) 바깥에서 생성해 갑자기 나타나 보이지 않게 한다.
            // Instantiate는 만든 복사본을 돌려주므로, 그 운석에 바로 속도를 정해줄 수 있다.
            Obstacle obstacle = Instantiate(obstaclePrefab, new Vector3(x, halfHeight + 1f, 0f), Quaternion.identity);
            obstacle.SetSpeed(fallSpeed);
        }

        // 여러 개가 동시에 생겨도 소리는 한 번만 (겹치면 너무 시끄럽다)
        soundManager.PlayMeteor();
    }

    // 화면에 남아 있는 운석을 모두 지운다. 게임 오버 때 GameManager가 호출한다.
    public void ClearObstacles()
    {
        // FindObjectsByType: Scene에 있는 Obstacle 컴포넌트를 모두 찾는다. (None: 정렬하지 않음 → 더 빠름)
        Obstacle[] obstacles = FindObjectsByType<Obstacle>(FindObjectsSortMode.None);
        foreach (Obstacle obstacle in obstacles)
        {
            // 컴포넌트가 아닌 운석 오브젝트(gameObject) 전체를 지운다.
            Destroy(obstacle.gameObject);
        }
    }
}
