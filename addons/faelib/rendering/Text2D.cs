using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Godot;
using Godot.Collections;
[Tool]
[GlobalClass]
[GodotClassName("Text2D")]
public partial class Text2D : Node2D {
    [Export(PropertyHint.MultilineText)] public string Text;
    [Export] public float ShadowOpacity = 0.25f;
    [Export] public bool ConstantlyRedraw = false;
    [Export] public float ShakingSpeed;
    [Export] public float ShakingOffset;
    [Export] public float FlashDuration = 0.5f;
    [Export] public bool CenterText = false;
    [Export] public bool DisplayBounds = false;
    [Export] public int CharsToDraw = -1;
    [Export] public int MaxWidth = -1;
    [Export] public bool WrapWithElipsis = true;
    double shake = 0f;
    long milliseconds;
    public override void _Process(double delta) {
        base._Process(delta);
        CurrentLine = 0;
        QueueRedraw();
        flashDurationLeft-= (float)delta;
        if (flashDurationLeft <= 0) {
            flashOn = !flashOn;
            flashDurationLeft = FlashDuration;
        }
    }

    float flashDurationLeft = 0;
    bool flashOn = true;
    public int totalChars = 0;
    [Export] public int MaxLines = -1;
    [Export] public FontTexture font;
    public float Width = 0;
    public float Height = 0;
    public Vector2 Size => new(Width,Height);    
    public string GetWrappedText() => FontUtil.WrapText(Text, MaxWidth, WrapWithElipsis);
    public string[] GetSplitWrappedText() {
        string[] lines = [];
        var tLines = Text.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        foreach (var tLine in tLines) { 
            lines = lines.Append(FontUtil.WrapText(tLine, MaxWidth, WrapWithElipsis)).ToArray();
        }
        return lines;
    }
    private Vector2 getShakeOffset(char current, char last, float shakeOffset) {
        last = last == '\0' ? ' ' : last;
        double T = (DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond);
        float A = (float)Math.Sin(ShakingSpeed * (T * 0.07f)+ rTmp.Position.X % last * current) * 0.075f;
        float B = (float)Math.Sin(ShakingSpeed * T * 0.025f % (current + rTmp.Position.X)) * 0.2f;
        float C = (float)Math.Cos(ShakingSpeed * T * 0.01f) * 2f;
        float X = C * (A * 3);
        float Y = B;
        return new Vector2(X, Y) * ShakingOffset;
    }
    int w = 0;
    private void newline(string line) {
        if (CenterText) {
            var lineWidth = font.getTextWidth(RegexSelectorPlus1().Replace(line, ""));
            // Width = Math.Max(Width, lineWidth);
            r.Position = new Vector2(-lineWidth/2, 0);
        } else {
            r.Position = new Vector2(0, r.Position.Y);
        }
    }
    public bool isTextOverflowing() => MaxLines != -1 && (GetWrappedText().Split(["\r\n", "\n", "\r"], StringSplitOptions.None).Length > MaxLines);
    private void DrawTextRaw(string line, bool _gibb, bool _bold, bool _strk, bool _undr, bool _ital, bool _shak, bool _flas, char last, Color _color, Transform2D transform, Rect2 r, float shakeOffset, float shakingSpeed, float flashDuration, bool _centered, bool _floating = false, bool resetLinePos = true) {
        Color color = _color;
        bool gibb = _gibb; // Random/gibberish
        bool bold = _bold; // bold
        bool strk = _strk; // strikethrough
        bool undr = _undr; // underscore
        bool ital = _ital; // italic
        bool shak = _shak; // shake
        bool flas = _flas; // shake
        bool floating = _floating; // shake
        w = 0;
        transform = transform.Translated(new Vector2(-font.FontCharWidth, font.FontCharHeight));
        string s ="";
        foreach (var item in font.Replacements) { line = line.Replace(""+item.Key, item.Value); }
        foreach (char tChar in line) {
            s+=tChar;
            if (MaxLines != -1 && CurrentLine >= MaxLines) break;
            // if (tChar == '\n') {
            //     // r.Position = new Vector2(r.Position.X, r.Position.Y + font.FontCharHeight);
            //     CurrentLine++;
            //     Height += font.FontCharHeight;
                
            //     newline(line);
            //     continue;
            // }
            totalChars++;
            if (tChar == FontUtil.FORMAT_CHAR) {
                last = tChar;
                continue;
            }
            if (last == FontUtil.FORMAT_CHAR) {
                switch (tChar) {
                    case 'k':
                        gibb = true;
                        last=tChar;
                        continue;
                    case 'l':
                        bold = true;
                        last=tChar;
                        continue;
                    case 'm':
                        strk=true;
                        last=tChar;
                        continue;
                    case 'n':
                        undr = true;
                        last=tChar;
                        continue;
                    case 'o':
                        ital = true;
                        last=tChar;
                        continue;
                    case 'p':
                        flas = true;
                        last=tChar;
                        continue;
                    case 'z':
                        shak = true;
                        last=tChar;
                        continue;
                    case 'y':
                        floating = true;
                        last=tChar;
                        continue;
                    case 'r': 
                        gibb = _gibb;
                        bold = _bold;
                        strk = _strk;
                        undr = _undr;
                        ital = _ital;
                        shak = _shak;
                        flas = _flas;
                        last=tChar;
                        color = _color;
                        continue;
                    default:
                    if (font.Colours.ContainsKey("" + tChar)) {
                        color = font.Colours[""+tChar];
                        last=tChar;
                        continue;
                    } else {
                        last=tChar;
                        continue;
                    }
                }
                
            }
            try {
                var tr1 = transform.Translated(Vector2.Zero);
                if (CharsToDraw != -1 && charsDrawn >= CharsToDraw) {
                    DrawSetTransformMatrix(transform);
                    break;
                }
                if (flas && !AerieLib.IsIntervalOn(flashDuration)) {
                    r.Position += new Vector2(font.FontCharWidth, 0);
                    continue;
                }
                DrawSetTransformMatrix(transform);
                var tCTmp = tChar;
                if (gibb) { 
                    tCTmp = font.GetRandomChar(); 
                }
                r.Position += new Vector2(font.FontCharWidth, 0);
                var cPos = font.getTextCoord(tCTmp) * new Vector2I(font.FontCharWidth, font.FontCharHeight);
                var tR = new Rect2(cPos, new Vector2I(font.FontCharWidth, font.FontCharHeight));
                // DrawRect(rTmp, Colors.Green, false);
                rTmp = r;
                // DrawRect(rTmp, Colors.Red, false);
                rTmp.Position = new Vector2(r.Position.X, font.FontCharHeight * (this.CurrentLine - 1));
                // DrawRect(rTmp, Colors.Blue, false);
                if (shak) {
                    var shake = milliseconds * 0.001 * shakingSpeed;
                    // rTmp.Position += new Vector2((float)Math.Sin(Math.Cos(shake) + ((rTmp.Position.X * font.FontCharWidth) + tChar * last)) * shakeOffset, (float)Math.Sin(shake + (rTmp.Position.X * font.FontCharHeight - font.FontCharWidth - tChar)) * shakeOffset);
                    rTmp.Position += getShakeOffset(tChar, last, shakeOffset);
                }
                if (floating) {
                    tr1 = tr1.Translated(new(0, -font.FontCharHeight/2f));
                    tr1 = tr1.Rotated(Mathf.DegToRad((float)Mathf.Sin((milliseconds+ (totalChars * 100)) * 0.0005) * 4));
                    tr1 = tr1.Translated(new(0, font.FontCharHeight/2f));
                    tr1 = tr1.Translated(new Vector2( 1 + rTmp.Position.Y / font.FontCharWidth,(float)Mathf.Sin((milliseconds + (totalChars * 100)) * 0.0005) * 0.5f));
                }
                if (undr) {
                    DrawLine(r.Position + new Vector2(0, font.FontCharHeight - 1), r.Position + new Vector2(font.FontCharWidth, font.FontCharHeight - 1), color, 1);
                }
                if (ital) {
                    tr1 = tr1.Translated(new Vector2( 1 + rTmp.Position.Y / font.FontCharWidth,0));
                    tr1.Y.X -= 0.2f;
                }
                DrawSetTransformMatrix(tr1);
                if (ShadowOpacity > 0) {
                    var sTmp = rTmp;
                    sTmp.Position += new Vector2(1,1);
                    if (tFrame > 0) DrawTextureRectRegion(font.Texture, sTmp, tR, new Color(0,0,0,ShadowOpacity));
                    if (bold) {
                        sTmp.Position += new Vector2(1,0);
                        if (tFrame > 0) DrawTextureRectRegion(font.Texture, sTmp, tR, new Color(0,0,0,ShadowOpacity));
                    }
                }
                // GD.Print("Drawing character " + tChar);
                if (tFrame > 0) DrawTextureRectRegion(font.Texture, rTmp, tR, color);
                if (bold) {
                    rTmp.Position += new Vector2(1, 0);
                    DrawTextureRectRegion(font.Texture, rTmp, tR, color);
                    r.Position += new Vector2(1, 0);
                }
                DrawSetTransformMatrix(transform);
                if (strk) {
                    DrawLine(r.Position + new Vector2(0, Mathf.RoundToInt(font.FontCharHeight/2)), r.Position + new Vector2(font.FontCharWidth, Mathf.RoundToInt(font.FontCharHeight/2)), color, 1);
                    if (ShadowOpacity > 0) {
                        DrawLine(r.Position + new Vector2(1, Mathf.RoundToInt(font.FontCharHeight/2) + 1), r.Position + new Vector2(font.FontCharWidth + 1, Mathf.RoundToInt(font.FontCharHeight/2) + 1), new Color(0,0,0,ShadowOpacity), 1);
                    }
                }
                if (DisplayBounds) {
                    if (tFrame > 0) DrawRect(rTmp, Colors.AliceBlue, false);
                }
                charsDrawn++;
            } catch (Exception e) { 
                if (e is not ArgumentException) GD.Print(e);
            }
            w++;
            last=tChar;
        }
        Width = Math.Max(Width, w * font.FontCharWidth);
    }
    int charsDrawn = 0;
    public int CurrentLine = 0;
    Rect2 r;
    Rect2 rTmp;
    public static List<string> ParseSections(string input)
    {
        var sections = new List<string>();
        var sb = new StringBuilder();
        int braceCount = 0;
        bool insideString = false;
        bool inJson = false;

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (c == '"' && (i == 0 || input[i - 1] != '\\'))
                insideString = !insideString;

            if (!insideString)
            {
                if (c == '{')
                {
                    if (braceCount == 0 && sb.Length > 0 && !inJson)
                    {
                        sections.Add(sb.ToString());
                        sb.Clear();
                    }
                    inJson = true;
                    braceCount++;
                }
                else if (c == '}')
                {
                    braceCount--;
                }
            }

            sb.Append(c);

            if (inJson && braceCount == 0)
            {
                sections.Add(sb.ToString());
                sb.Clear();
                inJson = false;
            }
        }

