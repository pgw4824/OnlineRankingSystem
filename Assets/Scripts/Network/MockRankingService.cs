using System;                     // Action, Math
using System.Collections.Generic; // List

// [역할] ※ 임시(가짜) 랭킹 서비스. 서버가 없는 지금, 서버 대신 메모리의 리스트에 기록을 저장한다.
//
// - IRankingService를 따르므로 나중에 ServerRankingService로 바꿔도 게임 코드는 그대로다.
// - 서버와 달리 결과를 기다릴 필요가 없어서, 받은 콜백(onDone)을 즉시 실행한다.
// - 기록은 게임을 끄면 사라진다. (실제 서버에서는 MySQL에 영구 저장될 예정)
// - MonoBehaviour가 아닌 순수 C# 클래스라서 Scene에 붙이지 않고, GameManager가 new로 만든다.
public class MockRankingService : IRankingService
{
    // ※ 가짜 데이터: 첫 판부터 랭킹이 비어 보이지 않도록 미리 넣어둔 가상의 플레이어 10명. 실제 사용자가 아니다.
    // static: 객체가 아닌 클래스에 속해서, RESTART/MENU로 Scene을 다시 불러와 객체가 새로 만들어져도 기록이 남는다.
    // { ... } 안에 미리 값을 채워 리스트를 만드는 문법을 "컬렉션 초기화"라고 한다.
    private static List<RankingEntry> entries = new List<RankingEntry>
    {
        new RankingEntry { nickname = "SpaceAce", score = 1250 },
        new RankingEntry { nickname = "Nova",     score = 980 },
        new RankingEntry { nickname = "Comet",    score = 760 },
        new RankingEntry { nickname = "StarDust", score = 620 },
        new RankingEntry { nickname = "Orbit",    score = 510 },
        new RankingEntry { nickname = "Luna",     score = 430 },
        new RankingEntry { nickname = "Meteor",   score = 350 },
        new RankingEntry { nickname = "Rocket",   score = 280 },
        new RankingEntry { nickname = "Pixel",    score = 200 },
        new RankingEntry { nickname = "Rookie",   score = 120 },
    };

    // 가짜 서비스라 닉네임 저장 없이 항상 성공으로 응답한다. (닉네임은 PlayerSession이 보관)
    public void RegisterUser(string nickname, Action<bool> onDone) => onDone(true);

    // 기록을 리스트에 추가하고 성공을 알린다.
    public void SubmitScore(RankingEntry entry, Action<bool> onDone)
    {
        entries.Add(entry);
        onDone(true);
    }

    // 점수 높은 순으로 정렬한 뒤 앞에서 count개를 돌려준다.
    public void GetTopRankings(int count, Action<List<RankingEntry>> onDone)
    {
        // Sort((a, b) => ...): 두 항목을 비교하는 규칙(람다식)을 넘겨 정렬한다.
        // b.score.CompareTo(a.score): b를 기준으로 비교 → 큰 점수가 앞으로 오는 내림차순.
        entries.Sort((a, b) => b.score.CompareTo(a.score));

        // GetRange(시작 위치, 개수): 리스트의 일부를 잘라 새 리스트로 만든다.
        // 기록이 count개보다 적을 수도 있으니 Math.Min으로 둘 중 작은 수만큼만 자른다.
        onDone(entries.GetRange(0, Math.Min(count, entries.Count)));
    }
}
