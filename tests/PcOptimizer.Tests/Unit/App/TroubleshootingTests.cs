/**
 * @file    : TroubleshootingTests.cs
 * @author  : ForUltraplayer
 * @brief   : 문제 해결 도구함의 임베드 카탈로그 검증(링크·명령·내장 도구 참조), 파서 거절, 명령 시작 정보(셸 없음·System32·환경 정리), 서비스 대역 흐름, 화면 모델 회귀
 */
using System.Diagnostics;
using System.IO;
using PcOptimizer.App.ViewModels;
using PcOptimizer.Core.Actions;
using PcOptimizer.Core.Drivers;
using PcOptimizer.Core.Troubleshooting;
using PcOptimizer.Probes.Drivers;
using PcOptimizer.Probes.Troubleshooting;
using PcOptimizer.Tests.Unit.App.Fakes;

namespace PcOptimizer.Tests.Unit.App;

/// <summary>실제 명령·WMI·프로세스는 실행하지 않습니다.</summary>
public sealed class TroubleshootingTests
{
    private static readonly VendorLinkCatalog Links = VendorLinkCatalogLoader.LoadEmbedded().Catalog!;
    private static readonly TroubleshootingCatalog Catalog = TroubleshootingCatalogLoader.LoadEmbedded(Links).Catalog!;

    /// <summary>임베드 카탈로그는 공식 링크 표와 닫힌 명령·내장 도구 목록에 대해 전부 검증을 통과합니다.</summary>
    [Fact]
    public void EmbeddedCatalogIsValidAgainstLinksAndCommands()
    {
        var result = TroubleshootingCatalogLoader.LoadEmbedded(Links);
        Assert.Empty(result.Errors); Assert.NotNull(result.Catalog);
        Assert.True(Catalog.Tools.Count >= 25); Assert.Equal(8, Catalog.Symptoms.Count);
        foreach (var tool in Catalog.Tools)
        {
            switch (tool.Mode)
            {
                case ToolMode.DirectCommand: Assert.True(RepairCommandCatalog.IsKnown(tool.Command)); break;
                case ToolMode.BuiltInTool: Assert.NotNull(BuiltInToolCatalog.Find(tool.OpenTarget)); break;
                default: Assert.Contains(Links.Entries, e => e.Id == tool.LinkId && Links.IsAllowedLink(e.Url)); break;
            }
            Assert.NotEmpty(tool.Steps);
            if (tool.Safety == PcOptimizer.Core.Models.SafetyLevel.Irreversible) { Assert.NotNull(tool.Warning); }
        }
        foreach (var step in Catalog.Symptoms.SelectMany(s => s.Steps)) { Assert.NotNull(Catalog.FindTool(step.ToolId)); }
    }

    /// <summary>공식 링크 표가 없으면 외부 도구 참조가 모두 오류가 되어 카탈로그를 쓰지 않습니다(부분 적용 없음).</summary>
    [Fact]
    public void MissingLinkTableRejectsWholeCatalog()
    {
        var result = TroubleshootingCatalogLoader.LoadEmbedded(null);
        Assert.Null(result.Catalog); Assert.Contains(result.Errors, e => e.EndsWith(".linkId:unknown", StringComparison.Ordinal));
    }

