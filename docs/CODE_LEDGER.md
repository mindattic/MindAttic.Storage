# Code ledger: MindAttic.Storage

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger MindAttic.Storage`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 27 of 27 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `src/MindAttic.Storage.Azure/` | M.MDIA-T54 | assigned | frozen Azure package (built as M.MDIA-T51); not wanted: its store repeats the local store's catalog code (row build, list, meta, delete), and M.MDIA-T54 removes the whole project once Prose and IdeaCms leave it; history credit was the rename sweep (R22) |
| `src/MindAttic.Storage.Tests/AzureBlobMediaStoreIntegrationTests.cs` | M.MDIA-T54 | assigned | Azure store tests, removed with it |
| `src/MindAttic.Storage.Tests/AzureBlobNamingTests.cs` | M.MDIA-T54 | assigned | Azure naming tests, removed with it |
| `src/MindAttic.Storage.Tests/LocalDiskMediaStoreTests.cs` | M.MDIA-T40 | assigned | local store tests |
| `src/MindAttic.Storage.Tests/MediaEndpointTests.cs` | M.MDIA-T46 | assigned | endpoint tests |
| `src/MindAttic.Storage.Tests/MediaNamingTests.cs` | M.MDIA-T45 | assigned | naming tests |
| `src/MindAttic.Storage.Tests/MediaStreamsTests.cs` | M.MDIA-T41 | assigned | copy-and-hash tests |
| `src/MindAttic.Storage.Tests/TestMediaContext.cs` | M.MDIA-T40 | assigned | test DbContext helper |
| `src/MindAttic.Storage.Tests/ThresholdSpillStreamTests.cs` | M.MDIA-T42 | assigned | spill tests |
| `src/MindAttic.Storage/EndpointRouteBuilderExtensions.cs` | M.MDIA-T46 | assigned | GET /_media/{uid} (S1.2.1 range and caching, S1.2.2 nosniff and sandbox, R1); its signer redirect branch goes with M.MDIA-T54 |
| `src/MindAttic.Storage/IMediaStore.cs` | M.MDIA-T40 | assigned | the store contract |
| `src/MindAttic.Storage/IMediaUrlSigner.cs` | M.MDIA-T54 | assigned | only the Azure signer implements it; removed with the Azure package (named in M.MDIA-T54) |
| `src/MindAttic.Storage/LocalDiskMediaStore.cs` | M.MDIA-T40 | assigned | the local store: upload, spill, catalog row, soft delete, cleanup on failure (S1.1.1 to S1.1.4, one feature, R1) |
| `src/MindAttic.Storage/MediaContentTypes.cs` | M.MDIA-T48 | assigned | active-content rule and sandbox CSP |
| `src/MindAttic.Storage/MediaItem.cs` | M.MDIA-T40 | assigned | the catalog row |
| `src/MindAttic.Storage/MediaItemTypeConfiguration.cs` | M.MDIA-T40 | assigned | the row's EF mapping |
| `src/MindAttic.Storage/MediaNaming.cs` | M.MDIA-T45 | assigned | portable sanitizer and the legacy rule old rows resolve by |
| `src/MindAttic.Storage/MediaStoreOptions.cs` | M.MDIA-T40 | assigned | store options; its SignedUrlLifetime serves only the Azure signer and goes with M.MDIA-T54 |
| `src/MindAttic.Storage/MediaStreams.cs` | M.MDIA-T41 | assigned | one-pass copy with size and SHA-256 |
| `src/MindAttic.Storage/ServiceCollectionExtensions.cs` | M.MDIA-T32 | assigned | AddMedia: the registration whose proof is F2.1 (M.MDIA-T4) |
| `src/MindAttic.Storage/ThresholdSpillStream.cs` | M.MDIA-T42 | assigned | inline below the threshold, spill above |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `src/MindAttic.Storage.Azure/AzureBlobContainerFactory.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Azure/AzureBlobMediaStore.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Azure/AzureBlobNaming.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Azure/AzureBlobUrlSigner.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Azure/AzureMediaOptions.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Azure/ServiceCollectionExtensions.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Tests/AzureBlobMediaStoreIntegrationTests.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Tests/AzureBlobNamingTests.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage.Tests/LocalDiskMediaStoreTests.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage.Tests/MediaEndpointTests.cs` | accounted | M.MDIA-T46 | assigned |  |
| `src/MindAttic.Storage.Tests/MediaNamingTests.cs` | accounted | M.MDIA-T45 | assigned |  |
| `src/MindAttic.Storage.Tests/MediaStreamsTests.cs` | accounted | M.MDIA-T41 | assigned |  |
| `src/MindAttic.Storage.Tests/ServiceCollectionExtensionsTests.cs` | accounted | M.MDIA-T4 | history | M.MDIA-T4 |
| `src/MindAttic.Storage.Tests/TestMediaContext.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage.Tests/ThresholdSpillStreamTests.cs` | accounted | M.MDIA-T42 | assigned |  |
| `src/MindAttic.Storage/EndpointRouteBuilderExtensions.cs` | accounted | M.MDIA-T46 | assigned |  |
| `src/MindAttic.Storage/IMediaStore.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage/IMediaUrlSigner.cs` | accounted | M.MDIA-T54 | assigned |  |
| `src/MindAttic.Storage/LocalDiskMediaStore.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage/MediaContentTypes.cs` | accounted | M.MDIA-T48 | assigned |  |
| `src/MindAttic.Storage/MediaItem.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage/MediaItemTypeConfiguration.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage/MediaNaming.cs` | accounted | M.MDIA-T45 | assigned |  |
| `src/MindAttic.Storage/MediaStoreOptions.cs` | accounted | M.MDIA-T40 | assigned |  |
| `src/MindAttic.Storage/MediaStreams.cs` | accounted | M.MDIA-T41 | assigned |  |
| `src/MindAttic.Storage/ServiceCollectionExtensions.cs` | accounted | M.MDIA-T32 | assigned |  |
| `src/MindAttic.Storage/ThresholdSpillStream.cs` | accounted | M.MDIA-T42 | assigned |  |
