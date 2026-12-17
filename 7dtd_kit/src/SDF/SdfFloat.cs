using System.IO;

namespace SDF;

public class SdfFloat : SdfTag
{
	public SdfFloat(string _name, float _value)
	{
		TagType = SdfTagType.Float;
		Name = _name;
		Value = _value;
	}

	public override void WritePayload(BinaryWriter bw)
	{
		bw.Write((float)Value);
	}
}
