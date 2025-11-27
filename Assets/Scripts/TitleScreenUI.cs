using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TitleScreenUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private GameObject activeOverlay;
    private void Start()
    {
        activeOverlay.SetActive(false);
        startButton.onClick.AddListener(() =>
   {
       SoundEffectManager.Instance.PlayClickSound();
       activeOverlay.SetActive(true);
       GameSceneManager.Instance.LoadScene(SceneEnum.MainScene.ToString());
   });

    }
}
