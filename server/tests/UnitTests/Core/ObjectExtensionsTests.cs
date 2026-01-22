using FluentAssertions;
using Xunit;
using Core.Extensions;
using System.Dynamic;

namespace UnitTests.Core
{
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
            // Arrange
            var source = new TestSource { Id = 1, Name = "Test", Description = "Desc" };

            // Act
            var result = source.ShapeData(null);

            // Assert
            var dict = (IDictionary<string, object?>)result;
            dict.Should().ContainKey("Id");
            dict.Should().ContainKey("Name");
            dict.Should().ContainKey("Description");
        }

        [Fact]
        public void ShapeData_ShouldReturnSelectedProperties_WhenFieldsIsProvided()
        {
            // Arrange
            var source = new TestSource { Id = 1, Name = "Test", Description = "Desc" };
            var fields = "Id, Name";

            // Act
            var result = source.ShapeData(fields);

            // Assert
            var dict = (IDictionary<string, object?>)result;
            dict.Should().ContainKey("Id");
            dict.Should().ContainKey("Name");
            dict.Should().NotContainKey("Description");
        }
    }
}
