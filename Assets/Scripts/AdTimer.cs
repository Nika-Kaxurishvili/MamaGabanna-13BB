using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AdTimer : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject adCanvas;

    [Header("Timer Text")]
    public Text timerText;

    [Header("Settings")]
    public int seconds = 10;

    private Coroutine timerCoroutine;

    // ?? ??????? ????????? ???? ???????? ???????
    public void StartTimer()
    {
        if (timerCoroutine != null)
            StopCoroutine(timerCoroutine);

        adCanvas.SetActive(true);

        timerCoroutine = StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        int timeLeft = seconds;

        while (timeLeft > 0)
        {
            timerText.text = timeLeft.ToString();

            yield return new WaitForSeconds(1f);

            timeLeft--;
        }

        timerText.text = "0";

        // ???????? ?????????? ?????? Canvas ???????
        adCanvas.SetActive(false);

        timerCoroutine = null;
    }
}