using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Plate plate;
    public OvenPan ovenPan;
    public TMP_Text orderText;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public GameObject[] hearts;
    public Transform player;
    public Transform head;
    public PlayerMovement playerMovement;
    public Transform gameOverSpot;
    public float gameTime = 180f;
    public float timeBetweenOrders = 2f;
    public int startingLives = 3;

    float timeLeft;
    int score;
    int lives;
    bool gameOver;
    bool waitingForNextOrder;
    string orderName;
    bool orderNeedsPasta;
    bool orderNeedsSauce;
    bool orderNeedsMeat;
    bool orderNeedsCheesePizza;
    bool orderNeedsPepperoniPizza;
    Color timerStartColor;

    void Start()
    {
        timerStartColor = timerText.color;
        StartGame();
    }

    [ContextMenu("Test: Restart Game")]
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void StartGame()
    {
        timeLeft = gameTime;
        score = 0;
        lives = startingLives;
        gameOver = false;
        waitingForNextOrder = false;
        timerText.color = timerStartColor;
        playerMovement.enabled = true;
        ShowHearts();
        plate.ClearPlate();
        NewOrder();
    }

    void Update()
    {
        if (gameOver)
        {
            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                RestartGame();
            }
            return;
        }

        timeLeft = timeLeft - Time.deltaTime;

        if (timeLeft <= 0)
        {
            timerText.text = "Time: 0:00";
            EndGame("Time's Up!");
            return;
        }

        int minutes = (int)(timeLeft / 60);
        int seconds = (int)(timeLeft % 60);
        timerText.text = "Time: " + minutes + ":" + seconds.ToString("00");

        if (timeLeft <= 60)
        {
            timerText.color = Color.red;
        }
        scoreText.text = "Score: " + score;

        if (waitingForNextOrder)
        {
            return;
        }

        ShowOrder();

        if (OrderIsDone())
        {
            CompleteOrder();
        }
    }

    void NewOrder()
    {
        waitingForNextOrder = false;

        orderNeedsPasta = false;
        orderNeedsSauce = false;
        orderNeedsMeat = false;
        orderNeedsCheesePizza = false;
        orderNeedsPepperoniPizza = false;

        int pick = Random.Range(0, 5);

        if (pick == 0)
        {
            orderName = "Pasta Marinara";
            orderNeedsPasta = true;
            orderNeedsSauce = true;
        }
        else if (pick == 1)
        {
            orderName = "Meat Sauce Pasta";
            orderNeedsPasta = true;
            orderNeedsSauce = true;
            orderNeedsMeat = true;
        }
        else if (pick == 2)
        {
            orderName = "Pasta and Meatballs";
            orderNeedsPasta = true;
            orderNeedsMeat = true;
        }
        else if (pick == 3)
        {
            orderName = "Cheese Pizza";
            orderNeedsCheesePizza = true;
        }
        else
        {
            orderName = "Pepperoni Pizza";
            orderNeedsPepperoniPizza = true;
        }

        plate.ClearPlate();
        plate.allowPasta = orderNeedsPasta;
        plate.allowSauce = orderNeedsSauce;
        plate.allowMeat = orderNeedsMeat;
        plate.allowCheesePizza = orderNeedsCheesePizza;
        plate.allowPepperoniPizza = orderNeedsPepperoniPizza;

        ovenPan.needsPepperoni = orderNeedsPepperoniPizza;
    }

    void ShowOrder()
    {
        string text = "ORDER: " + orderName + "\n";

        if (orderNeedsPasta)
        {
            text = text + CheckBox(plate.hasPasta) + "Pasta\n";
        }

        if (orderNeedsSauce)
        {
            text = text + CheckBox(plate.hasSauce) + "Sauce\n";
        }

        if (orderNeedsMeat)
        {
            text = text + CheckBox(plate.hasMeatballs) + "Meatballs\n";
        }

        if (orderNeedsCheesePizza)
        {
            text = text + CheckBox(plate.hasCheesePizza) + "Cheese Pizza\n";
        }

        if (orderNeedsPepperoniPizza)
        {
            text = text + CheckBox(plate.hasPepperoniPizza) + "Pepperoni Pizza\n";
        }

        orderText.text = text;
    }

    string CheckBox(bool done)
    {
        if (done)
        {
            return "[x] ";
        }
        return "[ ] ";
    }

    bool OrderIsDone()
    {
        if (orderNeedsPasta && !plate.hasPasta)
        {
            return false;
        }

        if (orderNeedsSauce && !plate.hasSauce)
        {
            return false;
        }

        if (orderNeedsMeat && !plate.hasMeatballs)
        {
            return false;
        }

        if (orderNeedsCheesePizza && !plate.hasCheesePizza)
        {
            return false;
        }

        if (orderNeedsPepperoniPizza && !plate.hasPepperoniPizza)
        {
            return false;
        }

        return true;
    }

    void CompleteOrder()
    {
        score = score + 1;
        scoreText.text = "Score: " + score;
        orderText.text = "Order Complete!";
        waitingForNextOrder = true;
        Invoke("NewOrder", timeBetweenOrders);
    }

    [ContextMenu("Test: Lose Life")]
    public void LoseLife()
    {
        if (gameOver)
        {
            return;
        }

        lives = lives - 1;
        ShowHearts();

        if (lives <= 0)
        {
            EndGame("Out of Lives!");
        }
    }

    void ShowHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(i < lives);
        }
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    void EndGame(string reason)
    {
        gameOver = true;
        CancelInvoke("NewOrder");
        orderText.text = reason + "\nOrders served: " + score + "\nPress A to play again";
        MovePlayerToCanvas();
    }

    void MovePlayerToCanvas()
    {
        playerMovement.enabled = false;

        float turn = gameOverSpot.eulerAngles.y - head.eulerAngles.y;
        player.RotateAround(head.position, Vector3.up, turn);

        Vector3 shift = gameOverSpot.position - head.position;
        shift.y = 0;
        player.position = player.position + shift;
    }
}
