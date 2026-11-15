using System;                     // Action, Serializable
using System.Collections;         // IEnumerator (코루틴)
using System.Collections.Generic; // List
using UnityEngine;                // MonoBehaviour, JsonUtility, Debug
using UnityEngine.Networking;     // UnityWebRequest (HTTP 통신)

// [역할] 실제 랭킹 서버(Spring Boot)와 HTTP로 통신하는 랭킹 서비스. ※ 서버 주소가 정해지면 사용한다.
//
// - IRankingService를 따르므로 GameManager는 Mock을 쓸 때와 똑같이 호출하면 된다.
// - 서버 응답은 시간이 걸리므로 코루틴으로 기다렸다가, 응답이 오면 콜백(onDone)을 실행한다.
// - 코루틴은 MonoBehaviour만 실행할 수 있다. 이 클래스는 MonoBehaviour가 아니라서
//   GameManager를 넘겨받아(runner) 대신 실행시킨다.
// - API 명세(예정): POST /api/users, POST /api/scores, GET /api/rankings?limit=10
public class ServerRankingService : IRankingService
{
    private const int TimeoutSeconds = 5; // 이 시간(초) 안에 응답이 없으면 실패로 처리

    // readonly: 생성자에서 한 번 정하면 바꿀 수 없는 필드
    private readonly string baseUrl;       // 서버 주소. 예) http://localhost:8080
    private readonly MonoBehaviour runner; // 코루틴을 대신 실행해 줄 오브젝트 (GameManager)

    // 생성자: new ServerRankingService(주소, this) 처럼 객체를 만들 때 한 번 실행된다.
    public ServerRankingService(string baseUrl, MonoBehaviour runner)
    {
        // TrimEnd('/'): 주소 끝의 / 를 지운다 → "…:8080/" + "/api/users" 처럼 //가 되는 것을 막는다.
        this.baseUrl = baseUrl.TrimEnd('/');
        this.runner = runner;
    }

    // 닉네임 등록. 보내는 JSON: {"nickname":"abc"}
    public void RegisterUser(string nickname, Action<bool> onDone)
    {
        string json = JsonUtility.ToJson(new UserRequest { nickname = nickname });
        // text => ... : 응답 본문(실패면 null)을 받아, 성공 여부(bool)로 바꿔 onDone에 전달
        Send(UnityWebRequest.Post(baseUrl + "/api/users", json, "application/json"), text => onDone(text != null));
    }

    // 점수 등록. 보내는 JSON: {"nickname":"abc","score":120}
    public void SubmitScore(RankingEntry entry, Action<bool> onDone)
    {
        string json = JsonUtility.ToJson(entry);
        Send(UnityWebRequest.Post(baseUrl + "/api/scores", json, "application/json"), text => onDone(text != null));
    }

    // 랭킹 조회. 받는 JSON: {"rankings":[{"nickname":"abc","score":120}, ...]}
    public void GetTopRankings(int count, Action<List<RankingEntry>> onDone)
    {
        Send(UnityWebRequest.Get($"{baseUrl}/api/rankings?limit={count}"), text =>
        {
            // 실패하면 null을 전달 → UIManager가 "Failed to load"를 보여준다.
            if (text == null)
            {
                onDone(null);
                return;
            }
            // FromJson<T>: JSON 글자를 T 객체로 바꾼다.
            onDone(JsonUtility.FromJson<RankingListResponse>(text).rankings);
        });
    }

    // 요청 공통 처리: 주소가 비어 있으면 보내지 않고 바로 실패, 아니면 코루틴으로 보낸다.
    private void Send(UnityWebRequest request, Action<string> onDone)
    {
        if (string.IsNullOrEmpty(baseUrl))
        {
            Debug.LogWarning("Server URL is empty. Request skipped.");
            request.Dispose(); // 보내지 않은 요청도 메모리를 정리한다.
            onDone(null);
            return;
        }
        runner.StartCoroutine(SendRoutine(request, onDone));
    }

    // 코루틴: yield return 에서 잠시 멈췄다가, 응답이 오면 다음 줄부터 이어서 실행된다. (그동안 게임은 멈추지 않음)
    private IEnumerator SendRoutine(UnityWebRequest request, Action<string> onDone)
    {
        // using: 블록이 끝나면 request를 자동으로 정리(Dispose)한다.
        using (request)
        {
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest(); // 응답(또는 실패)이 올 때까지 기다림

            // 연결 실패, 시간 초과, 4xx/5xx 오류 응답은 모두 Success가 아니다.
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Request failed: {request.url} ({request.error})");
                onDone(null);
            }
            else
            {
                onDone(request.downloadHandler.text); // 응답 본문(JSON 글자)
            }
        }
    }

    // 닉네임 등록 요청 본문. JsonUtility가 변환할 수 있도록 [Serializable] + public 필드로 만든다.
    [Serializable]
    private class UserRequest
    {
        public string nickname;
    }

    // 랭킹 조회 응답. JsonUtility는 [ ... ] 처럼 배열로 시작하는 JSON을 바로 읽지 못해서
    // {"rankings":[ ... ]} 형태로 한 번 감싼 객체로 받는다.
    [Serializable]
    private class RankingListResponse
    {
        public List<RankingEntry> rankings;
    }
}
