using UnityEngine; // MonoBehaviour, Instantiate, Random, Camera 등

// [역할] 일정 시간마다 화면 위쪽의 랜덤한 x 위치에 장애물을 만든다.
//
// - 게임 시작 전에는 GameManager가 이 컴포넌트를 꺼둔다(enabled = false) → Update가 멈춰 생성되지 않는다.
// - InvokeRepeating 대신 타이머를 직접 쓰는 이유: 컴포넌트를 끄면(enabled = false) 생성도 같이 멈추기 때문.
public class ObstacleSpawner : MonoBehaviour
{
    // 복사해서 찍어낼 장애물 프리팹(설계도). Project 창의 Obstacle 프리팹을 연결한다.
    [SerializeField] private Obstacle obstaclePrefab;

    // 장애물 생성 간격(초). 작을수록 많이 떨어진다.
    [SerializeField] private float spawnInterval = 0.8f;

    // 운석이 생길 때 낙하 소리를 재생할 SoundManager.
    // (프리팹은 Scene 오브젝트를 연결할 수 없어서, Scene에 있는 Spawner가 대신 소리를 요청한다)
    [SerializeField] private SoundManager soundManager;

    // 마지막 생성 이후 흐른 시간.
    private float timer;

    private void Update()
    {
        // 흐른 시간을 누적하고, 아직 간격이 안 됐으면 여기서 끝낸다.
        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0f;

        // 화면 가로 절반(PlayerController와 같은 계산)과 세로 절반.
        float halfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        float halfHeight = Camera.main.orthographicSize;

        // Random.Range(최소, 최대): 그 사이의 랜덤한 실수. 화면 위쪽(halfHeight + 1) 바깥에서 생성해 갑자기 나타나 보이지 않게 한다.
        Vector3 spawnPos = new Vector3(Random.Range(-halfWidth, halfWidth), halfHeight + 1f, 0f);

        // Instantiate(원본, 위치, 회전): 프리팹을 복사해 Scene에 새로 만든다. Quaternion.identity = 회전 없음.
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        soundManager.PlayMeteor();
    }
}
