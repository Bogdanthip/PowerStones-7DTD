using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BindingMethodCache
{
	public class BindingMethodData
	{
		public readonly string DefiningController;

		public readonly XuiBindingDelegate Delegate;

		public readonly XuiBindingBoxWriterDelegate BoxWriter;

		public readonly Func<object> CreateBox;

		public BindingMethodData(string _definingController, XuiBindingDelegate _delegate, XuiBindingBoxWriterDelegate _boxWriter = null, Func<object> _createBox = null)
		{
			DefiningController = _definingController;
			Delegate = _delegate;
			BoxWriter = _boxWriter;
			CreateBox = _createBox;
		}
	}

	public class BindingMethodTypeCache
	{
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Type controllerType;

		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<string, BindingMethodData> methods = new Dictionary<string, BindingMethodData>(64, StringComparer.Ordinal);

		public BindingMethodTypeCache(Type _controllerType, BindingMethodCache _owner)
		{
			controllerType = _controllerType;
			initCacheForController(_owner);
		}

		[PublicizedFrom(EAccessModifier.Private)]
		public void initCacheForController(BindingMethodCache _owner)
		{
			if (controllerType.BaseType != null)
			{
				_owner.getCacheForType(controllerType.BaseType).methods.CopyTo(methods);
			}
			ReflectionHelpers.GetMethodsWithAttribute<XuiXmlBindingAttribute>(controllerType, MethodFoundCallback);
			ReflectionHelpers.GetPropertiesWithAttribute<XuiXmlBindingAttribute>(controllerType, PropertyFoundCallback);
			if (!_owner.customBindingDelegates.TryGetValue(controllerType, out var value))
			{
				return;
			}
			foreach (var (text2, xuiBindingDelegate2) in value)
			{
				if (methods.TryGetValue(text2, out var value2))
				{
					Log.Warning("[XUi] Custom binding overriding overriding existing (" + value2.DefiningController + ") binding definition of '" + text2 + "'");
				}
				methods[text2] = new BindingMethodData("<Custom>", xuiBindingDelegate2);
			}
			[PublicizedFrom(EAccessModifier.Private)]
			void MethodFoundCallback(MethodInfo _method, bool _hasMultiple, XuiXmlBindingAttribute _bindingAttribute)
			{
				XuiBindingDelegate _func;
				XuiBindingBoxWriterDelegate _boxWriter;
				Func<object> _createBox;
				if (_method.IsStatic)
				{
					Log.Error("[XUi] XML binding has to be non-static! " + _method.DeclaringType.FullName + "." + _method.Name);
				}
				else if (_method.GetParameters().Length != 0)
				{
					Log.Error("[XUi] Failed creating binding method wrapper: Method has parameters (" + _method.DeclaringType.FullName + "." + _method.Name + ")");
				}
				else if (tryGetBindingObjectDelegate(_method, out _func, out _boxWriter, out _createBox))
				{
					BindingMethodData bindingMethodData = new BindingMethodData(_method.DeclaringType.FullName, _func, _boxWriter, _createBox);
					if (methods.TryGetValue(_bindingAttribute.BindingName, out var value3))
					{
						Log.Warning("[XUi] Child class (" + bindingMethodData.DefiningController + ") overriding parent (" + value3.DefiningController + ") binding definition of '" + _bindingAttribute.BindingName + "'");
					}
					methods[_bindingAttribute.BindingName] = bindingMethodData;
				}
			}
			[PublicizedFrom(EAccessModifier.Private)]
			void PropertyFoundCallback(PropertyInfo _property, bool _hasMultiple, XuiXmlBindingAttribute _bindingAttribute)
			{
				MethodInfo getMethod = _property.GetGetMethod(nonPublic: true);
				if (getMethod == null)
				{
					Log.Error("[XUi] Failed creating binding property wrapper: Property has no getter (" + _property.DeclaringType.FullName + "." + _property.Name + ")");
				}
				MethodFoundCallback(getMethod, _hasMultiple, _bindingAttribute);
			}
		}

		public bool TryGetBindingDelegate(string _bindingName, out XuiBindingDelegate _bindingDelegate)
		{
			if (methods.TryGetValue(_bindingName, out var value))
			{
				_bindingDelegate = value.Delegate;
				return true;
			}
			_bindingDelegate = null;
			return false;
		}

		public bool TryGetBindingData(string _bindingName, out BindingMethodData _data)
		{
			return methods.TryGetValue(_bindingName, out _data);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly MicroStopwatch mswInit = new MicroStopwatch(_bStart: false);

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<Type, BindingMethodTypeCache> cachePerType = new Dictionary<Type, BindingMethodTypeCache>(128);

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<Type, Dictionary<string, XuiBindingDelegate>> customBindingDelegates = new Dictionary<Type, Dictionary<string, XuiBindingDelegate>>();

	[PublicizedFrom(EAccessModifier.Private)]
	public static BindingMethodCache instance;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxed0 = 0;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxed1 = 1;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxedFalse = false;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly object boxedTrue = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly HashSet<Type> reusableBoxStructTypes = new HashSet<Type>
	{
		typeof(Color),
		typeof(Color32),
		typeof(Vector2),
		typeof(Vector3),
		typeof(Vector4),
		typeof(Quaternion),
		typeof(Vector2i),
		typeof(Vector3i),
		typeof(Vector2Int),
		typeof(Vector3Int)
	};

	public static BindingMethodCache Instance => instance ?? (instance = new BindingMethodCache());

	[PublicizedFrom(EAccessModifier.Private)]
	public BindingMethodTypeCache getCacheForType(Type _type)
	{
		if (!cachePerType.TryGetValue(_type, out var value))
		{
			mswInit.Start();
			value = new BindingMethodTypeCache(_type, this);
			mswInit.Stop();
			cachePerType[_type] = value;
		}
		return value;
	}

	public void RegisterCustomBindingMethod(string _bindingName, MethodInfo _method)
	{
		if (string.IsNullOrEmpty(_bindingName))
		{
			Log.Error("[XUi] Registering custom binding method for '" + _bindingName + "' failed: Binding name has to be non-empty. Method: " + _method.DeclaringType.FullName + "." + _method.Name);
		}
		if (!_method.IsStatic)
		{
			Log.Error("[XUi] Registering custom binding method for '" + _bindingName + "' failed: Method has to be static. Method: " + _method.DeclaringType.FullName + "." + _method.Name);
			return;
		}
		ParameterInfo[] parameters = _method.GetParameters();
		if (parameters.Length != 1 || !typeof(XUiController).IsAssignableFrom(parameters[0].ParameterType))
		{
			Log.Error("[XUi] Registering custom binding method for '" + _bindingName + "' failed: Methods have to take exactly one parameter with the type inheriting from XUiController. Method: " + _method.DeclaringType.FullName + "." + _method.Name);
			return;
		}
		Type parameterType = parameters[0].ParameterType;
		if (tryGetBindingObjectDelegate(_method, out var _func, out var _, out var _))
		{
			if (!customBindingDelegates.TryGetValue(parameterType, out var value))
			{
				value = new Dictionary<string, XuiBindingDelegate>();
				customBindingDelegates[parameterType] = value;
			}
			if (!value.TryAdd(_bindingName, _func))
			{
				Log.Warning("[XUi] Registering custom binding method for '" + _bindingName + "' failed: Custom binding with that name already registered. Method: " + _method.DeclaringType.FullName + "." + _method.Name);
			}
		}
	}

	public bool TryGetBindingDelegate(XUiController _controller, string _bindingName, out XuiBindingDelegate _bindingDelegate)
	{
		return getCacheForType(_controller.GetType()).TryGetBindingDelegate(_bindingName, out _bindingDelegate);
	}

	public bool TryGetBindingData(XUiController _controller, string _bindingName, out BindingMethodData _data)
	{
		return getCacheForType(_controller.GetType()).TryGetBindingData(_bindingName, out _data);
	}

	public void LogInitTotal()
	{
		Log.Out($"[XUi] BindingMethodCache total init time: {(float)mswInit.ElapsedMicroseconds / 1000f:F3} ms");
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool tryGetBindingObjectDelegate(MethodInfo _method, out XuiBindingDelegate _func, out XuiBindingBoxWriterDelegate _boxWriter, out Func<object> _createBox)
	{
		_func = null;
		_boxWriter = null;
		_createBox = null;
		if (_method == null)
		{
			Log.Error("[XUi] Failed creating binding method wrapper: MethodInfo null");
			return false;
		}
		Type returnType = _method.ReturnType;
		if (returnType == typeof(void))
		{
			Log.Error("[XUi] Failed creating binding method wrapper: Method has no return value (" + _method.DeclaringType.FullName + "." + _method.Name + ")");
			return false;
		}
		Type type = (_method.IsStatic ? _method.GetParameters()[0].ParameterType : _method.DeclaringType);
		MethodInfo methodInfo;
		if (returnType == typeof(bool))
		{
			methodInfo = new Func<MethodInfo, XuiBindingDelegate>(GetBindingObjectDelegateCoreBool<XUiController>).Method.GetGenericMethodDefinition().MakeGenericMethod(type);
		}
		else if (returnType == typeof(int))
		{
			methodInfo = new Func<MethodInfo, XuiBindingDelegate>(GetBindingObjectDelegateCoreInt<XUiController>).Method.GetGenericMethodDefinition().MakeGenericMethod(type);
		}
		else
		{
			methodInfo = ((!returnType.IsEnum) ? new Func<MethodInfo, XuiBindingDelegate>(GetBindingObjectDelegateCoreGeneric<XUiController, object>).Method.GetGenericMethodDefinition().MakeGenericMethod(type, returnType) : new Func<MethodInfo, XuiBindingDelegate>(GetBindingObjectDelegateCoreEnum<XUiController, int>).Method.GetGenericMethodDefinition().MakeGenericMethod(type, returnType));
		}
		_func = (XuiBindingDelegate)methodInfo.Invoke(null, new object[1] { _method });
		if (reusableBoxStructTypes.Contains(returnType))
		{
			(XuiBindingBoxWriterDelegate, Func<object>) tuple = ((XuiBindingBoxWriterDelegate, Func<object>))new Func<MethodInfo, (XuiBindingBoxWriterDelegate, Func<object>)>(GetBindingBoxWriterCore<XUiController, int>).Method.GetGenericMethodDefinition().MakeGenericMethod(type, returnType).Invoke(null, new object[1] { _method });
			XuiBindingBoxWriterDelegate item = tuple.Item1;
			Func<object> item2 = tuple.Item2;
			_boxWriter = item;
			_createBox = item2;
		}
		return true;
		[PublicizedFrom(EAccessModifier.Internal)]
		static (XuiBindingBoxWriterDelegate, Func<object>) GetBindingBoxWriterCore<TController, TValue>(MethodInfo _methodInner) where TController : XUiController where TValue : struct
		{
			Func<TController, TValue> typedFunc = (Func<TController, TValue>)Delegate.CreateDelegate(typeof(Func<TController, TValue>), _methodInner);
			XuiBindingBoxWriterDelegate item3 = [PublicizedFrom(EAccessModifier.Internal)] (XUiController _instance, object _box) =>
			{
				Unsafe.Unbox<TValue>(_box) = typedFunc((TController)_instance);
			};
			Func<object> item4 = [PublicizedFrom(EAccessModifier.Internal)] () => default(TValue);
			return (item3, item4);
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static XuiBindingDelegate GetBindingObjectDelegateCoreBool<TController>(MethodInfo _methodInner) where TController : XUiController
		{
			Func<TController, bool> typedFunc = (Func<TController, bool>)Delegate.CreateDelegate(typeof(Func<TController, bool>), _methodInner);
			return [PublicizedFrom(EAccessModifier.Internal)] (XUiController _instance) => (!typedFunc((TController)_instance)) ? boxedFalse : boxedTrue;
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static XuiBindingDelegate GetBindingObjectDelegateCoreEnum<TController, TEnum>(MethodInfo _methodInner) where TController : XUiController
		{
			Func<TController, TEnum> typedFunc = (Func<TController, TEnum>)Delegate.CreateDelegate(typeof(Func<TController, TEnum>), _methodInner);
			return [PublicizedFrom(EAccessModifier.Internal)] (XUiController _instance) => EnumBoxCache<TEnum>.Instance.GetBoxed(typedFunc((TController)_instance));
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static XuiBindingDelegate GetBindingObjectDelegateCoreGeneric<TController, TValue>(MethodInfo _methodInner) where TController : XUiController
		{
			Func<TController, TValue> typedFunc = (Func<TController, TValue>)Delegate.CreateDelegate(typeof(Func<TController, TValue>), _methodInner);
			return [PublicizedFrom(EAccessModifier.Internal)] (XUiController _instance) => typedFunc((TController)_instance);
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static XuiBindingDelegate GetBindingObjectDelegateCoreInt<TController>(MethodInfo _methodInner) where TController : XUiController
		{
			Func<TController, int> typedFunc = (Func<TController, int>)Delegate.CreateDelegate(typeof(Func<TController, int>), _methodInner);
			return [PublicizedFrom(EAccessModifier.Internal)] (XUiController _instance) =>
			{
				int num = typedFunc((TController)_instance);
				return num switch
				{
					0 => boxed0, 
					1 => boxed1, 
					_ => num, 
				};
			};
		}
	}
}
