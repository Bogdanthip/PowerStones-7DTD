using System.IO;

namespace SDF;

public class SdfString : SdfTag
{
	public SdfString(string _name, string _value)
	{
		TagType = SdfTagType.String;
		Name = _name;
		Value = _value;
	}

	public override void WritePayload(BinaryWriter bw)
	{
		if (Value == null)
		{
			Log.Error("Null value: " + Name);
		}
		bw.Write((short)Utils.ToBase64(Value.ToString()).Length);
		bw.Write(Utils.ToBase64(Value.ToString()));
	}
}
