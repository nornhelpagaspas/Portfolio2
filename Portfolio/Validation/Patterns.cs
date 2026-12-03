namespace portfolio.Validation;

/// <summary>Regular expressions shared by the server (Regex.IsMatch / [RegularExpression]) and the browser (JS).</summary>
public static class Patterns
{
    // 1) Each image URL: https://... ending in an image extension (optional ?query). Case-insensitive written out
    //    by hand so the very same pattern also works in JavaScript.
    public const string ImageUrl =
        @"^https?://[^\s/$.?#][^\s]*\.([Pp][Nn][Gg]|[Jj][Pp][Ee]?[Gg]|[Gg][Ii][Ff]|[Ww][Ee][Bb][Pp]|[Ss][Vv][Gg])(\?[^\s]*)?$";

    // 2) The video link: a YouTube watch / youtu.be / shorts link with an 11-character video id.
    public const string YouTube =
        @"^(https?://)?(www\.)?(youtube\.com/(watch\?v=|shorts/)|youtu\.be/)[A-Za-z0-9_-]{11}([&?#].*)?$";

    // 3) My own choice: the course code, e.g. IT101, CS 201, DBMWEB1.
    public const string CourseCode = @"^[A-Z]{2,6}[ -]?[0-9]{1,4}[A-Z]?$";
}
