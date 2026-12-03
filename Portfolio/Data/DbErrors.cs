using Npgsql;

namespace portfolio.Data;

/// <summary>Turns a refusal from the database into a sentence a visitor can understand.</summary>
public static class DbErrors
{
    public const string ForeignKey = PostgresErrorCodes.ForeignKeyViolation; // 23503
    public const string Unique = PostgresErrorCodes.UniqueViolation;         // 23505
    public const string Check = PostgresErrorCodes.CheckViolation;           // 23514

    public static string Describe(PostgresException ex) => ex.SqlState switch
    {
        ForeignKey => ex.ConstraintName switch
        {
            "fk_project_course" => "Refused (foreign key): the course is still used by projects, or the chosen course does not exist. Remove or move its projects first.",
            "fk_image_project"  => "Refused (foreign key): the project for this image does not exist.",
            _ => "Refused (foreign key): this record is linked to other records."
        },
        Unique => ex.ConstraintName switch
        {
            "uq_course_code"          => "Refused (unique): a course with that code already exists.",
            "uq_project_course_title" => "Refused (unique): this course already has a project with that title.",
            "uq_project_image_url"    => "Refused (unique): the same image URL appears more than once for this project. Nothing was saved.",
            _ => "Refused (unique): that value already exists."
        },
        Check => ex.ConstraintName switch
        {
            "ck_course_code_format" => "Refused (check): the course code format is not allowed.",
            "ck_course_units"       => "Refused (check): units must be from 1 to 6.",
            "ck_course_year_level"  => "Refused (check): year level must be from 1 to 4.",
            "ck_project_title_len"  => "Refused (check): the project title must have at least 3 characters.",
            "ck_project_video_url"  => "Refused (check): the video link must be a YouTube link.",
            "ck_image_url_http"     => "Refused (check): an image URL must start with http:// or https://.",
            "ck_image_sort_order"   => "Refused (check): the image order cannot be negative.",
            _ => "Refused (check): a value is outside what the database allows."
        },
        PostgresErrorCodes.NotNullViolation  => "Refused: a required value is missing.",
        PostgresErrorCodes.StringDataRightTruncation => "Refused: a value is too long.",
        _ => "The database refused this action. Please check your values and try again."
    };

    /// <summary>The form field a refusal belongs under, so the message appears beside the right box.</summary>
    public static string FieldFor(PostgresException ex) => ex.ConstraintName switch
    {
        "uq_course_code" or "ck_course_code_format" => "Code",
        "uq_project_course_title" or "ck_project_title_len" => "Title",
        "ck_project_video_url" => "VideoUrl",
        "uq_project_image_url" or "ck_image_url_http" => "ImageUrls",
        _ => ""
    };
}
