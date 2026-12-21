using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;

namespace Soenneker.GitHub.Repositories.Rulesets.Tests;

public sealed class PaginationTests
{
    [Test]
    public async Task DeleteAllUsesOneClientAndPreservesOrder()
    {
        using var handler = new PageHandler("""[{"id":1},{"id":2}]""");
        using var http = new HttpClient(handler) { BaseAddress = new Uri("https://github.test/") };
        using var provider = new PageClient(http);
        var util = new GitHubRepositoriesRulesetsUtil(NullLogger<GitHubRepositoriesRulesetsUtil>.Instance, provider);
        await util.DeleteAll("owner", "repo");
        if (provider.Gets != 1 || handler.Requests != 3 || handler.Deletes != 2)
            throw new InvalidOperationException("Unexpected client, page or deletion count.");
    }
}
