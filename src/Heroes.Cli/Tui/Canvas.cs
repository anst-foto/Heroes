using System.Text;

namespace Heroes.Cli.Tui;

/// <summary>Двумерный буфер кадра: символы и ANSI-стили ячеек.</summary>
public sealed class Canvas
{
    private readonly char[,] _chars;
    private readonly AnsiStyle[,] _styles;

    public Canvas(int width, int height)
    {
        if (width < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Ширина не может быть отрицательной.");
        }

        if (height < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Высота не может быть отрицательной.");
        }

        Width = width;
        Height = height;
        _chars = new char[height, width];
        _styles = new AnsiStyle[height, width];
        Clear();
    }

    public int Width { get; }

    public int Height { get; }

    public void Clear()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _chars[y, x] = ' ';
                _styles[y, x] = AnsiStyle.Normal;
            }
        }
    }

    public void Set(int x, int y, char value, AnsiStyle style)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return;
        }

        _chars[y, x] = value;
        _styles[y, x] = style;
    }

    public void Write(int x, int y, string text, AnsiStyle style)
    {
        if (string.IsNullOrEmpty(text) || y < 0 || y >= Height)
        {
            return;
        }

        int column = x;

        foreach (char ch in text)
        {
            if (column >= Width)
            {
                break;
            }

            if (column >= 0)
            {
                _chars[y, column] = ch;
                _styles[y, column] = style;
            }

            column++;
        }
    }

    public char GetChar(int x, int y)
    {
        return x < 0 || x >= Width || y < 0 || y >= Height ? ' ' : _chars[y, x];
    }

    public AnsiStyle GetStyle(int x, int y)
    {
        return x < 0 || x >= Width || y < 0 || y >= Height ? AnsiStyle.Normal : _styles[y, x];
    }

    public void FillRect(int x, int y, int width, int height, char value, AnsiStyle style)
    {
        for (int row = y; row < y + height; row++)
        {
            for (int column = x; column < x + width; column++)
            {
                Set(column, row, value, style);
            }
        }
    }

    public void DrawBox(int x, int y, int width, int height, string? title, AnsiStyle style)
    {
        if (width < 2 || height < 2)
        {
            return;
        }

        for (int column = x + 1; column < x + width - 1; column++)
        {
            Set(column, y, '─', style);
            Set(column, y + height - 1, '─', style);
        }

        for (int row = y + 1; row < y + height - 1; row++)
        {
            Set(x, row, '│', style);
            Set(x + width - 1, row, '│', style);
        }

        Set(x, y, '┌', style);
        Set(x + width - 1, y, '┐', style);
        Set(x, y + height - 1, '└', style);
        Set(x + width - 1, y + height - 1, '┘', style);

        if (!string.IsNullOrEmpty(title) && width >= 6)
        {
            string label = "─ " + title + " ";
            int maxLength = width - 2;

            if (label.Length > maxLength)
            {
                label = label[..maxLength];
            }

            Write(x + 1, y, label, style);
        }
    }

    public string ToPlainText()
    {
        StringBuilder builder = new();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                builder.Append(_chars[y, x]);
            }

            if (y < Height - 1)
            {
                builder.Append('\n');
            }
        }

        return builder.ToString();
    }
}
