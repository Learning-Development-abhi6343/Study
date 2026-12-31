// <copyright file="CustomEndPointFilter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace MinimalAPI.EndPointFilters
{
    /// <summary>
    /// Provides a custom filter for processing endpoint invocations.
    /// </summary>
    public class CustomEndPointFilter : IEndpointFilter
    {
        /// <summary>
        /// The logger used by <see cref="CustomEndPointFilter" /> to record diagnostic information.
        /// </summary>
        private readonly ILogger<CustomEndPointFilter> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEndPointFilter" /> class.
        /// </summary>
        /// <param name="logger">The logger used by the endpoint filter.</param>
        public CustomEndPointFilter(ILogger<CustomEndPointFilter> logger)
        {
            this._logger = logger;
        }

        /// <summary>
        /// Logs information before and after invoking the next endpoint filter or request delegate.
        /// </summary>
        /// <param name="context">The endpoint filter invocation context.</param>
        /// <param name="next">The delegate that invokes the next filter or endpoint.</param>
        /// <returns>A value task that represents the asynchronous operation and contains the invocation result, which may be <see langword="null" />.</returns>
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            // Before logic
            this._logger.LogInformation("Endppoint filter - before logic");
            var result = await next(context); // It invokes the subsequent filter or endpoint's request delegate

            // After logic
            this._logger.LogInformation("Endppoint filter - after logic");
            return result;
        }
    }
}
