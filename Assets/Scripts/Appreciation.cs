using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class Appreciation : MonoBehaviour
{
    [SerializeField] private string[] phrases;
    Text aprreciatetionText;
    CanvasGroup canvasGroup;
    public Gradient2 gradientText; 
    public UnityEngine.Gradient[] gradientColorsArray;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private string GetPhrase()
    {
        return phrases[Random.Range(0, phrases.Length)];
    }

    public void Appreciate()
    {
        gradientText.EffectGradient = gradientColorsArray[Random.Range(0, gradientColorsArray.Length)];
        string phrase = GetPhrase();
        aprreciatetionText = transform.GetChild(0).GetComponent<Text>();
        aprreciatetionText.text = phrase;
        aprreciatetionText.gameObject.SetActive(true);
        iTween.ValueTo(gameObject, iTween.Hash("from", 0, "to", 1f, "onupdate", "ChangeAlpha", "time", 0.5, "oncomplete", "Hide", "easetype", iTween.EaseType.linear));
    }

    public void Hide()
    {
        iTween.ValueTo(gameObject, iTween.Hash("from", 1, "to", 0f, "onupdate", "ChangeAlpha", "time", 0.5, "easetype", iTween.EaseType.linear));
    }

    public void ChangeAlpha(float value)
    {
        canvasGroup.alpha = value;
    }

    public void Deactive()
    {
        aprreciatetionText.gameObject.SetActive(false);
    }

}
