using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Godot;
public class FontUtil {
    public static int TILEMAP_WIDTH {get => 13;}
    public static int TILEMAP_HEIGHT {get => 7;}
    public static char FORMAT_CHAR = '§';
    public static string TILEMAP_REF {get => (
        "ABCDEFGHIJM"+
        "NOPQRSTUVWXYZ"+
        "abcdefghijklm"+
        "nopqrstuvwxyz"+
        "0123456789+-="+
        "()[]{}<>/*:#%"+
        "!?.,'\"@&$`~^\\"+
        "|;           "
    ).Replace("\n", ""); }
    public static string WrapText(string input, int maxWidth, bool wrapWithEllipsis = false)
    {
        var lines = input.Split(["\r\n", "\n"], StringSplitOptions.None);
        var result = new StringBuilder();

        foreach (var line in lines)
        {
            result.Append(WrapLine(line, maxWidth, wrapWithEllipsis));
            result.Append(System.Environment.NewLine);
        }

        return result.ToString().TrimEnd();
    }

private static string WrapLine(string line, int maxWidth, bool wrapWithEllipsis)
    {
        var sb = new StringBuilder();
        int visibleCount = 0;
        int lastVisibleIndex = -1;

        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '§' && i + 1 < line.Length)
            {
                sb.Append(line[i]);     // §
                sb.Append(line[i + 1]); // formatting character
                i++;
                continue;
            }

            if (visibleCount < maxWidth || maxWidth <= -1)
            {
                sb.Append(line[i]);
                lastVisibleIndex = sb.Length - 1;
                visibleCount++;
            }
            else
            {
                if (wrapWithEllipsis) {
                    if (lastVisibleIndex >= 0) sb[lastVisibleIndex] = '…';
                }
                else
                {
                    sb.Append(System.Environment.NewLine);
                    sb.Append(line[i]);
                    visibleCount = 1;
                    lastVisibleIndex = sb.Length - 1;
                }
            }
        }

        return sb.ToString();
    }
    
    public static int GetLastLineLength(string input) {
        string[] lines = input.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        return lines[lines.Length - 1].Length;
    }
    public static int GetLongestLineLength(string input) {
        if (string.IsNullOrEmpty(input)) return 0;

        string[] lines = input.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        int maxLength = 0;

        foreach (string line in lines) {
            if (line.Length > maxLength) maxLength = line.Length;
        }

        return maxLength;
    }

    public static string ReplaceEscapedUnicode(string input) {
        return Regex.Replace(input, @"\\u([0-9A-Fa-f]{4})", match =>
        {
            string hex = match.Groups[1].Value;
            int codePoint = Convert.ToInt32(hex, 16);
            return char.ConvertFromUtf32(codePoint);
        });
    }

    public static Vector2I getTextCoord(char character) {
        int index = TILEMAP_REF.IndexOf(character);
        if (index == -1) {
            throw new ArgumentException($"Character '{character}' not found in TILEMAP_REF.");
        }

        int x = index % TILEMAP_WIDTH;
        int y = index / TILEMAP_WIDTH;
        return new Vector2I(x, y);
    }
    public static char GetCharacterAtCoord(Vector2I tMapCoord) {
        if (tMapCoord.X < 0 || tMapCoord.X >= TILEMAP_WIDTH || tMapCoord.Y < 0 || tMapCoord.Y >= TILEMAP_HEIGHT) {
            throw new ArgumentOutOfRangeException($"Coordinate {tMapCoord} is out of bounds.");
        }

        int index = tMapCoord.Y * TILEMAP_WIDTH + tMapCoord.X;
        if (index >= TILEMAP_REF.Length) {
            throw new ArgumentOutOfRangeException($"Index {index} exceeds TILEMAP_REF length.");
        }

        return TILEMAP_REF[index];
    }

}