        if (sb.Length > 0)
            sections.Add(sb.ToString());

        return sections;
    }

    int tFrame = 0;
    float WidthLast = 0;
    int wTotalLineWidth = 0;
    public override void _Draw() {
        Text ??= "";
        WidthLast = Width;
        Width = 0;
        Height = 0;
        if (font == null) return;
        totalChars = 0;
        CurrentLine = 0;
        charsDrawn = 0;
        milliseconds = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
        var ratio = ((float)font.FontCharWidth) / ((float)font.FontCharHeight);
        r = new Rect2(0,0,font.FontCharWidth, font.FontCharHeight);
        base._Draw();
        Transform2D transform = Transform2D.Identity;
        var text1 = Text.Replace("\\n", "\n");
        char last = '\0';
        bool gibb = false; // Random/gibberish
        bool bold = false; // bold
        bool strk = false; // strikethrough
        bool undr = false; // underscore
        bool ital = false; // italic
        bool shak = false; // shake
        bool flas = false; // shake
        Color color = Colors.White;
        r.Position = Vector2.Zero;
        // foreach (var item in font.Replacements) { text1 = text1.Replace(""+item.Key, item.Value); }
        foreach (var tLine in text1.Split(["\r\n", "\n", "\r"], StringSplitOptions.None)) {
            w = 0;
            if (MaxLines != -1 && CurrentLine >= MaxLines) break;
            // Width = Math.Max(Width, lineWidth);
            List<string> nJsonSects = ParseSections(tLine);
            wTotalLineWidth = 0;
            foreach (var nJson in nJsonSects) {
                // GD.Print(nJson);
                var lineWidth = font.getTextWidth(RegexSelectorPlus1().Replace(nJson, ""));
                if (nJson.StartsWith('{') && nJson.EndsWith('}')) {
                    DrawTextJson(nJson, transform, r);
                }
                else {
                    if (CenterText) {
                        r = new Rect2(wTotalLineWidth - (Width / 2.0f), r.Position.Y,font.FontCharWidth, font.FontCharHeight);
                    } else {
                        r = new Rect2(wTotalLineWidth, r.Position.Y,font.FontCharWidth, font.FontCharHeight);
                    }
                    DrawTextRaw(nJson, gibb, bold, strk, undr, ital, shak, flas, last, color, transform, r, ShakingOffset, ShakingSpeed, FlashDuration, CenterText);
                }
                wTotalLineWidth += w * font.FontCharWidth;
            }
        
            CurrentLine++;
            Width = Math.Max(Width, (float)wTotalLineWidth);
        }
        Height = CurrentLine * font.FontCharHeight;
        if (DisplayBounds) {
            DrawSetTransformMatrix(Transform2D.Identity);

            DrawRect(new Rect2(new Vector2(CenterText?(-Width/2):0, 0), Width, Height), Colors.Orange, false);
        }
        tFrame++;
    }

    private void DrawTextJsonArray(string data, Transform2D transform, Rect2 r) {
        System.Collections.Generic.List<JsonText> texts = JsonText.parse(data);
        foreach (var text in texts) {
            DrawJsonTextRaw(text, transform, r);
        }
    }
    
    private void DrawTextJson(string data, Transform2D transform, Rect2 r, bool resetLinePos = true) {
        JsonText text = JsonText.parseSingle(data);
        DrawJsonTextRaw(text, transform, r, resetLinePos);
    }
    // Unformatted, but proper length. Optionally, include font replacements (recommended)
    public string GetFinalText(bool includeReplacements = true) {
        return string.Join('\n', GetFinalTextLines(includeReplacements));
    }
    public List<string> GetFinalTextLines(bool includeReplacements = true) {
        string text1 = "";
        List<string> lines = [];
        
        if (includeReplacements) foreach (var item in font.Replacements) { text1 = text1.Replace(""+item.Key, item.Value); }

        foreach (var tLine in text1.Split(["\r\n", "\n", "\r"], StringSplitOptions.None)) {
            var tmp1 = FontUtil.WrapText(tLine, MaxWidth, WrapWithElipsis);
            r.Position = Vector2.Zero;
            var tmp = tmp1;
            if (tLine.StartsWith('{') && tLine.EndsWith('}')) {
                lines.Add(JsonText.parseSingle(tLine).text);
            } else lines.Add(tLine);
        }
        return lines;
    }
    /// <summary>
    /// bool represents l/r sprite.
    /// left = true
    /// right = false
    /// </summary>
    private void DrawJsonTextRaw(JsonText jsonText, Transform2D transform, Rect2 r, bool resetLinePos = false) {
        string text = "INVALID JSON";
        if (jsonText.game_value != null && jsonText.game_value != "") {
            if (GameValues.TryGetValue(jsonText.game_value, out Variant value)) {
                text = value.ToString();
            } else {
                text = "VAL:☐";
            }
        } else if (!jsonText.text.AsSpan().IsWhiteSpace() && jsonText.text.Length != 0) {
            text = jsonText.text;
        } else if (jsonText.translation_key != null && jsonText.translation_key != null && jsonText.translation_key != "") {
            text = AerieLib.GetTranslation(jsonText.translation_key);
        } else if (jsonText.input_action != null && jsonText.input_action != "") {
            var ev = InputMap.ActionGetEvents(jsonText.input_action);
            text = "ACT:☐";
            foreach (var item in ev) {
                if (item is InputEventKey iek) {
                    GD.Print(iek.KeyLabel);
                    var k = OS.GetKeycodeString(iek.PhysicalKeycode);
                    string s = "<Key."+k+">";
                    text = font.Replacements.GetValueOrDefault(s, k);
                }
                if (item is InputEventMouseButton iemb) {
                    string s = "<Mouse."+iemb.ButtonIndex.ToString()+">";
                    text = font.Replacements.GetValueOrDefault(s, s);
                }
            }
            // if (ev is InputEventMouseButton iemb) {

            // }
        } else {
            text = jsonText.ToString();
        }
        float shake_speed = ShakingSpeed;
        float shake_offset = ShakingOffset;
        if (jsonText.shake) {
            ShakingSpeed = jsonText.shake_speed;
            ShakingOffset = jsonText.shake_offset;
        }
        var tLines = FontUtil.WrapText(text, MaxWidth, jsonText.elipsis).Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        int l = 0;
        
        foreach (var tLine in tLines) {
            if (MaxLines != -1 && CurrentLine >= MaxLines) break;
            if (jsonText.centered) {
                r = new Rect2(wTotalLineWidth - (Width / 2.0f), r.Position.Y,font.FontCharWidth, font.FontCharHeight);
            } else {
                r = new Rect2(wTotalLineWidth, r.Position.Y,font.FontCharWidth, font.FontCharHeight);
            }
            DrawTextRaw(
                line: tLine, 
                _gibb: jsonText.obfuscated,
                _bold: jsonText.bold,
                _strk: jsonText.strikethrough,
                _undr: jsonText.underscore,
                _ital: jsonText.italic,
                _shak: jsonText.shake,
                _flas: jsonText.flash,
                last: '\0', 
                _color: Color.FromString(jsonText.color, Colors.White), 
                transform: transform, 
                r: r,
                shakeOffset: jsonText.shake_offset,
                shakingSpeed: jsonText.shake_speed,
                flashDuration: jsonText.flash_duration,
                _centered: jsonText.centered,
                _floating: jsonText.floating,
                resetLinePos: resetLinePos
            );
            CurrentLine++;
            l++;
        }
        Height = Math.Max(Height, CurrentLine * font.FontCharHeight);
        CurrentLine--;
        ShakingSpeed = shake_speed;
        ShakingOffset = shake_offset;
    }

    [GeneratedRegex("§(?!§).")]
    public static partial Regex RegexSelectorPlus1();
}