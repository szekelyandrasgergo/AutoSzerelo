using AutoSzerelo.Server.Controllers;
using AutoSzerelo.Server.Services;
using AutoSzerelo.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace AutoSzerelo.Tests.Controllers;

public class CustomerControllerUnitTests
{
    private readonly ICustomerService _service = Substitute.For<ICustomerService>();
    private readonly CustomerController _controller;

    public CustomerControllerUnitTests()
    {
        _controller = new CustomerController(_service);
    }

    [Fact]
    public async Task GetCustomers_ReturnsOkWithCustomers()
    {
        var customers = new List<Customer> { new() { Id = 1 }, new() { Id = 2 } };
        _service.GetAllCustomersAsync().Returns(customers);

        var result = await _controller.GetCustomers();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(customers, ok.Value);
    }

    [Fact]
    public async Task ExistingCustomer_GetCustomer_ReturnsOk()
    {
        var customer = new Customer { Id = 1, Name = "Teszt" };
        _service.GetCustomerByIdAsync(1).Returns(customer);

        var result = await _controller.GetCustomer(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(customer, ok.Value);
    }

    [Fact]
    public async Task NonExistingCustomer_GetCustomer_ReturnsNotFound()
    {
        _service.GetCustomerByIdAsync(99).Returns((Customer?)null);

        var result = await _controller.GetCustomer(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task NewCustomer_CreateCustomer_ReturnsCreatedAtAction()
    {
        var input = new Customer { Name = "Új" };
        _service.CreateCustomerAsync(input).Returns(new Customer { Id = 5, Name = "Új" });

        var result = await _controller.CreateCustomer(input);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(CustomerController.GetCustomer), created.ActionName);
        Assert.Equal(5, created.RouteValues!["id"]);
    }

    [Fact]
    public async Task ExistingCustomer_UpdateCustomer_ReturnsNoContent()
    {
        var customer = new Customer { Id = 1 };
        _service.UpdateCustomerAsync(1, customer).Returns(true);

        var result = await _controller.UpdateCustomer(1, customer);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task NonExistingCustomer_UpdateCustomer_ReturnsBadRequest()
    {
        var customer = new Customer { Id = 99 };
        _service.UpdateCustomerAsync(99, customer).Returns(false);

        var result = await _controller.UpdateCustomer(99, customer);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task ExistingCustomer_DeleteCustomer_ReturnsNoContent()
    {
        _service.DeleteCustomerAsync(1).Returns(true);

        var result = await _controller.DeleteCustomer(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task NonExistingCustomer_DeleteCustomer_ReturnsNotFound()
    {
        _service.DeleteCustomerAsync(99).Returns(false);

        var result = await _controller.DeleteCustomer(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task ServiceThrowsInvalidOperation_DeleteCustomer_ReturnsBadRequestWithMessage()
    {
        _service.DeleteCustomerAsync(1).ThrowsAsync(new InvalidOperationException("Van munkája"));

        var result = await _controller.DeleteCustomer(1);

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Van munkája", bad.Value);
    }
}