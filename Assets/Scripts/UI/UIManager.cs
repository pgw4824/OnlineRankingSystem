using System.Collections.Generic; // List
using TMPro;            // TMP_InputField, TMP_Text (TextMeshPro UI)
using UnityEngine;      // MonoBehaviour, GameObject
using UnityEngine.UI;   // Button

// [역할] 화면(패널) 전환과 UI 입력 처리를 담당한다.
//
// - 닉네임이 올바른지 "검사"하는 일은 PlayerSession에 맡긴다.
// - UIManager는 검사 결과를 화면에 보여주고, 통과하면 GameManager에 게임 시작을 요청한다.
// - 이렇게 역할을 나누면, 나중에 서버 검사 로직이 추가돼도 UI 코드는 거의 바꿀 필요가 없다.
public class UIManager : MonoBehaviour
{
    // [Header("...")]: Inspector에서 칸들을 묶어 보여주는 제목. 코드 동작에는 영향 없음.
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel; // 메인 메뉴 화면 (닉네임 입력)
    [SerializeField] private GameObject hudPanel;      // 게임 중 화면 (점수 표시)
    [SerializeField] private GameObject gameOverPanel; // 게임 오버 화면 (최종 결과 + 버튼 3개)
    [SerializeField] private GameObject rankingPanel;  // 랭킹 화면 (TOP 10 표)

    [Header("Main Menu")]
    [SerializeField] private TMP_InputField nicknameInput; // 닉네임 입력창
    [SerializeField] private Button startButton;           // 시작 버튼
    [SerializeField] private TMP_Text errorText;           // 오류 메시지 표시용 텍스트
    [SerializeField] private Button quitButton;            // 게임 종료 버튼

    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;           // 게임 중 점수 표시
    [SerializeField] private TMP_Text levelText;           // 현재 레벨 표시 (점수 아래)
    [SerializeField] private TMP_Text levelUpText;         // 레벨업 순간 화면 가운데에 잠깐 뜨는 큰 글자

    [Header("Game Over")]
    [SerializeField] private TMP_Text resultText;          // 최종 점수와 레벨
    [SerializeField] private Button restartButton;         // 다시 시작 버튼
    [SerializeField] private Button rankingButton;         // 랭킹 확인 버튼
    [SerializeField] private Button menuButton;            // 메인 메뉴 버튼

    [Header("Ranking")]
    // 표의 세 열. 각 글자에 10줄을 줄바꿈(\n)으로 이어 붙여 표처럼 보이게 한다.
    [SerializeField] private TMP_Text rankColumn;          // 순위 열
    [SerializeField] private TMP_Text nameColumn;          // 닉네임 열
    [SerializeField] private TMP_Text scoreColumn;         // 점수 열
    [SerializeField] private Button closeButton;           // 랭킹 닫기 버튼
    // 랭킹 화면 전체에 쓸 한글 폰트. 영어 폰트를 쓰면 한글만 대체 폰트로 그려져 그 줄만 높이가 달라진다.
    [SerializeField] private TMP_FontAsset rankingFont;

    [Header("References")]
    [SerializeField] private GameManager gameManager;     // 게임 시작을 요청할 대상

    // Awake(): 모든 오브젝트의 Start()보다 먼저 한 번 호출된다.
    // Start가 아닌 Awake를 쓰는 이유: 다시 시작할 때 GameManager.Start()가 바로 게임 화면으로 바꾸는데,
    // 이 함수가 그보다 늦게 실행되면 메인 메뉴로 덮어써 버리기 때문.
    private void Awake()
    {
        // 입력창에 12자 넘게 입력 자체를 못 하게 막는다. (숫자는 PlayerSession의 상수를 그대로 사용)
        nicknameInput.characterLimit = PlayerSession.MaxLength;

        // 랭킹 패널 안의 모든 글자(헤더, 세 열, 제목, 버튼)를 한글 폰트로 통일한다 → 줄 높이가 같아진다.
        // GetComponentsInChildren(true): 꺼져 있는 오브젝트까지 포함해 자식들의 TMP_Text를 모두 찾는다.
        // font를 바꾸면 TMP가 그 폰트에 맞는 Material도 함께 바꿔준다.
        foreach (TMP_Text text in rankingPanel.GetComponentsInChildren<TMP_Text>(true))
        {
            text.font = rankingFont;
        }

        // AddListener: "이 이벤트가 일어나면 이 함수를 실행해라"라고 등록하는 것.
        // Inspector의 On Click() 칸 대신 코드로 연결해서, 연결 상태를 코드에서 바로 확인할 수 있다.
        startButton.onClick.AddListener(OnStartClicked);

        // 입력창에서 Enter를 누르면(onSubmit) 시작 버튼과 같은 동작을 한다.
        // "_ => OnStartClicked()" 는 람다식: onSubmit이 넘겨주는 입력 문자열(_)은 쓰지 않고 함수만 호출한다.
        nicknameInput.onSubmit.AddListener(_ => OnStartClicked());

        // QUIT 버튼 → 게임 종료. Application.Quit()은 빌드(.exe)에서만 동작하고, 에디터 Play 중에는 아무 일도 없다.
        quitButton.onClick.AddListener(Application.Quit);

        // 게임 오버 화면 버튼 3개 → GameManager의 각 함수 실행
        restartButton.onClick.AddListener(gameManager.Restart);
        rankingButton.onClick.AddListener(gameManager.ShowRanking);
        menuButton.onClick.AddListener(gameManager.GoToMenu);

        // CLOSE 버튼 → 랭킹 화면을 닫고 게임 오버 화면으로 돌아간다.
        // "() => ..." 는 받는 값이 없는 람다식. onClick에는 매개변수 없는 함수만 등록할 수 있어서 이렇게 감싼다.
        closeButton.onClick.AddListener(() => ShowPanel(gameOverPanel));

        // 메뉴로 돌아온 경우, 지난번 닉네임을 입력창에 미리 채워둔다. (처음 실행이면 Nickname이 null이라 건너뜀)
        if (PlayerSession.Nickname != null) nicknameInput.text = PlayerSession.Nickname;

        errorText.text = "";       // 처음에는 오류 메시지를 비워둔다.
        ShowPanel(mainMenuPanel);  // 게임 실행 시 메인 메뉴만 보이게 한다.
    }

