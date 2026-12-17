using System.IO;

namespace SDF;

public class SdfBinary : SdfTag
{
	public SdfBinary(string _name, string _value)
	{
		TagType = SdfTagType.Binary;
		Name = _name;
		Value = _value;
	}

	public override void WritePayload(BinaryWriter bw)
	{
		bw.Write((short)Utils.ToBase64(Value.ToString()).Length);
		bw.Write(Utils.ToBase64((string)Value));
	}
}