    /// <summary>알 수 없는 명령·내장 도구·증상 단계의 도구 참조를 거절합니다.</summary>
    [Theory]
    [InlineData("\"mode\": \"direct\", \"command\": \"format-c\"", ".command:unknown")]
    [InlineData("\"mode\": \"builtin\", \"openTarget\": \"regedit\"", ".openTarget:unknown")]
    [InlineData("\"mode\": \"external\", \"linkId\": \"not-in-table\"", ".linkId:unknown")]
    [InlineData("\"mode\": \"direct\", \"command\": \"flushdns\", \"linkId\": \"rufus\"", ":referenceCount")]
    public void ParserRejectsUnknownReferences(string modeFragment, string expectedError)
    {
        var json = "{\"schemaVersion\":1,\"tools\":[{\"id\":\"t\",\"category\":\"c\",\"name\":\"n\",\"when\":\"w\",\"what\":\"w\",\"caution\":\"c\"," + modeFragment
            + ",\"safety\":\"safe\",\"steps\":[\"s\"],\"rebootRequired\":false}],\"symptoms\":[{\"id\":\"s\",\"title\":\"t\",\"summary\":\"s\",\"steps\":[{\"tool\":\"t\",\"note\":\"n\"}]}]}";
        var result = TroubleshootingCatalogParser.Parse(json, id => id == "rufus");
        Assert.Null(result.Catalog); Assert.Contains(result.Errors, e => e.EndsWith(expectedError, StringComparison.Ordinal));
        var dangling = json.Replace("\"tool\":\"t\"", "\"tool\":\"missing\"", StringComparison.Ordinal).Replace("\"command\": \"format-c\"", "\"command\": \"flushdns\"", StringComparison.Ordinal);
        Assert.Contains(TroubleshootingCatalogParser.Parse(dangling, _ => true).Errors, e => e.EndsWith(".tool:unknown", StringComparison.Ordinal) || e.EndsWith(":referenceCount", StringComparison.Ordinal) || e.EndsWith(":unknown", StringComparison.Ordinal));
    }

