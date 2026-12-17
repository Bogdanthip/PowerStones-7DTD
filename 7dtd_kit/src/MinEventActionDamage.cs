using System.Xml.Linq;
using UnityEngine.Scripting;

[Preserve]
public class MinEventActionDamage : MinEventActionTargetedBase
{
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _cvarRef;

	[PublicizedFrom(EAccessModifier.Private)]
	public string _refCvarName;

	[PublicizedFrom(EAccessModifier.Private)]
	public int _damageStrength;

	public override void Execute(MinEventParams _params)
	{
		base.Execute(_params);
		foreach (EntityAlive target in targets)
		{
			int strength = ((!_cvarRef) ? _damageStrength : ((int)target.Buffs.GetCustomVar(_refCvarName)));
			DamageSource damageSource = new DamageSource(_params.Buff.BuffClass.DamageSource, _params.Buff.BuffClass.DamageType);
			damageSource.BuffClass = _params.Buff.BuffClass;
			target.DamageEntity(damageSource, strength, _criticalHit: false);
		}
	}

	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "amount")
		{
			if (_attribute.Value.StartsWith("@"))
			{
				_cvarRef = true;
				_refCvarName = _attribute.Value.Substring(1);
				return flag;
			}
			_damageStrength = StringParsers.ParseSInt32(_attribute.Value);
		}
		return flag;
	}
}
