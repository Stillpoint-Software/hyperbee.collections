using System.Collections;
using System.Collections.Specialized;
using Hyperbee.Collections.Extensions;

namespace Hyperbee.Collections.Tests.Extensions;

[TestClass]
public class CollectionExtensionsTests
{
    [TestMethod]
    public void IsNullOrEmpty_ShouldDetectNullAndEmpty()
    {
        Assert.IsTrue( ((ICollection) null).IsNullOrEmpty() );
        Assert.IsTrue( Array.Empty<int>().IsNullOrEmpty() );
        Assert.IsFalse( new[] { 1 }.IsNullOrEmpty() );
    }

    [TestMethod]
    public void GetDimensions_ShouldReturnLengthPerDimension()
    {
        CollectionAssert.AreEqual( new long[] { 4 }, new int[4].GetDimensions() );
        CollectionAssert.AreEqual( new long[] { 2, 3, 4 }, new int[2, 3, 4].GetDimensions( out var length ) );
        Assert.AreEqual( 24, length );
    }

    [TestMethod]
    public void AddOrUpdate_ShouldReplaceEqualItem()
    {
        var set = new HashSet<string>( StringComparer.OrdinalIgnoreCase ) { "a" };

        Assert.IsTrue( set.AddOrUpdate( "A" ) );
        Assert.IsTrue( set.AddOrUpdate( "b" ) );

        CollectionAssert.AreEquivalent( new[] { "A", "b" }, set.ToArray() );
        Assert.ThrowsExactly<ArgumentNullException>( () => ((ISet<string>) null).AddOrUpdate( "a" ) );
    }

    [TestMethod]
    public void ToDictionary_ShouldCopyValues_IgnoringCaseByDefault()
    {
        var collection = new NameValueCollection { { "a", "1" }, { "b", "2" } };

        var result = collection.ToDictionary();

        Assert.HasCount( 2, result );
        Assert.AreEqual( "1", result["A"] );
        Assert.IsFalse( collection.ToDictionary( StringComparer.Ordinal ).ContainsKey( "A" ) );
    }

    [TestMethod]
    public void ToDictionary_ShouldCombineKeysThatDifferByCase()
    {
        // the source is case-sensitive, so these are three separate keys
        var collection = new NameValueCollection( StringComparer.Ordinal ) { { "key", "1" }, { "Key", "2" }, { "KEY", "3" } };

        var result = collection.ToDictionary();

        Assert.HasCount( 1, result );
        CollectionAssert.AreEqual( new[] { "1", "2", "3" }, (List<string>) result["key"] );
    }

    [TestMethod]
    public void ToExpando_ShouldConvertNestedDictionariesAndCollections()
    {
        var source = new Dictionary<string, object>
        {
            ["name"] = "a",
            ["child"] = new Dictionary<string, object> { ["value"] = 1 },
            ["items"] = new object[] { 2, new Dictionary<string, object> { ["value"] = 3 } }
        };

        dynamic result = source.ToExpando();

        Assert.AreEqual( "a", (string) result.name );
        Assert.AreEqual( 1, (int) result.child.value );
        Assert.AreEqual( 2, (int) result.items[0] );
        Assert.AreEqual( 3, (int) result.items[1].value );
    }
}
