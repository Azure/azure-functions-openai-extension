// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

namespace Microsoft.Azure.Functions.Worker.Extensions.OpenAI.Embeddings;

/// <summary>
/// Options for interpreting input binding data.
/// </summary>
public enum InputType
{
    /// <summary>
    /// The input data is raw text.
    /// </summary>
    RawText = 0,

    // Value 1 was FilePath; keep Url at 2 for compatibility.

    /// <summary>
    /// The input data is a Url.
    /// </summary>
    Url = 2
}
