# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

The following packages maintain separate changelogs:

- [Azure AI Search](./src/WebJobs.Extensions.OpenAI.AzureAISearch/CHANGELOG.md) (starting with v0.1.0)
- [Azure Cosmos DB for NoSQL](./src/WebJobs.Extensions.OpenAI.CosmosDBNoSqlSearch/CHANGELOG.md)
- [Azure Cosmos DB for MongoDB](./src/WebJobs.Extensions.OpenAI.CosmosDBSearch/CHANGELOG.md)
- [Azure Data Explorer (Kusto)](./src/WebJobs.Extensions.OpenAI.Kusto/CHANGELOG.md) (starting with v0.13.0)

## v0.23.0 - Unreleased

### Breaking

- Removed the `FilePath` embeddings input type and the `OPENAI_EMBEDDINGS_FILE_PATH_ROOT` setting. Use `RawText` or `Url` inputs instead. Functions that still specify `FilePath` fail to load with a binding error, and C# in-process code that references `InputType.FilePath` no longer compiles.

## v0.22.2 - 2026/11/24

### Deprecated

- The Azure Functions OpenAI extension is deprecated. Retirement date: April 20, 2027. Package descriptions now include the retirement date. See [retirement and migration guidance](https://learn.microsoft.com/azure/azure-functions/functions-bindings-openai).

## v0.22.1 - 2026/11/24

### Changed

- Updated client and connection configuration handling.
- Updated model selection for chat and embedding bindings. For embedding model consistency between indexing and search, see [Semantic Search](./README.md#semantic-search).
- Updated assistant storage configuration.
- Updated request and assistant logging.

## v0.22.0 - 2026/10/19

### Added

- Added a startup warning about the Azure OpenAI extension retirement on April 20, 2027, with SDK migration, preview bundle pinning, and .NET NuGet package guidance.

### Changed

- Pinned preview extension bundle references in all bundle-based samples to `[4.*, 4.60.0)` so they exclude versions that no longer contain the OpenAI extension.

## v0.21.0 - 2026/09/21

### Changed

- Refined assistant table query construction.
- Added optional embeddings input settings:
  - `OPENAI_EMBEDDINGS_FILE_PATH_ROOT` limits file inputs to relative paths
    under a configured directory.
  - `OPENAI_EMBEDDINGS_URL_ALLOWED_ORIGINS` limits URL inputs to configured
    HTTPS origins.
  - Set these values in Azure Function App configuration or in the `local.settings.json` for local development.
- Restored Azure.Identity 1.17.1 and Microsoft.Extensions.Azure 1.13.1 compatibility.

## v0.20.0 - 2026/06/15

### Changed

- Updated Azure.Data.Tables from 12.10.0 to 12.11.0
- Updated Microsoft.Azure.WebJobs from 3.0.41 to 3.0.46
- Updated Azure.Identity from 1.13.2 to 1.21.0
- Updated Microsoft.Extensions.Azure from 1.10.0 to 1.14.0

## v0.19.0 - 2025/05/05

### Breaking

- Renamed model properites to `chatModel` and `embeddingsModel` in AssistantPost, Embeddings and TextCompletion bindings.
- Renamed connectionName to `searchConnectionName` in SemanticSearch binding.
- Renamed connectionName to `storeConnectionName` in EmbeddingsStore binding.
- Renamed ChatMessage entity to AssistantMessage.
- Managed identity support through config section and binding parameter `aiConnectionName` in AssistantPost, Embeddings, EmbeddingsStore, SemanticSearch and TextCompletion bindings.

### Changed

- Updated Azure.AI.OpenAI from 1.0.0-beta.15 to 2.1.0
- Updated Azure.Data.Tables from 12.9.1 to 12.10.0, Azure.Identity from 1.12.1 to 1.13.2, Microsoft.Extensions.Azure from 1.7.5 to 1.10.0

### Added

- Introduced experimental `isReasoningModel` property to support reasoning models. Setting of max_completion_tokens and reasoning_effort is not supported with current underlying Azure.AI.OpenAI

## v0.18.0 - 2024/10/08

### Changed

- Bug fix in managed identity support for table storage.
- Nuget dependencies updated.
- Fix assistant skill trigger handling of return values.

## v0.17.0 - 2024/08/30

### Breaking

- Added support for managed identity with table storage, now consistent with other Azure Functions extensions.

## v0.16.0 - 2024/05/18

### Changed

- Json property names updated for SemanticSearchContext

## v0.15.0 - 2024/05/06

### Changed

- Added support for azure openai key authentication back (use of managed identity is always recommended)
- Changed default embeddings model from `text-embedding-3-small` to `text-embedding-ada-002` as it is available in all regions of Azure.

### Breaking changes

- Added EmbeddingsStore binding and split SemanticSearch binding into two bindings: EmbeddingsStore and SemanticSearch
- AssistantPostOutput changed to AssistantPostInput

## v0.14.0 - 2024/04/24

### Changes

- Updated Azure.Identity from 1.10.4 to 1.11.0

### Breaking Changes

- Overlapping introduced to chunking in embeddings with word breaks and sentence endings.
- Removed authentication support based on Azure OpenAI Key, managed identity is default.
  
## v0.13.0 - 2024/04/05

### Added

- Added dotnet-isolated support for Embeddings
- Added support for multiple search providers.
- Added dotnet-isolated support for Kusto and Azure AI Search RAG scenarios.

### Breaking changes

- Changed default embeddings model from `text-embedding-ada-002` to `text-embedding-3-small`

### Changes

- Azure.AI.OpenAI package updated to 1.0.0-beta.15

## v0.12.0 - 2024/03/01

### Changes

- Added dotnet-isolated support to AssistantSkills
- Downgraded Microsoft.Azure.Kusto.Data and Microsoft.Azure.Kusto.Ingest packages to 11.3.5.

### Breaking changes

- Changed all references from `chatBot` to `assistants` (#17)
- Renamed namespace from `Microsoft.Azure.WebJobs.Extensions.OpenAI.Agents` to `Microsoft.Azure.WebJobs.Extensions.OpenAI.Assistants`
- Renamed namespace from `Functions.Worker.Extensions.OpenAI` to `Microsoft.Azure.Functions.Worker.Extensions.OpenAI`

## v0.11.0 - 2024/02/27

### Changes

- Added E2E test for ChatBot
- Extension bundle support

## v0.10.0 - 2024/02/21

### Changes

- Minor fixes to support extension bundles.

## v0.9.0 - 2024/02/21

### Changes

- Update nuget versions of available dependencies
- Bug fixed in totalTokens
- Minor fixes to support extension bundles.

## v0.8.0 - 2024/02/15

### Changes

- Enable Chat Completion to work with .NET Isolated ([#10](https://github.com/Azure/azure-functions-openai-extension/pull/10))
- Assistants: chat bots with skills via new `assistantSkillTrigger` trigger ([#14](https://github.com/Azure/azure-functions-openai-extension/pull/14))

## v0.7.0 - 2024/01/26

### Changes

- Text Completion using Chat Completion at the backend with default model as GPT 3.5 Turbo
- Added property totalTokens - total token usage to Chat Bot and Text Completion.

## v0.6.0 - 2024/01/22

### Changes

- Migrated from Betalgo to Azure OpenAI 1.0.0-beta.12
- Text Completion default model updated.

## v0.5.0 - 2024/01/03

### Changes

- Moved to Microsoft repository and references updated

## v0.4.0 - 2023/11/14

### Added

- Added support for text completion input bindings in .NET Isolated
- Added support for configuring the model used by chat bots

### Changes

- Updated [Betalgo.OpenAI](https://www.nuget.org/packages/Betalgo.OpenAI) from 7.3.0 to 7.4.0.
  - Fixes bad error handling behavior that was introduced in 7.3.0.

## v0.3.1 - 2023/11/5

### Changes

- Replace System.Text.Json usage with Newtonsoft.Json (unblocks .NET Isolated support)

## v0.3.0

### Added

- Support for dynamic deployment IDs with Azure OpenAI
- Added README.md for the semantic search sample

### Breaking changes

- Updated [Betalgo.OpenAI](https://www.nuget.org/packages/Betalgo.OpenAI) from 6.8.* to 7.3.0.
