using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum GameType
{
    Practice,
    Challenge,
}

public enum Result
{
    PlayerWin,
    PlayerLose,
}

[DefaultExecutionOrder(-100)]
public class PlayLogics : MonoBehaviour
{
    private static PlayLogics instance;
    public static PlayLogics Instance => instance;

    public Button practiceButton;
    public Button challengeButton;

    public Action OnStartGame;
    public Action OnFinishGame;

    public bool isPractice;
    public bool isChallenge;

    public bool isShoot;

    public bool isSpinOver;

    public GameObject userObject;
    public GameObject enemyObject;

    public Transform practiceTransfom;
    public Transform challengeTransform;

    [SerializeField] private Transform practiceResultTransform;
    [SerializeField] private Transform challengeResultTransform;

    [Header("Spin Over Judgment")]
    [SerializeField] private float stopAngularSpeed = 2f;
    [SerializeField] private float stopDuration = 0.8f;
    [SerializeField] private float judgmentDelay = 0.5f;

    [SerializeField] private GameResult resultUIController;


    private void Awake()
    {
        if(instance != null )
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnValidate()
    {
        stopAngularSpeed = Mathf.Max(0f, stopAngularSpeed);
        stopDuration = Mathf.Max(0.02f, stopDuration);
        judgmentDelay = Mathf.Max(0f, judgmentDelay);
    }

    private void OnEnable()
    {
        practiceButton.onClick.AddListener(StartPractice);
        challengeButton.onClick.AddListener(StartChallenge);
    }

    private void OnDisable()
    {
        practiceButton.onClick.RemoveListener(StartPractice);
        challengeButton.onClick.RemoveListener(StartChallenge);
    }

    private void Start()
    {
        if (resultUIController == null)
        {
            Debug.Log("ResultUIController is null");
        }
    }

    private void InitObjects()
    {
        userObject = null;
        enemyObject = null;
    }

    public void StartPractice()
    {
        if (isPractice || isChallenge)
            return;

        InitObjects();

        isPractice = true;
        isChallenge = false;
        isShoot = false;

        OnStartGame?.Invoke();

        if (enemyObject != null)
            enemyObject.transform.position = practiceTransfom.position;

        StartCoroutine(WaitShoot(GameType.Practice));
    }

    public void StartChallenge()
    {
        if (isChallenge || isChallenge)
            return;

        InitObjects();

        isPractice = false;
        isChallenge = true;
        isShoot = false;

        OnStartGame?.Invoke();

        if (enemyObject != null)
            enemyObject.transform.position = challengeTransform.position;

        StartCoroutine(WaitShoot(GameType.Challenge));
    }

    IEnumerator WaitShoot(GameType currentType)
    {
        yield return new WaitUntil(() => isShoot);

        if(enemyObject == null || userObject == null)
        {
            Debug.Log($"{enemyObject} is null && {userObject} is null");
            yield break;
        }

        Rigidbody enemyRb = enemyObject.transform.GetChild(0).GetComponent<Rigidbody>();
        Rigidbody userRb = userObject.GetComponent<Rigidbody>();

        enemyRb.isKinematic = false;

        TopSpin enemySpin = enemyObject.transform.GetChild(0).GetComponent<TopSpin>();
        enemySpin.EnemySpin();

        isSpinOver = false;

        StartCoroutine(SpinOverCoroutine(userRb, enemyRb, currentType));
    }

    private bool IsLowSpin(Rigidbody rb)
    {
        if (rb == null)
            return true;

        float spinSpeed = Mathf.Abs(Vector3.Dot(rb.angularVelocity, rb.transform.up));
        return spinSpeed < stopAngularSpeed;
    }

    IEnumerator SpinOverCoroutine(Rigidbody userRb, Rigidbody enemyRb, GameType currentType)
    {
        yield return new WaitForSeconds(judgmentDelay);

        float userLowSpinTime = 0f;
        float enemyLowSpinTime = 0f;

        while (!isSpinOver)
        {
            yield return new WaitForFixedUpdate();

            if (isSpinOver)
                yield break;

            userLowSpinTime = IsLowSpin(userRb)
                ? userLowSpinTime + Time.fixedDeltaTime
                : 0f;

            enemyLowSpinTime = IsLowSpin(enemyRb)
                ? enemyLowSpinTime + Time.fixedDeltaTime
                : 0f;

            bool userStopped = userLowSpinTime >= stopDuration;
            bool enemyStopped = enemyLowSpinTime >= stopDuration;

            Result currentResult;

            if (!userStopped && !enemyStopped)
                continue;

            if (userStopped && enemyStopped)
            {
                Debug.Log("Draw");
                currentResult = Result.PlayerWin;
            }
            else if (enemyStopped)
            {
                Debug.Log("Enemy Lose");
                currentResult = Result.PlayerWin;
            }
            else
            {
                Debug.Log("Player Lose");
                currentResult = Result.PlayerLose;
            }

            SetObjectDisplay(userRb.gameObject, currentType);
            resultUIController.ShowResultUI(currentType, currentResult);

            break;
        }

        if (isSpinOver)
            yield break;

        if (enemyRb != null)
            Destroy(enemyRb.gameObject);

        SpinOver();
    }

    public void TopExitedArena(GameObject obj, GameType stadiumType)
    {
        if (isSpinOver)
            return;

        Result currentResult;

        if (obj == userObject)
        {
            Debug.Log("Player Lose: 경기장 이탈");
            currentResult = Result.PlayerLose;
        }
        else if (enemyObject != null &&
                 obj == enemyObject.transform.GetChild(0).gameObject)
        {
            Debug.Log("Enemy Lose: 경기장 이탈");
            currentResult = Result.PlayerWin;
        }
        else
        {
            currentResult = Result.PlayerWin;
        }

        SetObjectDisplay(obj, stadiumType);
        resultUIController.ShowResultUI(stadiumType, currentResult);

        if (enemyObject != null)
            Destroy(enemyObject);

        SpinOver();
    }

    public void SpinOver()
    {
        if (isSpinOver)
            return;

        isSpinOver = true;
        isPractice = false;
        isChallenge = false;
        OnFinishGame?.Invoke();
    }

    private void SetObjectDisplay(GameObject obj, GameType currentType)
    {
        Debug.Log($"{obj.name} / {currentType}");

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (currentType == GameType.Practice)
            obj.transform.position = practiceResultTransform.position;
        else
            obj.transform.position = challengeResultTransform.position;
    }
}
