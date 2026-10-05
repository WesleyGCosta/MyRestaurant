using Domain.Entities;
using Domain.Exceptions;

namespace Tests.Units.Domain.Entities
{
    public class CashSessionTests
    {
        [Fact]
        public void Contructor_WithValidParameters_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            var openedBy = Guid.NewGuid();
            var openingAmount = 100m;
            // Act
            var cashSession = new CashSession(openedBy, openingAmount);
            // Assert
            Assert.Equal(openedBy, cashSession.OpenedBy);
            Assert.Equal(openingAmount, cashSession.OpeningAmount);
            Assert.NotEqual(default, cashSession.OpenedAt);
            Assert.Null(cashSession.ClosedAt);
            Assert.Null(cashSession.ClosedBy);
            Assert.Null(cashSession.ClosingAmount);
        }

        [Theory]
        [InlineData(-0.01)]
        [InlineData(-100)]
        public void Constructor_WithNegativeOpeningAmount_ShouldThrowBusinessException(double openingAmountValue)
        {
            // Arrange
            var openedBy = Guid.NewGuid();
            var openingAmount = (decimal)openingAmountValue;

            // Act & Assert
            var exception = Assert.Throws<BusinessException>(
                () => new CashSession(openedBy, openingAmount));

            Assert.Equal(nameof(openingAmount), exception.ParamName);
        }

        [Fact]
        public void Constructor_WithEmptyOpenedBy_ShouldThrowBusinessException()
        {
            // Arrange
            var openedBy = Guid.Empty;
            var openingAmount = 100m;
            // Act & Assert
            var exception = Assert.Throws<BusinessException>(
                () => new CashSession(openedBy, openingAmount));
            Assert.Equal(nameof(openedBy), exception.ParamName);
        }

        [Fact]
        public void CloseSession_WithValidParameters_ShouldUpdatePropertiesCorrectly()
        {
            // Arrange
            var openedBy = Guid.NewGuid();
            var openingAmount = 100m;
            var cashSession = new CashSession(openedBy, openingAmount);
            var closedBy = Guid.NewGuid();
            var closingAmount = 150m;

            // Act
            cashSession.CloseSession(closedBy, closingAmount);

            // Assert
            Assert.Equal(closedBy, cashSession.ClosedBy);
            Assert.Equal(closingAmount, cashSession.ClosingAmount);
        }

        [Fact]
        public void CloseSession_WhenAlreadyClosed_ShouldThrowConflictException()
        {
            // Arrange
            var openedBy = Guid.NewGuid();
            var openingAmount = 100m;
            var cashSession = new CashSession(openedBy, openingAmount);
            var closedBy = Guid.NewGuid();
            var closingAmount = 150m;
            cashSession.CloseSession(closedBy, closingAmount);
            // Act & Assert
            Assert.Throws<ConflictException>(() => cashSession.CloseSession(closedBy, closingAmount));
        }
    }
}
