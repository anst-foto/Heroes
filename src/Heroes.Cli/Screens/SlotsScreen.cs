using Heroes.Cli.Tui;
using Heroes.Core.Models;
using Heroes.Core.Saving;

namespace Heroes.Cli.Screens;

public enum SlotScreenMode
{
    Save,
    Load
}

/// <summary>Экран списка слотов: сохранение в ручные слоты или загрузка автослотов и ручных слотов.</summary>
public static class SlotsScreen
{
    private const int ItemHeight = 3;

    public static Canvas Render(
        int width,
        int height,
        SlotScreenMode mode,
        IReadOnlyList<SlotInfo> slots,
        int selectedIndex)
    {
        ArgumentNullException.ThrowIfNull(slots);

        Canvas canvas = new(width, height);
        string title = mode == SlotScreenMode.Save ? "СОХРАНИТЬ В СЛОТ" : "ЗАГРУЗИТЬ СОХРАНЕНИЕ";
        ScreenLayout.WriteCentered(canvas, 1, title, AnsiStyle.Accent);

        if (mode == SlotScreenMode.Load)
        {
            ScreenLayout.WriteCentered(canvas, 2, "Автослоты доступны только для чтения", AnsiStyle.Muted);
        }

        int blockWidth = Math.Min(76, Math.Max(40, width - 8));
        int x = Math.Max(2, (width - blockWidth) / 2);
        int startY = 4;

        for (int i = 0; i < slots.Count; i++)
        {
            int y = startY + i * ItemHeight;

            if (y + 1 >= height - 1)
            {
                break;
            }

            SlotInfo info = slots[i];
            bool selectable = mode == SlotScreenMode.Save || info.HasData;
            bool selected = i == selectedIndex && selectable;
            AnsiStyle style = selected ? AnsiStyle.Selected : selectable ? AnsiStyle.Normal : AnsiStyle.Muted;
            string titleLine = $"{(selected ? "▸ " : "  ")}{i + 1}. {SlotTitle(info.Slot)}";
            string metadata = "     " + ScreenLayout.Fit(SlotMetadata(info, mode), Math.Max(1, blockWidth - 5));

            canvas.Write(x, y, ScreenLayout.Fit(titleLine, blockWidth), style);
            canvas.Write(x, y + 1, metadata, style);
        }

        string hint = mode == SlotScreenMode.Save
            ? "↑/↓ — выбор   Enter — сохранить   1–3 — быстрый выбор   Esc — назад"
            : "↑/↓ — выбор   Enter — загрузить   1–5 — быстрый выбор   Esc — назад";
        ScreenLayout.WriteHint(canvas, hint);

        return canvas;
    }

    public static string SlotTitle(SaveSlot slot)
    {
        return slot switch
        {
            SaveSlot.AutoPreBattle => "Автослот «до боя»",
            SaveSlot.AutoPostBattle => "Автослот «после боя»",
            SaveSlot.Manual1 => "Слот 1",
            SaveSlot.Manual2 => "Слот 2",
            SaveSlot.Manual3 => "Слот 3",
            _ => "Слот"
        };
    }

    private static string SlotMetadata(SlotInfo info, SlotScreenMode mode)
    {
        if (info.Error is not null)
        {
            return mode == SlotScreenMode.Save
                ? $"Занято (повреждено: {info.Error})"
                : $"Недоступно: {info.Error}";
        }

        if (info.Data is null)
        {
            return "Пусто";
        }

        RunSaveData run = info.Data.Run;
        string className = HeroClassCatalog.GetName(run.ClassId);
        string savedAt = info.Data.SavedAtUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

        return $"{className}, ур. {run.Level} · волна {run.Wave} · {savedAt}";
    }
}
