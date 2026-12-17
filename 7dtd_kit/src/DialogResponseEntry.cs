using UnityEngine.Scripting;

[Preserve]
public class DialogResponseEntry : BaseResponseEntry
{
	public DialogResponseEntry(string _ID)
	{
		ID = _ID;
		ResponseType = ResponseTypes.Response;
	}
}
