using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.Domain.Entities;
using TechnicalAssessment.Domain.Enums;

namespace TechnicalAssessment.Infrastructure.Data
{
    public static class AppDbInitiate
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Users.Any())
                return;

            context.Users.AddRange(new User
            {
                Id = 1,
                Name = "Administrator",
                Role = Role.Admin
            }, new User
            {
                Id = 2,
                Name = "Mohamad Semreen",
                Role = Role.User
            });

            context.Tasks.AddRange(
                new Tasks
                {
                    Id = 1,
                    Title = "User Task 1",
                    Description = "Genovation AI Technical Task 1",
                    UserId = 2,
                    Status = (int)Domain.Enums.TaskStatus.Pending
                },
                new Tasks
                {
                    Id = 2,
                    Title = "User Task 2",
                    Description = "Genovation AI Technical Task 2",
                    UserId = 2,
                    Status = (int)Domain.Enums.TaskStatus.Failed
                },
                new Tasks
                {
                    Id = 3,
                    Title = "Admin Task 1",
                    UserId = 1,
                    Status = (int)Domain.Enums.TaskStatus.Finished
                }
            );

            context.SaveChanges();
        }
    }
}
