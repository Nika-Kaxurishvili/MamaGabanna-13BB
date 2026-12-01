using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TypeWriterEffect2 : MonoBehaviour
{
    public Text textComponent;
    public string fullText;
    public float typingSpeed = 0.05f;


    void Start()
    {
        StartCoroutine(moica());
    }

    IEnumerator moica()
    {
        yield return new WaitForSeconds(4);
        textComponent.text = "";

        foreach (char letter in fullText.ToCharArray())
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

    }
}