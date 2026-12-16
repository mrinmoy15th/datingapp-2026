using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using API.DTOs;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class Seed
    {
        public static async Task SeedUsers(AppDbContext context)
        {
            if (await context.AppUsers.AnyAsync()) return;

            var memberData = await File.ReadAllTextAsync("Data/UserSeedData.json");
            var members = JsonSerializer.Deserialize<List<SeedUserDTO>>(memberData);

            if(members == null)
            {
                Console.WriteLine("No members found in the seed data.");
                return;
            }

            using var hmac = new System.Security.Cryptography.HMACSHA512();


            foreach (var member in members)
            {   
                var user = new AppUser
                {
                    Id = member.Id,
                    DisplayName = member.DisplayName,
                    Email = member.Email,
                    ImageUrl = member.ImageUrl,
                    PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes("Pa$$w0rd")),
                    PasswordSalt = hmac.Key,
                    Member = new Member
                    {
                        Id = member.Id,
                        DisplayName = member.DisplayName,
                        DateOfBirth = member.DateOfBirth,
                        Gender = member.Gender,
                        Description = member.Description,
                        ImageUrl = member.ImageUrl,
                        City = member.City,
                        Country = member.Country,
                        Created = member.Created,
                        LastActive = member.LastActive
                    }
                };

                user.Member.Photos.Add(new Photo
                {
                    Url = member.ImageUrl ?? "",
                    MemberId = member.Id
                });

                context.AppUsers.Add(user);
            }

            await context.SaveChangesAsync();
        }
    }
}