using System;
using System.Collections;
using System.Collections.Generic;
using Tennis;
using TMPro;
using UnityEngine;

public class AuthorizationMenu : MonoBehaviour
{
    [SerializeField] private int _minCharInName = 4;
    [SerializeField] private int _minCharInPassword = 5;
    [SerializeField] private GameObject _checkMark;
    [SerializeField] private Keyboard _keyboardRefName;
    [SerializeField] private Keyboard _keyboardRefPassword;

    [SerializeField] private TMP_Text _inputTextRefName;
    [SerializeField] private TMP_Text _inputTextRefPassword;
    [SerializeField] private TMP_Text _refNameWorning;
    [SerializeField] private TMP_Text _refPasswordWorning;
    [SerializeField] private Color _errorMassaggeColor;

    private const string Default_Name = "Enter your name...";
    private const string Default_Password = "Enter your password...";

    private Coroutine _messageCoroutine;
    private const float Time_Wait = 3f;

    private bool _isSelectName = false;
    private bool _isSelectPassword = false;

    public string Name;
    public string Password;
    public string ErrorMessage;


    private Dictionary<string, string> _rightCredentinals = new Dictionary<string, string>()
    {
        {"Tester1316", "Test159013"},
        {"TestUser01", "Test159013"},
        {"TestUser02", "Test159013"},
        {"TestUser03", "Test159013"}
    };

    private void OnEnable()
    {
        ClearInput();
        _keyboardRefName.OnKeyPress += OnKeyPress;
        _keyboardRefPassword.OnKeyPress += OnKeyPressPassword;
    }

    private void OnDisable()
    {
        _keyboardRefName.OnKeyPress -= OnKeyPress;
        _keyboardRefPassword.OnKeyPress -= OnKeyPressPassword;
    }

    private void ClearInput()
    {
        _refNameWorning.text = string.Empty;
        _refPasswordWorning.text = string.Empty;
        _inputTextRefName.text = Default_Name;
        _inputTextRefPassword.text = Default_Password;
        _keyboardRefName.OnKeyPress = null;
        _keyboardRefPassword.OnKeyPress = null;
    }

    public void LogIn()
    {
        Name = _inputTextRefName.text;
        Password = _inputTextRefPassword.text;
        if (CheckRightInput())
        {
            _inputTextRefName.text = Name;
            _inputTextRefPassword.text = Password;
            _keyboardRefName.gameObject.SetActive(false);
            _keyboardRefPassword.gameObject.SetActive(false);
            if (CheckRingtCredentinals())
            {
                Debug.Log("Login");
            }
        }
    }

    public bool CheckRingtCredentinals()
    {
        string password = string.Empty;
        if (_rightCredentinals.TryGetValue(Name, out password))
        {
            if (password == Password)
            {
                return true;
            }
            else
            {
                ErrorMessage = "Wrong Password";
                //Error(_refPasswordWorning, "Wrong Password");
                return false;
            }
        }
        else
        {
            ErrorMessage = "Wrong Name";
            //Error(_refNameWorning, "Wrong Name");
            return false;
        }
    }

    public bool CheckRightInput()
    {
        char[] nameArray = Name.ToCharArray();
        for (int i = nameArray.Length - 1; i > 0; i--)
        {
            if (nameArray[i].Equals(' '))
            {
                Name.Remove(i);
            }
            else
            {
                break;
            }
        }

        if (Name.Length < _minCharInName)
        {
            ErrorMessage = "Name must be at least " + _minCharInName + " characters";
            //Error(_refNameWorning, "Name must be at least " + _minCharInName + " characters");
            return false;
        }
        else
        {
            Debug.Log("Name is correct");
        }

        if (Password.Length < _minCharInPassword)
        {
            ErrorMessage = "The password must be at least " + _minCharInPassword + " characters";
            //Error(_refPasswordWorning, "The password must be at least " + _minCharInPassword + " characters");
            return false;
        }
        else
        {
            Debug.Log("Password is correct");
        }
        return true;
    }

    public void Error(TMP_Text textField, string massege)
    {
        textField.text = string.Empty;

        textField.text = massege;
        KillCoroutine(ref _messageCoroutine);
        _messageCoroutine = StartCoroutine(MessageMistake(textField));
    }


    private IEnumerator MessageMistake(TMP_Text massege)
    {
        massege.color = _errorMassaggeColor;
        yield return new WaitForSeconds(Time_Wait);
        float counter = 255f;
        while (counter > 0)
        {
            massege.color = new Color(_errorMassaggeColor.r, _errorMassaggeColor.g, _errorMassaggeColor.b, counter / 255f);
            yield return new WaitForSeconds(0.002f);
            counter -= 1f;
        }
    }

    public void KillCoroutine(ref Coroutine coroutine)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }
    }

    public void OnKeyPress(string s)
    {
        if (s == "bs")
        {
            if (_inputTextRefName.text.Length > 0)
                _inputTextRefName.text = _inputTextRefName.text.Remove(_inputTextRefName.text.Length - 1, 1);
            return;
        }
        _inputTextRefName.text += s;
    }

    public void OnKeyPressPassword(string s)
    {
        if (s == "bs")
        {
            if (_inputTextRefPassword.text.Length > 0)
                _inputTextRefPassword.text = _inputTextRefPassword.text.Remove(_inputTextRefPassword.text.Length - 1, 1);
            return;
        }
        _inputTextRefPassword.text += s;
    }

    public void OnSelectedName()
    {
        if (_isSelectName)
        {
            _isSelectName = false;
            _keyboardRefName.gameObject.SetActive(false);
            if (_inputTextRefName.text.Length > 0 && _inputTextRefName.text != Default_Name && _inputTextRefPassword.text.Length > 0 && _inputTextRefPassword.text != Default_Password)
            {
                LogIn();
            }
        }
        else
        {
            if (_inputTextRefName.text == Default_Name)
            {
                _inputTextRefName.text = "";
            }
            _isSelectName = true;
            _keyboardRefName.gameObject.SetActive(true);
            _isSelectPassword = false;
            _keyboardRefPassword.gameObject.SetActive(false);
        }
    }

    public void OnSelectedPassword()
    {
        if (_isSelectPassword)
        {
            _isSelectPassword = false;
            _keyboardRefPassword.gameObject.SetActive(false);
            if (_inputTextRefName.text.Length > 0 && _inputTextRefName.text != Default_Name && _inputTextRefPassword.text.Length > 0 && _inputTextRefPassword.text != Default_Password)
            {
                LogIn();
            }
        }
        else
        {
            if (_inputTextRefPassword.text == Default_Password)
            {
                _inputTextRefPassword.text = "";
            }
            _isSelectPassword = true;
            _keyboardRefPassword.gameObject.SetActive(true);
            _isSelectName = false;
            _keyboardRefName.gameObject.SetActive(false);
        }
    }
}
