using System;
using API.Entities;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class LikesRepository(AppDbContext context) : ILikesRepository
{
    public void AddLike(MemberLike like)
    {
        context.Likes.Add(like);
    }

    public void DeleteLike(MemberLike like)
    {
        context.Likes.Remove(like);
    }

    public async Task<IReadOnlyList<string>> GetCurrentMemberLikeIds(string memberId)
    {
        return await context.Likes
            .Where(x => x.SourceMemberId == memberId)
            .Select(x => x.TargetMemberId)
            .ToListAsync();
    }

    public async Task<MemberLike> GetMemberLike(string sourceMemberId, string targetMemberId)
    {
        return await context.Likes
            .FirstOrDefaultAsync(x => x.SourceMemberId == sourceMemberId && x.TargetMemberId == targetMemberId);
    }

    public async Task<IReadOnlyList<Member>> GetMemberLikes(string predicate, string memberId)
    {
        return predicate switch
        {
            "liked" => await context.Likes
                .Where(x => x.SourceMemberId == memberId)
                .Select(x => x.TargetMember)
                .ToListAsync(),
            "likedBy" => await context.Likes
                .Where(x => x.TargetMemberId == memberId)
                .Select(x => x.SourceMember)
                .ToListAsync(),
            _ => throw new ArgumentException("Invalid predicate value. Must be 'liked' or 'likedBy'.")
        };
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }
}
