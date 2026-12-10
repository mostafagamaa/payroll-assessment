using FluentValidation;
using Payroll.Application.Common;
using Payroll.Application.Employees;

namespace Payroll.UnitTests.Employees;

public sealed class EmployeeServiceTests
{
    private readonly InMemoryEmployeeRepository _repository = new();
    private readonly EmployeeService _service;

    public EmployeeServiceTests()
    {
        _service = new EmployeeService(
            _repository,
            _repository,
            new EmployeeRequestValidator(new FixedClock(new DateOnly(2026, 3, 15))),
            new EmployeeSearchQueryValidator());
    }

    [Fact]
    public async Task Create_ValidRequest_SavesAndNormalizesEmail()
    {
        var created = await _service.CreateAsync(EmployeeFactory.ValidRequest(" New.Person@Example.COM "), default);

        Assert.Equal("new.person@example.com", created.Email);
        Assert.Equal(1, _repository.SaveCount);
    }

    [Fact]
    public async Task Create_InvalidRequest_ThrowsValidationAndDoesNotSave()
    {
        var request = EmployeeFactory.ValidRequest() with { BaseMonthlySalary = 0 };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(request, default));
        Assert.Equal(0, _repository.SaveCount);
    }

    [Fact]
    public async Task Create_DuplicateEmailIgnoringCase_ThrowsConflict()
    {
        await _service.CreateAsync(EmployeeFactory.ValidRequest("a@example.com"), default);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.CreateAsync(EmployeeFactory.ValidRequest("A@Example.com"), default));
    }

    [Fact]
    public async Task Update_KeepingOwnEmail_IsNotAConflict()
    {
        var created = await _service.CreateAsync(EmployeeFactory.ValidRequest("a@example.com"), default);

        var updated = await _service.UpdateAsync(created.Id, EmployeeFactory.ValidRequest("a@example.com") with { JobTitle = "Lead" }, default);

        Assert.Equal("Lead", updated.JobTitle);
    }

    [Fact]
    public async Task Update_ToAnotherEmployeesEmail_ThrowsConflict()
    {
        await _service.CreateAsync(EmployeeFactory.ValidRequest("a@example.com"), default);
        var second = await _service.CreateAsync(EmployeeFactory.ValidRequest("b@example.com"), default);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.UpdateAsync(second.Id, EmployeeFactory.ValidRequest("a@example.com"), default));
    }

    [Fact]
    public async Task Get_UnknownId_ThrowsNotFound() =>
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetAsync(42, default));

    [Fact]
    public async Task Delete_IsSoft_AndEmployeeIsNoLongerFound()
    {
        var created = await _service.CreateAsync(EmployeeFactory.ValidRequest(), default);

        await _service.DeleteAsync(created.Id, default);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetAsync(created.Id, default));
    }

    [Fact]
    public async Task Delete_FreesEmailForReuse()
    {
        var created = await _service.CreateAsync(EmployeeFactory.ValidRequest("a@example.com"), default);
        await _service.DeleteAsync(created.Id, default);

        var recreated = await _service.CreateAsync(EmployeeFactory.ValidRequest("a@example.com"), default);

        Assert.NotEqual(created.Id, recreated.Id);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task Search_InvalidPaging_ThrowsValidation(int page, int pageSize) =>
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.SearchAsync(new EmployeeSearchQuery(Page: page, PageSize: pageSize), default));
}
