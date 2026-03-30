using System;
using System.Collections.Generic;
using System.Linq;
using GameScene.Manager;
using Menu;
using Menu.Menu;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace Menu
{
    public class ControlSettingMenu : MonoBehaviour
    {
        [Header("KeyBindings")]
        [SerializeField] private List<ControlUIBinding> m_controlUIBindings;
        [Header("Slider")]
        [SerializeField] private Slider m_slider;

        public event EventHandler OnKeyBindChanged;
        
        private Dictionary<ControlType, ControlUIBinding> m_uiMap;

        private void Start()
        {
            m_slider.value = PlayerPrefs.GetFloat("MouseSensitivity", 0.5f);
            m_slider.onValueChanged.AddListener((ChangeMouseSensitivity));

            ControlSettingTools.Initialize();

            BuildMap();
            InitializeUI();
            InitButtonsCallback();
            UpdateAllButtonColors();
            
        }

        private void BuildMap()
        {
            m_uiMap = new Dictionary<ControlType, ControlUIBinding>();

            foreach (var binding in m_controlUIBindings)
            {
                m_uiMap[binding.m_controlType] = binding;
            }
        }

        private Dictionary<string, int> BuildBindingCount()
        {
            var playerInput = GameInputManager.Instance.GetPlayerInput();

            return playerInput.asset.actionMaps
                .SelectMany(m => m.actions)
                .SelectMany(a => a.bindings)
                .Where(b =>
                    !b.isComposite &&
                    !string.IsNullOrEmpty(b.effectivePath))
                .GroupBy(b => b.effectivePath)
                .ToDictionary(g => g.Key, g => g.Count());
        }
        
        private void UpdateButtonColor(ControlType type)
        {
            var data = ControlSettingTools.GetBindingData(type);
            var path = data.Action.bindings[data.BindingIndex].effectivePath;

            var counts = BuildBindingCount();

            bool isDuplicate = counts.ContainsKey(path) && counts[path] > 1;

            var button = m_uiMap[type].m_button;
            button.image.color = isDuplicate ? Color.red : Color.white;
        }
        
        private void UpdateAllButtonColors()
        {
            foreach (var type in m_uiMap.Keys)
            {
                UpdateButtonColor(type);
            }
        }
        
        private void InitializeUI()
        {
            foreach (var pair in m_uiMap)
            {
                UpdateText(pair.Key);
            }
        }

        private void UpdateText(ControlType type)
        {
            m_uiMap[type].m_text.text = ControlSettingTools.GetKeyBinding(type);
        }

        private void InitButtonsCallback()
        {
            foreach (var pair in m_uiMap)
            {
                var controlType = pair.Key;

                pair.Value.m_button.onClick.AddListener(() =>
                {
                    StartRebinding(controlType);
                });
            }
        }

        private void StartRebinding(ControlType type)
        {
            var data = ControlSettingTools.GetBindingData(type);
            var action = data.Action;
            var index = data.BindingIndex;

            m_uiMap[type].m_text.text = "Press a key...";

            action.Disable();

            action.PerformInteractiveRebinding(index)
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(op =>
                {
                    action.Enable();
                    op.Dispose();

                    UpdateText(type);

                    var playerInput = GameInputManager.Instance.GetPlayerInput();
                    PlayerPrefs.SetString("rebinds",
                        playerInput.asset.SaveBindingOverridesAsJson());

                    UpdateText(type);
                    UpdateAllButtonColors();
                    OnKeyBindChanged?.Invoke(this, EventArgs.Empty);
                })
                .OnCancel(op =>
                {
                    action.Enable();
                    op.Dispose();

                    UpdateText(type);
                })
                .Start();
            
        }

        private void ChangeMouseSensitivity(float value)
        {
            var changeValue = 10f + value * 20f;
            GameInputManager.Instance.MouseSensitivity = changeValue;
            PlayerPrefs.SetFloat("MouseSensitivity", value);
        }
    }
}
    
[System.Serializable]
public class ControlUIBinding
{
    public ControlType m_controlType;
    public TextMeshProUGUI m_text;
    public Button m_button;
}
