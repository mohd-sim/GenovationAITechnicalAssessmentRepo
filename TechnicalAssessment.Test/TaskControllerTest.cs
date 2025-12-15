using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.API.Controllers;
using TechnicalAssessment.Application.Services;
using TechnicalAssessment.Domain.Entities;
using TechnicalAssessment.Domain.Enums;
using TechnicalAssessment.Infrastructure.Data;
using TechnicalAssessment.Infrastructure.Repositories;

namespace TechnicalAssessment.Test
{
    public class TaskControllerTest
    {
        private readonly AppDbContext _context;
        private readonly TasksService _tasksService;
        private readonly TasksController _controller;

        public TaskControllerTest()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDb").Options;

            _context = new AppDbContext(options);
            _context.Users.AddRange(
                new User { Id = 1, Name = "Admin", Role = Role.Admin },
                new User { Id = 2, Name = "User", Role = Role.User }
            );

            _context.Tasks.AddRange(
                new Tasks { Id = 1, Title = "Admin Task", Description = "Admin Desc", UserId = 1, Status = (int)Domain.Enums.TaskStatus.Pending },
                new Tasks { Id = 2, Title = "User Task", Description = "User Desc", UserId = 2, Status = (int)Domain.Enums.TaskStatus.Finished }
            );

            _context.SaveChanges();

            var genericRepository = new GenericRepository<Tasks>(_context);

            _tasksService = new TasksService(genericRepository, _context);
            _controller = new TasksController(_tasksService);

            var admin = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "Admin")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = admin }
            };
        }

        [Fact]
        public async Task Admin_Can_Get_All_Tasks()
        {
            var result = await _controller.GetAllTasks();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var tasks = Assert.IsAssignableFrom<IEnumerable<Tasks>>(okResult.Value);
            Assert.Equal(2, tasks.Count());
        }

        [Fact]
        public async Task User_Can_Only_See_Assigned_Tasks()
        {
            _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "2"),
                new Claim(ClaimTypes.Role, "User")
            }, "mock"));

            var result = await _controller.GetAllTasks();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var tasks = Assert.IsAssignableFrom<IEnumerable<Tasks>>(okResult.Value);
            Assert.Single(tasks);
            Assert.All(tasks, t => Assert.Equal(2, t.UserId));
        }
    }
}
