using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 화면(패널) 전환과 UI 입력 처리를 담당하는 스크립트.
// 닉네임 "검사"는 PlayerSession에 맡기고, 여기서는 결과를 화면에 보여주기만 한다.
public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject hudPanel;

    [Header("Main Menu")]
    [SerializeField] private TMP_InputField nicknameInput;
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text errorText;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        nicknameInput.characterLimit = PlayerSession.MaxLength;        // 12자 넘게 입력 자체를 막음
        startButton.onClick.AddListener(OnStartClicked);               // 버튼 클릭 시 실행
        nicknameInput.onSubmit.AddListener(_ => OnStartClicked());     // Enter 키로도 시작
        errorText.text = "";
        ShowPanel(mainMenuPanel);
    }

    private void OnStartClicked()
    {
        if (!PlayerSession.TrySetNickname(nicknameInput.text, out string error))
        {
            errorText.text = error;
            return;
        }

        gameManager.StartGame();
    }

    public void ShowGameScreen() => ShowPanel(hudPanel);

    // 전달받은 패널 하나만 켜고 나머지는 끈다.
    private void ShowPanel(GameObject target)
    {
        mainMenuPanel.SetActive(target == mainMenuPanel);
        hudPanel.SetActive(target == hudPanel);
    }
}
