using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Application.DTOs;
using RecruitmentCrm.Domain.Entities;
using RecruitmentCrm.Domain.Enums;
using RecruitmentCrm.Infrastructure.Data;

namespace RecruitmentCrm.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;

    public ClientsController(ApplicationDbContext context, ICurrentTenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> GetClients()
    {
        // Candidate has no access to client records
        if (_tenantService.Role == UserRole.Candidate)
        {
            return Ok(new List<ClientDto>());
        }

        var query = _context.Clients.AsQueryable();

        // Corporate HR / Client can only see their own company
        if ((_tenantService.Role == UserRole.CorporateHr || _tenantService.Role == UserRole.Client) && _tenantService.ClientId.HasValue)
        {
            query = query.Where(c => c.Id == _tenantService.ClientId.Value);
        }

        var clients = await query
            .Include(c => c.Jobs)
            .Select(c => new ClientDto(
                c.Id,
                c.Name,
                c.Code,
                c.Industry,
                c.CountryCode,
                c.City,
                c.BillingAddress,
                c.DefaultFeePercentage,
                c.DefaultPaymentTermsDays,
                c.ReplacementGuaranteeDays,
                c.Jobs.Count
            ))
            .ToListAsync();

        return Ok(clients);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> CreateClient([FromBody] CreateClientRequest request)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            Industry = request.Industry,
            CountryCode = request.CountryCode,
            City = request.City,
            BillingAddress = request.BillingAddress,
            DefaultFeePercentage = request.DefaultFeePercentage,
            DefaultPaymentTermsDays = request.DefaultPaymentTermsDays,
            ReplacementGuaranteeDays = request.ReplacementGuaranteeDays
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return Ok(new ClientDto(
            client.Id,
            client.Name,
            client.Code,
            client.Industry,
            client.CountryCode,
            client.City,
            client.BillingAddress,
            client.DefaultFeePercentage,
            client.DefaultPaymentTermsDays,
            client.ReplacementGuaranteeDays,
            0
        ));
    }
}

