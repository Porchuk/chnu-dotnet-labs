using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using ShoppingSystemWeb.Controllers;
using ShoppingSystemWeb.Services;

namespace ShoppingSystemWeb.Tests;

public sealed class GreetingControllerTests
{
    [TestCase("  Ivan  ", "Ivan")]
    [TestCase("", "guest")]
    [TestCase(null, "guest")]
    public void IndexPassesNormalizedNameToService(string? supplied, string expected)
    {
        var greetings = new Mock<IGreetingService>(MockBehavior.Strict);
        greetings.Setup(service => service.Greet(expected)).Returns("Expected greeting");
        var controller = new GreetingController(greetings.Object);

        var view = (ViewResult)controller.Index(supplied);

        Assert.That(view.Model, Is.EqualTo("Expected greeting"));
        greetings.Verify(service => service.Greet(expected), Times.Once);
    }
}
