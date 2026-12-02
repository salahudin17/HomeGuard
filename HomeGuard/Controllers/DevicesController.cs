using HomeGuard.Core.DTOs.Devices;
using HomeGuard.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HomeGuard.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _deviceService;

    public DevicesController(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DeviceDto>>> GetAll()
    {
        var devices = await _deviceService.GetAllAsync();
        return Ok(devices);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceDto>> GetById(int id)
    {
        var device = await _deviceService.GetByIdAsync(id);

        if (device is null)
            return NotFound();

        return Ok(device);
    }

    [HttpPost]
    public async Task<ActionResult<DeviceDto>> Create(CreateDeviceDto dto)
    {
        try
        {
            var device = await _deviceService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = device.Id },
                device);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DeviceDto>> Update(
        int id,
        UpdateDeviceDto dto)
    {
        try
        {
            var device = await _deviceService.UpdateAsync(id, dto);

            if (device is null)
                return NotFound();

            return Ok(device);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _deviceService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
