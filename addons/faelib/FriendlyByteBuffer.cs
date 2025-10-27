using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;

#pragma warning disable AL0001_FriendlyByteBuffer
public class FriendlyByteBuffer {
    public static byte[] StreamToBytes(Stream stream) {
        if (stream is MemoryStream memoryStream) {
            return memoryStream.ToArray();
        }
        MemoryStream ms = new MemoryStream();
        stream.CopyTo(ms);
        var byts = ms.ToArray();
        ms.Dispose();
        return byts;
    }
    [Experimental("AL0001_FriendlyByteBuffer")]
    public FriendlyByteBuffer(bool _readonly, bool _writeonly, byte[] bytes = null, bool ignoreReadonlyFlagForOffset = false) {
        this._readonly = _readonly;
        this._writeonly = _writeonly;
        this.MemoryStream = new System.IO.MemoryStream(bytes ?? [], !_readonly);
        if (bytes != null && (!_readonly || ignoreReadonlyFlagForOffset)) {
            this.MemoryStream.Position = bytes.Length;
        }
    }
    System.IO.MemoryStream MemoryStream;
    public bool CanRead => MemoryStream.CanRead && !_writeonly;
    public bool CanWrite => MemoryStream.CanWrite;
    public bool IsReadonly => !MemoryStream.CanWrite || _readonly;
    public long Offset => MemoryStream.Position;
    private bool _readonly = false;
    private bool _writeonly = false;
    public void ResetOffset() {
        this.MemoryStream.Position = 0;
    }
    public void Reset() {
        this.MemoryStream = new System.IO.MemoryStream([], IsReadonly);
    }
    public byte[] ReadByteArray(int length) {
        byte[] buffer = new byte[length];
        MemoryStream.Read(buffer, (int)Offset, length);
        MemoryStream.Position += length;
        return buffer;
    }
    public T ReadAs<T>() where T: struct {
        if (_writeonly) throw new WriteOnlyException();
        return MemoryMarshal.Cast<byte, T>(ReadByteArray(AerieLib.TypeSize<T>.SizeOf()))[0];
    }
    public bool ReadBool() => ReadAs<bool>();
    public short ReadShort() => ReadAs<short>();
    public int ReadInt() => ReadAs<int>();
    public long ReadLong() => ReadAs<long>();
    public string ReadStringUTF8(int string_length) => Encoding.UTF8.GetString(ReadByteArray(string_length));
    public string ReadStringAscii(int string_length) => Encoding.ASCII.GetString(ReadByteArray(string_length));
    public virtual FriendlyByteBuffer WriteBytes(ReadOnlySpan<byte> bytes) {
        if (_readonly) throw new ReadOnlyException();
        MemoryStream.Write(bytes);
        return this;
    }
    public virtual FriendlyByteBuffer WriteValue<T>(T value) where T: struct {
        WriteBytes(MemoryMarshal.AsBytes([value]));
        return this;
    }
    public virtual FriendlyByteBuffer WriteBool(bool value) => WriteValue(value);
    public virtual FriendlyByteBuffer WriteShort(short value) => WriteValue(value);
    public virtual FriendlyByteBuffer WriteInt(int value) => WriteValue(value);
    public virtual FriendlyByteBuffer WriteLong(long value) => WriteValue(value);
    public virtual FriendlyByteBuffer WritreUTF8(string value) => WriteBytes(Encoding.UTF8.GetBytes(value));
    public virtual FriendlyByteBuffer WritreAscii(string value) => WriteBytes(Encoding.ASCII.GetBytes(value));
    /// <summary>
    /// Creates a writer for the current instance, which starts at the end of the current instance's Offset.
    /// </summary>
    /// <returns></returns>
    public virtual Writer ToWriter() { return new Writer(this); }
    /// <summary>
    /// Creates a reader for the current instance, which starts at the beginning.
    /// </summary>
    /// <returns></returns>
    public virtual Reader ToReader() { return new Reader(this); }
    /// <summary>
    /// Creates a reader for the current instance, which starts at the end of the current instance's Offset.
    /// </summary>
    /// <returns></returns>
    public virtual Reader ToReaderOffset() { return new Reader(this); }

    public static FriendlyByteBuffer empty() {
        return new FriendlyByteBuffer(true, false);
    }
    /// <summary>
    /// Creates a FriendlyByteBuffer which isn't managed by either a Reader or a Writer instance.
    /// </summary>
    /// <returns></returns>
    public static FriendlyByteBuffer createUnmanaged() {
        return new FriendlyByteBuffer(false, false, []);
    }
    public class Writer : FriendlyByteBuffer {
        public Writer(System.IO.Stream stream) : base(false, true, StreamToBytes(stream)) {}
        public Writer(FriendlyByteBuffer writer) : base(false, true, StreamToBytes(writer.MemoryStream)) {}
        public Writer(byte[] bytes) : base(false, true, bytes) {}
    }
    public class Reader : FriendlyByteBuffer{
        public Reader(System.IO.Stream stream, bool fromEnd = false) : base(true, false, StreamToBytes(stream), fromEnd) {}
        public Reader(FriendlyByteBuffer writer, bool fromEnd = false) : base(true, false, StreamToBytes(writer.MemoryStream), fromEnd) {}
        public Reader(byte[] bytes, bool fromEnd = false) : base(true, false, bytes, fromEnd) {}
    }

    [Serializable] private class WriteOnlyException : DataException {}
}
#pragma warning restore AL0001_FriendlyByteBuffer