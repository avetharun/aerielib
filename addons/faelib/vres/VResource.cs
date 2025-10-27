using System.Collections.Generic;
using Godot;
[GlobalClass, GodotClassName("VResource")]
public partial class VResource : Resource {
    public virtual void Write(FriendlyByteBuffer.Writer writer) {}
    public virtual void Read(FriendlyByteBuffer.Reader writer) {}
}