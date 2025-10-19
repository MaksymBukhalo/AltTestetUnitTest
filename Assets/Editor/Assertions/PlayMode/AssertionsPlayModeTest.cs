using System.Collections;
using System.Collections.Generic;
using System.Net;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class AssertionsPlayModeTest
{

    private const string playerName = "Pllayer1";
    private const string password = "Pllayer1Password";

    [UnityTest]
    public IEnumerator TestStartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("AltTesterTennis");
        yield return new WaitForSeconds(10f);

        var authorizationGO = GameObject.FindObjectOfType<AuthorizationMenu>();
        Assert.IsNotNull(authorizationGO, "AuthorizationMenu не знайдено на сцені");

        var enterNameButton = GameObject.Find("EnterNameButon")?.GetComponent<UnityEngine.UI.Button>();
        Assert.IsNotNull(enterNameButton, "EnterNameButton не знайдено");
        enterNameButton.onClick.Invoke();
        yield return new WaitForSeconds(0.3f);

        foreach (char c in playerName)
        {
            authorizationGO.OnKeyPress(c.ToString());
            yield return new WaitForSeconds(0.3f);
        }

        var enterPasswordButton = GameObject.Find("EnterPasswordButton")?.GetComponent<UnityEngine.UI.Button>();
        Assert.IsNotNull(enterPasswordButton, "EnterPasswordButton не знайдено");
        enterPasswordButton.onClick.Invoke();
        yield return new WaitForSeconds(0.3f);

        foreach (char c in password)
        {
            authorizationGO.OnKeyPressPassword(c.ToString());
            yield return new WaitForSeconds(0.3f);
        }

        var loginButton = GameObject.Find("LoginButton")?.GetComponent<UnityEngine.UI.Button>();
        Assert.IsNotNull(loginButton, "LoginButton не знайдено");
        loginButton.onClick.Invoke();
        yield return new WaitForSeconds(0.3f);

        //Assert.IsTrue(/* умова успішного входу */, "Логін не пройшов");
    }
}