namespace EditorJsonToHtmlConverter.Models;

/// <summary>
/// Represents the data associated with an Editor.js block.
/// </summary>
public sealed class EditorJsBlockData : IEditorJsEntity<EditorJsBlockData>
{
    [JsonIgnore]
    public static EditorJsBlockData Empty => new();

    /// <summary>
    /// Gets or sets the text content for various block types like paragraphs and quotes.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Gets or sets the heading level for header blocks.
    /// </summary>
    [JsonPropertyName("level")]
    public int? Level { get; set; }

    /// <summary>
    /// Gets or sets the style for list blocks (e.g., ordered or unordered).
    /// </summary>
    [JsonPropertyName("style")]
    public string? Style { get; set; }

    /// <summary>
    /// Gets or sets the list of items for list blocks.
    /// </summary>
    [JsonPropertyName("items")]
    public List<EditorJsBlockContent>? Items { get; set; }

    /// <summary>
    /// Gets or sets the content for table blocks.
    /// </summary>
    [JsonPropertyName("content")]
    public List<List<string?>>? Content { get; set; }

    /// <summary>
    /// Gets or sets the caption for quote, image or embed blocks.
    /// </summary>
    [JsonPropertyName("caption")]
    public string? Caption { get; set; }

    /// <summary>
    /// Gets or sets the alignment for quote blocks.
    /// </summary>
    [JsonPropertyName("alignment")]
    public string? Alignment { get; set; }

    /// <summary>
    /// Gets or sets the checkbox status for checklist items.
    /// </summary>
    [JsonPropertyName("checked")]
    public bool? Checked { get; set; }

    /// <summary>
    /// Gets or sets the flag indicating whether table blocks have headings.
    /// </summary>
    [JsonPropertyName("withHeadings")]
    public bool? WithHeadings { get; set; }

    // New properties for image rendering

    /// <summary>
    /// Gets or sets the URL for image blocks saved by <c>@editorjs/simple-image</c>.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Gets or sets the uploaded file for image blocks saved by <c>@editorjs/image</c>, which keeps the URL at
    /// <c>file.url</c> rather than <c>url</c>.
    /// </summary>
    [JsonPropertyName("file")]
    public EditorJsImageFile? File { get; set; }

    /// <summary>
    /// Gets or sets the flag indicating whether image blocks have borders.
    /// </summary>
    [JsonPropertyName("withBorder")]
    public bool? WithBorder { get; set; }

    /// <summary>
    /// Gets or sets the flag indicating whether image blocks have background colors.
    /// </summary>
    [JsonPropertyName("withBackground")]
    public bool? WithBackground { get; set; }

    /// <summary>
    /// Gets or sets the flag indicating whether image blocks are stretched to 100% width.
    /// </summary>
    [JsonPropertyName("stretched")]
    public bool? Stretched { get; set; }

    // Added properties for warning block

    /// <summary>
    /// Gets or sets the title for warning blocks.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the message content for warning blocks.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    // New properties for embed block

    /// <summary>
    /// Gets or sets the service associated with the embed block.
    /// </summary>
    [JsonPropertyName("service")]
    public string? Service { get; set; }

    /// <summary>
    /// Gets or sets the source URL for the embed block.
    /// </summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>
    /// Gets or sets the embed URL for the embed block.
    /// </summary>
    [JsonPropertyName("embed")]
    public string? Embed { get; set; }

    /// <summary>
    /// Gets or sets the width of the embed block.
    /// </summary>
    [JsonPropertyName("width")]
    public int? Width { get; set; }

    /// <summary>
    /// Gets or sets the height in pixels. Used by embed blocks and map blocks.
    /// </summary>
    [JsonPropertyName("height")]
    public int? Height { get; set; }

    // New properties for text block

    /// <summary>
    /// Gets or sets the wrap of the text block.
    /// </summary>
    [JsonPropertyName("wrap")]
    public string? Wrap { get; set; }

    // Code block properties

    /// <summary>
    /// Gets or sets the source of a code block - plain text as typed, never markup.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    // Map block properties

    /// <summary>
    /// Gets or sets the map centre coordinates for map blocks.
    /// </summary>
    [JsonPropertyName("center")]
    public EditorJsMapCenter? Center { get; set; }

    /// <summary>
    /// Gets or sets the map zoom level for map blocks.
    /// </summary>
    [JsonPropertyName("zoom")]
    public int? Zoom { get; set; }

    /// <summary>
    /// Legacy field — no longer authoritative. The editorjs-leaflet plugin no longer
    /// persists tileUrl on block data; the rendering layer is the source of truth
    /// (see <see cref="EditorJsonProcessorOptions.TileUrlTemplate"/>). Retained here
    /// so block JSON saved before the migration deserialises without error; the
    /// renderer ignores this value.
    /// </summary>
    [Obsolete("tileUrl is no longer persisted on block data. Set EditorJsonProcessorOptions.TileUrlTemplate via DI instead. This property is retained only so legacy JSON can still deserialise; the renderer ignores its value.")]
    [JsonPropertyName("tileUrl")]
    public string? TileUrl { get; set; }

    /// <summary>
    /// Gets or sets the venue GUID references for map blocks.
    /// </summary>
    [JsonPropertyName("venueGuids")]
    public List<string>? VenueGuids { get; set; }

    /// <summary>
    /// Gets or sets the space GUID references for map blocks.
    /// </summary>
    [JsonPropertyName("spaceGuids")]
    public List<string>? SpaceGuids { get; set; }

    /// <summary>
    /// Gets or sets the typology GUID references for map blocks.
    /// </summary>
    [JsonPropertyName("typologyGuids")]
    public List<string>? TypologyGuids { get; set; }

    /// <summary>
    /// Gets or sets the activity GUID references with space snapshots for map blocks.
    /// </summary>
    [JsonPropertyName("activityGuids")]
    public List<EditorJsMapActivityReference>? ActivityGuids { get; set; }

    // Map block resolved data (populated by the GUID resolver for embedded mode)

    /// <summary>
    /// Gets or sets the resolved venue data for map blocks in embedded mode.
    /// </summary>
    [JsonPropertyName("venues")]
    public List<JsonElement>? Venues { get; set; }

    /// <summary>
    /// Gets or sets the resolved space data for map blocks in embedded mode.
    /// </summary>
    [JsonPropertyName("spaces")]
    public List<JsonElement>? Spaces { get; set; }

    /// <summary>
    /// Gets or sets the resolved typology data for map blocks in embedded mode.
    /// </summary>
    [JsonPropertyName("typologies")]
    public List<JsonElement>? Typologies { get; set; }

    /// <summary>
    /// Gets or sets the resolved POI data for map blocks in embedded mode.
    /// </summary>
    [JsonPropertyName("pois")]
    public List<JsonElement>? Pois { get; set; }

    /// <summary>
    /// Gets or sets the resolved activity data for map blocks in embedded mode.
    /// </summary>
    [JsonPropertyName("activities")]
    public List<JsonElement>? Activities { get; set; }
}
