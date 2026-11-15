using UnityEngine;                // MonoBehaviour, Debug, SerializeField 등 Unity 기능을 쓰기 위해 필요
using UnityEngine.SceneManagement; // SceneManager (Scene 다시 불러오기)

// [역할] 게임의 흐름(시작 → 플레이 → 종료 → 다시 시작/메뉴)을 총괄하고, 랭킹 서비스에 기록을 요청한다.
//
// - 게임 시작 시 이동·장애물 생성·점수 계산·BGM을 켜고, 충돌 시 게임 오버로 모두 멈춘다.
// - 다시 시작/메뉴는 Scene을 새로 불러오는 방식 → 운석·점수·레벨·플레이어 위치가 한 번에 처음 상태로 돌아간다.
// - 랭킹은 IRankingService를 통해서만 다룬다 → Inspector의 useServer 체크 하나로 Mock ↔ 서버를 바꾼다.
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

    // 랭킹 서버 설정. Inspector에서 바꿀 수 있다.
    // ※ 서버 주소가 정해지기 전까지는 useServer를 꺼두고 가짜 데이터(Mock)를 사용한다.
    [SerializeField] private bool useServer = false; // 체크하면 실제 서버, 끄면 Mock
    [SerializeField] private string serverUrl = "";  // 예) http://localhost:8080

    // 랭킹 서비스. 인터페이스는 Inspector에 연결할 수 없어서 Awake에서 new로 만든다.
    private IRankingService rankingService;

    // Awake: Start보다 먼저 실행된다 → StartGame에서 쓰기 전에 서비스가 준비된다.
    private void Awake()
    {
        // 게임 코드는 IRankingService만 쓰므로, 어느 쪽을 만들어도 아래 코드는 바뀌지 않는다.
        if (useServer)
            rankingService = new ServerRankingService(serverUrl, this); // this: 코루틴을 대신 실행할 GameManager 자신
        else
            rankingService = new MockRankingService();
    }

    // 랭킹 화면에 보여줄 인원 수 (기획서: 상위 10명)
    private const int RankingCount = 10;

    // RESTART를 눌러 Scene을 다시 불러온 것인지 기억하는 표시.
    // static: 객체가 아닌 클래스에 속한 변수라서, Scene을 다시 불러와 GameManager가 새로 만들어져도 값이 남아 있다.
    private static bool isRestart;

    private void Start()
    {
        // enabled = false: 컴포넌트를 끈다 → Update()가 멈춰 메뉴에서는 이동·장애물 생성·점수 증가가 일어나지 않는다.
        player.enabled = false;
        spawner.enabled = false;
        scoreManager.enabled = false;

        // 다시 시작이면 메뉴를 건너뛰고 바로 게임 시작 (닉네임은 static인 PlayerSession에 그대로 남아 있다)
        if (isRestart)
        {
            isRestart = false;
            StartGame();
        }
        else
        {
            soundManager.PlayTitleBgm(); // 처음 실행이거나 메뉴로 돌아온 경우 메인 메뉴 배경음
        }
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

        // 닉네임 등록 요청 (서버: POST /api/users). 결과를 기다리지 않고 게임은 바로 시작한다.
        // 다시 시작할 때마다 호출되므로, 서버는 이미 있는 닉네임이면 성공으로 처리하도록 맞출 예정.
        // success => ... : 등록 결과(bool)를 받아 실행할 콜백 함수(람다식)
        rankingService.RegisterUser(PlayerSession.Nickname, success => Debug.Log($"Register user: {success}"));

        // Console 창에 출력되는 확인용 메시지. 게임 화면에는 보이지 않는다.
        Debug.Log($"Game started. Nickname: {PlayerSession.Nickname}");
    }

    // 게임 오버. 플레이어가 운석에 맞으면 PlayerController가 호출한다.
    public void GameOver()
    {
        // 조작, 운석 생성, 점수 증가를 멈춘다.
        player.enabled = false;
        spawner.enabled = false;
        scoreManager.enabled = false;

        // 화면에 남은 운석을 모두 지운다. (멈추기만 하면 게임 오버 화면 뒤에 운석이 그대로 보인다)
        spawner.ClearObstacles();

        // Time.timeScale: 게임 시간의 흐름 속도(1 = 보통, 0 = 정지).
        // 0으로 하면 Time.deltaTime이 0이 되어 움직임과 애니메이션이 그 자리에 멈춘다.
        Time.timeScale = 0f;

        // 배경음을 끄고 충돌음을 낸다. (소리는 timeScale의 영향을 받지 않는다)
        soundManager.StopBgm();
        soundManager.PlayHit();

        // 게임 오버 화면에 최종 점수와 레벨을 보여준다.
        uiManager.ShowGameOver(scoreManager.Score, spawner.Level);

        // 내 기록을 랭킹에 등록한다 (서버: POST /api/scores).
        // new RankingEntry { ... }: 객체를 만들면서 필드 값을 바로 채우는 문법(객체 초기화)
        RankingEntry myEntry = new RankingEntry { nickname = PlayerSession.Nickname, score = scoreManager.Score };
        rankingService.SubmitScore(myEntry, success => Debug.Log($"Submit score {myEntry.score}: {success}"));
    }

    // 랭킹 보기. 게임 오버 화면의 RANKING 버튼을 누르면 UIManager가 호출한다.
    public void ShowRanking()
    {
        // 먼저 패널을 "Loading..." 상태로 연다. (서버는 응답이 늦게 오기 때문)
        uiManager.OpenRankingPanel();

        // 응답이 오면 콜백이 실행되어 표를 채운다. Mock은 즉시, 서버는 응답이 온 뒤에 실행된다.
        rankingService.GetTopRankings(RankingCount, list => uiManager.ShowRanking(list, scoreManager.Score));
    }

    // RESTART 버튼 → 메뉴 없이 바로 새 게임 / MENU 버튼 → 메인 메뉴
    public void Restart() => ReloadScene(true);
    public void GoToMenu() => ReloadScene(false);

    // 현재 Scene을 처음부터 다시 불러온다. 남아 있던 운석도 이때 모두 사라진다.
    private void ReloadScene(bool restart)
    {
        // timeScale은 Scene을 다시 불러와도 0으로 남아 있으므로 꼭 1로 되돌려야 한다. (안 하면 다시 시작해도 멈춰 있음)
        Time.timeScale = 1f;
        isRestart = restart;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
