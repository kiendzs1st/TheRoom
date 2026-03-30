using System;
using System.Collections;
using Furniture;
using GameScene.Furniture;
using GameScene.Manager;
using GameScene.PlayerFolder;
using Interaction;
using Manager;
using Scene.GameScene.Audio;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using AudioType = Scene.GameScene.Audio.AudioType;

namespace Scene.GameScene.Manager
{
    public class LoopManager : MonoBehaviour
    {
        private const int MAX_LOOP_COUNT = 8;
        
        public static LoopManager Instance { get; private set; }
        
        [Header("Toggle Anomaly")]
        [SerializeField] private bool m_isAnomalyActive;
        [Header("Fade effect")]
        [SerializeField] private ScreenFade m_fade;
        [Header("Digital clock")]
        [SerializeField] private DigitalClock m_clock;
        [Header("Instruction Paper")]
        [SerializeField] private InstructionPaper m_instructionPaper;

        public event EventHandler OnLoopToggle;
        
        private Player m_player;
        private AsyncOperation m_loadOperation;
        private int m_loopCount;
        private bool m_isTransitioning;
        
        public bool IsAnomalyActive
        {
            get => m_isAnomalyActive;
            set => m_isAnomalyActive = value;
        }

        public bool IsAnomalyTaken { get; set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            m_player = ContextManager.Instance.GetPlayer();
            
            m_loadOperation = SceneManager.LoadSceneAsync("Scenes/LoadingEndScene");
            if (m_loadOperation != null)
            {
                m_loadOperation.allowSceneActivation = false;
            }
        }

        public void ToggleLoop(InteractedObjectType objectType)
        {
            if (m_isTransitioning)
            {
                return;
            }

            if (m_instructionPaper != null)
            {
                m_instructionPaper.gameObject.SetActive(false);
            }
            
            switch (objectType)
            {
                case InteractedObjectType.None :
                    if (!m_isAnomalyActive)
                    {
                        m_loopCount++;
                    }
                    else
                    {
                        m_loopCount = 0;
                    }
                    break;
                case InteractedObjectType.Anomaly :
                    if (m_isAnomalyActive)
                    {
                        if (IsAnomalyTaken)
                        {
                            m_loopCount++;
                        }
                        else
                        {
                            m_loopCount = 0;
                        }
                    }
                    else
                    {
                        m_loopCount = 0;
                    }
                    break;
            }
            
            AudioManager.Instance.PlaySoundEffect(AudioType.ClockChimes);
            ContextManager.Instance.GetPlayer()
                .PlayerFlashLightHandler.TurnOffFlashLight();
            OnLoopToggle?.Invoke(this, EventArgs.Empty);
            StartCoroutine(LoopTransition());
            
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private IEnumerator LoopTransition()
        {
            m_isTransitioning = true;
            
            GameInputManager.Instance.LockPlayerInput();
            
            m_player.PlayerInteractionUIHandler.HideButtonUI();
            
            yield return m_fade.FadeToBlack();
            
            m_player.ResetPlayerState();
            
            m_player.PlayerCameraHandler.ResetTakeCounter();
            
            AnomalyManager.Instance.ExecuteAnomaly();
            
            IsAnomalyTaken = false;
            
            if (m_loopCount >= MAX_LOOP_COUNT)
            {
                m_loadOperation.allowSceneActivation = true;
            }
                        
            yield return m_fade.FadeFromBlack();
            
            m_clock.SetTimeText(m_loopCount);
            
            GameInputManager.Instance.UnlockPlayerInput();
            
            m_isTransitioning = false;

        }
    }
}
