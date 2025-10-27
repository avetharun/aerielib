using System;
using System.Linq;
using Godot;
using Godot.Collections;
[Tool]
[GlobalClass]
[GodotClassName("FontTexture")]
public partial class FontTexture : Resource {
    [Export] public Texture2D Texture;
    [Export(PropertyHint.MultilineText)] public string Glyphs =  (
        "ABCDEFGHIJKLM"+
        "NOPQRSTUVWXYZ"+
        "abcdefghijklm"+
        "nopqrstuvwxyz"+
        "0123456789+-="+
        "()[]{}<>/*:#%"+
        "!?.,'\"@&$`~^\\"+
        "|;_…¥¤"
    ).Replace("\n", "");
    [Export] public Dictionary<string, string> Replacements = [];
    [Export] public Dictionary<string, Color> Colours = new Dictionary<string, Color>();

    [Export] public int charsPerLine = 12;
    [Export] public int FontCharWidth = 16;
    [Export] public int FontCharHeight = 16;
    public int getTextWidth(String text) {
        return FontUtil.GetLongestLineLength(text) * FontCharWidth;
    }
    public Vector2I getTextCoord(char character) {
        int index = Glyphs.Replace("\n", " ".Repeat(charsPerLine)).IndexOf(character);
        if (index == -1) {
            throw new ArgumentException($"Character '{character}' not found in TILEMAP_REF.");
        }

        int x = index % (charsPerLine);
        int y = index / (charsPerLine);
        return new Vector2I(x, y);
    }
    public char GetCharacterAtCoord(Vector2I tMapCoord) {
        if (tMapCoord.X < 0 || tMapCoord.X >= (charsPerLine + 1) || tMapCoord.Y < 0 || tMapCoord.Y >= (charsPerLine + 1)) {
            throw new ArgumentOutOfRangeException($"Coordinate {tMapCoord} is out of bounds.");
        }

        int index = tMapCoord.Y * (charsPerLine + 1) + tMapCoord.X;
        if (index >= Glyphs.Length) {
            throw new ArgumentOutOfRangeException($"Index {index} exceeds TILEMAP_REF length.");
        }

        return Glyphs.Replace("\n", "")[index];
    }
    public char GetRandomChar() {
        return Glyphs[GD.RandRange(0, Glyphs.Length-1)];
    }
    public char GetRandomAlphaChar() {
        return Glyphs.Where(c=>c.ToString().Match("^[a-zA-Z]")).ToArray()[GD.RandRange(0, Glyphs.Length-1)];
    }

}