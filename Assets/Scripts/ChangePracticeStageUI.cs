using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum Stage
{
    FirstStage = 1,
    SecondStage = 2,
    ThridStage = 3,
}
public class ChangePracticeStageUI : MonoBehaviour
{
    public Stage currentStage;
    private int maxStageCount = 3;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;

    public List<GameObject> enemyList = new();
    
    private void Awake()
    {
        currentStage = Stage.FirstStage;
        stageText.text = $" {(int)currentStage} / {maxStageCount} ";
    }

    private void OnEnable()
    {
        prevButton.onClick.AddListener(PrevStage);
        nextButton.onClick.AddListener(NextStage);

        if (PlayLogics.Instance != null)
            PlayLogics.Instance.OnStartPracticeGame += SpawnEnemy;
    }

    private void OnDisable()
    {
        prevButton.onClick.RemoveListener(PrevStage);
        nextButton.onClick.RemoveListener(NextStage);

        if (PlayLogics.Instance != null)
            PlayLogics.Instance.OnStartPracticeGame -= SpawnEnemy;
    }

    public void PrevStage()
    {
        if ((int)currentStage <= 1)
        {
            currentStage = (Stage)(maxStageCount);
        }
        else
        {
            currentStage = (Stage)(currentStage - 1);
        }
        stageText.text = $" {(int)currentStage} / {maxStageCount} ";
    }

    public void NextStage()
    {
        if ((int)currentStage >= maxStageCount)
        {
            currentStage = (Stage)((maxStageCount + 1) / maxStageCount);
        }
        else
        {
            currentStage = (Stage)(currentStage + 1);
        }
        stageText.text = $" {(int)currentStage} / {maxStageCount} ";
    }

    public void SpawnEnemy()
    {
        if (enemyList.Count <= 0)
        {
            Debug.Log("List Count <= 0");
            return;
        }

        GameObject enemy = Instantiate(enemyList[(int)currentStage -1]);
        Rigidbody enemyRb = enemy.transform.GetChild(0).GetComponent<Rigidbody>();
        enemyRb.isKinematic = true;

        PlayLogics.Instance.enemyObject = enemy;
    }
}