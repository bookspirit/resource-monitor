using ResourceMonitor.Core.Localization;
using Xunit;

namespace ResourceMonitor.Core.Tests
{
    public class LocalizerTests
    {
        [Fact]
        public void English_IsTheDefault()
        {
            Localizer.UseLanguage("en-US");
            Assert.Equal("Resource Monitor", Localizer.Get("Dashboard.Title"));
            Assert.Equal("Memory", Localizer.Get("Card.Memory"));
        }

        [Fact]
        public void Chinese_IsSelectedForZhCultures()
        {
            Localizer.UseLanguage("zh-CN");
            Assert.Equal("资源监视器", Localizer.Get("Dashboard.Title"));
            Assert.Equal("内存", Localizer.Get("Card.Memory"));
            Assert.Equal("返回", Localizer.Get("Detail.Back"));
        }

        [Fact]
        public void Japanese_IsSelectedForJaCultures()
        {
            Localizer.UseLanguage("ja-JP");
            Assert.Equal("リソース モニター", Localizer.Get("Dashboard.Title"));
            Assert.Equal("メモリ", Localizer.Get("Card.Memory"));
            Assert.Equal("戻る", Localizer.Get("Detail.Back"));
        }

        [Fact]
        public void UnknownCultures_FallBackToEnglish()
        {
            Localizer.UseLanguage("fr-FR");
            Assert.Equal("en", Localizer.CurrentLanguage);
            Assert.Equal("Resource Monitor", Localizer.Get("Dashboard.Title"));
        }

        [Fact]
        public void UnknownKeys_FallBackToTheKey()
        {
            Localizer.UseLanguage("en");
            Assert.Equal("Does.Not.Exist", Localizer.Get("Does.Not.Exist"));
        }
    }
}
