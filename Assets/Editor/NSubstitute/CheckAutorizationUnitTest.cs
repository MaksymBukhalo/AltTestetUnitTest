using NUnit.Framework;
using UnityEngine.Assertions.Must;

public class CheckAutorizationUnitTest
{
    [Test]
    public void CheckCorrectInput()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Player1";
        authorizationMenu.Password = "Password";
        authorizationMenu.CheckRightInput().MustBeTrue();
    }

    [Test]
    public void CheckUnCorrectInput()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Pl";
        authorizationMenu.Password = "Password";
        authorizationMenu.CheckRightInput().MustBeFalse();
    }

    [Test]
    public void CheckUnCorrectName()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Pl";
        authorizationMenu.Password = "Password";
        authorizationMenu.CheckRightInput().MustBeFalse();
        authorizationMenu.ErrorMessage.Contains("Name must be at least").MustBeTrue();
    }

    [Test]
    public void CheckUnCorrectPassword()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Plaier";
        authorizationMenu.Password = "Pa";
        authorizationMenu.CheckRightInput().MustBeFalse();
        authorizationMenu.ErrorMessage.Contains("The password must be at least").MustBeTrue();
    }

    [Test]
    public void CheckVerificationUser()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Tester1316";
        authorizationMenu.Password = "Test159013";
        authorizationMenu.CheckRingtCredentinals().MustBeTrue();
    }

    [Test]
    public void CheckUnVerificationUserWrongName()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Tester026916";
        authorizationMenu.Password = "Test159013";
        authorizationMenu.CheckRingtCredentinals().MustBeFalse();
    }

    [Test]
    public void CheckUnVerificationUserWrongPassword()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Tester1316";
        authorizationMenu.Password = "Test106313";
        authorizationMenu.CheckRingtCredentinals().MustBeFalse();
    }
}
