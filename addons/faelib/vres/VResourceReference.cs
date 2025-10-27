using System.Runtime.CompilerServices;
using Godot;

[GodotClassName("VResourceReference"), GlobalClass]
public partial class VResourceReference : Godot.Resource {
    [Export] public VResource resource;
}