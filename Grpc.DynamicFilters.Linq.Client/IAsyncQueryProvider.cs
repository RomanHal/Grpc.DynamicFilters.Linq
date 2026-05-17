// This file contains code copied or derived from Entity Framework Core.
// Original source: https://github.com/dotnet/efcore
//
// Copyright (c) .NET Foundation and contributors
// Licensed under the MIT License.
//
// Modifications copyright (c) 2026 RomanHal

using System.Linq.Expressions;

namespace Grpc.DynamicFilters.Linq.Client
{
    public interface IAsyncQueryProvider : IQueryProvider
    {
        /// <summary>
        ///     Executes the strongly-typed query represented by a specified expression tree asynchronously.
        /// </summary>
        TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default);
    }
}
