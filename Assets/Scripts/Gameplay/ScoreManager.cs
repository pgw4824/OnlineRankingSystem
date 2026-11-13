using UnityEngine; // MonoBehaviour, Time

// [역할] 살아남은 시간만큼 점수를 올리고, HUD에 표시를 요청한다.
//
// - 게임 시작 전·게임 오버 후에는 GameManager가 이 컴포넌트를 꺼둔다(enabled = false) → 점수가 멈춘다.
// - 최종 점수(Score)는 나중에 게임 오버 화면과 랭킹 서버(POST /api/scores)에 보낼 때 꺼내 쓴다.
public class ScoreManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;          // 점수 표시를 요청할 대상
    [SerializeField] private float pointsPerSecond = 10f;  // 1초 버틸 때마다 오르는 점수

    // 점수를 float로 쌓는 이유: 한 프레임에 오르는 점수(예: 10 × 0.016초 = 0.16)는 1보다 작아서
    // int에 바로 더하면 계속 0으로 잘려 점수가 오르지 않는다.
    private float score;

    // 외부에는 소수점을 버린 정수로만 보여준다. (int)는 소수점 아래를 버리는 형변환.
    // get만 있는 읽기 전용 속성 → 다른 스크립트가 점수를 마음대로 바꿀 수 없다.
    public int Score => (int)score;

    private void Update()
    {
        score += pointsPerSecond * Time.deltaTime;
        uiManager.UpdateScore(Score);
    }
}
