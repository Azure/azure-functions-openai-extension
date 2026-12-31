# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## v0.6.0 - Unreleased

### Breaking

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.23.0, which removes the `FilePath` embeddings input type. See the [core changelog](../../CHANGELOG.md#v0230---unreleased).

## v0.5.3 - 2026/11/24

### Deprecated

- This package is deprecated. Retirement date: April 20, 2027. See [retirement and migration guidance](https://learn.microsoft.com/azure/azure-functions/functions-bindings-openai).
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.2.

## v0.5.2 - 2026/11/24

### Changed

- Updated connection configuration handling.
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.1.

## v0.5.1 - 2026/09/21

### Changed

- Updated MongoDB.Driver to 3.11.1

## v0.5.0 - 2026/06/15

### Changed

- Updated MongoDB.Driver from 2.30.0 to 3.8.1
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.20.0
- Fixed `CosmosDBSearchProvider` to properly initialize `databaseName` and `indexName` in constructor
  - Previously, `SearchAsync` could fail if called before `AddDocumentAsync` due to uninitialized database name

## v0.4.0 - 2025/05/05

### Added

- Added DiskANN support for CosmosDB (MongoDB) Search Provider. Refer [README](../../samples/rag-cosmosdb/README.md) for more information on usage.

### Changed

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.19.0

## v0.3.0 - 2024/10/08

### Added

- Added HNSW support for CosmosDB (MongoDB) Search Provider. Refer [README](../../samples/rag-cosmosdb/README.md) for more information on usage.

### Changed

- Updated nuget dependencies

## v0.2.0 - 2024/05/06

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.15.0

## v0.1.0 - 2024/04/24

### Added

- Added support for CosmosDB (MongoDB) Search Provider. Refer [README](../../samples/rag-cosmosdb/README.md) for more information on usage.
