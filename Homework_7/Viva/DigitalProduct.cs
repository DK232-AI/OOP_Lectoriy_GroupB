using System;

namespace Marketplace.Domain;

public class DigitalProduct : Product
{
    private int fileSizeMb;

    public string DownloadUrl { get; init; } = string.Empty;

    public int FileSizeMb
    {
        get => fileSizeMb;
        init
        {
            EnsureFileSize(value);
            fileSizeMb = value;
        }
    }

    public override string GetInfo() => base.GetInfo() + $", размер файла: {FileSizeMb} МБ";

    private static void EnsureFileSize(int fileSizeMb)
    {
        if (fileSizeMb <= 0)
            throw new ArgumentOutOfRangeException(nameof(fileSizeMb), "Размер файла должен быть больше нуля.");
    }
}
