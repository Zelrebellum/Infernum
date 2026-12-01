using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingSceneLoader : MonoBehaviour
{
    private bool loadingCredits;

    public void OpenEndingCredits()
    {
        if (loadingCredits)
        {
            return;
        }

        loadingCredits = true;
        StartCoroutine(LoadCreditsAfterClick());
    }

    private IEnumerator LoadCreditsAfterClick()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        SceneManager.LoadScene("EndingCredits");
    }
}