using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PongGameUi : MonoBehaviour
{
    GameManager manager;

    [SerializeField] TextMeshProUGUI playerScoreLabel;
    [SerializeField] TextMeshProUGUI opponentScoreLabel;
    [SerializeField] TextMeshProUGUI instructionLabel;

    private void OnEnable()
    {
        if (manager == null)
        {
            // Versi Lama
            /*manager = FindObjectOfType<GameManager>();*/

            //Versi Baru
            manager = FindFirstObjectByType<GameManager>();
        }

        manager.playerWin.AddListener(UpdatePlayerScore);
        manager.opponentWin.AddListener(UpdateOpponentScore);
        manager.startGame.AddListener(StartGameUIOperation);
        manager.finishGame.AddListener(GameFinishedUIOperation);
    }

    private void OnDisable()
    {
        manager.playerWin.RemoveListener(UpdatePlayerScore);
        manager.opponentWin.RemoveListener(UpdateOpponentScore);
        manager.startGame.RemoveListener(StartGameUIOperation);
        manager.finishGame.RemoveListener(GameFinishedUIOperation);
    }



    void StartGameUIOperation()
    {
        instructionLabel.gameObject.SetActive(false);
        playerScoreLabel.SetText(manager.playerScore.ToString());
        opponentScoreLabel.SetText(manager.opponentScore.ToString());
    }

    void GameFinishedUIOperation()
    {
        if (manager.playerScore == 11)
        {
            instructionLabel.SetText("You Win!\nPress Space to Play Again");
        }
        else
        {
            instructionLabel.SetText("You Lose!\nPress Space to Play Again");
        }
        instructionLabel.gameObject.SetActive(true);
    }

    void UpdatePlayerScore()
    {
        StartCoroutine(WaitForEventBeforeUpdatingPlayerScore());
    }

    IEnumerator WaitForEventBeforeUpdatingPlayerScore()
    {
        yield return new WaitForSeconds(0.2f);
        playerScoreLabel.SetText(manager.playerScore.ToString());
    }
    void UpdateOpponentScore()
    {
        StartCoroutine(WaitForEventBeforeUpdatingOpponentScore());
    }

    IEnumerator WaitForEventBeforeUpdatingOpponentScore()
    {
        yield return new WaitForSeconds(0.2f);
        opponentScoreLabel.SetText(manager.opponentScore.ToString());
    }

}
