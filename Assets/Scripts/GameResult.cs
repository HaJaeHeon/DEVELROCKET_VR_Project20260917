using System.Collections;
using TMPro;
using UnityEngine;

public class GameResult : MonoBehaviour
{
    [SerializeField] private Canvas practiceResultCanvas;
    [SerializeField] private Canvas challengeResultCanves;

    [SerializeField] private TMP_Text practiceResultText;
    [SerializeField] private TMP_Text challengeResultText;

    [SerializeField] private float uiTimer;

    private void Awake()
    {
        if (challengeResultCanves == null)
        {
            Debug.LogWarning("ChallengeResultCanvas is Null");
            return;
        }
        else if (practiceResultCanvas == null)
        {
            Debug.LogWarning("PracticeResultCanvas is Null");
            return;
        }

        practiceResultCanvas.gameObject.SetActive(false);
        challengeResultCanves.gameObject.SetActive(false);
    }

    public void ShowResultUI(GameType currentType, Result gameResult)
    {
        StartCoroutine(ResultUI(currentType, gameResult));
    }

    private IEnumerator ResultUI(GameType currentType, Result gameResult)
    {
        WaitForSeconds ws = new WaitForSeconds(uiTimer);

        if(currentType == GameType.Practice)
        {
            practiceResultText.text = gameResult.ToString();
            practiceResultCanvas.gameObject.SetActive(true);
            yield return ws;
            practiceResultText.text = null;
            practiceResultCanvas.gameObject.SetActive(false);
        }
        else
        {
            challengeResultText.text = gameResult.ToString();
            challengeResultCanves.gameObject.SetActive(true);
            yield return ws;
            challengeResultText.text = null;
            challengeResultCanves.gameObject.SetActive(false);
        }
    }
}
