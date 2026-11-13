using UnityEngine; // MonoBehaviour, Debug, SerializeField 등 Unity 기능을 쓰기 위해 필요

// [역할] 게임의 흐름(시작 → 플레이 → 종료)을 총괄한다.
//
// - 게임 시작 시 이동·장애물 생성·점수 계산·BGM을 켜고, 충돌 시 게임 오버로 모두 멈춘다.
// - 다음 단계에서 게임 오버 화면과 다시 시작을 여기에 추가한다.
// - MonoBehaviour를 상속했으므로 Scene의 GameObject(GameManager)에 붙여서 사용한다.
public class GameManager : MonoBehaviour
{
    // [SerializeField] private:
    //   다른 스크립트에서는 접근할 수 없지만(private), Inspector에는 칸이 보여서
    //   Hierarchy의 UIManager 오브젝트를 드래그해 연결할 수 있다.
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlayerController player; // 시작 전에는 꺼두고, 게임 시작 시 켤 플레이어
    [SerializeField] private ObstacleSpawner spawner; // 시작 전에는 꺼두고, 게임 시작 시 켤 장애물 생성기
    [SerializeField] private ScoreManager scoreManager; // 시작 전에는 꺼두고, 게임 시작 시 켤 점수 계산기
    [SerializeField] private SoundManager soundManager; // 화면에 맞는 배경음 재생

    private void Start()
    {
        soundManager.PlayTitleBgm(); // 메인 메뉴 배경음

        // enabled = false: 컴포넌트를 끈다 → Update()가 멈춰 메뉴에서는 이동·장애물 생성·점수 증가가 일어나지 않는다.
        player.enabled = false;
        spawner.enabled = false;
        scoreManager.enabled = false;
    }

    // 게임을 시작한다. UIManager가 닉네임 검사를 통과한 뒤에 호출한다.
    public void StartGame()
    {
        // 메인 메뉴를 끄고 게임 화면(HUD)을 켠다.
        uiManager.ShowGameScreen();

        // 플레이어 조작, 장애물 생성, 점수 계산을 시작한다.
        player.enabled = true;
        spawner.enabled = true;
        scoreManager.enabled = true;

        // 메뉴 배경음 → 게임 배경음으로 교체
        soundManager.PlayGameBgm();

        // Console 창에 출력되는 확인용 메시지. 게임 화면에는 보이지 않는다.
        Debug.Log($"Game started. Nickname: {PlayerSession.Nickname}");
    }

    // 게임 오버. 플레이어가 운석에 맞으면 PlayerController가 호출한다.
    // (게임 오버 화면과 다시 시작은 7단계에서 추가)
    public void GameOver()
    {
        // 조작, 운석 생성, 점수 증가를 멈춘다.
        player.enabled = false;
        spawner.enabled = false;
        scoreManager.enabled = false;

        // Time.timeScale: 게임 시간의 흐름 속도(1 = 보통, 0 = 정지).
        // 0으로 하면 Time.deltaTime이 0이 되어 떨어지던 운석과 애니메이션이 그 자리에 멈춘다.
        Time.timeScale = 0f;

        // 배경음을 끄고 충돌음을 낸다. (소리는 timeScale의 영향을 받지 않는다)
        soundManager.StopBgm();
        soundManager.PlayHit();

        Debug.Log($"Game Over. Score: {scoreManager.Score}");
    }
}
