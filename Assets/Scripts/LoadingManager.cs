using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    public Slider slider;
    public Text progressText;

    void Start()
    {
        int level = PlayerPrefs.GetInt("UseGame1", 0);

        string sceneName = "Game";

        if (level == 1)
            sceneName = "Game1";
        else if (level == 2)
            sceneName = "Game2";

        StartCoroutine(LoadAsync(sceneName));
    }

    IEnumerator LoadAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (slider != null)
                slider.value = progress;

            if (progressText != null)
                progressText.text = (progress * 100f).ToString("F0") + "%";

            if (operation.progress >= 0.9f)
            {
                if (slider != null)
                    slider.value = 1f;

                if (progressText != null)
                    progressText.text = "100%";

                yield return new WaitForSeconds(1f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}