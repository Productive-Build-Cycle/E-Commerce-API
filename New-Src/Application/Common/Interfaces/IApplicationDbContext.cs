using Core.Entities;
using Core.Entities.Auth;
using Core.Entities.Auth.Relation;
using Core.Entities.Organ;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Application.Common.Interfaces;

public interface IApplicationDbContext
{
    // Auth
    DbSet<User> Users { get; }
    DbSet<Session> Sessions { get; }
    DbSet<Role> Roles { get; }
    DbSet<RoleClaim> RoleClaims { get; }
    DbSet<Menu> Menus { get; }
    DbSet<UserClaim> UserClaims { get; }
    DbSet<Service> Services { get; }

    // Junction Tables
    DbSet<UserRole> UserRoles { get; }
    DbSet<RoleMenu> RoleMenus { get; }
    DbSet<RoleService> RoleServices { get; }
    DbSet<MenuService> MenuServices { get; }

    // Base
    DbSet<Setting> Settings { get; }

    // Organization
    DbSet<Organization> Organizations { get; }
    DbSet<OrganizationMember> OrganizationMembers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

