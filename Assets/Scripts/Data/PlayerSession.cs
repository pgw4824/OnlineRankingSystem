// [역할] 현재 플레이어의 닉네임을 보관하고, 닉네임 규칙(2~12자, 한글·영문·숫자만)을 검사한다.
//
// - MonoBehaviour를 상속하지 않은 "순수 C# 클래스"라서 GameObject에 붙일 필요가 없다.
// - static 클래스라서 객체를 만들지 않고 PlayerSession.Nickname 처럼 바로 사용한다.
//   → 게임 어디서든 같은 닉네임 하나를 공유하고, 게임이 끝날 때까지 값이 유지된다.
// - 나중에 서버(POST /api/users)에 닉네임을 등록할 때도 이 값을 꺼내 쓴다.
public static class PlayerSession
{
    // const: 절대 바뀌지 않는 값(상수). 숫자를 코드 곳곳에 직접 쓰지 않고 이름을 붙여 관리한다.
    // 규칙을 바꾸고 싶으면 이 두 줄만 고치면 된다.
    public const int MinLength = 2;   // 최소 글자 수
    public const int MaxLength = 12;  // 최대 글자 수

    // 현재 닉네임.
    // get(읽기)은 누구나 가능, set(쓰기)은 private → 이 클래스 안에서만 바꿀 수 있다.
    // 덕분에 검사를 통과하지 않은 닉네임이 저장되는 일이 생기지 않는다.
    public static string Nickname { get; private set; }

    // 닉네임 저장을 "시도"하는 함수.
    // - 반환값(bool): 성공하면 true, 실패하면 false
    // - out string error: 실패 이유를 함수 밖으로 돌려주는 통로 (성공하면 null)
    // 사용 예) if (PlayerSession.TrySetNickname("abc", out string error)) { ... }
    public static bool TrySetNickname(string input, out string error)
    {
        // Trim(): 앞뒤 공백 제거. "  abc  " → "abc", "   " → "" (빈 문자열)
        string trimmed = input.Trim();

        // 길이가 2보다 짧거나 12보다 길면 실패.
        // 빈 문자열(길이 0)도 여기서 함께 걸러지므로 따로 검사하지 않는다.
        if (trimmed.Length < MinLength || trimmed.Length > MaxLength)
        {
            // $"...{변수}..." : 문자열 안에 변수 값을 넣는 문법 (문자열 보간)
            error = $"Nickname must be {MinLength}-{MaxLength} characters.";
            return false;
        }

        // 한 글자씩 검사: 한글·영문·숫자만 허용한다. (특수문자, 띄어쓰기, 이모지 등은 폰트에 없거나 랭킹 표시가 깨질 수 있음)
        // foreach: 문자열의 글자를 처음부터 끝까지 하나씩 c에 담아 반복한다.
        // char는 내부적으로 번호(유니코드)라서 >=, <= 로 범위를 비교할 수 있다. '가'~'힣'은 완성된 한글 전체 범위.
        foreach (char c in trimmed)
        {
            bool allowed = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || (c >= '가' && c <= '힣');
            if (!allowed)
            {
                error = "Only Korean, English letters and numbers.";
                return false;
            }
        }

        // 검사 통과 → 저장
        Nickname = trimmed;
        error = null;
        return true;
    }
}
