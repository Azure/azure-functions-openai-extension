# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## v0.18.0 - Unreleased

### Breaking

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.23.0, which removes the `FilePath` embeddings input type. See the [core changelog](../../CHANGELOG.md#v0230---unreleased).

## v0.17.2 - 2026/11/24

### Deprecated

- This package is deprecated. Retirement date: April 20, 2027. See [retirement and migration guidance](https://learn.microsoft.com/azure/azure-functions/functions-bindings-openai).
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.2.

## v0.17.1 - 2026/11/24

### Changed

- Updated collection name validation.

## v0.17.0 - 2025/05/08

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.19.0

## v0.16.0 - 2024/10/08

### Changed

- Updated nuget dependencies

## v0.15.0 - 2024/05/06

### Changed

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.15.0

## v0.14.0 - 2024/04/24

### Changed

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.14.0

## v0.13.0 - 2024/04/05

### Added and Breaking Change

- Added support for multiple search providers and named Kusto search provider type to `Kusto`. Refer [README](../../samples/rag/README.md) for usage information

## For previous versions

Refer root Changelog.
