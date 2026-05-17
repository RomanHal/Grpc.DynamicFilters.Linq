# Grpc.DynamicFilters.Linq


> A schema-first gRPC remote query provider for .NET `IQueryable`.

Grpc.DynamicFilters.Linq is a custom implementation of a remote LINQ query provider for .NET.

It allows client-side `IQueryable<T>` expressions to be translated into a serializable query model and sent to a remote server over gRPC. The project uses a schema-first design based on `.proto` contracts and the default .NET gRPC tooling.

The goal is not to support the full LINQ surface. Instead, the project focuses on a predictable subset of query operations that can be safely represented by a rigid gRPC schema.

## Project status

Grpc.DynamicFilters.Linq currently supports a practical subset of LINQ operations for remote querying, including:

- filtering
- ordering
- paging
- counting
- string operations
- single-result operations
- existence checks

The project is still experimental, but it is already capable of handling common query patterns such as:

```csharp
var result = remoteUsersSet
    .Where(x => x.Age > 18)
    .OrderBy(x => x.Name)
    .Skip(10)
    .Take(20)
    .ToList();
```

## Supported operations

The query translator currently supports the following operation/function nodes:

```proto
Unknown = 0;
ToUpper = 1;
ToLower = 2;
Contains = 3;
StartsWith = 4;
EndsWith = 5;
IsNullOrEmpty = 6;
All = 7;
Any = 8;
FirstOrDefault = 9;
First = 10;
SingleOrDefault = 11;
Single = 12;
Where = 13;
Skip = 14;
Take = 15;
Count = 16;
Order = 17;
OrderDesc = 18;
OrderThen = 19;
OrderDescThen = 20;
```

In practical terms, this means the provider supports queries such as:

```csharp
query.Where(x => x.Name.Contains("abc"));
query.Where(x => x.Name.StartsWith("A"));
query.Where(x => x.Name.EndsWith("z"));
query.Where(x => !string.IsNullOrEmpty(x.Name));

query.Where(x => x.Age > 18);
query.Where(x => x.Name.ToLower() == "john");
query.Where(x => x.Name.ToUpper() == "JOHN");

query.OrderBy(x => x.Name);
query.OrderByDescending(x => x.CreatedAt);
query.ThenBy(x => x.Id);
query.ThenByDescending(x => x.Id);

query.Skip(10);
query.Take(20);

query.Any();
query.Any(x => x.IsActive);
query.All(x => x.IsActive);

query.Count();


query.First();
query.FirstOrDefault();
query.Single();
query.SingleOrDefault();
```

## Design limitations

Some LINQ features are intentionally not supported.

### No `Select`

`Select` is not supported by design.

Because this project uses a schema-first gRPC contract, the response shape is expected to be known and rigid. Arbitrary LINQ projections would require dynamic result shapes, which does not fit well with the current design.

Instead of this:

```csharp
query.Select(x => new
{
    x.Id,
    x.Name
});
```

the remote contract should expose a known response model through the `.proto` schema.

### No `GroupBy`

`GroupBy` is not supported by design.

Grouping usually requires more complex server-side aggregation behavior and different result shapes. This project currently focuses on predictable filtering, ordering, paging, counting, and single-result query operations.

### Limited binary expression support

Simple comparison expressions are supported:

```csharp
query.Where(x => x.Age > 12);
query.Where(x => x.Name == "John");
query.Where(x => x.CreatedAt <= cutoffDate);
```

Arithmetic or computed binary expressions are not currently supported:

```csharp
query.Where(x => x.Age + 12 > 30);            // Not supported
query.Where(x => x.Price * x.Quantity > 100); // Not supported
```

Unsupported expressions should throw during translation instead of producing an incorrect remote query.

## Testing

The test suite includes both supported-query tests and unsupported-query tests.

Tests with `NotSupported` in the name are intentional. They verify that unsupported LINQ expressions fail during translation.


This behavior is part of the design: if a LINQ expression cannot be represented safely by the remote query model, it should fail early.

## Why schema-first gRPC?

The project uses schema-first gRPC because it gives a strict and predictable contract between client and server.

This means:

- request and response messages are defined in `.proto` files
- remote query nodes are serialized explicitly
- the server does not need to understand arbitrary .NET expression trees
- unsupported expressions can be rejected before execution
- the API contract stays stable and language-neutral

The trade-off is that fully dynamic LINQ features, especially projections and grouping, are intentionally limited or unsupported.

## Attribution

Some interface definitions in this project are copied or derived from Entity Framework Core.

Entity Framework Core is developed by the .NET Foundation and contributors and is licensed under the MIT License.

Original project:

```text
https://github.com/dotnet/efcore
```

The implementations in this project are original unless explicitly noted otherwise.

See [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md) for attribution and license information.

## License

This project is licensed under the MIT License.

See [`LICENSE`](LICENSE) for details.