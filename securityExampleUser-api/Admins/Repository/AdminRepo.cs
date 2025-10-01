using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Admins.Dto;
using securityExampleStudent_api.Admins.Models;
using securityExampleStudent_api.Data;
using System.Data.Entity;

namespace securityExampleStudent_api.Admins.Repository
{
    public class AdminRepo:IAdminRepo
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;

        public AdminRepo(IMapper mapper, AppDbContext db)
        {
            _mapper = mapper;
            _db = db;
        }

        public async Task<Admin> CreateAdmin(Admin admin)
        {
            _db.Admins.Add(admin);
            await _db.SaveChangesAsync();
            return admin;
        }

    }
}
