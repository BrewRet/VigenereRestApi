namespace RestApi.Services
{
    public class VigenereService
{
    public string Encrypt(string text, string key)
    {
        if (string.IsNullOrEmpty(key))
            throw new ArgumentException("Key cannot be empty");
            
        key = key.ToUpper();
        text = text.ToUpper();
        string result = "";
        int keyIndex = 0;

        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsLetter(text[i]))
            {
                int textChar = text[i] - 'A';
                int keyChar = key[keyIndex % key.Length] - 'A';
                int encryptedChar = (textChar + keyChar) % 26;
                result += (char)(encryptedChar + 'A');
                keyIndex++;
            }
            else
            {
                result += text[i];
            }
        }

        return result;
    }

    public string Decrypt(string text, string key)
    {
        if (string.IsNullOrEmpty(key))
            throw new ArgumentException("Key cannot be empty");
            
        key = key.ToUpper();
        text = text.ToUpper();
        string result = "";
        int keyIndex = 0;

        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsLetter(text[i]))
            {
                int textChar = text[i] - 'A';
                int keyChar = key[keyIndex % key.Length] - 'A';
                int decryptedChar = (textChar - keyChar + 26) % 26;
                result += (char)(decryptedChar + 'A');
                keyIndex++;
            }
            else
            {
                result += text[i];
            }
        }

        return result;
    }
}
}