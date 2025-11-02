using System;
using NUnit.Framework;
using System.Collections.Generic;

namespace TestApp.Tests;
public class PalindromeFinderTests
{
    [Test]
    public void Test_GetPalindromes_NullWordsList_ReturnsEmptyString()
    {
        // Arrange
        List<string> input = null;
            string expected = string.Empty;

        // Act
        string result = PalindromeFinder.GetPalindromes(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_GetPalindromes_EmptyWordsList_ReturnsEmptyString()
    {
        // Arrange
        List<string> input = new List<string>() { };
        string expected = string.Empty;

        // Act
        string result = PalindromeFinder.GetPalindromes(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_GetPalindromes_ListWithWords_ReturnsOnlyPalidromeWords()
    {
        // Arrange
        List<string> input = new List<string>() { "bab", "dad", "abc", "doc", "rar"};
        string expected = "bab dad rar";

        // Act
        string result = PalindromeFinder.GetPalindromes(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_GetPalindromes_ListWithoutPalindromeWords_ReturnsEmptyString()
    {
        // Arrange
        List<string> input = new List<string>() { "bad", "dab", "abc", "doc", "rat" };
        string expected = string.Empty;

        // Act
        string result = PalindromeFinder.GetPalindromes(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_GetPalindromes_ListOnlyWithPalidromeWords_ReturnsStringWithAllWords()
    {
        // Arrange
        List<string> input = new List<string>() { "bab", "dad", "dod", "rar" };
        string expected = "bab dad dod rar";

        // Act
        string result = PalindromeFinder.GetPalindromes(input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}

