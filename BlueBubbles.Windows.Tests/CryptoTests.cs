using BlueBubbles.Core.Utils;

namespace BlueBubbles.Windows.Tests;

public class CryptoUtilsTests
{
    public static TheoryData<string> PlainTexts =>
        ["Hello, BlueBubbles!", "", "Hello 🌎 世界 مرحبا", new string('A', 10_000)];

    [Theory]
    [MemberData(nameof(PlainTexts))]
    public void EncryptDecrypt_RoundTrip_ReturnsOriginal(string plainText)
    {
        var passphrase = "test-password-123";

        var encrypted = CryptoUtils.EncryptAESCryptoJS(plainText, passphrase);
        var decrypted = CryptoUtils.DecryptAESCryptoJS(encrypted, passphrase);

        Assert.Equal(plainText, decrypted);
    }

    [Fact]
    public void Encrypt_ProducesSaltedPrefix()
    {
        var encrypted = CryptoUtils.EncryptAESCryptoJS("test", "pass");
        var bytes = Convert.FromBase64String(encrypted);

        Assert.True(bytes.Length >= 16);
        Assert.Equal((byte)'S', bytes[0]);
        Assert.Equal((byte)'a', bytes[1]);
        Assert.Equal((byte)'l', bytes[2]);
        Assert.Equal((byte)'t', bytes[3]);
        Assert.Equal((byte)'e', bytes[4]);
        Assert.Equal((byte)'d', bytes[5]);
        Assert.Equal((byte)'_', bytes[6]);
        Assert.Equal((byte)'_', bytes[7]);
    }

    [Fact]
    public void Encrypt_ProducesNonZeroSalt()
    {
        var encrypted = CryptoUtils.EncryptAESCryptoJS("test", "pass");
        var bytes = Convert.FromBase64String(encrypted);
        var salt = bytes[8..16];

        Assert.All(salt, b => Assert.NotEqual(0, b));
    }

    [Fact]
    public void Encrypt_DifferentCallsProduceDifferentOutput()
    {
        var a = CryptoUtils.EncryptAESCryptoJS("test", "pass");
        var b = CryptoUtils.EncryptAESCryptoJS("test", "pass");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Decrypt_WrongPassword_Throws()
    {
        var encrypted = CryptoUtils.EncryptAESCryptoJS("secret data", "correct-password");

        Assert.ThrowsAny<Exception>(() =>
            CryptoUtils.DecryptAESCryptoJS(encrypted, "wrong-password"));
    }
}
