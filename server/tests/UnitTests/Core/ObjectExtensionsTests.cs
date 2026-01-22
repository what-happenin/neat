using FluentAssertions;
using Xunit;
using Core.Extensions;
using System.Dynamic;

namespace UnitTests.Core
{
    /// <summary>
    /// 对象扩展方法单元测试
    /// </summary>
    public class ObjectExtensionsTests
    {
        private class TestSource
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
        }

        [Fact]
        public void ShapeData_ShouldReturnAllProperties_WhenFieldsIsNull()
        {
            // Arrange (准备)
            var source = new TestSource { Id = 1, Name = "Test", Description = "Desc" };

            // Act (执行)
            var result = source.ShapeData(null);

            // Assert (断言)
            var dict = (IDictionary<string, object?>)result;
            dict.Should().ContainKey("Id");
            dict.Should().ContainKey("Name");
            dict.Should().ContainKey("Description");
        }

        [Fact]
        public void ShapeData_ShouldReturnSelectedProperties_WhenFieldsIsProvided()
        {
            // Arrange (准备)
            var source = new TestSource { Id = 1, Name = "Test", Description = "Desc" };
            var fields = "Id, Name";

            // Act (执行)
            var result = source.ShapeData(fields);

            // Assert (断言)
            var dict = (IDictionary<string, object?>)result;
            dict.Should().ContainKey("Id");
            dict.Should().ContainKey("Name");
            dict.Should().NotContainKey("Description");
        }
    }
}
