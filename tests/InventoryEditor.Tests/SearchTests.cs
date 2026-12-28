using Xunit;

namespace InventoryEditor.Tests;

public class SearchTests
{
    [Theory]
    [InlineData("士兵的注射器", "shibingdezhusheqi|sbdzsq")]
    [InlineData("撬棍", "qiaogun|qg")]
    [InlineData("导弹 1 号", "daodan1hao|dd1h")]
    public void EmbeddedDictionaryProvidesSpellingAndInitials(string name, string expected)
        => Assert.Equal(expected, Pinyin.Romanize(name));
}
