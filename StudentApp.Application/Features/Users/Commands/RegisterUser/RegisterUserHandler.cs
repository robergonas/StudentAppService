using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentApp.Domain.Entities;
using StudentApp.Infrastructure.Persistence;
using StudentApp.Infrastructure.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp.Application.Features.Users.Commands.RegisterUser
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly StudentAppContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserHandler(StudentAppContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken ct)
        {
            // 1. Validar si el estudiante existe
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.DocumentNumber == request.DocumentNumber, ct);

            if (student == null)
                throw new Exception("El estudiante no está registrado en el sistema.");

            // 2. Validar si ya tiene un usuario creado
            var existingUser = await _context.Users
                .AnyAsync(u => u.StudentId == student.Id, ct);

            if (existingUser)
                throw new Exception("Este estudiante ya tiene una cuenta de acceso.");

            // 3. Crear el usuario con Hash de contraseña (OWASP)
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                StudentId = student.Id,
                Username = request.Username,
                PasswordHash = _passwordHasher.Hash(request.Password), // BCrypt
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync(ct);

            return newUser.Id;
        }
    }
}
