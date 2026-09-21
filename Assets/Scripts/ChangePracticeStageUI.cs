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
    private Stage currentStage;
    private int maxStageCount = 3;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private GameObject StageUI;
    
    [SerializeField] private List<GameObject> EnemysList = new();
    [SerializeField] private Transform SpawnTransform;

    private void Awake()
    {
        currentStage = Stage.FirstStage;
        stageText.text = $" {(int)currentStage} / {maxStageCount} ";
    }

    private void OnEnable()
    {
        prevButton.onClick.AddListener(PrevStage);
        nextButton.onClick.AddListener(NextStage);
    }

    private void OnDisable()
    {
        prevButton.onClick.RemoveListener(PrevStage);
        nextButton.onClick.RemoveListener(NextStage);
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
        if (EnemysList.Count <= 0)
        {
            Debug.Log("List Count <= 0");
            return;
        }

        GameObject enemy = Instantiate(EnemysList[(int)currentStage], SpawnTransform);
    }
}