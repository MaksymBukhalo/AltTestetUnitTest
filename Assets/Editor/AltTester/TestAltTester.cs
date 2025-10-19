using NUnit.Framework;
using AltTester.AltTesterSDK.Driver;


public class TestAltTester
{
    private AltDriver altDriver;



    private const string playerName = "Player1";
    private const string password = "Player1";
    [OneTimeSetUp]
    public void SetUp()
    {
        altDriver = new AltDriver();
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        altDriver.Stop();
    }



    [Test]
    public void TestStartGame()
    {
        var Autoization = altDriver.FindObject(By.NAME, "LoginPanel");
        System.Threading.Thread.Sleep(1000);

        altDriver.FindObject(By.NAME, "EnterNameButon").Tap();
        for (int i = 0; i < playerName.Length; i++)
        {
            Autoization.CallComponentMethod<string>("AuthorizationMenu", "OnKeyPress", "Assembly-CSharp", new object[1] { playerName[i] });
            System.Threading.Thread.Sleep(300);
        }
        altDriver.FindObject(By.NAME, "EnterPasswordButton").Tap();
        for (int i = 0; i < password.Length; i++)
        {
            Autoization.CallComponentMethod<string>("AuthorizationMenu", "OnKeyPressPassword", "Assembly-CSharp", new object[1] { password[0] });
            System.Threading.Thread.Sleep(300);
        }


        altDriver.FindObject(By.NAME, "LoginButton").Tap();
        System.Threading.Thread.Sleep(300);
    }
}