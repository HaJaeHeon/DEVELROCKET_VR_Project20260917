using UnityEngine;
using UnityEngine.UI;

public class ClearUI : MonoBehaviour
{
    [SerializeField] private Button keepPlayingButton;
    [SerializeField] private Button exitGameButton;

    [SerializeField] ChallengeMode mode;

    private void OnEnable()
    {
        keepPlayingButton.onClick.AddListener(KeepPlaying);
        exitGameButton.onClick.AddListener(ExitGame);
    }
    private void OnDisable()
    {
        keepPlayingButton?.onClick?.RemoveListener(KeepPlaying);
        exitGameButton?.onClick?.RemoveListener(ExitGame);
    }

    public void KeepPlaying()
    {
        mode.InitCurrentRound();
        mode.ChangeRountText();
        gameObject.SetActive(false);
    }
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
