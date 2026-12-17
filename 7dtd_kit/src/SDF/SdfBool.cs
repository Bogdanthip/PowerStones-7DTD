using System.IO;

namespace SDF;

public class SdfBool : SdfTag
{
	public SdfBool(string _name, bool _value)
	{
		TagType = SdfTagType.Bool;
		Name = _name;
		Value = _value;
	}

	public override void WritePayload(BinaryWriter bw)
	{
		bw.Write((bool)Value);
	}
}
