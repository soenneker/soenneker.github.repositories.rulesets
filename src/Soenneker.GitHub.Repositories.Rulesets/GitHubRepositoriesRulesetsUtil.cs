using Soenneker.GitHub.Repositories.Rulesets.Abstract;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using Soenneker.Extensions.ValueTask;
using Soenneker.GitHub.Client.Http.Abstract;
using Microsoft.Extensions.Logging;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.Object;
using Soenneker.Extensions.HttpResponseMessage;
using Soenneker.GitHub.Repositories.Rulesets.Dtos;

namespace Soenneker.GitHub.Repositories.Rulesets;

public sealed class GitHubRepositoriesRulesetsUtil : IGitHubRepositoriesRulesetsUtil
{
    private readonly ILogger<GitHubRepositoriesRulesetsUtil> _logger;
    private readonly IGitHubHttpClient _gitHubHttpClient;

    public GitHubRepositoriesRulesetsUtil(ILogger<GitHubRepositoriesRulesetsUtil> logger, IGitHubHttpClient gitHubHttpClient)
    {
        _logger = logger;
        _gitHubHttpClient = gitHubHttpClient;
    }

    public async ValueTask Add(string owner, string name, RepositoryRuleset ruleset, CancellationToken cancellationToken = default)
    {
        GitHubRepositoriesRulesetsLog.Add(_logger, owner, name, null);

        var uri = $"repos/{owner}/{name}/rulesets";

        HttpClient client = await _gitHubHttpClient.Get(cancellationToken).NoSync();

        using var request = new HttpRequestMessage(HttpMethod.Post, uri);

        request.Content = ruleset.ToHttpContent(RulesetJsonContext.Default.RepositoryRuleset);

        using HttpResponseMessage response = await client.SendAsync(request, cancellationToken).NoSync();
        response.EnsureSuccessStatusCode();
    }

    public ValueTask<List<RepositoryRuleset>> GetAll(string owner, string name, CancellationToken cancellationToken = default) =>
        GetAllCore(owner, name, null, cancellationToken);

    private async ValueTask<List<RepositoryRuleset>> GetAllCore(string owner, string name, HttpClient? client, CancellationToken cancellationToken)
    {
        GitHubRepositoriesRulesetsLog.GetAll(_logger, owner, name, null);

        client ??= await _gitHubHttpClient.Get(cancellationToken).NoSync();
        List<RepositoryRuleset>? rulesets = null;
        var page = 1;
        const int perPage = 100;

        while (true)
        {
            var url = $"repos/{owner}/{name}/rulesets?per_page={perPage}&page={page}";
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken).NoSync();
            response.EnsureSuccessStatusCode();

            List<RepositoryRuleset>? pageOfRulesets = await response.To(RulesetJsonContext.Default.ListRepositoryRuleset, _logger, cancellationToken).NoSync();

            if (pageOfRulesets == null || pageOfRulesets.Count == 0)
                break;

            if (rulesets == null) rulesets = pageOfRulesets;
            else rulesets.AddRange(pageOfRulesets);

            if (pageOfRulesets.Count < perPage)
                break;

            page++;
        }

        return rulesets ?? [];
    }

    public async ValueTask DeleteAll(string owner, string name, CancellationToken cancellationToken = default)
    {
        GitHubRepositoriesRulesetsLog.DeleteAll(_logger, owner, name, null);

        HttpClient client = await _gitHubHttpClient.Get(cancellationToken).NoSync();
        List<RepositoryRuleset> rulesets = await GetAllCore(owner, name, client, cancellationToken).NoSync();

        for (var i = 0; i < rulesets.Count; i++)
        {
            RepositoryRuleset ruleset = rulesets[i];

            if (ruleset.Id is not int rulesetId)
                throw new System.InvalidOperationException("GitHub returned a repository ruleset without an ID.");

            await DeleteCore(client, owner, name, rulesetId, cancellationToken).NoSync();
        }
    }

    public ValueTask Delete(string owner, string name, int rulesetId, CancellationToken cancellationToken = default) =>
        DeleteCore(null, owner, name, rulesetId, cancellationToken);

    private async ValueTask DeleteCore(HttpClient? client, string owner, string name, int rulesetId, CancellationToken cancellationToken)
    {
        GitHubRepositoriesRulesetsLog.Delete(_logger, rulesetId, owner, name, null);

        // Set up the request URL
        var url = $"repos/{owner}/{name}/rulesets/{rulesetId}";

        using var request = new HttpRequestMessage(HttpMethod.Delete, url);

        client ??= await _gitHubHttpClient.Get(cancellationToken).NoSync();

        // Send the request
        using HttpResponseMessage response = await client.SendAsync(request, cancellationToken).NoSync();
        response.EnsureSuccessStatusCode();
    }
}
