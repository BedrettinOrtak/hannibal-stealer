namespace SHARP
{
    internal struct PasswordFormat
    {
        internal readonly string Username;

        internal readonly string Password;

        internal readonly string Url;

        internal PasswordFormat(string username, string password, string url)
        {
            Username = username;
            Password = password;
            Url = url;
        }
    }

    internal struct CookieFormat
    {
        internal string Host;

        internal string Name;

        internal string Path;

        internal string Cookie;

        internal string Expiry;

        internal CookieFormat(string host, string name, string path, string cookie, string expiry)
        {
            Host = host;
            Name = name;
            Path = path;
            Cookie = cookie;
            Expiry = expiry;
        }
    }

    internal struct AutoFilesFormat
    {
        internal string Key;

        internal string Value;

        internal AutoFilesFormat(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }

    internal struct CreditCardFormat 
    {
        internal string Number;
        internal string ExpYear;
        internal string ExpMonth;
        internal string Name;

        internal CreditCardFormat(string number, string expyear, string expmonth, string name)
        {
            Name = name;
            Number = number;
            ExpYear = expyear;
            ExpMonth = expmonth;
        }
    }
}