using Microsoft.CSharp.RuntimeBinder;

namespace Hyperbee.Collections.Tests;

[TestClass]
public class DynamicDictionaryTests
{
    [TestMethod]
    public void Member_ShouldReadAndWriteSource()
    {
        var dictionary = new DynamicDictionary();
        dynamic dyn = dictionary;

        dyn.Name = "Hyperbee";

        Assert.AreEqual( "Hyperbee", (string) dyn.Name );
        Assert.AreEqual( "Hyperbee", (string) dyn["Name"] );
        Assert.AreEqual( "Hyperbee", dictionary.Source["Name"] );
    }

    [TestMethod]
    public void MissingName_ShouldThrowFromMember_AndReturnNullFromIndexer()
    {
        dynamic dyn = new DynamicDictionary();

        Assert.IsNull( (object) dyn["Missing"] );
        Assert.ThrowsExactly<RuntimeBinderException>( () => { _ = dyn.Missing; } );
    }

    [TestMethod]
    public void Enumeration_ShouldReturnItemsAndMemberNames()
    {
        var dictionary = new DynamicDictionary { ["a"] = 1, ["b"] = 2 };

        CollectionAssert.AreEquivalent( new[] { "a", "b" }, dictionary.GetDynamicMemberNames().ToArray() );
        CollectionAssert.AreEquivalent( new object[] { 1, 2 }, dictionary.Select( pair => pair.Value ).ToArray() );
    }

    [TestMethod]
    public void Equals_ShouldBeTrueForSameInstance_AndFalseForNull()
    {
        var dictionary = new DynamicDictionary { ["a"] = 1 };

        Assert.IsTrue( dictionary.Equals( (object) dictionary ) );
        Assert.IsTrue( dictionary.Equals( dictionary ) );
        Assert.IsFalse( dictionary.Equals( (object) null ) );
        Assert.IsFalse( dictionary.Equals( (DynamicDictionaryBase<object>) null ) );
        Assert.IsFalse( dictionary.Equals( "a" ) );
        Assert.AreEqual( dictionary.GetHashCode(), dictionary.GetHashCode() );
    }

    [TestMethod]
    public void DerivedDictionary_ShouldKeepValueType()
    {
        var dictionary = new IntDictionary();
        dynamic dyn = dictionary;

        dyn.Count = 5;

        Assert.AreEqual( 5, dictionary.Source["Count"] );
        Assert.ThrowsExactly<RuntimeBinderException>( () => { dyn.Count = "five"; } );
    }

    [TestMethod]
    public void FromObject_ShouldCopyReadWriteProperties()
    {
        var result = DynamicDictionary.FromObject( new Sample { Name = "a" } );

        CollectionAssert.AreEquivalent( new[] { "Name" }, result.Source.Keys.ToArray() );
        Assert.AreEqual( "a", result.Source["Name"] );
    }

    [TestMethod]
    public void FromObject_ShouldIncludeNonPublicProperties_WhenRequested()
    {
        var result = DynamicDictionary.FromObject( new Sample { Name = "a", Secret = "b" }, includeNonPublic: true );

        CollectionAssert.AreEquivalent( new[] { "Name", "Secret" }, result.Source.Keys.ToArray() );
        Assert.AreEqual( "b", result.Source["Secret"] );
    }

    [TestMethod]
    public void FromObject_ShouldThrow_WhenInstanceIsNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>( () => DynamicDictionary.FromObject( null ) );
    }

    private class IntDictionary : DynamicDictionaryBase<int>;

    private class Sample
    {
        public string Name { get; set; }
        public string ReadOnly => "ignored";
        internal string Secret { get; set; }
    }
}
