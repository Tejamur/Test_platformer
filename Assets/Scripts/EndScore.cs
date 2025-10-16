using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EndScore : MonoBehaviour
{
    //--Public kintamieji--
    public GameObject endScore;

    [Header("Textboxes")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestText;

    private void Start()
    {
        endScore.SetActive(false);
    }

    public void ShowScore(int carrotCount)
    {
        scoreText.text =  "SCORE: " + carrotCount.ToString();
        endScore.SetActive(true);

        if(PlayerPrefs.HasKey("BestScore")) //jei yra geriausias score
        {
            var best = PlayerPrefs.GetInt("BestScore");

            if(best > carrotCount)
            {
                bestText.text = "BEST: " + best.ToString();
            }
            else
            {
                bestText.text = "BEST: " + carrotCount.ToString();
                PlayerPrefs.SetInt("BestScore", carrotCount);
                PlayerPrefs.Save();
            }
            
        }
        else//jei nera geriausio score
        {
            bestText.text = "BEST: " + carrotCount.ToString();
            PlayerPrefs.SetInt("BestScore", carrotCount);
            PlayerPrefs.Save();
        }
    }

}
