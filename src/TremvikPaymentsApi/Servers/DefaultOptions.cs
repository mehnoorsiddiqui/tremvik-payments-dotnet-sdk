using System;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("baseUrl", Production.BaseUrl2)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "{baseUrl}/v3.1";
        public string BaseUrl2 { get; set; } = "http://127.0.0.1:5400";
    }
}
