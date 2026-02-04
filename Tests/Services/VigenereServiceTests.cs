using RestApi.Services;
using Xunit;


namespace VigenereApi.Tests.Services
{
    public class VigenereServiceTests
    {
        private readonly VigenereService _service = new VigenereService();

        [Fact]
        public void Encrypt_WithValidInput_ReturnsEncryptedText()
        {
            string text = "HELLO";
            string key = "KEY";

            string result = _service.Encrypt(text, key);

            Assert.Equal("RIJVS", result);
        }

        [Fact]
        public void Decrypt_WithValidInput_ReturnsDecryptedText()
        {
            string encryptedText = "RIJVS";
            string key = "KEY";

            string result = _service.Decrypt(encryptedText, key);

            Assert.Equal("HELLO", result);
        }

        [Fact]
        public void EncryptDecrypt_ShouldBeReversible()
        {
            string originalText = "TEST MESSAGE";
            string key = "PASSWORD";

            string encrypted = _service.Encrypt(originalText, key);
            string decrypted = _service.Decrypt(encrypted, key);

            Assert.Equal(originalText.ToUpper(), decrypted);
        }

        [Theory]
        [InlineData("ATTACKATDAWN", "LEMON", "LXFOPVEFRNHR")]
        [InlineData("ABCD", "KEY", "KFAN")]
        public void Encrypt_WithVariousInputs_ReturnsCorrectResult(string text, string key, string expected)
        {
            string result = _service.Encrypt(text, key);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Encrypt_WithLowerCase_ConvertsToUpperCase()
        {
            string text = "hello";
            string key = "test";

            string result = _service.Encrypt(text, key);

            Assert.Equal(_service.Encrypt("HELLO", "TEST"), result);
        }

        [Fact]
        public void Encrypt_WithKeyShorterThanText_RepeatsKey()
        {
            string text = "LONGTEXT";
            string key = "KEY";

            string result = _service.Encrypt(text, key);

            Assert.Equal("VSLQXCHX", result); 
        }

        [Fact]
        public void Encrypt_WithSpacesAndPunctuation_PreservesThem()
        {
            string text = "HELLO, WORLD!";
            string key = "KEY";

            string result = _service.Encrypt(text, key);

            Assert.Equal("RIJVS, UYVJN!", result);
        }

        [Fact]
        public void Encrypt_WithEmptyKey_ThrowsArgumentException()
        {
            string text = "HELLO";
            string key = "";

            Assert.Throws<ArgumentException>(() => _service.Encrypt(text, key));
        }

        [Fact]
        public void Encrypt_WithNullKey_ThrowsArgumentException()
        {
            string text = "HELLO";
            string key = null;

            Assert.Throws<ArgumentException>(() => _service.Encrypt(text, key));
        }
    }
}