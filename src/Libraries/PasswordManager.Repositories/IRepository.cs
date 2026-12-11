using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace PasswordManager.Repositories
{
    public interface IRepository<T> where T : class, new()
    {
        T FindById(object pkValue);
        IEnumerable<T> FindAll();
        IEnumerable<T> FindListByClause(Expression<Func<T, bool>> predicate, string orderBy = "");
        T FindByClause(Expression<Func<T, bool>> predicate);
        long Insert(T entity);
        bool Update(T entity);
        bool Delete(T entity);
        bool Delete(Expression<Func<T, bool>> @where);
        bool DeleteById(object id);
        bool DeleteByIds(object[] ids);
        IPagedList<T> FindPagedList(Expression<Func<T, bool>> predicate, string orderBy = "", int pageIndex = 1, int pageSize = 20);
    }
}
