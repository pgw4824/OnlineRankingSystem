using UnityEngine;                // MonoBehaviour, Transform, Camera, Mathf 등
using UnityEngine.InputSystem;    // Keyboard (새 Input System)

// [역할] 키보드 입력(A/D, ←/→)으로 플레이어를 좌우로 움직이고, 화면 밖으로 나가지 못하게 막는다.
//        이동 방향에 맞춰 걷기/대기 애니메이션과 발소리도 재생한다.
//
// - 게임 시작 전에는 GameManager가 이 컴포넌트를 꺼둔다(enabled = false).
//   컴포넌트가 꺼져 있으면 Update()가 호출되지 않으므로 메뉴 화면에서는 움직이지 않는다.
public class PlayerController : MonoBehaviour
{
    // 초당 이동 거리. Inspector에서 값을 바꿔가며 조작감을 조절할 수 있다.
    [SerializeField] private float moveSpeed = 8f;

    // 운석에 맞았을 때 게임 오버를 알릴 대상.
    [SerializeField] private GameManager gameManager;

    // 발소리 재생용. 걷는 동안 stepInterval초마다 한 번씩 재생한다.
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private float stepInterval = 0.25f;
    private float stepTimer; // 다음 발소리까지 남은 시간

    // 플레이어가 갈 수 있는 x 좌표의 최대값. (왼쪽 끝은 -limitX)
    private float limitX;

    // 애니메이션 재생기. 같은 오브젝트에 붙은 Animator를 Start에서 가져온다.
    private Animator animator;

    // Start(): 컴포넌트가 처음 켜질 때 한 번 호출된다.
    private void Start()
    {
        // GetComponent<T>(): 같은 GameObject에 붙어 있는 T 컴포넌트를 찾아온다.
        animator = GetComponent<Animator>();

        // 화면 가로 절반 길이(월드 좌표) = 카메라 세로 절반(orthographicSize) × 화면 비율(가로/세로)
        float halfScreen = Camera.main.orthographicSize * Camera.main.aspect;

        // 플레이어 그림의 가로 절반 길이. 이만큼 빼야 몸이 화면 밖으로 반쯤 나가지 않는다.
        float halfPlayer = GetComponent<SpriteRenderer>().bounds.extents.x;

        limitX = halfScreen - halfPlayer;
    }

    // Update(): 매 프레임마다 호출된다.
    private void Update()
    {
        // Keyboard.current: 현재 연결된 키보드. isPressed는 "누르고 있는 동안" true.
        // 왼쪽이면 -1, 오른쪽이면 +1, 둘 다 누르거나 안 누르면 0.
        float input = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input += 1f;

        // transform.position.x만 직접 바꿀 수 없어서(구조체) 복사 → 수정 → 다시 대입한다.
        Vector3 pos = transform.position;

        // Time.deltaTime(지난 프레임 이후 흐른 시간)을 곱해 컴퓨터 성능과 상관없이 같은 속도로 움직이게 한다.
        // Mathf.Clamp(값, 최소, 최대): 값이 범위를 벗어나면 끝값으로 잘라낸다 → 화면 경계 제한.
        pos.x = Mathf.Clamp(pos.x + input * moveSpeed * Time.deltaTime, -limitX, limitX);

        transform.position = pos;

        // 입력 방향에 맞는 애니메이션 상태(Player.controller 안의 이름)를 재생한다.
        // 이미 재생 중인 상태를 다시 Play하면 처음부터 다시 틀지 않고 그대로 이어서 재생된다.
        if (input > 0) animator.Play("WalkRight");
        else if (input < 0) animator.Play("WalkLeft");
        else animator.Play("Idle");

        // 발소리: 움직이는 동안 타이머가 0 이하가 될 때마다 재생.
        // 멈추면 타이머를 0으로 → 다시 걷기 시작하는 순간 바로 첫 발소리가 난다.
        if (input == 0) { stepTimer = 0f; return; }
        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            soundManager.PlayStep();
            stepTimer = stepInterval;
        }
    }

    // OnTriggerEnter2D: 내 Collider2D가 다른 Trigger Collider2D(운석)와 겹치기 시작할 때 Unity가 자동 호출한다.
    // 조건: 둘 중 하나에 Rigidbody2D가 있어야 한다 → Player에 Kinematic Rigidbody2D를 붙여 두었다.
    // 지금 Collider가 있는 오브젝트는 운석뿐이라 상대가 무엇인지 따로 검사하지 않는다.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 충돌 이벤트는 컴포넌트가 꺼져 있어도(enabled = false) 호출된다.
        // 이미 게임 오버라 꺼진 상태면 무시 → 운석 여러 개에 동시에 맞아도 게임 오버가 한 번만 일어난다.
        if (!enabled) return;

        gameManager.GameOver();
    }
}
