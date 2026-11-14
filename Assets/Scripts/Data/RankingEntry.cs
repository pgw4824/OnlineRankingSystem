using System; // Serializable

// [역할] 랭킹 한 줄(닉네임 + 점수)을 담는 데이터 클래스.
//
// - [Serializable]: 이 클래스를 JSON 같은 형식으로 변환할 수 있다는 표시.
//   나중에 서버와 주고받을 때 JsonUtility.ToJson(entry) → {"nickname":"abc","score":120} 처럼 바뀐다.
// - JsonUtility는 public 필드만 변환하기 때문에 속성(get/set)이 아닌 public 필드로 만든다.
// - 필드 이름(nickname, score)은 서버 JSON의 키 이름과 같아야 한다. (서버 API 확정 시 맞출 것)
[Serializable]
public class RankingEntry
{
    public string nickname; // 플레이어 닉네임
    public int score;       // 최종 점수
}
