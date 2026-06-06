using System.Data.SqlClient;

namespace demo.Infrastructure.Data
{
    public interface ISqlConnectionFactory
    {
        SqlConnection Create();
    }
}
