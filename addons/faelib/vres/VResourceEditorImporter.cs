using System;
using Godot;
using Godot.Collections;
[GlobalClass, GodotClassName("VResourceEditorImporter")]
public partial class VResourceEditorImporter : EditorImportPlugin {
    public override string _GetVisibleName() {
        return "VResource";
    }
    public override Array<Dictionary> _GetImportOptions(string path, int presetIndex) {
        return [new Dictionary(){
            {"name","Class"},
            {"default_value", "VResource"},
            {"hint", (int)PropertyHint.Enum},
            {"hint_string", String.Join(",", AerieLib.TypesUsingAttribute<VFileTypeAttribute>().Map(type=>{
                return type.FullName;
            }))}
        }];
    }
    public override string _GetResourceType() {
        return "VResource";
    }
    public override string _GetImporterName() {
        return "VResourceEditorImporter";
    }
    public override string[] _GetRecognizedExtensions() {
        return ["vres", "vres_c"];
    }
    
    public override int _GetImportOrder() {
        return 0;
    }
    public override string _GetSaveExtension() {
        return ".vres_c";
    }
    public override Error _Import(string sourceFile, string savePath, Dictionary options, Array<string> platformVariants, Array<string> genFiles) {
        var vres_ref = new VResourceReference();
        var out_filename = savePath + "." + _GetSaveExtension();
        return ResourceSaver.Save(vres_ref, out_filename);
    }
}