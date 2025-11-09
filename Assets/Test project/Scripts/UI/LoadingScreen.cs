using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

//Класс с логикой загрузочного экрана
public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text MessageText;
    [SerializeField] private TMP_Text ProgressText;
    [SerializeField] private Image ProgressBar;
    [SerializeField] private TMP_Text PressAnyButtonText;
    [SerializeField, Range(0.5f, 1f)] private float BlinkDuration = 0.5f;

    public void OnProgressChange(string message, float progress)
    {
        MessageText.text = message;
        ProgressBar.fillAmount = progress;
        ProgressText.text = $"{Mathf.Round(progress * 100)}%";
    }

    public async void OnInitiateEnd()
    {
        PressAnyButtonText.gameObject.SetActive(true);
        PressAnyButtonText.DOFade(0f, BlinkDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);

        await UniTask.WaitUntil(() => Input.anyKeyDown);
        gameObject.SetActive(false);
    }
}
