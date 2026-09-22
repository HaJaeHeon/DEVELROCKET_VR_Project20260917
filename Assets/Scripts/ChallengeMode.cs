using TMPro;
using UnityEngine;

public class ChallengeMode : MonoBehaviour
{
    private int currentRound;
    public int CurrentRound
    {
        get => currentRound;
        set
        {
            currentRound = value;

            if (value > maxRound)
            {
                GameClear();
            }
        }
    }

    [SerializeField] private int maxRound;
    [SerializeField] private ChangePracticeStageUI stageUI;
    [SerializeField] private TMP_Text challengeRoundText;

    [SerializeField] private Canvas clearUI;

    private void Awake()
    {
        if(stageUI == null)
        {
            Debug.Log("stageUI is null");
        }
        else
        {
            maxRound = stageUI.enemyList.Count;
        }

        InitCurrentRound();

        clearUI.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        PlayLogics.Instance.OnStartChallengeGame += SpawnEnemy;
    }
    private void OnDisable()
    {
        PlayLogics.Instance.OnStartChallengeGame -= SpawnEnemy;
    }

    public void InitCurrentRound()
    {
        currentRound = 1;
        ChangeRountText();
    }

    public void SpawnEnemy()
    {
        if (stageUI.enemyList.Count <= 0)
        {
            Debug.Log("List Count <= 0");
            return;
        }

        if (currentRound > maxRound)
        {
            Debug.Log("Clear Challenge");
            return;
        }

        challengeRoundText.text = $"{currentRound} / {maxRound}";

        GameObject enemy = Instantiate(stageUI.enemyList[currentRound-1]);
        Rigidbody enemyRb = enemy.transform.GetChild(0).GetComponent<Rigidbody>();
        enemyRb.isKinematic = true;

        PlayLogics.Instance.enemyObject = enemy;
    }

    private void GameClear()
    {
        clearUI.gameObject.SetActive(true);
    }

    public void ChangeRountText()
    {
        challengeRoundText.text = $"{currentRound} / {maxRound}";
    }
}
