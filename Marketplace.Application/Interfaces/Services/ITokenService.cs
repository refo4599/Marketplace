using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Marketplace.Domain.Entities;

namespace Marketplace.Application.Interfaces.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
        Guid? ValidateToken(string token);
    }
}