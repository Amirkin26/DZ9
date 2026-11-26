class ACipher : ICipher
{
    public string encode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            if (c >= 'А' && c <= 'Я')
                result += c == 'Я' ? 'А' : (char)(c + 1);
            else if (c >= 'а' && c <= 'я')
                result += c == 'я' ? 'а' : (char)(c + 1);
            else
                result += c;
        }

        return result;
    }

    public string decode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            if (c >= 'А' && c <= 'Я')
                result += c == 'А' ? 'Я' : (char)(c - 1);
            else if (c >= 'а' && c <= 'я')
                result += c == 'а' ? 'я' : (char)(c - 1);
            else
                result += c;
        }

        return result;
    }
}