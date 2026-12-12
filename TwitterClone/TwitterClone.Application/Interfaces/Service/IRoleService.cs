using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces.Service
{
    public interface IRoleService
    {
        List<RoleDto> GetRoles();
    }
}
