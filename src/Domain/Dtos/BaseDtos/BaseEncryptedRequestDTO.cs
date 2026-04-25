using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.BaseDtos;

public class BaseEncryptedRequestDto
{
    [MinLength(32, ErrorMessage = "{0} must be more than {1} characters.")]
    public string? EncryptedData { get; set; }
    public bool IsValid(out string problemSource)
    {
        problemSource = string.Empty;

        if (string.IsNullOrEmpty(EncryptedData))
        {
            problemSource = "Invalid Encrypted Data";
            return false;
        }

        return true;
    }
}
