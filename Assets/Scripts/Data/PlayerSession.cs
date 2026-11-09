// 현재 플레이어의 닉네임을 보관하고, 닉네임 규칙(2~12자)을 검사한다.
// MonoBehaviour가 아닌 순수 C# 클래스라서 GameObject에 붙일 필요가 없다.
// static이므로 어느 스크립트에서든 PlayerSession.Nickname 으로 바로 꺼내 쓸 수 있다.
// 나중에 서버(POST /api/users)에 닉네임을 등록할 때도 이 값을 사용한다.
public static class PlayerSession
{
    public const int MinLength = 2;
    public const int MaxLength = 12;

    // 밖에서는 읽기만 가능, 값 변경은 TrySetNickname을 통해서만 가능
    public static string Nickname { get; private set; }

    // 규칙에 맞으면 닉네임을 저장하고 true, 아니면 오류 메시지와 함께 false를 돌려준다.
    public static bool TrySetNickname(string input, out string error)
    {
        string trimmed = input.Trim(); // 앞뒤 공백 제거 ("  " 같은 입력을 빈 값으로 처리)

        if (trimmed.Length < MinLength || trimmed.Length > MaxLength)
        {
            error = $"Nickname must be {MinLength}-{MaxLength} characters.";
            return false;
        }

        Nickname = trimmed;
        error = null;
        return true;
    }
}
