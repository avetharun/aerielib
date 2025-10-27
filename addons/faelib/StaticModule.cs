using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.NativeInterop;
using Microsoft.VisualBasic;
static class StaticModule {
    
    public static int AsInt(this bool value) {
        return value ? 1 : 0;
    }
    public static string Repeat(this string value, long times) {
        string _out = value;
        while (times-->0) {
            _out+=value;
        }
        return _out;
    }
    public static decimal Map (decimal value, decimal fromSource, decimal toSource, decimal fromTarget, decimal toTarget)
    {
        return (value - fromSource) / (toSource - fromSource) * (toTarget - fromTarget) + fromTarget;
    }
    public static decimal MapNum (this decimal value, decimal fromSource, decimal toSource, decimal fromTarget, decimal toTarget)
    {
        return (value - fromSource) / (toSource - fromSource) * (toTarget - fromTarget) + fromTarget;
    }
    public static float Map (float value, float fromSource, float toSource, float fromTarget, float toTarget)
    {
        return (value - fromSource) / (toSource - fromSource) * (toTarget - fromTarget) + fromTarget;
    }
    public static float MapNum (this float value, float fromSource, float toSource, float fromTarget, float toTarget)
    {
        return (value - fromSource) / (toSource - fromSource) * (toTarget - fromTarget) + fromTarget;
    }
    public static bool IsEmpty(this IList<object> value) {return value.Any();}
    public static bool None<TSource>(this IEnumerable<TSource> source, Predicate<TSource> predicate = null) {return !source.Any(a=> (bool)(predicate?.Invoke(a)));}
    
    public static IEnumerable<L> ForEach<L> (this IEnumerable<L> source, Action<L> action) {
        foreach (var item in source) action(item);
        return source;
    }
    public static V AddAndReturnValue<K, V>(this IDictionary<K,V> source, K key, V value) {
        source.Add(key, value);
        return source[key];
    }
    public static V ComputeIfAbsent<K, V>(this IDictionary<K,V> source, K key, Func<V> provider) {
        if (source.ContainsKey(key)) {
            return source[key];
        }
        source.Add(key, provider.Invoke());
        return source[key];
    }
    /// Returns a copy of the list, with elements filtered by the predicate provided.
    public static L Filter<L, T>(this L value, L values, Predicate<T> predicate) where L : IList<T>{
        foreach (var v in value) {
            if (predicate.Invoke(v)) {
                values.Add(v);
            }
        }
        return values;
    }
    public static IEnumerable<TO> Map<FROM, TO>(this IEnumerable<FROM> source, Func<FROM, TO> func) {
        List<TO> os = [];
        foreach (var i in source) {
            os.Add(func(i));
        }
        return os;
    }
    /// Converts a list of type list<x> into a single list of type y
    public static IEnumerable<TO> FlatMap<FROM, TO>(this IEnumerable<IEnumerable<FROM>> source, Func<FROM, TO> func) {
        List<TO> os = [];
        foreach (var x in source) {
            foreach (var i in x) {
                os.Add(func(i));
            }
        }
        return os;
    }
    /// <summary>
    ///  Converts a list of type list<t> into a single list of type t
    /// </summary>
    /// <typeparam name="FROM"></typeparam>
    /// <param name="source"></param>
    /// <returns></returns>
    public static IEnumerable<FROM> Flatten<FROM>(this IEnumerable<IEnumerable<FROM>> source) {
        List<FROM> os = [];
        foreach (var x in source) {
            foreach (var i in x) {
                os.Add(i);
            }
        }
        return os;
    }
    public static T GetOrDefault<T>(this IEnumerable<T> source, int index, T @default) {
        return source.Count() > index ? source.ToArray()[index] : @default;
    }
    public static T Get<T>(this IEnumerable<T> source, int index) {
        return source.ToArray()[index];
    }
    public static Godot.Collections.Array<Godot.Node> GetChildrenOfType<T>(this Node node) {
        return node.GetChildren().Filter<Godot.Collections.Array<Node>, Node>([], (child)=> { return child is T; });
    }
    public static Godot.Collections.Array<Godot.Node> GetBranchChildren(this Node node) {
        Godot.Collections.Array<Godot.Node> nodes = [];
        foreach (var c1 in node.GetChildren()) {
            nodes.Add(c1);
            if (c1.GetChildCount() > 0) {
                nodes.AddRange(c1.GetBranchChildren());
            }
        }
        return nodes;
    }
    public static Variant CallDeferredAction(this Node node, Action method) {
        node.GetTree().Connect(SceneTree.SignalName.ProcessFrame, Callable.From(()=>{
            method.Invoke();
        }), (uint)GodotObject.ConnectFlags.OneShot);
        return Variant.From(VariantType.Null);
    }
    public static void SwapParent(this Node node, Node new_parent) {
        var np = node.GetParent();
        if (np == null) {
            np.RemoveChild(node);
        }
        new_parent.AddChild(node);
    }
    public static List<Node> ClearChildren(this Node node, bool QueueFree = true, Predicate<Node> allow = null) {
        allow ??= (_)=>true;
        List<Node> children = [];
        foreach (var child in node.GetChildren()) {
            if (!allow.Invoke(child)) continue;
            node.RemoveChild(child);
            if (QueueFree) child.QueueFree();
            else children.Add(child);
        }
        return children;
    }
}
