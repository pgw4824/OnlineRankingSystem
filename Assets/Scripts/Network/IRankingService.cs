using System;                     // Action
using System.Collections.Generic; // List

// [역할] 랭킹 서버와 주고받는 기능의 "틀(약속)". 실제 동작은 이 틀을 따르는 클래스가 만든다.
//
// - interface: 함수 이름과 모양만 정해두고 내용은 없는 것. 이를 따르는 클래스는 아래 함수를 반드시 다 만들어야 한다.
//   지금은 MockRankingService(가짜 데이터), 나중에는 ServerRankingService(실제 서버)가 이 틀을 따른다.
//   → 게임 코드는 IRankingService만 보고 쓰므로, 어느 쪽으로 바꿔도 게임 코드를 고칠 필요가 없다.
//
// - 결과를 return으로 바로 돌려주지 않고 콜백(Action)으로 돌려주는 이유:
//   서버 통신은 응답이 오기까지 시간이 걸린다. return 방식이면 그동안 게임이 멈추거나, 서버로 바꿀 때 부르는 쪽 코드도 고쳐야 한다.
//   콜백은 "결과가 준비되면 이 함수를 실행해 줘"라고 맡기는 방식이라, 결과가 바로 오든(Mock) 나중에 오든(서버) 똑같이 쓸 수 있다.
//
// - Action<T>: T 하나를 받고 반환값이 없는 함수를 담는 변수. 예) Action<bool> → bool 하나를 받는 함수.
public interface IRankingService
{
    // 닉네임 등록 (서버: POST /api/users). 성공하면 onDone(true), 실패하면 onDone(false)
    void RegisterUser(string nickname, Action<bool> onDone);

    // 점수 등록 (서버: POST /api/scores). 성공하면 onDone(true), 실패하면 onDone(false)
    void SubmitScore(RankingEntry entry, Action<bool> onDone);

    // 점수 높은 순 상위 count명 조회 (서버: GET /api/rankings). 실패하면 onDone(null)
    void GetTopRankings(int count, Action<List<RankingEntry>> onDone);
}
