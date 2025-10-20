using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneSwitcherWithFade : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage; // assign a black Image that covers the whole screen
    public float fadeDuration = 1f;

    private void Start()
    {
        // Start with fade-in when Intro Scene loads
        if (fadeImage != null)
        {
            StartCoroutine(FadeIn());
        }
    }

    public void GoToSampleScene()
    {
        // Start fade-out, then load scene
        if (fadeImage != null)
        {
            StartCoroutine(FadeOutAndLoad("SampleScene"));
        }
        else
        {
            // fallback if fadeImage not set
            SceneManager.LoadScene("SampleScene");
        }
    }

    IEnumerator FadeIn()
    {
        float t = 1f;
        Color color = fadeImage.color;

        while (t > 0f)
        {
            t -= Time.deltaTime / fadeDuration;
            color.a = t;
            fadeImage.color = color;
            yield return null;
        }
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        float t = 0f;
        Color color = fadeImage.color;

        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            color.a = t;
            fadeImage.color = color;
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}
