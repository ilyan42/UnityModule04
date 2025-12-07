using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class panelEndGame : MonoBehaviour
{
    private CanvasGroup canvasGroup; // Contrôle l'alpha du panneau
    
    [Header("Fade Settings")]
    public float fadeDuration = 1f; // Durée du fade en secondes
    
    private bool isFading = false; // Flag pour éviter que le fade joue plusieurs fois

    void Start()
    {
        // Récupère le CanvasGroup, sinon le crée
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        // Initialise le panneau invisible
        canvasGroup.alpha = 0f;
    }

    public void ShowEndGamePanel()
    {
        // Vérifie que le fade n'est pas déjà en cours
        if (isFading)
            return;
        
        // Arrête les coroutines en cours
        StopAllCoroutines();
        isFading = true; // Active le flag immédiatement
        
        // Lance le fade in
        StartCoroutine(FadeIn());
    }

    public void HideEndGamePanel()
    {
        // Vérifie que le fade n'est pas déjà en cours
        if (isFading)
            return;
        
        // Arrête les coroutines en cours
        StopAllCoroutines();
        isFading = true; // Active le flag immédiatement
        
        // Lance le fade out
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
            yield return null;
        }
        
        // Assure que alpha est bien à 1
        canvasGroup.alpha = 1f;
        yield return new WaitForSeconds(2f); // Petit délai avant de réinitialiser
        isFading = false;
    }

    private IEnumerator FadeOut()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsedTime / fadeDuration);
            yield return null;
        }
        
        // Assure que alpha est bien à 0
        canvasGroup.alpha = 0f;
        yield return new WaitForSeconds(1f); // Petit délai avant de réinitialiser
        isFading = false;
    }
}
