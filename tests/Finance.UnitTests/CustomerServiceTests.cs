
using Finance.Application.Customers;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;
using FluentValidation;
using Moq;
using Xunit;

namespace Finance.UnitTests;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _repo = new();
    private readonly CustomerService _service;

    public CustomerServiceTests()
        => _service = new CustomerService(_repo.Object, new SaveCustomerRequestValidator());

    private static SaveCustomerRequest ValidRequest() => new("Ali", "Veli", "ali@test.com", null);

    [Fact]
    public async Task Create_WithDuplicateEmail_ThrowsConflict()
    {
        _repo.Setup(r => r.EmailExistsAsync("ali@test.com", null, It.IsAny<CancellationToken>()))
             .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(ValidRequest(), default));
        _repo.Verify(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WithInvalidRequest_ThrowsValidationBeforeTouchingRepository()
    {
        var bad = new SaveCustomerRequest("", "Veli", "ali@test.com", null);

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(bad, default));
        _repo.Verify(r => r.EmailExistsAsync(It.IsAny<string>(), It.IsAny<Guid?>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_ValidRequest_SavesAndReturnsResponse()
    {
        var response = await _service.CreateAsync(ValidRequest(), default);

        Assert.Equal("ali@test.com", response.Email);
        _repo.Verify(r => r.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetById_Unknown_ThrowsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync((Customer?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid(), default));
    }
}

