using BE.Properties;

namespace GUI.Web.Services;

public static class ErrorText
{
    public static string WithCode(string? message, string? errorCode)
    {
        if (string.IsNullOrEmpty(errorCode))
        {
            return message ?? string.Empty;
        }

        string code = string.Format(Resources.Error_CodeFormat, errorCode);

        return string.IsNullOrEmpty(message)
            ? code
            : string.Concat(message, " ", code);
    }
}
