using System.IO;

namespace SDF;

public class SdfByteArray : SdfTag
{
	public SdfByteArray(string _name, byte[] _value)
	{
		TagType = SdfTagType.ByteArray;
		Name = _name;
		Value = _value;
	}

	public override void WritePayload(BinaryWriter bw)
	{
		bw.Write(((byte[])Value).Length);
		bw.Write((byte[])Value);
	}
}
