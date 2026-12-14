# Changelog

Changes to the `EditorJsonToHtmlConverter` NuGet package. Versions before 1.0.0.33 are described in the repository's commit history.

## 1.0.0.37 (2026-12-14)

### Fixed

- **The package contains `staticwebassets/EjsRenderFragment.razor.js` again.** 1.0.0.36 was published without it, although its `build/EditorJsonToHtmlConverter.PackageAssets.json` manifest still declares it, so every Blazor or ASP.NET Core application that referenced 1.0.0.36 failed to build with "The asset '...EjsRenderFragment.razor.js' can not be found at any of the searched locations". Use 1.0.0.37 in place of 1.0.0.36. Nothing else changed: the package still targets .NET 11 only, with `Microsoft.AspNetCore.Components.Web` 11.0.1.

### Packaging

- `GeneratePackageOnBuild` is now `false`. From the .NET 11 SDK on, with it `true`, the static web assets pack step runs before the build has resolved the static web assets, and the build then removes the script it had added to the package. The .NET 10 SDK, which built 1.0.0.35 with the same setting, kept it. The package is made with `dotnet pack`, which builds first, as the publish workflow already does. A clean `dotnet pack` no longer fails with "Manifest file at 'obj\Release\net11.0\staticwebassets.build.json' not found".

## 1.0.0.36 (2026-12-13)

### Breaking

- **Targets .NET 11 only.** The package now targets `net11.0` instead of `net10.0`, so it installs only into .NET 11 projects. Applications that stay on .NET 10 should stay on 1.0.0.35.
- The `Microsoft.AspNetCore.Components.Web` dependency moves from 10.0.12 to 11.0.1. This also clears the high-severity advisory [GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53) that restore reported for `Microsoft.Extensions.Validation` 10.0.12, which the 10.0.12 dependency brought in.

### Fixed

- **Image blocks saved by `@editorjs/image` now render their image** ([#1](https://github.com/kibblewhite/EditorJsonProcessor/issues/1)). That tool saves the image address at `data.file.url`, while the renderer read only `data.url`, so the `<img>` had an empty `src`. The renderer now reads `data.file.url` when `data.url` is absent or blank, so blocks from both `@editorjs/simple-image` and `@editorjs/image` render. When both are present, `data.url` is used.

### Added

- `EditorJsBlockData.File` (`EditorJsImageFile`), which holds the `file` object that `@editorjs/image` saves. Only its `url` is read; any other fields the upload server stored there are ignored.

### Packaging

- The `build\` and `buildTransitive\` files have swapped extensions. In 1.0.0.35, the SDK's Blazor static web assets imports were `EditorJsonToHtmlConverter.props` and the package's runtime XML documentation support was `EditorJsonToHtmlConverter.targets`. The .NET 11 SDK now writes its static web assets imports as `EditorJsonToHtmlConverter.targets`, so the documentation support moved to `EditorJsonToHtmlConverter.props`. Consumers need to change nothing: setting `<IncludeEditorJsDocumentationFile>true</IncludeEditorJsDocumentationFile>` still copies `EditorJsonToHtmlConverter.xml` into the build output.

### Documentation

- The README covers both image tools. The block table lists `file.url`, and the tool table adds `@editorjs/image` 2.10.3, marked "not yet load-verified" because its contract was taken from the tool's documented output.
- The README now gives the correct number of block renderers (thirteen, not twelve) and states that .NET 11 is required.

## 1.0.0.35 (2026-10-04)

### Changed

- `EditorJsBlocksExtensions.IsEmptyTemplate` now also counts a document whose `version` is absent, `null`, not a string or blank as a template, so such a document can never be published as if someone had written it. In 1.0.0.34 these documents were not templates.

### Added

New members on `EditorJsBlocksExtensions`:

- `HasNoBlocks` (`string` and `JsonObject` overloads): true for a blank value, or a document whose `blocks` is missing, `null` or empty.
- `TemplateWhenUnauthored` (`string` and `JsonObject` overloads): a value with no blocks becomes the empty document, content with no version is given `EditorJsBlocks.EmptyVersion`, and anything else is returned unchanged.
- `PlainText`: each block's `data.text` in order, joined by a space. A value that is not a document is returned unchanged.

## 1.0.0.34 (2026-10-04)

### Added

- **Telling templates from authored content.** Documents built by `TextDocument` and `ParagraphDocument` carry `EditorJsBlocks.EmptyVersion` (`"0.0.0"`), so a field pre-filled with placeholder text could not be told apart from one someone had written. The version now carries that meaning:
  - `EditorJsBlocks.EmptyVersion` marks a template: a document with no content, or only placeholder content no one has written yet.
  - `EditorJsBlocks.ContentVersion` (`"1.0.0"`) marks a document built as authored content. It follows no Editor.js release. Documents saved by the editor carry the editor's own version and are not templates either.
  - `TextDocument` (both overloads) and `ParagraphDocument` take an optional `is_authored_content` argument. The default, `false`, builds a template stamped `EmptyVersion` as before; `true` stamps `ContentVersion`.
  - `EditorJsBlocksExtensions.IsEmptyTemplate(string?)` reports whether a stored value is a template: true for `null`, empty or whitespace, or a JSON object whose `version` is `"0.0.0"`. Invalid JSON returns false; it never throws.
- **Reverting short block ids.**
  - `EditorJsBlock.Revert(ReadOnlySpan<char>, bool)` turns a short block id (1 to 10 hex characters, either case, no prefix) back into a `UInt128` whose low 40 bits are the id. The 88 bits dropped when the id was made cannot be recovered, so the high bits are zero by default (the result equals the id) or a fixed pattern when `include_high_bits` is true. The same id always gives the same value; anything else throws `FormatException`.
  - `EditorJsBlock.RevertToGuid(ReadOnlySpan<char>, bool)` returns the same value as a `Guid`. It is not the original GUID.

### Compatibility

- Source compatible: existing calls compile unchanged and build the same documents.
- Not binary compatible for `TextDocument` and `ParagraphDocument`: the optional argument changes their signatures, so assemblies built against 1.0.0.33 that call them must be recompiled.

## 1.0.0.33 (2026-09-27)

### Added

- **Code block** (`@editorjs/code` 2.9.4): `SupportedRenderers.Code`, `EditorJsBlockData.Code` and `RenderCode`. It renders `<pre><code>` with the text HTML-encoded (never treated as markup), keeps spacing and line breaks, and takes its class from the styling map. A block whose `code` is absent or empty is dropped. The contract was taken from the tool's `save()` and has not been load-verified.
- **Block types and text wraps as enums**, so consumers no longer retype Editor.js strings such as `"paragraph"` or the wrap `"title"`:
  - `SupportedRenderersLookup.ToBlockType()` returns the exact block type Editor.js writes. `SupportedRenderers.Empty` has no block type. `TryGetBlockType` reads from the same table, so the two always agree.
  - `TextWrapType` (`Text`, `Custom`, `Title`, `Synopsis`) and `TextWrapTypeLookup` (`ToWrap`, `TryGetWrap`) for a text block's wrap.
  - `EditorJsBlocksExtensions.TextDocument(string, TextWrapType)` overload.
