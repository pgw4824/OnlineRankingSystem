using UnityEngine;

// 게임의 흐름(시작 → 플레이 → 종료)을 총괄하는 스크립트.
// 지금은 "게임 시작"만 담당하고, 플레이어·장애물·점수 제어는 다음 단계에서 추가한다.
public class GameManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;

    public void StartGame()
    {
        uiManager.ShowGameScreen();
        Debug.Log($"Game started. Nickname: {PlayerSession.Nickname}");
    }
}
