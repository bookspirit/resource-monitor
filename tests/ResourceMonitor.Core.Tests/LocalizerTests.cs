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
            Assert.Equal("Overview", Localizer.Get("Mode.Overview"));
            Assert.Equal("Memory", Localizer.Get("Card.Memory"));
        }

        [Fact]
        public void Chinese_IsSelectedForZhCultures()
        {
            Localizer.UseLanguage("zh-CN");
            Assert.Equal("总览", Localizer.Get("Mode.Overview"));
            Assert.Equal("内存", Localizer.Get("Card.Memory"));
            Assert.Equal("进程", Localizer.Get("Mode.Processes"));
        }

        [Fact]
        public void Japanese_IsSelectedForJaCultures()
        {
            Localizer.UseLanguage("ja-JP");
            Assert.Equal("概要", Localizer.Get("Mode.Overview"));
            Assert.Equal("メモリ", Localizer.Get("Card.Memory"));
            Assert.Equal("プロセス", Localizer.Get("Mode.Processes"));
        }

        [Fact]
        public void UnknownCultures_FallBackToEnglish()
        {
            Localizer.UseLanguage("fr-FR");
            Assert.Equal("en", Localizer.CurrentLanguage);
            Assert.Equal("Overview", Localizer.Get("Mode.Overview"));
        }

        [Fact]
        public void UnknownKeys_FallBackToTheKey()
        {
            Localizer.UseLanguage("en");
            Assert.Equal("Does.Not.Exist", Localizer.Get("Does.Not.Exist"));
        }
    }
}
