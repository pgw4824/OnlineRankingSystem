using UnityEngine; // MonoBehaviour, Debug, SerializeField 등 Unity 기능을 쓰기 위해 필요

// [역할] 게임의 흐름(시작 → 플레이 → 종료)을 총괄한다.
//
// - 지금(3단계)은 "게임 시작"과 "플레이어 이동 허용"을 담당한다.
// - 다음 단계에서 장애물 생성, 점수 계산 시작/정지를 여기에 추가한다.
// - MonoBehaviour를 상속했으므로 Scene의 GameObject(GameManager)에 붙여서 사용한다.
public class GameManager : MonoBehaviour
{
    // [SerializeField] private:
    //   다른 스크립트에서는 접근할 수 없지만(private), Inspector에는 칸이 보여서
    //   Hierarchy의 UIManager 오브젝트를 드래그해 연결할 수 있다.
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlayerController player; // 시작 전에는 꺼두고, 게임 시작 시 켤 플레이어

    private void Start()
    {
        // enabled = false: 컴포넌트를 끈다 → PlayerController의 Update()가 멈춰 메뉴에서 움직이지 않는다.
        player.enabled = false;
    }

    // 게임을 시작한다. UIManager가 닉네임 검사를 통과한 뒤에 호출한다.
    public void StartGame()
    {
        // 메인 메뉴를 끄고 게임 화면(HUD)을 켠다.
        uiManager.ShowGameScreen();

        // 플레이어 조작을 허용한다.
        player.enabled = true;

        // Console 창에 출력되는 확인용 메시지. 게임 화면에는 보이지 않는다.
        Debug.Log($"Game started. Nickname: {PlayerSession.Nickname}");
    }
}
