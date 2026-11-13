using UnityEngine; // MonoBehaviour, Transform, Camera, Time 등

// [역할] 장애물 하나의 움직임. 아래로 떨어지다가 화면 밖으로 나가면 스스로 삭제된다.
//
// - 이 스크립트는 Obstacle 프리팹에 붙어 있고, ObstacleSpawner가 프리팹을 복사(Instantiate)해서 만든다.
public class Obstacle : MonoBehaviour
{
    // 초당 떨어지는 거리. 레벨에 따라 달라지므로 ObstacleSpawner가 생성 직후 SetSpeed로 정해준다.
    private float fallSpeed;

    public void SetSpeed(float speed) => fallSpeed = speed;

    // Update(): 매 프레임마다 호출된다.
    private void Update()
    {
        // Translate: 현재 위치에서 주어진 만큼 이동한다. Vector3.down = (0, -1, 0)
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // 화면 아래 끝(-orthographicSize)보다 1만큼 더 내려가면 삭제한다.
        // 지우지 않으면 보이지 않는 장애물이 계속 쌓여 메모리와 성능을 낭비한다.
        if (transform.position.y < -Camera.main.orthographicSize - 1f)
        {
            Destroy(gameObject);
        }
    }
}
