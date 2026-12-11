using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;

public class ServerConfigTests
{
    [Test]
    public void CheckServer_ValidConfig_ReturnsReady()
    {
        string result = Program.CheckServer(4, 50, "true", "false");
        Assert.That(result, Is.EqualTo("Сервер полностью исправен и готов к запуску"));
    }
    [Test]
    public void CheckServer_NegativePlayers_ReturnsError()
    {
        string result = Program.CheckServer(4, -5, "true", "false");
        Assert.That(result, Is.EqualTo("Некорректное количество игроков"));
    }
    [Test]
    public void CheckServer_ZeroRam_ReturnsNotEnoughRam()
    {
        string result = Program.CheckServer(0, 10, "true", "false");
        Assert.That(result, Is.EqualTo("Памяти недостаточно"));
    }
    [Test]
    public void CheckServer_SmallOverload_ReturnsWarning()
    {
        string result = Program.CheckServer(2, 50, "true", "false");
        Assert.That(result, Is.EqualTo("Памяти маловато для такого кол-во пользоватей, но не критично"));
    }
    [Test]
    public void CheckServer_CriticalOverload_ReturnsNotEnoughRam()
    {
        string result = Program.CheckServer(2, 59, "true", "false");
        Assert.That(result, Is.EqualTo("Памяти недостаточно"));
    }
    [Test]
    public void CheckServer_PrivateOrPassword_DeniesAccess()
    {
        Assert.That(Program.CheckServer(4, 20, "false", "false"), Is.EqualTo("Доступ невозможен тк сервер частный"));
        Assert.That(Program.CheckServer(4, 20, "true", "true"), Is.EqualTo("Доступ невозможен тк сервер защищен поролем"));
    }
}