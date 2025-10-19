using System.Collections;
using System.Collections.Generic;
using FluentAssertions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class CheckAutorizationAssertions
{
    [Test]
    public void CheckCorrectInput()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Player1";
        authorizationMenu.Password = "Password";
        authorizationMenu.CheckRightInput().Should().BeTrue();
    }

    [Test]
    public void CheckUnCorrectInput()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Pl";
        authorizationMenu.Password = "Password";
        authorizationMenu.CheckRightInput().Should().BeFalse();
    }

    [Test]
    public void CheckUnCorrectName()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Pl";
        authorizationMenu.Password = "Password";
        authorizationMenu.CheckRightInput().Should().BeFalse();
        authorizationMenu.ErrorMessage.Should().Contain("Name must be at least");
    }

    [Test]
    public void CheckUnCorrectPassword()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Plaier";
        authorizationMenu.Password = "Pa";
        authorizationMenu.CheckRightInput().Should().BeFalse();
        authorizationMenu.ErrorMessage.Should().Contain("The password must be at least");
    }

    [Test]
    public void CheckVerificationUser()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Tester1316";
        authorizationMenu.Password = "Test159013";
        authorizationMenu.CheckRingtCredentinals().Should().BeTrue();
    }

    [Test]
    public void CheckUnVerificationUserWrongName()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Tester026916";
        authorizationMenu.Password = "Test159013";
        authorizationMenu.CheckRingtCredentinals().Should().BeFalse();
    }

    [Test]
    public void CheckUnVerificationUserWrongPassword()
    {
        AuthorizationMenu authorizationMenu = new AuthorizationMenu();

        authorizationMenu.Name = "Tester1316";
        authorizationMenu.Password = "Test106313";
        authorizationMenu.CheckRingtCredentinals().Should().BeFalse();
    }
}
