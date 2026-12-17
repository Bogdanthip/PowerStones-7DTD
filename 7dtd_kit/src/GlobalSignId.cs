using System;

public readonly struct GlobalSignId : IEquatable<GlobalSignId>
{
	public readonly string libraryId;

	public readonly Guid signGuid;

	public static GlobalSignId InvalidId => new GlobalSignId(string.Empty, Guid.Empty);

	public bool IsValid => !string.IsNullOrEmpty(libraryId);

	public GlobalSignId(string libraryId, Guid signGuid)
	{
		if (libraryId == null)
		{
			Log.Error("GlobalSignId has been passed a null libraryId. This is unexpected and may indicate malformed data.");
		}
		this.libraryId = libraryId;
		this.signGuid = signGuid;
	}

	public bool Equals(GlobalSignId other)
	{
		if (libraryId == other.libraryId)
		{
			return signGuid == other.signGuid;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is GlobalSignId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(libraryId, signGuid);
	}

	public override string ToString()
	{
		return string.Format("{0}:{1}", libraryId ?? "NULL", signGuid);
	}

	public static bool operator ==(GlobalSignId a, GlobalSignId b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(GlobalSignId a, GlobalSignId b)
	{
		return !a.Equals(b);
	}

	public static GlobalSignId FromStream(PooledBinaryReader _br)
	{
		string text = _br.ReadString();
		Span<byte> span = stackalloc byte[16];
		if (_br.Read(span) != 16)
		{
			Log.Error("Invalid Guid data.");
		}
		Guid guid = new Guid(span);
		return new GlobalSignId(text, guid);
	}

	public void ToStream(PooledBinaryWriter _bw)
	{
		_bw.Write(libraryId);
		Span<byte> span = stackalloc byte[16];
		signGuid.TryWriteBytes(span);
		_bw.Write(span);
	}
}
