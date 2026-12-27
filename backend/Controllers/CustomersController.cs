using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionERP.Common;
using DistributionERP.DTOs.Customers;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(
        ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _customerService.GetAllAsync(
            search, isActive, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<CustomerResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _customerService.GetByIdAsync(id, ct);

        if (result is null)
            return NotFound(
                ApiResponse<CustomerResponseDto>.Fail(
                    "Customer not found"));

        return Ok(
            ApiResponse<CustomerResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCustomerDto request,
        CancellationToken ct)
    {
        var result = await _customerService.CreateAsync(
            request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<CustomerResponseDto>.Ok(
                result, "Customer created successfully"));
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateCustomerDto request,
        CancellationToken ct)
    {
        var result = await _customerService.UpdateAsync(
            id, request, ct);

        return Ok(
            ApiResponse<CustomerResponseDto>.Ok(
                result, "Customer updated successfully"));
    }

    [HttpPatch("{id:int:min(1)}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        [FromQuery] bool? isActive,
        CancellationToken ct)
    {
        if (isActive is null)
            return BadRequest(
                ApiResponse<bool>.Fail("isActive is required"));

        await _customerService.ChangeStatusAsync(
            id, isActive.Value, ct);

        return Ok(
            ApiResponse<bool>.Ok(
                true, "Customer status updated"));
    }
}