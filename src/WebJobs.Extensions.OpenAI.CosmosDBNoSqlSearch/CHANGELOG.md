# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## v0.3.0 - Unreleased

### Breaking

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.23.0, which removes the `FilePath` embeddings input type. See the [core changelog](../../CHANGELOG.md#v0230---unreleased).

## v0.2.2 - 2026/11/24

### Deprecated

- This package is deprecated. Retirement date: April 20, 2027. See [retirement and migration guidance](https://learn.microsoft.com/azure/azure-functions/functions-bindings-openai).
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.2.

## v0.2.1 - 2026/11/24

### Changed

- Updated connection configuration handling.
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.1.

## v0.2.0 - 2026/06/15

### Changed

- Updated Microsoft.Azure.Cosmos from 3.49.0 to 3.60.0
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.20.0

## v0.1.0 - 2025/05/08

### Added

- Added support for CosmosDB (NoSql) Search Provider. Refer [README](../../samples/rag-cosmosdb-nosql/README.md) for more information on usage.
