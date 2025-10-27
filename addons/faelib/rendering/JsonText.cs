using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Godot;
public partial class JsonText {
    public string color = "#ffffff";
    public string translation_key = null;
    public string text = "";
    public bool obfuscated = false;
    public bool bold = false;
    public bool strikethrough = false;
    public bool underscore = false;
    public bool italic = false;
    public bool shake = false;
    public bool elipsis = true;
    public bool flash = false;
    public bool centered = false;

    public bool floating = false;
    public float flash_duration = 1f;
    public float shake_offset = 0.25f;
    public float shake_speed = 0.25f;
    public string game_value = null;
    public string input_action = null;
    public static List<JsonText> parse(string input) {
        List<JsonText> texts = new();
            var baseJson = JsonObject.Parse(input);
            if (baseJson is JsonArray array) {
                foreach (var json in array) {
                    if (json is not JsonObject) {continue;}
                    texts.Add(parseSingle(json.AsObject()));
                }
            } else {
                if (baseJson is not JsonObject) {return texts;}
                parseSingle(baseJson.AsObject());
            }
        return texts;
    }
    public static JsonText parseSingle(JsonObject input) {
        var d = input.ToDictionary();
        JsonText text = new();
        try {
            text.color = d.GetValueOrDefault("color", text.color).AsValue().ToString();
            text.text = d.GetValueOrDefault("text", text.text).AsValue().ToString();
            if (d.TryGetValue("translation_key", out JsonNode value)) text.translation_key = value.ToString();
            text.elipsis = bool.Parse(d.GetValueOrDefault("elipsis", text.elipsis).AsValue().ToString());
            text.shake = bool.Parse(d.GetValueOrDefault("shake", text.shake).AsValue().ToString());
            text.obfuscated = bool.Parse(d.GetValueOrDefault("obfuscated", text.obfuscated).AsValue().ToString());
            text.bold = bool.Parse(d.GetValueOrDefault("bold", text.bold).AsValue().ToString());
            text.strikethrough = bool.Parse(d.GetValueOrDefault("strikethrough", text.strikethrough).AsValue().ToString());
            text.underscore = bool.Parse(d.GetValueOrDefault("underscore", text.underscore).AsValue().ToString());
            text.underscore = bool.Parse(d.GetValueOrDefault("underline", text.underscore).AsValue().ToString());
            text.italic = bool.Parse(d.GetValueOrDefault("italic", text.italic).AsValue().ToString());
            text.flash = bool.Parse(d.GetValueOrDefault("flash", text.flash).AsValue().ToString());
            text.centered = bool.Parse(d.GetValueOrDefault("centered", text.centered).AsValue().ToString());
            text.floating = bool.Parse(d.GetValueOrDefault("floating", text.floating).AsValue().ToString());
            text.flash_duration = float.Parse(d.GetValueOrDefault("flash_duration", text.flash_duration).AsValue().ToString());
            text.shake_speed = float.Parse(d.GetValueOrDefault("shake_speed", text.shake_speed).AsValue().ToString());
            text.shake_offset = float.Parse(d.GetValueOrDefault("shake_offset", text.shake_offset).AsValue().ToString());
            text.input_action = d.GetValueOrDefault("input_action", "").AsValue().ToString();
            if (d.ContainsKey("game_value")) text.game_value = d.GetValueOrDefault("game_value", "").AsValue().ToString();
        } catch (Exception) {}
        return text;
    }
    public static JsonText parseSingle(string input) {
        try {
            return parseSingle(JsonObject.Parse(input).AsObject());
        }
        catch (Exception) {

        }
        return new JsonText();
    }
}