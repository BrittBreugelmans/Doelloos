using Xunit;
using Doelloos.Domain.Darts;

namespace Doelloos.Domain.Tests.Darts
{
    public class DartTests
    {
        [Fact]
        public void Value_Triple20_Is60()
        {
            //Arrange
            var dart = Dart.Triple(20);

            //Act
            var value = dart.Value;

            //Assert
            Assert.Equal(60, value);
        }

        [Fact]
        public void Value_InnerBull_Is50()
        {
            //Arrange
            var dart = Dart.InnerBull;

            //Act
            var value = dart.Value;

            //Assert
            Assert.Equal(50, value);
        }

        [Fact]
        public void Value_OuterBull_Is25()
        {
            //Arrange
            var dart = Dart.OuterBull;

            //Act
            var value = dart.Value;

            //Assert
            Assert.Equal(25, value);
        }

        [Fact]
        public void Value_Miss_Is0()
        {
            //Arrange
            var dart = Dart.Miss;

            //Act
            var value = dart.Value;

            //Assert
            Assert.Equal(0, value);
        }

        [Fact]
        public void IsDouble_InnerBull_IsTrue()
        {
            //Arrange
            var dart = Dart.InnerBull;

            //Act
            var isDouble = dart.IsDouble;

            //Assert
            Assert.True(isDouble);
        }

        [Fact]
        public void IsDouble_OuterBull_IsFalse()
        {
            //Arrange
            var dart = Dart.OuterBull;

            //Act
            var isDouble = dart.IsDouble;

            //Assert
            Assert.False(isDouble);
        }

        [Fact]
        public void Single_Segment21_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Dart.Single(21));
        }

        [Fact]
        public void Single_Segment0_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Dart.Single(0));
        }

        [Fact]
        public void Double_Segment25_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Dart.Double(25));
        }

        [Theory]
        [InlineData(1)]
        [InlineData(16)]
        [InlineData(20)]
        public void IsDouble_DoubleSegment_IsTrue(int segment)
        {
            var dart = Dart.Double(segment);
            var isDouble = dart.IsDouble;
            Assert.True(isDouble);
        }

        [Theory]
        [InlineData(20, Multiplier.Single)]
        [InlineData(20, Multiplier.Triple)]
        public void IsDouble_SingleOrTriple_IsFalse(int segment, Multiplier multiplier)
        {
            Dart.TryCreate(segment, multiplier, out var dart);
            var isDouble = dart!.Value.IsDouble;
            Assert.False(isDouble);

        }

        [Theory]
        [InlineData(25, Multiplier.Triple)]
        [InlineData(0, Multiplier.Double)]
        [InlineData(0, Multiplier.Triple)]
        [InlineData(21, Multiplier.Single)]
        [InlineData(24, Multiplier.Single)]
        [InlineData(5, (Multiplier)7)]
        public void TryCreate_ImpossibleDart_ReturnsFalse(int segment, Multiplier multiplier)
        {
            Assert.False(Dart.TryCreate(segment, multiplier, out _));
        }

        [Fact]
        public void TryCreate_AllCombinations_Gives63Darts()
        {
            var count = 0;

            for (int i = 0; i <= 25; i++)
            {
                foreach(var m in Enum.GetValues<Multiplier>())
                {
                    if (Dart.TryCreate(i, m, out _))  count++;
                }
            }

            Assert.Equal(63, count);
        }
    }

}