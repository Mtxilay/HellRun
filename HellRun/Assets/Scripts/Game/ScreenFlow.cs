using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFlow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void LoadLevel()
    {
        SceneManager.LoadScene("Level");
    }

    public async void CompleteLevel()
    {
        var upload = Services.Save.FlushAsync();
        LoadHome();
        await upload;
            
    }

        public void LoadHome()
    {
        FindAnyObjectByType<LevelManager>()?.RecordRunEnd("quit_to_menu");
        FindAnyObjectByType<RunCrystalCounter>()?.DiscardRun();
        SceneManager.LoadScene("Home");
    }
}
