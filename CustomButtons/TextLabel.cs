using TMPro;
using UnityEngine;

namespace BaldiPlusLevelMaker.CustomButtons
{
    public class TextLabel : MonoBehaviour
    {
        public void OnPress()
        {
            if (!onEdit)
            {
                //CursorController.Instance.Hide(true);
                cursorPosition = CursorController.Instance.position;
                onEdit = true;
                return;
            }

           // CursorController.Instance.Hide(false);
            onEdit = false;
        }

        private void Update()
        {
            if (onEdit)
            {
                CursorController.Instance.Teleport(cursorPosition);

                if (Input.anyKeyDown)
                {
                    if (Input.GetKeyDown(KeyCode.Backspace))
                    {
                        if (value.Length > 0)
                        {
                            value = value.Substring(0, value.Length - 1);
                            text.text = value;
                            return;
                        }
                    }
                    else
                    {
                        if (Input.inputString.Length > 0 && char.IsNumber(Input.inputString, 0))
                        {
                            value += Input.inputString[0].ToString();
                            text.text = value;
                            return;
                        }
                        if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand)) && Input.GetKeyDown(KeyCode.V))
                        {
                            string systemCopyBuffer = GUIUtility.systemCopyBuffer;
                            if (this.ValueIsValid(systemCopyBuffer))
                            {
                                value = systemCopyBuffer;
                                text.text = value;
                            }
                        }
                    }
                }
            }
        }

        private bool ValueIsValid(string value)
        {
            long num;
            return value.Length <= 11 && long.TryParse(value, out num) && num <= 2147483615L && num >= -2147483615L;
        }

        public int NumberValue => int.Parse(value);

        public bool onEdit;
        public TextMeshProUGUI text;
        public string value;
        public Vector2 cursorPosition;
    }
}
