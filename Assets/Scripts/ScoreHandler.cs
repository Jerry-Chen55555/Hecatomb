using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreHandler : MonoBehaviour
{
    public TMP_Text scoreText;
    public Color flashColor;
    private Coroutine scoreFlashCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChangeScore(int addValue)
    {
        if (scoreFlashCoroutine != null)
            StopCoroutine(scoreFlashCoroutine);
        scoreText.text = (int.Parse(scoreText.text) + addValue).ToString();
        scoreFlashCoroutine = StartCoroutine("ScoreFlash");
    }

    private IEnumerator ScoreFlash()
    {
        for (int frame = 0; frame <= 15; frame++)
        {
            float progress = frame / 15f;
            scoreText.color = Color.Lerp(flashColor, Color.white, progress);
            yield return new WaitForSeconds(1f / 60f);
        }

        scoreText.color = Color.white;
        scoreFlashCoroutine = null;
    } 
}
