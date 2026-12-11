using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Repositories
{
    public static class SqlSugarExtensions
    {
        public static List<T> Distinct<T>(this ISugarQueryable<T> queryable)
        {
            return queryable.ToList().Distinct().ToList();
        }

        public static List<TResult> Distinct<T, TResult>(this ISugarQueryable<T> queryable, System.Linq.Expressions.Expression<System.Func<T, TResult>> expression)
        {
            return queryable.Select(expression).ToList().Distinct().ToList();
        }
    }
}
