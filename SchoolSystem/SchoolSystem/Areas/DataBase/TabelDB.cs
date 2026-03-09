using Dapper;
using Microsoft.Data.SqlClient;
using SchoolSystem.Data;
using System.Net;

namespace SchoolSystem.Areas.DataBase
{
    public class TabelDB
    {
        public int EditStudent(SqlConnection cn, Student s )
        {
            string sql = "UPDATE nestor.Student SET Address = @Address,GetBusscard = @GetBusscard, ExtraInfo = @ExtraInfo, Distance = @Distance WHERE Id = @Id";
            return cn.Execute(sql, new { Address = s.Address, GetBusscard = s.GetBusscard, ExtraInfo = s.ExtraInfo, Distance = s.Distance, Id = s.Id });
        }

        public async Task<IEnumerable<Group>> GetGroups(SqlConnection cn, string SchoolId)
        {
            string sql = "SELECT * FROM nestor.[Group] WHERE SchoolId = @Id";
            return await cn.QueryAsync<Group>(sql, new { Id = SchoolId });
        }

        public async Task<IEnumerable<Student>> GetStudents(SqlConnection cn, string GroupId)
        {
            string sql = "SELECT * FROM nestor.Student WHERE GroupId = @GroupId";
            return await cn.QueryAsync<Student>(sql, new { GroupId = GroupId });
        }
    }
}
