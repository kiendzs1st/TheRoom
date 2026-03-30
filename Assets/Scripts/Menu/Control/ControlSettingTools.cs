namespace Menu
{
    using System.Collections.Generic;
    using GameScene.Manager;

    namespace Menu
    {
        public static class ControlSettingTools
        {
            private static Dictionary<ControlType, ControlBindingData> bindingMap;

            public static void Initialize()
            {
                var playerInput = GameInputManager.Instance.GetPlayerInput();

                bindingMap = new Dictionary<ControlType, ControlBindingData>
                {
                    { ControlType.Forward, new ControlBindingData(playerInput.Movement.Moving, 1) },
                    { ControlType.Backward, new ControlBindingData(playerInput.Movement.Moving, 2) },
                    { ControlType.Left, new ControlBindingData(playerInput.Movement.Moving, 3) },
                    { ControlType.Right, new ControlBindingData(playerInput.Movement.Moving, 4) },

                    { ControlType.Interact, new ControlBindingData(playerInput.Interaction.Interact, 0) },
                    { ControlType.ToggleCamera, new ControlBindingData(playerInput.Camera.Toggle, 0) },
                    { ControlType.TakePhoto, new ControlBindingData(playerInput.Camera.TakePhoto, 0) },
                    { ControlType.ToggleFlash, new ControlBindingData(playerInput.FlashLight.Toggle, 0) },
                };
            }

            public static string GetKeyBinding(ControlType type)
            {
                var data = bindingMap[type];
                return data.Action.bindings[data.BindingIndex].ToDisplayString();
            }

            public static ControlBindingData GetBindingData(ControlType type)
            {
                return bindingMap[type];
            }

            public static string GetCurrentBindingPath(ControlType type)
            {
                var data = bindingMap[type];
                return data.Action.bindings[data.BindingIndex].path;
            }
        }
    }

    public enum ControlType
    {
        Forward,
        Backward,
        Left,
        Right,
        Interact,
        ToggleCamera,
        TakePhoto,
        ToggleFlash,
    }
}