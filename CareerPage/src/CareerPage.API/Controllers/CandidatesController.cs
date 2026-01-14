using Microsoft.AspNetCore.Mvc;
using CareerPage.Core.Interfaces;
using CareerPage.Core.DTOs;
using CareerPage.Core.Entities;

namespace CareerPage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IVerificationCodeRepository _verificationCodeRepository;

    public CandidatesController(ICandidateRepository candidateRepository, IVerificationCodeRepository verificationCodeRepository)
    {
        _candidateRepository = candidateRepository;
        _verificationCodeRepository = verificationCodeRepository;
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartApplication([FromBody] VerificationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var candidate = await _candidateRepository.GetByEmailAsync(request.Email);
        if (candidate == null)
        {
            candidate = new Candidate { Email = request.Email };
            await _candidateRepository.AddAsync(candidate);
        }

        var code = new Random().Next(100000, 999999).ToString();
        var verificationCode = new VerificationCode
        {
            Email = request.Email,
            Code = code,
            ExpiryDate = DateTime.UtcNow.AddMinutes(10),
            IsUsed = false
        };
        await _verificationCodeRepository.AddAsync(verificationCode);

        // In a real app, you would email this code. For now, we just return it for testing.
        return Ok(new { message = "Verification code sent.", code = code });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var verificationCode = await _verificationCodeRepository.GetLatestByEmailAsync(request.Email);

        if (verificationCode == null || verificationCode.Code != request.Code || verificationCode.ExpiryDate < DateTime.UtcNow || verificationCode.IsUsed)
        {
            return BadRequest(new { message = "Invalid or expired verification code." });
        }

        verificationCode.IsUsed = true;
        await _verificationCodeRepository.UpdateAsync(verificationCode);

        var candidate = await _candidateRepository.GetByEmailAsync(request.Email);

        return Ok(new { message = "Verification successful.", candidateId = candidate?.Id });
    }
}