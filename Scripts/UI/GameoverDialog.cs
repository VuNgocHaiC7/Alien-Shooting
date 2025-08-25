using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameoverDialog : Dialog
{
    public Text totalScoreText;
    public Text bestScoreText;

    public override void Show(bool isShow)
    {
        base.Show(isShow);
        if (totalScoreText && GameManager.Ins)
        {
            totalScoreText.text = GameManager.Ins.Score.ToString();
        }

        if (bestScoreText)
            bestScoreText.text = Pref.BestScore.ToString();

        if (AudioController.Ins)
        {
            AudioController.Ins.PlaySound(AudioController.Ins.loseSound);
        }
    }

    public void BackToMenu()
    {
        if (SceneController.Ins)
        {
            SceneController.Ins.LoadCurrentScene();
        }
    }

    public void Replay()
    {
        Close();
        if (GameManager.Ins)
        {
            GameManager.Ins.StartGame();
        }
    }
}
