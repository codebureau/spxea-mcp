using System.ComponentModel;
using ModelContextProtocol.Server;
using SpxEaMcp.Backends;
using SpxEaMcp.Models;

namespace SpxEaMcp.Tools;

[McpServerToolType]
public sealed class EnquiryTools(IEaRepository repository)
{
    [McpServerTool(Name = "get_root_packages")]
    [Description("Returns the EA model's root (top-level) packages.")]
    public async Task<IReadOnlyList<PackageInfo>> GetRootPackagesAsync(CancellationToken cancellationToken)
        => await repository.GetRootPackagesAsync(cancellationToken);
}
