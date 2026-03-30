using UnityEngine.InputSystem;

namespace Menu
{
    public class ControlBindingData
    {
        public readonly InputAction Action;
        public readonly int BindingIndex;

        public ControlBindingData(InputAction action, int index)
        {
            Action = action;
            BindingIndex = index;
        }
    }
}