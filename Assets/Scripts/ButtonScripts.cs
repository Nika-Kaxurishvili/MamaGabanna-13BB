using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScripts : MonoBehaviour
{
    [SerializeField] private string instagramUrl = "https://www.instagram.com/nika_kaxurishvili/";
    [SerializeField] private string kisa = "https://www.kisa.ge/donate/nikoloz";
    [SerializeField] private string giveaway = "https://www.tiktok.com/@mamagabana/";
    public void OpenProfile()
    {
        Application.OpenURL(instagramUrl);
    }
    public void Donate()
    {
        Application.OpenURL(kisa);
    }
    public void giveaw()
    {
        Application.OpenURL(giveaway);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
    public void start()
    {
        SceneManager.LoadScene("LoadingScene");
    }
    public void GoFullscreen()
    {
        Screen.fullScreen = true;
    }
    public void ResetPlayerData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        SceneManager.LoadScene("Loading");
    }
}