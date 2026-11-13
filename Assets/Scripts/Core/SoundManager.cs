using UnityEngine; // MonoBehaviour, AudioSource, AudioClip

// [역할] 게임의 모든 소리(배경음, 효과음)를 한 곳에서 재생한다.
//
// - 다른 스크립트는 "어떤 소리를 낼지"만 요청하고, 어떤 파일을 어떻게 트는지는 여기서만 관리한다.
//   → 나중에 소리 파일을 바꿔도 이 오브젝트의 Inspector만 수정하면 된다.
// - AudioSource를 2개로 나눈 이유: 배경음(반복 재생)과 효과음(짧게 겹쳐 재생)이 서로를 끊지 않게 하기 위해.
public class SoundManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource; // 배경음 전용 (Loop 켜짐)
    [SerializeField] private AudioSource sfxSource; // 효과음 전용

    [Header("BGM")]
    [SerializeField] private AudioClip titleBgm; // 메인 메뉴: 잔잔하고 신비로운 우주 분위기
    [SerializeField] private AudioClip gameBgm;  // 게임 중: 빠르고 긴장감 있는 분위기

    [Header("SFX")]
    [SerializeField] private AudioClip stepSfx;   // 플레이어 발소리
    [SerializeField] private AudioClip meteorSfx; // 운석 낙하 소리
    [SerializeField] private AudioClip hitSfx;    // 운석에 맞았을 때 충돌 소리
    [SerializeField] private AudioClip levelUpSfx; // 레벨업 알림음

    public void PlayTitleBgm() => PlayBgm(titleBgm);
    public void PlayGameBgm() => PlayBgm(gameBgm);
    public void StopBgm() => bgmSource.Stop();

    // PlayOneShot: 지금 나는 소리를 끊지 않고 위에 겹쳐서 한 번 재생한다. (운석이 연달아 떨어져도 소리가 다 들림)
    public void PlayStep() => sfxSource.PlayOneShot(stepSfx);
    public void PlayMeteor() => sfxSource.PlayOneShot(meteorSfx);
    public void PlayHit() => sfxSource.PlayOneShot(hitSfx);

    // 레벨업: 알림음을 내고, 배경음을 5%씩 빠르게(최대 1.3배) 해서 긴장감을 높인다.
    // pitch: 재생 속도. 1 = 원래 속도, 1.1 = 10% 빠르고 음도 살짝 높아진다.
    public void PlayLevelUp()
    {
        sfxSource.PlayOneShot(levelUpSfx);
        bgmSource.pitch = Mathf.Min(bgmSource.pitch + 0.05f, 1.3f);
    }

    // 배경음 교체: 재생할 곡을 바꾸고, 속도를 원래대로 돌린 뒤 처음부터 튼다.
    private void PlayBgm(AudioClip clip)
    {
        bgmSource.clip = clip;
        bgmSource.pitch = 1f;
        bgmSource.Play();
    }
}
