namespace EditorJsonToHtmlConverter.Models;

/// <summary>
/// Represents the <c>file</c> object that the <c>@editorjs/image</c> tool saves on an image block.
/// </summary>
/// <remarks>
/// The tool stores whatever its backend uploader returned here; only <c>url</c> is always present, and it is the
/// only field the renderer reads.
/// </remarks>
public sealed class EditorJsImageFile : IEditorJsEntity<EditorJsImageFile>
{
    [JsonIgnore]
    public static EditorJsImageFile Empty => new();

    /// <summary>
    /// Gets or sets the URL of the uploaded image.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
