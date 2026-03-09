using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using SchoolSystem.Data;
using Dapper;
using System.Net;

namespace SchoolSystem.Areas.DataBase
{
    public class WizardDB
    {
        public async Task<string> GetCurEntId(SqlConnection cn, string UserId)
        {
            string sql = "SELECT SchoolId FROM nestor.AspNetUsers WHERE Id = @UserId";
            return await cn.QuerySingleAsync<string>(sql, new { UserId });
        }
        public int CreateGroup(SqlConnection cn, Group g)
        {
            string sql = "INSERT INTO nestor.[Group] (Id,SchoolId,SchoolAddress,Name) VALUES (@Id,@SchoolId,@SchoolAddress,@Name)";
            return cn.Execute(sql, new { Id = g.Id, SchoolId = g.SchoolId, SchoolAddress = g.SchoolAddress, Name = g.Name });
        }
        public int CreateStudent(SqlConnection cn, Student s)
        {
            string sql = "INSERT INTO nestor.Student (Id,SchoolId,GroupId,Name,SecondName,Distance,GetBusscard,Address,ExtraInfo) VALUES (@Id,@SchoolId,@GroupId,@Name,@SecondName,@Distance,@GetBusscard,@Address,@ExtraInfo)";
            return cn.Execute(sql, new { Id = s.Id, SchoolId = s.SchoolId, GroupId = s.GroupId, Name = s.Name, SecondName = s.SecondName, Distance = s.Distance, GetBusscard = s.GetBusscard, Address = s.Address, ExtraInfo = s.ExtraInfo });
        }
    }
}
