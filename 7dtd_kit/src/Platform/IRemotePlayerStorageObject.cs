namespace Platform;

public interface IRemotePlayerStorageObject
{
	void ReadInto(PooledBinaryReader _reader);

	void WriteFrom(PooledBinaryWriter _writer);
}
