using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tennis
{
    public class Keyboard : MonoBehaviour
    {
        public Action<string> OnKeyPress;

        public void OnBtnPress(string s)
        {
            if (s == "space")
                s = " ";

            OnKeyPress?.Invoke(s);
        }
    }
}
