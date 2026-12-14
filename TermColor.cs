namespace NullDescent;

public readonly record struct Rgb(byte R, byte G, byte B);

public static class TermColor
{
    public static readonly Rgb Black       = new(10, 10, 14);
    public static readonly Rgb DarkBlue    = new(18, 28, 68);
    public static readonly Rgb DarkGreen   = new(22, 101, 52);
    public static readonly Rgb DarkCyan    = new(14, 116, 144);
    public static readonly Rgb DarkRed     = new(153, 27, 27);
    public static readonly Rgb DarkMagenta = new(107, 33, 168);
    public static readonly Rgb DarkYellow  = new(161, 98, 7);
    public static readonly Rgb Gray        = new(163, 163, 175);
    public static readonly Rgb DarkGray    = new(82, 82, 91);
    public static readonly Rgb Blue        = new(59, 130, 246);
    public static readonly Rgb Green       = new(34, 197, 94);
    public static readonly Rgb Cyan        = new(34, 211, 238);
    public static readonly Rgb Red         = new(239, 68, 68);
    public static readonly Rgb Magenta     = new(192, 132, 252);
    public static readonly Rgb Yellow      = new(250, 204, 21);
    public static readonly Rgb White       = new(244, 244, 246);
    public static readonly Rgb FacingBg    = new(34, 34, 44);

    public static Rgb FromConsoleColor(ConsoleColor c) => c switch
    {
        ConsoleColor.Black       => Black,
        ConsoleColor.DarkBlue    => DarkBlue,
        ConsoleColor.DarkGreen   => DarkGreen,
        ConsoleColor.DarkCyan    => DarkCyan,
        ConsoleColor.DarkRed     => DarkRed,
        ConsoleColor.DarkMagenta => DarkMagenta,
        ConsoleColor.DarkYellow  => DarkYellow,
        ConsoleColor.Gray        => Gray,
        ConsoleColor.DarkGray    => DarkGray,
        ConsoleColor.Blue        => Blue,
        ConsoleColor.Green       => Green,
        ConsoleColor.Cyan        => Cyan,
        ConsoleColor.Red         => Red,
        ConsoleColor.Magenta     => Magenta,
        ConsoleColor.Yellow      => Yellow,
        ConsoleColor.White       => White,
        _                        => Gray
    };

    public static string Fg(Rgb c) => $"\x1b[38;2;{c.R};{c.G};{c.B}m";
    public static string Bg(Rgb c) => $"\x1b[48;2;{c.R};{c.G};{c.B}m";
    public static string Pair(Rgb fg, Rgb bg) => $"\x1b[38;2;{fg.R};{fg.G};{fg.B};48;2;{bg.R};{bg.G};{bg.B}m";
    public const string Reset = "\x1b[0m";

    public static void SetFg(Rgb c) => Console.Write(Fg(c));
    public static void SetBg(Rgb c) => Console.Write(Bg(c));
    public static void SetPair(Rgb fg, Rgb bg) => Console.Write(Pair(fg, bg));
    public static void ResetAll() => Console.Write(Reset);

    /// <summary>
    /// Czyści ekran i wypełnia go stałym czarnym tłem TrueColor (ignorując motyw terminala).
    /// </summary>
    public static void ClearScreen()
    {
        Console.Write($"{Bg(Black)}{Fg(White)}\x1b[2J\x1b[H");
    }
}