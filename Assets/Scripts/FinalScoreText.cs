using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class FinalScoreText : MonoBehaviour
{
    public TMP_Text actualScoreText;

    public TMP_Text thisScoreText;
    public GameObject GameOver;
    private bool scoreSet = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameOver.activeInHierarchy && !scoreSet)
        {
            SetScore();
            scoreSet = true;
        }
    }

    public void SetScore()
    {
        thisScoreText.text = "Score: " + actualScoreText.text;
    }
}
