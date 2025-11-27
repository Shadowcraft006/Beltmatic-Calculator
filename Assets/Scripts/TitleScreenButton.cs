using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TitleScreenButton : MonoBehaviour
{
    [SerializeField] private Button titleButton;
    [SerializeField] private GameObject activeOverlay;
    private void Start()
    {
        activeOverlay.SetActive(false);
        titleButton.onClick.AddListener(() =>
   {
       SoundEffectManager.Instance.PlayClickSound();
       activeOverlay.SetActive(true);
       GameSceneManager.Instance.LoadScene(SceneEnum.TitleScene.ToString());
   });

    }
}
