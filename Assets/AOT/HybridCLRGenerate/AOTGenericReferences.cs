using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"System.Core.dll",
		"UnityEngine.CoreModule.dll",
		"UnityEngine.JSONSerializeModule.dll",
		"YooAsset.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// System.Action<HotUpdate.Entry.MetadataProbeValue>
	// System.Action<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Action<UnityEngine.Vector3>
	// System.Action<int,int>
	// System.Action<int>
	// System.Action<object>
	// System.Collections.Generic.ArraySortHelper<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.ArraySortHelper<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.ArraySortHelper<UnityEngine.Vector3>
	// System.Collections.Generic.ArraySortHelper<object>
	// System.Collections.Generic.Comparer<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.Comparer<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.Comparer<UnityEngine.Vector3>
	// System.Collections.Generic.Comparer<object>
	// System.Collections.Generic.Dictionary.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.KeyCollection<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
	// System.Collections.Generic.Dictionary.ValueCollection<object,object>
	// System.Collections.Generic.Dictionary<object,object>
	// System.Collections.Generic.EqualityComparer<UnityEngine.Vector3>
	// System.Collections.Generic.EqualityComparer<object>
	// System.Collections.Generic.ICollection<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.ICollection<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.ICollection<UnityEngine.Vector3>
	// System.Collections.Generic.ICollection<object>
	// System.Collections.Generic.IComparer<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IComparer<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.IComparer<UnityEngine.Vector3>
	// System.Collections.Generic.IComparer<object>
	// System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerable<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.IEnumerable<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerable<int>
	// System.Collections.Generic.IEnumerable<object>
	// System.Collections.Generic.IEnumerator<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
	// System.Collections.Generic.IEnumerator<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.IEnumerator<UnityEngine.Vector3>
	// System.Collections.Generic.IEnumerator<int>
	// System.Collections.Generic.IEnumerator<object>
	// System.Collections.Generic.IEqualityComparer<object>
	// System.Collections.Generic.IList<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IList<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.IList<UnityEngine.Vector3>
	// System.Collections.Generic.IList<object>
	// System.Collections.Generic.IReadOnlyCollection<object>
	// System.Collections.Generic.IReadOnlyList<object>
	// System.Collections.Generic.KeyValuePair<object,object>
	// System.Collections.Generic.List.Enumerator<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.List.Enumerator<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.List.Enumerator<UnityEngine.Vector3>
	// System.Collections.Generic.List.Enumerator<object>
	// System.Collections.Generic.List<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.List<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.List<UnityEngine.Vector3>
	// System.Collections.Generic.List<object>
	// System.Collections.Generic.ObjectComparer<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.ObjectComparer<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.Generic.ObjectComparer<UnityEngine.Vector3>
	// System.Collections.Generic.ObjectComparer<object>
	// System.Collections.Generic.ObjectEqualityComparer<UnityEngine.Vector3>
	// System.Collections.Generic.ObjectEqualityComparer<object>
	// System.Collections.Generic.Queue.Enumerator<object>
	// System.Collections.Generic.Queue<object>
	// System.Collections.ObjectModel.ReadOnlyCollection<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Vector3>
	// System.Collections.ObjectModel.ReadOnlyCollection<object>
	// System.Comparison<HotUpdate.Entry.MetadataProbeValue>
	// System.Comparison<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Comparison<UnityEngine.Vector3>
	// System.Comparison<object>
	// System.Func<HotUpdate.Entry.MetadataProbeValue,byte>
	// System.Func<HotUpdate.Entry.MetadataProbeValue,int>
	// System.Func<int,byte>
	// System.Linq.Enumerable.Iterator<HotUpdate.Entry.MetadataProbeValue>
	// System.Linq.Enumerable.Iterator<int>
	// System.Linq.Enumerable.WhereArrayIterator<HotUpdate.Entry.MetadataProbeValue>
	// System.Linq.Enumerable.WhereEnumerableIterator<HotUpdate.Entry.MetadataProbeValue>
	// System.Linq.Enumerable.WhereEnumerableIterator<int>
	// System.Linq.Enumerable.WhereListIterator<HotUpdate.Entry.MetadataProbeValue>
	// System.Linq.Enumerable.WhereSelectArrayIterator<HotUpdate.Entry.MetadataProbeValue,int>
	// System.Linq.Enumerable.WhereSelectEnumerableIterator<HotUpdate.Entry.MetadataProbeValue,int>
	// System.Linq.Enumerable.WhereSelectListIterator<HotUpdate.Entry.MetadataProbeValue,int>
	// System.Predicate<HotUpdate.Entry.MetadataProbeValue>
	// System.Predicate<System.ValueTuple<object,UnityEngine.Vector3>>
	// System.Predicate<UnityEngine.Vector3>
	// System.Predicate<object>
	// System.ValueTuple<object,UnityEngine.Vector3>
	// }}

	public void RefMethods()
	{
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Select<HotUpdate.Entry.MetadataProbeValue,int>(System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>,System.Func<HotUpdate.Entry.MetadataProbeValue,int>)
		// int System.Linq.Enumerable.Sum<HotUpdate.Entry.MetadataProbeValue>(System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>,System.Func<HotUpdate.Entry.MetadataProbeValue,int>)
		// System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue> System.Linq.Enumerable.Where<HotUpdate.Entry.MetadataProbeValue>(System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>,System.Func<HotUpdate.Entry.MetadataProbeValue,bool>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Iterator<HotUpdate.Entry.MetadataProbeValue>.Select<int>(System.Func<HotUpdate.Entry.MetadataProbeValue,int>)
		// object& System.Runtime.CompilerServices.Unsafe.As<object,object>(object&)
		// System.Void* System.Runtime.CompilerServices.Unsafe.AsPointer<object>(object&)
		// object UnityEngine.Component.GetComponent<object>()
		// object UnityEngine.Component.GetComponentInChildren<object>()
		// object UnityEngine.GameObject.AddComponent<object>()
		// object UnityEngine.GameObject.GetComponent<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>()
		// object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
		// object UnityEngine.JsonUtility.FromJson<object>(string)
		// object UnityEngine.Object.FindObjectOfType<object>()
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform,bool)
		// object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Vector3,UnityEngine.Quaternion)
		// YooAsset.AssetHandle YooAsset.ResourcePackage.LoadAssetSync<object>(string)
	}
}