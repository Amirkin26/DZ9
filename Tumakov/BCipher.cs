class BCipher : ICipher
{
    private string _alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

    public string encode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            int index = _alphabet.IndexOf(char.ToUpper(c));

            if (index != -1)
            {
                char newChar = _alphabet[_alphabet.Length - 1 - index];

                if (char.IsLower(c))
                    newChar = char.ToLower(newChar);

                result += newChar;
            }
            else
                result += c;
        }

        return result;
    }

    public string decode(string text)
    {
        return encode(text);
    }
}