using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    PlayerInput inputActions;
    bool gameOngoing = false;
    bool matchOngoing = false;
    // bool finished = false;
    public float playerScore = 0;
    public float opponentScore = 0;

    public UnityEvent startGame;
    public UnityEvent finishGame;
    public UnityEvent playerWin;
    public UnityEvent opponentWin;

    [SerializeField] PongBall ball;

    void Start()
    {
        if (ball == null)
        {
            // ball = FindObjectOfType<PongBall>();
            ball = FindFirstObjectByType<PongBall>();
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.StartGame.performed += OnStartGamePressed;

        opponentWin.AddListener(OpponentWin);
        playerWin.AddListener(PlayerWin);
    }

    private void OnDisable()
    {
        inputActions.Player.StartGame.performed -= OnStartGamePressed;
        inputActions.Player.Disable();

        opponentWin.RemoveAllListeners();
        playerWin.RemoveAllListeners();
        startGame.RemoveAllListeners();
        finishGame.RemoveAllListeners();
    }
    void Update()
    {
        /*if (Input.GetKeyDown(KeyCode.Space) && !matchOngoing && !gameOngoing)
        {
            StartNewGame();
        }*/
    }
    void StartNewGame()
    {
        // Reset the score
        playerScore = 0;
        opponentScore = 0;
        // finished = false;
        gameOngoing = true;

        startGame.Invoke();

        StartMatch();
    }

    void StartMatch()
    {
        matchOngoing = true;

        Debug.Log("Match started");

        // Put the ball on random position in the center, then
        // push it to random direction
        float yPos = Random.Range(-4.8f, 4.8f);
        ball.transform.position = new Vector3(0f, yPos);
        ball.gameObject.SetActive(true);
        ball.LaunchBall();
    }

    void FinishMatch()
    {
        matchOngoing = false;
        ball.gameObject.SetActive(false);

        if (playerScore == 11 || opponentScore == 11)
        {
            FinishGame();
        }
        else
        {
            StartCoroutine(StartNextMatch());

        }
    }

    IEnumerator StartNextMatch()
    {
        yield return new WaitForSeconds(2f);
        StartMatch();
    }

    void FinishGame()
    {
        // finished = true;
        gameOngoing = false;

        finishGame.Invoke();
    }

    void PlayerWin()
    {
        playerScore += 1;
        Debug.Log("You win this match");
        FinishMatch();
    }

    void OpponentWin()
    {
        opponentScore += 1;
        Debug.Log("The opponent wins this match");
        FinishMatch();
    }

    void Awake()
    {
        inputActions = new PlayerInput();
    }

    void OnStartGamePressed(InputAction.CallbackContext context)
    {
        if (!matchOngoing && !gameOngoing)
        {
            StartNewGame();
        }
    }
}
