using System.Text;

namespace Sdn.Shared;

public static class MatrixTextFormatter
{
    public static string Render(int n, Func<int, int, string> cell, int columnWidth = 14)
    {
        var sb = new StringBuilder();
        sb.Append(new string(' ', 5));
        for (var j = 1; j <= n; j++)
        {
            sb.Append(j.ToString().PadLeft(columnWidth));
        }
        sb.AppendLine();

        for (var i = 1; i <= n; i++)
        {
            sb.Append(i.ToString().PadLeft(4)).Append(' ');
            for (var j = 1; j <= n; j++)
            {
                sb.Append((i == j ? "—" : cell(i, j)).PadLeft(columnWidth));
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }
}
