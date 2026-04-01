namespace Net10.BlazorServer.Grpc.IssueBoard.Helpers;

public static class IssueStatusHelper
{
    public static string GetDisplayName(int status) => status switch
    {
        0 => "未着手",
        1 => "着手中",
        2 => "解決失敗",
        3 => "課題確認不能",
        4 => "解決済み",
        _ => "不明"
    };

    public static IReadOnlyList<(int Value, string DisplayName)> GetAll() =>
    [
        (0, "未着手"),
        (1, "着手中"),
        (2, "解決失敗"),
        (3, "課題確認不能"),
        (4, "解決済み"),
    ];
}
