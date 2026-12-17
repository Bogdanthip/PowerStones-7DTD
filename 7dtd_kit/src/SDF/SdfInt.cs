using System.IO;

namespace SDF;

public class SdfInt : SdfTag
{
	public SdfInt(string _name, int _value)
	{
		TagType = SdfTagType.Int;
		Name = _name;
		Value = _value;
	}

	public override void WritePayload(BinaryWriter bw)
	{
		bw.Write((int)Value);
	}
}
