using System;
using Godot;

public partial class GameValues : Resource {
    
    private static Godot.Collections.Dictionary<string, Variant> Values = [];
    public static void CompileIntoBase(Godot.Collections.Dictionary<string, Variant> baseValues, bool overwrite = false) {
        Values.Merge(baseValues, overwrite);
    }

    public static bool TryGetValue(string game_value, out Variant value) {
        return Values.TryGetValue(game_value, out value);
    }
    public static void AddValue(string game_value, Variant value) {
        Values[game_value] = value;
    }
}