using System;
using System.IO;
using DotNetEnv;

namespace utils;

public record LlmApi(string Url, string Key, string Model);
public record Config(string Host, string Server, LlmApi LlmApi);

public static class AppConfig
{
    public static readonly Lazy<Config> Instance = new(() =>
    {
        string env = Environment.GetEnvironmentVariable("APPENV") ?? "dev";
        string envFile = env == "prod" ? ".env.prod" : ".env";
        string envPath = Path.Combine("..", envFile);

        Env.Load(envPath);

        string host = Environment.GetEnvironmentVariable("HOST") ?? throw new Exception("HOST not set");
        string server = Environment.GetEnvironmentVariable("SERVER_NAME") ?? throw new Exception("SERVER_NAME not set");
        string llmUrl = Environment.GetEnvironmentVariable("LLM_API_URL") ?? throw new Exception("LLM_API_URL not set");
        string llmKey = Environment.GetEnvironmentVariable("LLM_API_KEY") ?? throw new Exception("LLM_API_KEY not set");
        string llmModel = Environment.GetEnvironmentVariable("LLM_API_MODEL") ?? throw new Exception("LLM_API_MODEL not set");

        var llmApi = new LlmApi(llmUrl, llmKey, llmModel);

        return new Config(host, server, llmApi);
    });
}