    // 시작 버튼 클릭 또는 Enter 입력 시 실행된다.
    private void OnStartClicked()
    {
        // 닉네임 검사. 실패하면(! = not) 오류 메시지를 보여주고 함수를 끝낸다(return).
        if (!PlayerSession.TrySetNickname(nicknameInput.text, out string error))
        {
            errorText.text = error;
            return;
        }

        // 검사 통과 → 게임 시작 요청
        gameManager.StartGame();
    }

    // GameManager가 호출: 게임 화면(HUD)으로 전환한다.
    // "=>" 는 한 줄짜리 함수를 짧게 쓰는 문법. { ShowPanel(hudPanel); } 와 같다.
    public void ShowGameScreen() => ShowPanel(hudPanel);

    // ScoreManager가 매 프레임 호출: HUD의 점수 글자를 바꾼다.
    public void UpdateScore(int score) => scoreText.text = $"Score: {score}";

    // ObstacleSpawner가 레벨이 오를 때 호출: 레벨 글자를 바꾸고, 가운데에 큰 글자를 1.5초 동안 띄운다.
    public void ShowLevelUp(int level)
    {
        levelText.text = $"LEVEL {level}";
        levelUpText.text = $"LEVEL {level}!";
        levelUpText.gameObject.SetActive(true);

        // Invoke(함수 이름, 초): 지정한 시간 뒤에 함수를 한 번 실행한다.
        // nameof(HideLevelUp)은 "HideLevelUp" 문자열과 같지만, 오타가 나면 컴파일 오류로 알려줘서 더 안전하다.
        Invoke(nameof(HideLevelUp), 1.5f);
    }

    private void HideLevelUp() => levelUpText.gameObject.SetActive(false);

    // GameManager가 게임 오버 때 호출: 게임 오버 화면으로 바꾸고 최종 결과를 보여준다. (\n = 줄바꿈)
    public void ShowGameOver(int score, int level)
    {
        resultText.text = $"Score: {score}\nLEVEL {level}";
        ShowPanel(gameOverPanel);
    }

    // GameManager가 RANKING 버튼 때 호출: 랭킹 화면을 "Loading..." 상태로 연다.
    // 서버는 응답이 늦게 오므로, 결과가 오기 전까지 빈 화면 대신 불러오는 중임을 보여준다.
    public void OpenRankingPanel()
    {
        rankColumn.text = "";
        nameColumn.text = "Loading...";
        scoreColumn.text = "";
        ShowPanel(rankingPanel);
    }

    // 랭킹 응답이 오면 GameManager의 콜백이 호출: 표를 채운다. 내 기록(닉네임과 점수가 같은 줄)은 노란색으로 강조.
    // 화면 전환(ShowPanel)은 하지 않는다 → 응답이 늦게 와서 그사이 CLOSE를 눌렀어도 화면이 갑자기 바뀌지 않는다.
    public void ShowRanking(List<RankingEntry> list, int myScore)
    {
        // 약속: 불러오기에 실패하면 null이 온다 (서버 연결 실패 등)
        if (list == null)
        {
            nameColumn.text = "Failed to load";
            return;
        }

        string ranks = "", names = "", scores = "";
        bool foundMe = false; // 같은 닉네임·점수 기록이 여러 개여도 한 줄만 강조하기 위한 표시

        for (int i = 0; i < list.Count; i++)
        {
            bool isMe = !foundMe && list[i].nickname == PlayerSession.Nickname && list[i].score == myScore;
            if (isMe) foundMe = true;

            // <color=...>글자</color>: TMP의 rich text 문법. 그 부분만 색을 바꾼다.
            // 조건 ? A : B (삼항 연산자): 조건이 true면 A, false면 B
            string color = isMe ? "#FFD54A" : "#FFFFFF";
            ranks += $"<color={color}>{i + 1}</color>\n";
            // <noparse>: 닉네임에 "<b>" 같은 글자가 있어도 태그로 해석하지 않고 글자 그대로 보여준다.
            names += $"<color={color}><noparse>{list[i].nickname}</noparse></color>\n";
            scores += $"<color={color}>{list[i].score}</color>\n";
        }

        rankColumn.text = ranks;
        nameColumn.text = names;
        scoreColumn.text = scores;
    }

    // 전달받은 패널 하나만 켜고, 나머지는 끈다.
    // SetActive(true/false): GameObject를 켜고 끄는 함수.
    // (target == mainMenuPanel)은 같으면 true, 다르면 false가 되므로 if문 없이 한 줄로 처리된다.
    // 새 패널이 생기면 여기에 한 줄씩 추가한다.
    private void ShowPanel(GameObject target)
    {
        mainMenuPanel.SetActive(target == mainMenuPanel);
        hudPanel.SetActive(target == hudPanel);
        gameOverPanel.SetActive(target == gameOverPanel);
        rankingPanel.SetActive(target == rankingPanel);
    }
}