    /// <summary>직접 실행 명령은 System32 절대 경로·고정 인자·셸 없음·System32 작업 폴더이며 주입 가능 환경 변수를 지웁니다.</summary>
    [Fact]
    public void StartInfoIsFixedAndShellFree()
    {
        var runner = new RepairCommandRunner(null, @"C:\Windows\System32", "C:");
        Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS", "x");
        try
        {
            foreach (var command in RepairCommandCatalog.Commands)
            {
                var start = runner.CreateStartInfo(command, command.RequiresSource ? @"WIM:E:\sources\install.wim:1" : null);
                Assert.DoesNotContain(start.ArgumentList, a => a.Contains(RepairCommandCatalog.SOURCE_TOKEN, StringComparison.Ordinal));
                if (command.RequiresSource) { Assert.Contains(@"/Source:WIM:E:\sources\install.wim:1", start.ArgumentList); Assert.Contains("/LimitAccess", start.ArgumentList); Assert.Throws<ArgumentException>(() => runner.CreateStartInfo(command)); }
                Assert.Equal(Path.Combine(@"C:\Windows\System32", command.Executable), start.FileName);
                Assert.False(start.UseShellExecute); Assert.True(start.RedirectStandardOutput); Assert.Equal(@"C:\Windows\System32", start.WorkingDirectory);
                Assert.DoesNotContain(RepairCommandCatalog.SYSTEM_DRIVE_TOKEN, start.ArgumentList);
                Assert.False(start.Environment.ContainsKey("DOTNET_STARTUP_HOOKS"));
            }
            var chk = runner.CreateStartInfo(RepairCommandCatalog.Find(RepairCommandCatalog.CHKDSK_SCHEDULE)!);
            Assert.Equal(["dirty", "set", "C:"], chk.ArgumentList); Assert.EndsWith("fsutil.exe", chk.FileName, StringComparison.OrdinalIgnoreCase);
        }
        finally { Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS", null); }
    }

    /// <summary>이 PC의 System32에 모든 직접 실행·내장 도구 실행 파일이 있습니다.</summary>
    [Fact]
    public void CatalogExecutablesExistOnThisWindows()
    {
        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        foreach (var command in RepairCommandCatalog.Commands) { Assert.True(File.Exists(Path.Combine(system, command.Executable)), command.Executable); }
        foreach (var tool in BuiltInToolCatalog.Tools.Where(t => t.Executable is not null)) { Assert.True(File.Exists(Path.Combine(system, tool.Executable!)), tool.Executable); }
    }

    /// <summary>복원 지점 결과 코드를 구분하고, 내장 도구는 고정 인자로 열며, 알 수 없는 ID는 거절합니다. 검사 중이면 Busy입니다.</summary>
    [Fact]
    public async Task ServiceMapsRestorePointCodesAndOpensBuiltInsWithFixedArguments()
    {
        var operations = new OperationCoordinator();
        ProcessStartInfo? captured = null;
        var service = new TroubleshootingService(operations, null, new RepairCommandRunner(null, @"C:\Windows\System32", "C:"), () => TroubleshootingService.RESTORE_SERVICE_DISABLED,
            start => { captured = start; return true; }, Environment.GetFolderPath(Environment.SpecialFolder.System));
        var lines = new List<string>();
        var result = await service.RunAsync(RepairCommandCatalog.RESTORE_POINT, new SynchronousProgress(lines), default);
        Assert.Equal(TroubleshootingService.CODE_PROTECTION_DISABLED, result.Code); Assert.Contains(lines, l => l.Contains("시스템 보호"));
        Assert.Equal("Unsupported", (await service.RunAsync("rm-rf", null, default)).Code);
        Assert.True(service.OpenBuiltIn(BuiltInToolCatalog.EVENT_VIEWER, _ => false));
        Assert.Equal(["eventvwr.msc"], captured!.ArgumentList); Assert.False(captured.UseShellExecute); Assert.EndsWith("mmc.exe", captured.FileName, StringComparison.OrdinalIgnoreCase);
        var settingsOpened = false;
        Assert.True(service.OpenBuiltIn(BuiltInToolCatalog.NETWORK_TROUBLESHOOTER, uri => { settingsOpened = uri == BuiltInToolCatalog.TROUBLESHOOT_SETTINGS_URI; return true; }));
        Assert.True(settingsOpened); Assert.False(service.OpenBuiltIn("regedit", _ => true));
        using (operations.TryAcquire(OperationKind.Scan)) { Assert.Equal(RepairCommandRunner.CODE_BUSY, (await service.RunAsync(RepairCommandCatalog.FLUSH_DNS, null, default)).Code); }
    }

    /// <summary>증상 선택은 권장 순서 카드를 만들고, 외부 도구는 공식 URL만 열며, 내장 도구는 서비스로 엽니다.</summary>
    [Fact]
    public async Task ViewModelBuildsCardsAndRoutesActions()
    {
        var opened = new List<string>(); ProcessStartInfo? started = null;
        var service = new TroubleshootingService(new OperationCoordinator(), null, new RepairCommandRunner(null, @"C:\Windows\System32", "C:"), () => 0, s => { started = s; return true; }, Environment.GetFolderPath(Environment.SpecialFolder.System));
        using var vm = new TroubleshootingViewModel(Catalog, service, new ImmediateUiDispatcher(), url => { opened.Add(url); return true; }, _ => true, Links);
        Assert.Equal("slow", vm.SelectedSymptom!.Id); Assert.True(vm.Cards.Count >= 3); Assert.Equal("1단계", vm.Cards[0].OrderText);
        vm.SelectSymptomCommand.Execute(vm.Symptoms.Single(s => s.Id == "storage"));
        var external = vm.Cards.First(c => c.Tool.Mode == ToolMode.ExternalGuide);
        await external.ActCommand.ExecuteAsync(null);
        Assert.Single(opened); Assert.True(Links.IsAllowedLink(opened[0])); Assert.Contains("공식 사이트", vm.Status);
        var builtin = vm.Cards.First(c => c.Tool.Mode == ToolMode.BuiltInTool);
        await builtin.ActCommand.ExecuteAsync(null);
        Assert.NotNull(started); Assert.Contains("열었어요", vm.Status);
        vm.SelectSymptomCommand.Execute(vm.Symptoms.Single(s => s.Id == TroubleshootingViewModel.ALL_TOOLS_ID));
        Assert.Equal(Catalog.Tools.Count, vm.Cards.Count); Assert.All(vm.Cards, c => Assert.Equal(c.Tool.Category, c.OrderText));
        var card = vm.Cards[0]; Assert.False(card.ShowSteps); card.ToggleStepsCommand.Execute(null); Assert.True(card.ShowSteps); Assert.StartsWith("1. ", card.Steps[0]);
    }

    /// <summary>주의 수준이거나 재부팅이 필요한 직접 실행 명령은 확인 창에서 승인해야 실행하고, 안전한 명령은 묻지 않습니다. 확인 창이 없으면 실행하지 않습니다.</summary>
    [Fact]
    public async Task CautionOrRebootCommandsRequireConfirmation()
    {
        // 없는 System32 경로라 승인해도 실제 명령은 시작되지 않고 ExecutableMissing으로 끝난다.
        var missingSystem = Path.Combine(Path.GetTempPath(), "pco-missing-system32-" + Guid.NewGuid().ToString("N"));
        TroubleshootingService Service() => new(new OperationCoordinator(), null, new RepairCommandRunner(null, missingSystem, "C:"),
            () => throw new InvalidOperationException("Unexpected restore point"), _ => throw new InvalidOperationException("Unexpected process"), missingSystem);
        var prompts = new List<string>(); var answer = false;
        using var vm = new TroubleshootingViewModel(Catalog, Service(), new ImmediateUiDispatcher(), _ => true, _ => true, Links, confirm: text => { prompts.Add(text); return answer; });
        vm.SelectSymptomCommand.Execute(vm.Symptoms.Single(s => s.Id == TroubleshootingViewModel.ALL_TOOLS_ID));
        ToolCardViewModel Card(string command) => vm.Cards.Single(c => c.Tool.Command == command);
        foreach (var (command, reboot) in new[] { (RepairCommandCatalog.WINSOCK_RESET, true), (RepairCommandCatalog.CHKDSK_SCHEDULE, true), (RepairCommandCatalog.SFC_SCANNOW, false), (RepairCommandCatalog.DISM_RESTORE_HEALTH, false) })
        {
            prompts.Clear();
            await Card(command).ActCommand.ExecuteAsync(null);
            var prompt = Assert.Single(prompts);
            Assert.Contains(Card(command).Tool.Caution, prompt); Assert.EndsWith("실행할까요?", prompt);
            Assert.Equal(reboot, prompt.Contains("다시 시작", StringComparison.Ordinal));
            Assert.Contains("실행하지 않았어요", vm.Status); Assert.Null(vm.ResultText); Assert.False(vm.IsRunning);
        }
        answer = true; prompts.Clear();
        await Card(RepairCommandCatalog.WINSOCK_RESET).ActCommand.ExecuteAsync(null);
        Assert.Single(prompts); Assert.Contains("해당 명령이 없어요", vm.ResultText);
        prompts.Clear();
        await Card(RepairCommandCatalog.FLUSH_DNS).ActCommand.ExecuteAsync(null);
        Assert.Empty(prompts); Assert.Contains("해당 명령이 없어요", vm.ResultText);
        using var withoutConfirm = new TroubleshootingViewModel(Catalog, Service(), new ImmediateUiDispatcher(), _ => true, _ => true, Links);
        withoutConfirm.SelectSymptomCommand.Execute(withoutConfirm.Symptoms.Single(s => s.Id == TroubleshootingViewModel.ALL_TOOLS_ID));
        await withoutConfirm.Cards.Single(c => c.Tool.Command == RepairCommandCatalog.WINSOCK_RESET).ActCommand.ExecuteAsync(null);
        Assert.Contains("실행하지 않았어요", withoutConfirm.Status); Assert.Null(withoutConfirm.ResultText);
    }

    /// <summary>설치 미디어 폴더는 sources\install.wim(esd)이 있을 때만 /Source 값으로 바뀌고, 상대 경로·UNC·와일드카드는 거절합니다.</summary>
    [Theory]
    [InlineData(@"E:\", @"E:\sources\install.wim", @"WIM:E:\sources\install.wim:1")]
    [InlineData(@"E:\sources", @"E:\sources\install.esd", @"ESD:E:\sources\install.esd:1")]
    [InlineData(@"D:\Win11", @"D:\Win11\sources\install.esd", @"ESD:D:\Win11\sources\install.esd:1")]
    public void InstallMediaResolvesImageFile(string folder, string existing, string expected)
    {
        Assert.True(InstallMediaSource.TryResolve(folder, path => path.Equals(existing, StringComparison.OrdinalIgnoreCase), out var source));
        Assert.Equal(expected, source);
        Assert.False(InstallMediaSource.TryResolve(folder, _ => false, out _));
        Assert.False(InstallMediaSource.TryResolve(@"\server\share", _ => true, out _));
        Assert.False(InstallMediaSource.TryResolve("sources", _ => true, out _));
        Assert.False(InstallMediaSource.TryResolve(@"E:*b", _ => true, out _));
    }

    /// <summary>원본이 필요한 명령은 폴더 없이는 실행하지 않고, 잘못된 폴더는 SourceInvalid로 거절합니다.</summary>
    [Fact]
    public async Task SourceCommandRefusesWithoutValidFolder()
    {
        var service = new TroubleshootingService(new OperationCoordinator(), null, new RepairCommandRunner(null, @"C:\Windows\System32", "C:"), () => 0, _ => true, Environment.GetFolderPath(Environment.SpecialFolder.System));
        Assert.Equal(TroubleshootingService.CODE_SOURCE_INVALID, (await service.RunAsync(RepairCommandCatalog.DISM_RESTORE_HEALTH_SOURCE, null, default, null)).Code);
        Assert.Equal(TroubleshootingService.CODE_SOURCE_INVALID, (await service.RunAsync(RepairCommandCatalog.DISM_RESTORE_HEALTH_SOURCE, null, default, Path.GetTempPath())).Code);
        var runner = new RepairCommandRunner(null, @"C:\Windows\System32", "C:");
        Assert.Equal(RepairCommandRunner.CODE_SOURCE_REQUIRED, (await runner.RunAsync(RepairCommandCatalog.Find(RepairCommandCatalog.DISM_RESTORE_HEALTH_SOURCE)!, null, default)).Code);
    }

    /// <summary>알려진 DISM 종료 코드는 한국어 안내로 바뀌고, 유틸리티 탭은 외부 도구만 분류별로 묶습니다.</summary>
    [Fact]
    public void ExitCodesAreExplainedAndUtilityGroupsHoldExternalToolsOnly()
    {
        Assert.Contains("0x800f0915", TroubleshootingViewModel.ExplainExitCode(unchecked((int)0x800F0915)));
        Assert.Contains("설치 미디어", TroubleshootingViewModel.ExplainExitCode(unchecked((int)0x800F0954)));
        Assert.Null(TroubleshootingViewModel.ExplainExitCode(1));
        var service = new TroubleshootingService(new OperationCoordinator(), null, new RepairCommandRunner(null, @"C:\Windows\System32", "C:"), () => 0, _ => true, Environment.GetFolderPath(Environment.SpecialFolder.System));
        using var vm = new TroubleshootingViewModel(Catalog, service, new ImmediateUiDispatcher(), _ => true, _ => true, Links);
        Assert.True(vm.UtilityGroups.Count >= 5);
        Assert.All(vm.UtilityGroups.SelectMany(g => g.Cards), c => Assert.Equal(ToolMode.ExternalGuide, c.Tool.Mode));
        Assert.Equal(Catalog.Tools.Count(t => t.Mode == ToolMode.ExternalGuide), vm.UtilityGroups.Sum(g => g.Cards.Count));
        var sourceCard = vm.Symptoms.Select(sym => { vm.SelectSymptomCommand.Execute(sym); return vm.Cards.FirstOrDefault(c => c.Tool.Command == RepairCommandCatalog.DISM_RESTORE_HEALTH_SOURCE); }).First(c => c is not null)!;
        Assert.True(sourceCard.NeedsSourceFolder); Assert.Contains("설치 미디어", sourceCard.ActionText);
    }

    /// <summary>Rufus 카드는 공식 사이트 버튼과 별도로 홍차의 꿈 블로그 보조 버튼을 두며, 둘 다 허용 목록 URL만 엽니다.</summary>
    [Fact]
    public void RufusCardHasKoreanGuideExtraLink()
    {
        var opened = new List<string>();
        var service = new TroubleshootingService(new OperationCoordinator(), null, new RepairCommandRunner(null, @"C:\Windows\System32", "C:"), () => 0, _ => true, Environment.GetFolderPath(Environment.SpecialFolder.System));
        using var vm = new TroubleshootingViewModel(Catalog, service, new ImmediateUiDispatcher(), url => { opened.Add(url); return true; }, _ => true, Links);
        var rufus = vm.UtilityGroups.SelectMany(g => g.Cards).Single(c => c.Tool.Id == "rufus");
        Assert.True(rufus.HasExtraLinks); var extra = Assert.Single(rufus.ExtraLinks); Assert.Contains("홍차의 꿈", extra.Label);
        extra.OpenCommand.Execute(null);
        Assert.Equal("https://jsb000.tistory.com/search/rufus", Assert.Single(opened)); Assert.True(Links.IsAllowedLink(opened[0])); Assert.Contains("홍차의 꿈", vm.Status);
        Assert.All(Catalog.Tools.SelectMany(t => t.ExtraLinks), l => Assert.Contains(Links.Entries, e => e.Id == l.LinkId));
    }

    /// <summary>글에서 소개한 도구와 대안은 중복 없이 유틸리티 탭에 나타나고 실제 카드 명령은 허용된 배포 페이지로 연결됩니다.</summary>
    [Fact]
    public async Task ArticleUtilitiesAreUniqueAndOpenRegisteredDownloadPages()
    {
        string[] ids = ["bandizip", "7-zip", "everything", "wiztree", "windirstat", "sharex", "picpick", "obs-studio", "vlc", "potplayer",
            "gimp", "paint-net", "xnconvert", "photocraft", "photon-studio", "powertoys", "hwinfo64", "crystaldiskinfo", "libreoffice", "notepad-plus-plus", "ditto"];
        var opened = new List<string>();
        var service = new TroubleshootingService(new OperationCoordinator(), null, new RepairCommandRunner(null, @"C:\Windows\System32", "C:"),
            () => throw new InvalidOperationException("Unexpected repair"), _ => throw new InvalidOperationException("Unexpected process"), @"C:\Windows\System32");
        using var vm = new TroubleshootingViewModel(Catalog, service, new ImmediateUiDispatcher(), url => { opened.Add(url); return true; },
            _ => throw new InvalidOperationException("Unexpected settings"), Links);
        var cards = vm.UtilityGroups.SelectMany(g => g.Cards).ToList();
        foreach (var id in ids)
        {
            var card = Assert.Single(cards, c => c.Tool.Id == id);
            Assert.Equal(ToolMode.ExternalGuide, card.Tool.Mode);
            Assert.False(card.Tool.RebootRequired);
            var link = Assert.Single(Links.Entries, l => l.Id == card.Tool.LinkId);
            var count = opened.Count;
            await card.ActCommand.ExecuteAsync(null);
            Assert.Equal(count + 1, opened.Count);
            Assert.Equal(link.Url, opened[^1]);
            Assert.True(Links.IsAllowedLink(opened[^1]));
        }
        Assert.Equal(ids.Length, opened.Distinct(StringComparer.Ordinal).Count());
    }

    private sealed class SynchronousProgress(List<string> lines) : IProgress<string>
    {
        public void Report(string value) => lines.Add(value);
    }
}
