using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Books.Models;
using securityExampleStudent_api.Data;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Exceptions;
using securityExampleStudent_api.Students.Models;
using securityExampleUser_api.Auth.Models;
using securityExampleUser_api.System.Id;
using System.Reflection.Emit;

namespace securityExampleStudent_api.Students.Repository
{
    public class StudentRepo:IStudentRepo
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;

        public StudentRepo(IMapper mapper, AppDbContext db)
        {
            _mapper = mapper;
            _db = db;
        }

        public async Task<GetAllStudentDto> GetAllAsync()
        {
            var student = await _db.Students
                .AsNoTracking()
                .ToListAsync();

            var mappedUsers = _mapper.Map<List<StudentResponse>>(student);

            return new GetAllStudentDto
            {
                ListStudent = mappedUsers
            };
        }

        public async Task<StudentResponse> CreateStudent(CreateRequestStudent studentReq)
        {
            var student = _mapper.Map<Student>(studentReq);

            student.Id = IdGenerator.New("student");
            student.Role = SystemRoles.User;//Student

            if (!string.IsNullOrEmpty(studentReq.Password))
            {
                var hp = securityExampleStudent_api.Auth.Service.PasswordHasher.HashPaswword(studentReq.Password);
                student.PasswordHash = hp.Hash;
                student.PasswordSalt = hp.Salt;
            }

            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            var studentResponse = _mapper.Map<StudentResponse>(student);
            return studentResponse;
        }

        public async Task<StudentResponse> FindStudentByName(string name)
        {
            Student searched = await _db.Students.FirstOrDefaultAsync(m => m.UserName == name);

            StudentResponse response = _mapper.Map<StudentResponse>(searched);

            return response;
        }

        public async Task<StudentResponse> DeleteStudent(string id)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                throw new StudentNotFoundException();

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();

            return _mapper.Map<StudentResponse>(student);
        }

        public async Task<StudentResponse> FindStudentById(string id)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            return _mapper.Map<StudentResponse>(student);
        }

    }
}
