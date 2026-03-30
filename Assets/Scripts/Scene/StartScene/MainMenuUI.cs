using System.Collections;
using System.Collections.Generic;
using Menu;
using Scene.GameScene.Audio;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace Scene.StartScene
{
    public class MainMenuUI : MonoBehaviour
    {
        [System.Serializable]
        private struct UIElement
        {
            public RectTransform m_rect;
            public Vector3 m_startPos;
            public Vector3 m_targetPos;
        }

        private const float DURATION = 2f;

        [Header("UI")]
        [SerializeField] private RectTransform m_gameTitleRect;
        [SerializeField] private Button m_playButton;
        [SerializeField] private Button m_settingsButton;
        [SerializeField] private Button m_quitButton;
        [SerializeField] private ScreenFade m_screenFade;
        [SerializeField] private CanvasGroup m_canvasGroup;

        [Header("Systems")]
        [SerializeField] private CameraHandler m_cameraHandler;
        [SerializeField] private EnteringDoor m_enteringDoor;

        [Header("Setting Menu")]
        [SerializeField] private SettingMenu m_settingMenu;

        private readonly List<UIElement> m_uiElements = new();

        private float m_timeCounter;
        private bool m_isAnimating;
        private bool m_canInteract;

        private void Awake()
        {
            StartCoroutine(FadeIn());
            
            SetupUIElements();
            
            DisableButtons();
            
            PrepareUI();
            
            StartAnimation();


            m_playButton.onClick.AddListener(() =>
            {
                if (!m_canInteract) return;

                StartCoroutine(OnPlayClicked());
                AudioManager.Instance.PlaySoundEffect(AudioType.UIButton);
            });

            m_settingsButton.onClick.AddListener(() =>
            {
                if (!m_canInteract) return;

                HideUI();
                m_settingMenu.gameObject.SetActive(true);
                AudioManager.Instance.PlaySoundEffect(AudioType.UIButton);
            });

            m_quitButton.onClick.AddListener(() =>
            {
                if (!m_canInteract) return;

                AudioManager.Instance.PlaySoundEffect(AudioType.UIButton);
                Application.Quit();
            });

            m_settingMenu.gameObject.SetActive(false);

            Time.timeScale = 1;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private void Start()
        {
            m_settingMenu.OnBackToggle += (_, _) =>
            {
                ShowUI();
                m_settingMenu.gameObject.SetActive(false);
            };
        }

        private void Update()
        {
            if (m_isAnimating)
            {
                AnimateUI();
            }
        }


        private void SetupUIElements()
        {
            AddElement( m_gameTitleRect, new Vector2(0, -400));
            AddElement( m_playButton.GetComponent<RectTransform>(), new Vector2(1000, 0));
            AddElement( m_settingsButton.GetComponent<RectTransform>(), new Vector2(1000, 0));
            AddElement(m_quitButton.GetComponent<RectTransform>(), new Vector2(1000, 0));
        }

        private void AddElement( RectTransform rect, Vector2 offset)
        {
            var element = new UIElement
            {
                m_rect = rect,
                m_targetPos = rect.anchoredPosition,
                m_startPos = rect.anchoredPosition + offset
            };

            rect.anchoredPosition = element.m_startPos;

            m_uiElements.Add(element);
        }

        private float GetPositionCoefficient(float x)
        {
            return -0.7f * Mathf.Pow(x, 3) + Mathf.Sin(Mathf.PI * Mathf.Pow(x, 3) + 1.5f);
        }

        private void AnimateUI()
        {
            m_timeCounter += Time.deltaTime;

            float t = Mathf.Clamp01(m_timeCounter / DURATION);
            float value = Mathf.Clamp01(GetPositionCoefficient(t));

            foreach (var ui in m_uiElements)
            {
                ui.m_rect.anchoredPosition = Vector3.LerpUnclamped(
                    ui.m_startPos,
                    ui.m_targetPos,
                    value
                );
            }

            if (t >= 1f)
            {
                m_isAnimating = false;
                m_canInteract = true;
                EnableButtons();
            }
        }

        private void HideUI()
        {
            m_canvasGroup.alpha = 0f;
            m_canvasGroup.interactable = false;
            m_canvasGroup.blocksRaycasts = false;

            m_canInteract = false;
        }

        private void ShowUI()
        {
            m_canvasGroup.alpha = 1f;
            m_canvasGroup.interactable = true;
            m_canvasGroup.blocksRaycasts = true;

            m_canInteract = true;
        }


        private IEnumerator FadeIn()
        {
            yield return m_screenFade.FadeFromBlack();
            
        }

        private void PrepareUI()
        {
            foreach (var ui in m_uiElements)
            {
                ui.m_rect.gameObject.SetActive(true);
                ui.m_rect.anchoredPosition = ui.m_startPos;
            }

            m_canvasGroup.alpha = 1f;
        }

        private void StartAnimation()
        {
            m_timeCounter = 0f;
            m_isAnimating = true;
            m_canInteract = false;

            DisableButtons();
        }


        private void DisableButtons()
        {
            m_playButton.interactable = false;
            m_settingsButton.interactable = false;
            m_quitButton.interactable = false;
        }

        private void EnableButtons()
        {
            m_playButton.interactable = true;
            m_settingsButton.interactable = true;
            m_quitButton.interactable = true;
        }


        private IEnumerator OnPlayClicked()
        {
            HideUI();

            m_enteringDoor.TriggerAnimation();

            m_cameraHandler.SwitchToEnteringCamera();

            yield return new WaitForSeconds(m_enteringDoor.GetAnimationLength());

            m_enteringDoor.EnablePostProcessing();

            yield return new WaitForSeconds(0.5f);
            
            m_cameraHandler.SwitchToEndCamera();

            yield return new WaitForSeconds(1f);

            SceneManager.LoadScene("Scenes/LoadingStartScene");
        }
    }
}