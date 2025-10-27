#if TOOLS
using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;

[Tool]
public partial class AerieLib : EditorPlugin {
    public static bool IsRunningFromEditor => EngineDebugger.IsActive();
    public static System.Collections.Generic.List<string> TranslationLocales = [];
    public static System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>> TranslationLocaleFiles = [];
    public static System.Collections.Generic.Dictionary<string, Translation> Translators = [];
    public static PropertyHint VResourcePropHint = CreatePropertyHint("VResourcePropHint");
    private VResourceEditorImporter VResourceEditorImporterRef;
	public override void _EnterTree() {
        VResourceEditorImporterRef = new VResourceEditorImporter();
		// Initialization of the plugin goes here.
        AddAutoloadSingleton("AerieLib", this.GetScript().As<Script>().ResourcePath);
        AddImportPlugin(VResourceEditorImporterRef);
	}
    private static Dictionary<string, PropertyHint> propHintMaps = [];
    public static PropertyHint CreatePropertyHint(string key) {
        return propHintMaps.ComputeIfAbsent(key, ()=> (PropertyHint) propHintMaps.Count + 1);
    }
	public override void _ExitTree() {
        RemoveImportPlugin(VResourceEditorImporterRef);
		// Clean-up of the plugin goes here.
	}
    public static double T => new TimeSpan(DateTime.Now.Ticks).TotalSeconds;
    public static bool IsIntervalOn(float flashDurationSeconds) {
        double totalSeconds = T;
        int interval = (int)(totalSeconds / flashDurationSeconds);
        return interval % 2 == 0;
    }
    public static  void RegisterTranslationFile(string locale, string full_path) {
        if (!full_path.EndsWith(".json")) throw new System.ArgumentException("Path must end in .json: " + full_path);
        var ls = TranslationLocaleFiles.GetValueOrDefault(locale, []);
        ls.Add(full_path);
        TranslationLocaleFiles[locale] = ls;
    }

    public static string TranslationLocale {get; set{
        if (value != "automatic") {
            field = TranslationServer.StandardizeLocale(value);
        } else {
            field = OS.GetLocaleLanguage();
        }
        TranslationServer.SetLocale(field);
        if (!Translators.ContainsKey(field)) {
            Translators.Add(field, new(){Locale = field});
        }
    }} = "en";
    private static Translation GetTranslator() => Translators[TranslationLocale];
    public static bool HasTranslationLayout() { return GetTranslator() != null; }
    public static string GetTranslation(string key) {
        if (HasTranslationLayout() && HasTranslation(key)) {
            return GetTranslator().GetMessage(key.ToString());
        }
        return key;
    }
    public static bool HasTranslation(string key) {
        return HasTranslationLayout() && GetTranslator().GetMessageList().Contains(key);
    }
    public static void ReloadTranslations() {
        TranslationLocaleFiles.Clear();
        foreach (var tl in Translators) {
            foreach( var msg in tl.Value.GetMessageList()) {
                tl.Value.EraseMessage(msg);
            }
        }
        var resTLfiles = ResourceLoader.ListDirectory("res://lang/").Map(p=>TranslationServer.StandardizeLocale(p.Replace(".json", "")));
        var runtimeda = DirAccess.Open("./lang");
        var runtimeTLfiles = (runtimeda == null ? [] : runtimeda.GetFiles()).Map(p=>TranslationServer.StandardizeLocale(p.Replace(".json", "")));
        foreach (var file in resTLfiles) {
            RegisterTranslationFile(file, "res://lang/" + file + ".json");
        }
        foreach (var file in runtimeTLfiles) {
            RegisterTranslationFile(file, "./lang/" + file + ".json");
        }
        foreach (var paths in TranslationLocaleFiles) {
            string locale = paths.Key;
            bool exists = Translators.ContainsKey(locale);
            var to = Translators.GetValueOrDefault(locale, new() {Locale = locale});
            if (!exists) {
                GD.Print("Creating new translator for locale \""+locale+"\"");
                TranslationServer.AddTranslation(to);
                Translators.Add(locale, to);
            }
            Godot.Collections.Dictionary<string, string> translations = [];
            foreach (var path in paths.Value) {
                var f = FileAccess.Open(path, FileAccess.ModeFlags.Read);
                if (f == null) continue;
                var str = f.GetAsText(true);
                var dta = JsonObject.Parse(str, documentOptions:new(){AllowTrailingCommas=true, CommentHandling=System.Text.Json.JsonCommentHandling.Skip}).AsObject();
                foreach (var item in dta) {
                    var key =  item.Key;
                    GD.Print(key + " : " + item.Value);
                    if (item.Value is JsonArray ja) {
                        translations[key] = string.Join("\n", ja.Map(e=>e.ToString()));
                    } else if (item.Value.GetValueKind() == System.Text.Json.JsonValueKind.String) {
                        translations[key] = item.Value.ToString();
                    }
                }
            }
            to.Messages = (Godot.Collections.Dictionary)translations;
        }
        // foreach (var tl in Translators) {
        //     foreach( var msg in tl.Value.GetMessageList()) {
        //         GD.Print(tl + "- "+ msg + " : " + tl.Value.GetMessage(msg));
        //     }
        // }
    }
    public static class TypeSize<T> {
        public static int SizeOf() {
            return Marshal.SizeOf(default(T));
        }
        public readonly static int Size;

        static TypeSize()
        {
            var dm = new DynamicMethod("SizeOfType", typeof(int), []);
            ILGenerator il = dm.GetILGenerator();
            il.Emit(OpCodes.Sizeof, typeof(T));
            il.Emit(OpCodes.Ret);
            Size = (int)dm.Invoke(null, null);
        }
    }
    public static Type ByName(string name) {
        return typeof(StaticModule).Assembly.GetType(name);
    }
    public static Type[] TypesUsingAttribute<T>() {
        return [..from type in typeof(AerieLib).Assembly.GetTypes()
                    where Attribute.IsDefined(type, typeof(T))
                    select type];
    }
}
#endif
