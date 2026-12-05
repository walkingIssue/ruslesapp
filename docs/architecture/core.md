# Core geospatial resolution

[Every core file and type](core-files.md) · [Start here](README.md)

The active path is registered in AddPositionResolutionPipeline. It opens the raster and OGR municipality data and wires singleton pipeline workers into hosted-service execution. WGS84 browser coordinates are transformed to EPSG:3006 raster coordinates; the dataset geotransform determines pixel indices. The original 5m raster is preferred locally, with a generated 100m fallback for a fresh checkout. Their precision is not equivalent.

1. **PositionResolveQue** transforms and bounds-checks a ClientPosition, builds BatchRequest with a fresh request identity, and hands it to Batcher. ValidateTransposedCoordinates rejects pixels outside the raster.
2. **Batcher** updates the latest request per user in a hot cache. Replacement/cancellation records allow in-flight older work to be rejected later. TileKey identifies a 256×256 raster tile.
3. **Batched** groups current cells by tile. ITileBatcher exposes hot-cache, compute and dequeue collections. RequestCell groups request/user identities for a local cell; ClientCell holds row/column; RequestUserKey identifies one user request. HotcacheValue and dequeue records preserve request identity through replacement.
4. **BatchFlusher** snapshots work on a signal or timer, coordinates with a semaphore and emits GeoRasterWorkItem through a bounded channel. Work items map tile-local raster indices to request identities.
5. **TileWorkResolver** reads tile pixels through GeoRasterAccess and emits TileWorkResult with municipality code and matching requests. The result channel uses DropWrite when full; it is not a durable queue.
6. **CompletionSink** rejects canceled/superseded results, resolves natural names and emits AssignUserRoom. Its bounded output also uses DropWrite. The host's MunipDispatcher performs the final current-request check and room assignment.

GeoOgrAccess loads municipality records from fixed fields in the GeoPackage. ResolveMunip sorts those records by municipality code and binary-searches them with MunipComparer; unknown codes return an empty record/name fallback. Reverse name lookup and some serialization APIs are not implemented. Raster/GPKG field assumptions are important when replacing datasets.

## Legacy boundaries

Raster2KMAccess is the earlier single-position resolver, not the registered batched path. BulkDispatcher is an obsolete no-op host; WorkFactory throws NotSupportedException and belongs to the abandoned TaskCompletionSource path. Tile<T> and IWorkFactory remain legacy types. Core Room/User/facade/message-manager abstractions are earlier design scaffolding and are not the current persisted chat model. Class1 placeholders have no application responsibility. They are documented, not removed by this frontend-only cleanup.

The core tests focus on request identity, replacement/cancellation, batching and flush behavior. They do not prove native GDAL dataset correctness. For a real geodata ticket use the source raster, the GeoPackage, known coordinates, and the [projection reference](../geodata-projection-and-raster-design.md). Do not silently substitute benchmark datasets or treat the fallback as a 5m resolution result.
