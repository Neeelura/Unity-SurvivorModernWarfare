using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

	// {{ AOT assemblies
	public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
	{
		"System.Core.dll",
		"mscorlib.dll",
	};
	// }}

	// {{ constraint implement type
	// }} 

	// {{ AOT generic types
	// System.Action<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.ArraySortHelper<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.Comparer<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.ICollection<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IComparer<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IEnumerable<int>
	// System.Collections.Generic.IEnumerator<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.IEnumerator<int>
	// System.Collections.Generic.IList<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.List.Enumerator<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.List<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.Generic.ObjectComparer<HotUpdate.Entry.MetadataProbeValue>
	// System.Collections.ObjectModel.ReadOnlyCollection<HotUpdate.Entry.MetadataProbeValue>
	// System.Comparison<HotUpdate.Entry.MetadataProbeValue>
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
	// }}

	public void RefMethods()
	{
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Select<HotUpdate.Entry.MetadataProbeValue,int>(System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>,System.Func<HotUpdate.Entry.MetadataProbeValue,int>)
		// int System.Linq.Enumerable.Sum<HotUpdate.Entry.MetadataProbeValue>(System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>,System.Func<HotUpdate.Entry.MetadataProbeValue,int>)
		// System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue> System.Linq.Enumerable.Where<HotUpdate.Entry.MetadataProbeValue>(System.Collections.Generic.IEnumerable<HotUpdate.Entry.MetadataProbeValue>,System.Func<HotUpdate.Entry.MetadataProbeValue,bool>)
		// System.Collections.Generic.IEnumerable<int> System.Linq.Enumerable.Iterator<HotUpdate.Entry.MetadataProbeValue>.Select<int>(System.Func<HotUpdate.Entry.MetadataProbeValue,int>)
	}
}