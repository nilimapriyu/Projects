using AutoMapper;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Reporting.Domain.Enums;
using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Domain.Models;

namespace FinDavos.Reporting.Application.Services;

public sealed class FolderService(
    IFolderRepository folderRepository,
    IMapper mapper) : IFolderService
{
    public async Task<IReadOnlyList<FolderDto>> GetFoldersAsync(
        string userSubjectId,
        bool isAdmin,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var folders = await folderRepository.GetAccessibleAsync(userSubjectId, isAdmin, search, cancellationToken);
        return mapper.Map<IReadOnlyList<FolderDto>>(folders);
    }

    public async Task<FolderDto> CreateFolderAsync(
        CreateFolderDto dto,
        string userSubjectId,
        CancellationToken cancellationToken = default)
    {
        if (dto.ParentFolderId.HasValue)
        {
            var parent = await folderRepository.GetByIdAsync(dto.ParentFolderId.Value, cancellationToken)
                         ?? throw new KeyNotFoundException($"Parent folder {dto.ParentFolderId} not found.");
            EnsureWriteAccess(parent, userSubjectId, isAdmin: false);
        }

        var folder = new Folder
        {
            Name = dto.Name.Trim(),
            ParentFolderId = dto.ParentFolderId,
            OwnerSubjectId = userSubjectId
        };

        await folderRepository.AddAsync(folder, cancellationToken);
        await folderRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<FolderDto>(folder);
    }

    public async Task<FolderDto> RenameFolderAsync(
        Guid id,
        UpdateFolderDto dto,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var folder = await folderRepository.GetByIdAsync(id, cancellationToken)
                     ?? throw new KeyNotFoundException($"Folder {id} not found.");

        EnsureWriteAccess(folder, userSubjectId, isAdmin);

        folder.Name = dto.Name.Trim();
        folder.UpdatedAt = DateTime.UtcNow;

        await folderRepository.UpdateAsync(folder, cancellationToken);
        await folderRepository.SaveChangesAsync(cancellationToken);

        return mapper.Map<FolderDto>(folder);
    }

    public async Task DeleteFolderAsync(
        Guid id,
        string userSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var folder = await folderRepository.GetByIdAsync(id, cancellationToken)
                     ?? throw new KeyNotFoundException($"Folder {id} not found.");

        if (!isAdmin && !string.Equals(folder.OwnerSubjectId, userSubjectId, StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("Only the folder owner or an Admin can delete this folder.");
        }

        folder.IsDeleted = true;
        folder.UpdatedAt = DateTime.UtcNow;

        await folderRepository.UpdateAsync(folder, cancellationToken);
        await folderRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task GrantPermissionAsync(
        Guid folderId,
        GrantFolderPermissionDto dto,
        string actorSubjectId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var folder = await folderRepository.GetByIdAsync(folderId, cancellationToken)
                     ?? throw new KeyNotFoundException($"Folder {folderId} not found.");

        if (!isAdmin && !string.Equals(folder.OwnerSubjectId, actorSubjectId, StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("Only the folder owner or an Admin can manage permissions.");
        }

        var existing = folder.Permissions.FirstOrDefault(p => p.UserSubjectId == dto.UserSubjectId);
        if (existing is not null)
        {
            existing.AccessLevel = dto.AccessLevel;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            await folderRepository.AddPermissionAsync(new FolderPermission
            {
                FolderId = folderId,
                UserSubjectId = dto.UserSubjectId,
                AccessLevel = dto.AccessLevel
            }, cancellationToken);
        }

        await folderRepository.SaveChangesAsync(cancellationToken);
    }

    internal static bool HasReadAccess(Folder folder, string userSubjectId, bool isAdmin) =>
        isAdmin
        || string.Equals(folder.OwnerSubjectId, userSubjectId, StringComparison.Ordinal)
        || folder.Permissions.Any(p => p.UserSubjectId == userSubjectId);

    internal static void EnsureWriteAccess(Folder folder, string userSubjectId, bool isAdmin)
    {
        if (isAdmin || string.Equals(folder.OwnerSubjectId, userSubjectId, StringComparison.Ordinal))
        {
            return;
        }

        var hasWrite = folder.Permissions.Any(p =>
            p.UserSubjectId == userSubjectId && p.AccessLevel >= AccessLevel.Write);

        if (!hasWrite)
        {
            throw new UnauthorizedAccessException("You do not have write access to this folder.");
        }
    }
}
