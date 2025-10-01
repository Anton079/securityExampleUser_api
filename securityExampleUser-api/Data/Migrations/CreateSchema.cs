using FluentMigrator;
using Microsoft.AspNetCore.Http.HttpResults;

namespace securityExampleStudent_api.Data.Migrations
{
    [Migration(15092025)]
    public class CreateSchema : Migration
    {
        public override void Up()
        {
            Create.Table("students")
                .WithColumn("Id").AsString().PrimaryKey()
                .WithColumn("UserName").AsString().NotNullable()
                .WithColumn("Role").AsString().NotNullable()
                .WithColumn("Email").AsString().NotNullable()
                .WithColumn("PasswordHash").AsString().NotNullable()
                .WithColumn("PasswordSalt").AsString().NotNullable();

            Create.Table("admins")
                .WithColumn("Id").AsString().PrimaryKey()
                .WithColumn("UserName").AsString().NotNullable()
                .WithColumn("Role").AsString().NotNullable()
                .WithColumn("Email").AsString().NotNullable()
                .WithColumn("PasswordHash").AsString().NotNullable()
                .WithColumn("PasswordSalt").AsString().NotNullable();

            Create.Table("books")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn("IdStudent").AsString().NotNullable()
                .WithColumn("Name").AsString().NotNullable()
                .WithColumn("Description").AsString().NotNullable();
        }

        public override void Down()
        {
            Delete.Table("students");
            Delete.Table("admins");
            Delete.Table("books");
        }
    }
}
