namespace Hyperbee.Collections.Tests;

[TestClass]
public class AhoCorasickTests
{
    private static string Match<TType>( FindResult<TType> match, string source ) => source.Substring( match.Index, match.Length );

    [TestMethod]
    public void Should_find_entries()
    {
        const string haystack = "all your bbbaselless belongs to us base base!";

        var trie = new AhoCorasickTrie();
        trie.Add( "all" );
        trie.Add( "bbaselless" );
        trie.Add( "base" );
        trie.Add( "ase" );
        trie.Add( "sell" );

        var matches = trie.Find( haystack ).ToArray();

        Assert.HasCount( 9, matches );

        Assert.IsTrue( "all" == Match( matches[0], haystack ) && 0 == matches[0].Index );
        Assert.IsTrue( "base" == Match( matches[1], haystack ) && 11 == matches[1].Index );
        Assert.IsTrue( "ase" == Match( matches[2], haystack ) && 12 == matches[2].Index );
        Assert.IsTrue( "sell" == Match( matches[3], haystack ) && 13 == matches[3].Index );
        Assert.IsTrue( "bbaselless" == Match( matches[4], haystack ) && 10 == matches[4].Index );
        Assert.IsTrue( "base" == Match( matches[5], haystack ) && 35 == matches[5].Index );
        Assert.IsTrue( "ase" == Match( matches[6], haystack ) && 36 == matches[6].Index );
        Assert.IsTrue( "base" == Match( matches[7], haystack ) && 40 == matches[7].Index );
        Assert.IsTrue( "ase" == Match( matches[8], haystack ) && 41 == matches[8].Index );
    }

    [TestMethod]
    public void Should_find_selected_entries()
    {
        const string haystack = "all your bbbaselless belongs to us base base!";

        var trie = new AhoCorasickTrie();
        trie.Add( "all" );
        trie.Add( "bbaselless" );
        trie.Add( "base" );
        trie.Add( "ase" );
        trie.Add( "sell" );

        var matches = trie.Find( haystack ).Where( x => x.Overlap == 0 ).ToArray();

        Assert.HasCount( 4, matches );

        Assert.IsTrue( "all" == Match( matches[0], haystack ) && 0 == matches[0].Index );
        Assert.IsTrue( "bbaselless" == Match( matches[1], haystack ) && 10 == matches[1].Index );
        Assert.IsTrue( "base" == Match( matches[2], haystack ) && 35 == matches[2].Index );
        Assert.IsTrue( "base" == Match( matches[3], haystack ) && 40 == matches[3].Index );
    }

    [TestMethod]
    public void Should_find_selected1_entries()
    {
        const string haystack = "all your Base belongs to us! living in a tent fortification base.";

        var counter = new Dictionary<string, int>();

        var trie = new AhoCorasickTrie<string>( true );
        trie.Add( "base", "key_base" );
        trie.Add( "fortification", "key_base" );
        trie.Add( "tent", "key_tent" );

        var matches = trie.Find( haystack )
            .Where( x =>
            {
                counter.TryGetValue( x.Tag, out var value );
                value++;
                counter[x.Tag] = value;

                return value < 3;
            } )
            .ToArray();

        Assert.HasCount( 3, matches );

        Assert.IsTrue( Match( matches[0], haystack ) == "Base" && "key_base" == matches[0].Tag && 9 == matches[0].Index );
        Assert.IsTrue( Match( matches[1], haystack ) == "tent" && "key_tent" == matches[1].Tag && 41 == matches[1].Index );
        Assert.IsTrue( Match( matches[2], haystack ) == "fortification" && "key_base" == matches[2].Tag && 46 == matches[2].Index );
    }

    [TestMethod]
    public void Should_find_caseinsensistive_entries()
    {
        const string haystack = "all your Base belongs to us base!";

        var trie = new AhoCorasickTrie( true );
        trie.Add( "base" );

        var matches = trie.Find( haystack ).ToArray();

        Assert.HasCount( 2, matches );
    }

    [TestMethod]
    public void Should_return_associated_value()
    {
        const string haystack = "all your base are belongs to us!";
        var words = new[] { "belongs", "base" };

        var trie = new AhoCorasickTrie<int>();

        for ( var i = 0; i < words.Length; i++ )
            trie.Add( words[i], i );

        var matches = trie.Find( haystack );
        var lines = matches.Select( x => x.Tag ).ToArray();

        Assert.HasCount( 2, lines );
        Assert.AreEqual( 1, lines[0] );
        Assert.AreEqual( 0, lines[1] );
    }

    [TestMethod]
    public void Should_return_projected_value()
    {
        const string haystack = "all your base are belongs to us!";

        var guid0 = Guid.NewGuid();
        var guid1 = Guid.NewGuid();
        var guidRef = Guid.NewGuid();

        var trie = new AhoCorasickTrie<Guid>();
        trie.Add( "belongs", guid0 );
        trie.Add( "base", guid1 );

        var matches = trie.Find( haystack )
            .Select( x => new
            {
                x.Index,
                x.Length,
                Word = haystack.Substring( x.Index, x.Length ),
                GuidTag = x.Tag,
                GuidRef = guidRef
            } )
            .ToArray();

        Assert.HasCount( 2, matches );
        Assert.AreEqual( "base", matches[0].Word );
        Assert.AreEqual( guid1, matches[0].GuidTag );
        Assert.AreEqual( guidRef, matches[1].GuidRef );
    }

    [TestMethod]
    public void Should_find_phrases_added_after_a_search()
    {
        var trie = new AhoCorasickTrie();
        trie.Add( "she" );
        Assert.HasCount( 1, trie.Find( "ushers" ).ToArray() );

        trie.Add( "he" );
        trie.Add( "hers" );

        var words = trie.Find( "ushers" ).Select( x => Match( x, "ushers" ) ).ToArray();
        CollectionAssert.AreEqual( new[] { "she", "he", "hers" }, words );
    }

    [TestMethod]
    public void Should_find_the_same_matches_as_a_naive_search()
    {
        // a two letter alphabet produces many overlaps and suffix links
        for ( var seed = 0; seed < 50; seed++ )
        {
            var random = new Random( seed );
            string Next( int length ) => string.Concat( Enumerable.Range( 0, length ).Select( _ => random.Next( 2 ) == 0 ? 'a' : 'b' ) );

            var phrases = Enumerable.Range( 0, 8 ).Select( _ => Next( random.Next( 1, 6 ) ) ).Distinct().ToArray();
            var text = Next( 60 );

            var trie = new AhoCorasickTrie<string>();
            foreach ( var phrase in phrases )
                trie.Add( phrase, phrase );

            var expected = phrases
                .SelectMany( phrase => Enumerable.Range( 0, text.Length )
                    .Where( i => string.CompareOrdinal( text, i, phrase, 0, phrase.Length ) == 0 )
                    .Select( i => $"{i}:{phrase}" ) )
                .ToArray();

            var result = trie.Find( text ).Select( x => $"{x.Index}:{x.Tag}" ).ToArray();
            CollectionAssert.AreEquivalent( expected, result, $"seed {seed}" );
        }
    }

    [TestMethod]
    public void Should_find_nothing_without_a_match()
    {
        var trie = new AhoCorasickTrie();
        Assert.IsEmpty( trie.Find( "text" ) );

        trie.Add( "Base" );
        Assert.IsEmpty( trie.Find( "" ) );
        Assert.IsEmpty( trie.Find( "base" ) ); // case-sensitive by default
    }
}
