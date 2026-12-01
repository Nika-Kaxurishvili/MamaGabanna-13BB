using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TypeWriterEffect : MonoBehaviour
{
    public Text textComponent;
    public string fullText;
    public float typingSpeed = 0.05f;
    public GameObject textia;

    private string firstTimeKey = "FirstTimePlayed";

    void Start()
    {
        // ?? ???????? ????? ???????
        if (PlayerPrefs.GetInt(firstTimeKey, 0) == 0)
        {
            StartCoroutine(moica());

            // ???????? ??? ???? ?????? ??????
            PlayerPrefs.SetInt(firstTimeKey, 1);
            PlayerPrefs.Save();
        }
        else
        {
            // ?????? ??????????? ?????? ???? ??????????
            textia.SetActive(false);
        }
    }

    IEnumerator moica()
    {
        yield return new WaitForSeconds(3);

        textia.SetActive(true);
        textComponent.text = "";

        foreach (char letter in fullText.ToCharArray())
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(9);
        textia.SetActive(false);
    }
}