# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## v0.7.0 - Unreleased

### Breaking

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.23.0, which removes the `FilePath` embeddings input type. See the [core changelog](../../CHANGELOG.md#v0230---unreleased).

## v0.6.3 - 2026/11/24

### Deprecated

- This package is deprecated. Retirement date: April 20, 2027. See [retirement and migration guidance](https://learn.microsoft.com/azure/azure-functions/functions-bindings-openai).
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.2.

## v0.6.2 - 2026/11/24

### Changed

- Updated connection configuration handling.
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI dependency to 0.22.1.

## v0.6.1 - 2026/09/21

### Changed

- Updated Azure.Search.Documents to 11.7.0 while preserving the existing .NET 8 dependency graph.

## v0.6.0 - 2026/06/15

### Changed

- Updated Azure.Search.Documents from 11.6.0 to 12.0.0
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.20.0

## v0.5.0 - 2025/05/08

### Breaking

- Managed identity support and consistency established with other Azure Functions extensions

### Changed

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.19.0

## v0.4.0 - 2024/10/08

### Changed

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.18.0

## v0.3.0 - 2024/05/06

### Changed

- Added support for key authentication back (use of managed identity is always recommended)
- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.15.0

## v0.2.0 - 2024/04/24

### Changed

- Updated Microsoft.Azure.WebJobs.Extensions.OpenAI to 0.14.0

### Breaking

- Removed authentication support based on Search API Key, managed identity is default.

## v0.1.0 - 2024/04/05

### Added

- Added support for Azure AI Search Provider. Refer [README](../../samples/rag-aisearch/README.md) for more information on usage.
