using System;
[AttributeUsage(AttributeTargets.Class)]
public partial class VFileTypeAttribute : Attribute {
    public string FileType;
    public string ClassName;
    public VFileTypeAttribute(string FileType, string ClassName) {
        this.FileType = FileType;
        this.ClassName = ClassName;
    }
    public Type Type => AerieLib.ByName(ClassName);
}